using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.Reports;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmHoaDon : Form
    {
        private DataTable invoices, pending;
        private int detailVersion;
        private bool loading, syncing;
        private string selectedKey;

        public frmHoaDon()
        {
            InitializeComponent();
            HydroScreen.Prepare(this);
            dtpKy.Value = DateTime.Today;
            if (cboFilter.Items.Count > 0) cboFilter.SelectedIndex = 0;

            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            dtpKy.ValueChanged += async (s, e) => { if (!loading) await LoadDataAsync(); };
            btnReset.Click += (s, e) =>
            {
                syncing = true;
                txtSearch.Clear();
                if (cboTuyen.Items.Count > 0) cboTuyen.SelectedIndex = 0;
                if (cboFilter.Items.Count > 0) cboFilter.SelectedIndex = 0;
                syncing = false;
                ApplyFilter();
            };
            txtSearch.TextChanged += (s, e) => { if (!syncing) ApplyFilter(); };
            cboTuyen.SelectedIndexChanged += (s, e) => { if (!loading && !syncing) ApplyFilter(); };
            cboFilter.SelectedIndexChanged += (s, e) => { if (!loading && !syncing) ApplyFilter(); };

            dgvList.CellClick += async (s, e) => { if (e.RowIndex >= 0) await ShowInvoiceAsync(); };
            dgvList.KeyUp += async (s, e) => await ShowInvoiceAsync();
            dgvChoLap.CellClick += (s, e) => { if (e.RowIndex >= 0) PreviewSelectedGridRow(); };
            dgvChoLap.KeyUp += (s, e) => PreviewSelectedGridRow();
            cboKhachHangChoLap.SelectedIndexChanged += (s, e) => { if (!loading && !syncing) SelectPendingFromCombo(); };
            tabDanhSach.SelectedIndexChanged += async (s, e) =>
            {
                if (loading) return;
                if (tabDanhSach.SelectedTab == tabHoaDon)
                {
                    syncing = true;
                    cboKhachHangChoLap.SelectedIndex = -1;
                    syncing = false;
                    selectedKey = null;
                    await ShowInvoiceAsync();
                }
                else PreviewSelectedGridRow();
            };

            bool write = PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "KeToan";
            btnCreate.Text = "Lập HĐ nháp";
            btnCreate.Enabled = btnIssue.Enabled = btnCancel.Enabled = write;
            btnCreate.Click += async (s, e) => await InvoiceAction("create");
            btnIssue.Click += async (s, e) => await InvoiceAction("issue");
            btnCancel.Click += async (s, e) => await InvoiceAction("cancel");
            lblActionNote.Text = "Chọn tuyến hoặc khách hàng đã chốt chỉ số để xem tạm tính lũy tiến, lập và xuất hóa đơn.";

            var bar = NghiepVuUI.Toolbar(this);
            if (write)
            {
                NghiepVuUI.Action(bar, "Lập + Phát hành KH chọn", async (s, e) => await InvoiceAction("create_issue"));
                NghiepVuUI.Action(bar, "Lập HĐ theo tuyến/kỳ", async (s, e) => await InvoiceAction("route_create"));
                NghiepVuUI.Action(bar, "Phát hành nháp theo tuyến/kỳ", async (s, e) => await InvoiceAction("route_issue"));
            }
            NghiepVuUI.Action(bar, "Xuất Hóa đơn GTGT", (s, e) => PrintOfficialInvoice());
            NghiepVuUI.Action(bar, "In giấy báo tiền nước", (s, e) => PrintNotice());
        }

        private string SelectedRouteCode()
        {
            return cboTuyen.SelectedValue == null || cboTuyen.SelectedValue is DataRowView
                ? ""
                : Convert.ToString(cboTuyen.SelectedValue).Trim();
        }

        private string SelectedRouteLabel()
        {
            string code = SelectedRouteCode();
            return code.Length == 0 ? "Toàn kỳ" : cboTuyen.Text;
        }

        private string ResolvePendingContract()
        {
            if (tabDanhSach.SelectedTab != tabChoLap)
            {
                tabDanhSach.SelectedTab = tabChoLap;
                throw new InvalidOperationException("Hãy chọn khách hàng trong danh sách 'Khách hàng chờ lập HĐ' (hoặc dùng nút 'Lập HĐ theo tuyến/kỳ' dưới thanh công cụ).");
            }
            if (cboKhachHangChoLap.SelectedIndex >= 0 && cboKhachHangChoLap.SelectedValue != null && !(cboKhachHangChoLap.SelectedValue is DataRowView))
                return Convert.ToString(cboKhachHangChoLap.SelectedValue);
            var row = HydroScreen.Selected(dgvChoLap);
            if (row == null)
                throw new InvalidOperationException("Chọn khách hàng đã chốt chỉ số cần lập hóa đơn.");
            if (!Convert.ToBoolean(row["DuDieuKien"]))
                throw new InvalidOperationException("Hợp đồng " + row["MaHopDong"] + " (" + row["HoTen"] + ") chưa chốt đủ chỉ số các đồng hồ trong kỳ.");
            return Convert.ToString(row["MaHopDong"]);
        }

        private async Task InvoiceAction(string action)
        {
            if (loading) return;
            try
            {
                int month = dtpKy.Value.Month, year = dtpKy.Value.Year;
                string focusInvoice = null, statusNote = "Đã cập nhật hóa đơn.";

                if (action == "create" || action == "create_issue")
                {
                    string contract = ResolvePendingContract();
                    DateTime? due = NghiepVuUI.DueDate(this);
                    if (!due.HasValue) return;
                    using (var tx = new GiaoDichNghiepVu())
                    {
                        focusInvoice = NghiepVuChinh.CreateInvoice(tx, contract, month, year, due.Value);
                        if (action == "create_issue") NghiepVuChinh.Issue(tx, focusInvoice);
                        tx.Commit();
                    }
                    tabDanhSach.SelectedTab = tabHoaDon;
                    statusNote = action == "create_issue"
                        ? "Đã lập và phát hành hóa đơn " + focusInvoice + "."
                        : "Đã lập hóa đơn nháp " + focusInvoice + ". Kiểm tra chi tiết rồi bấm Phát hành.";
                }
                else if (action == "route_create")
                {
                    DateTime? due = NghiepVuUI.DueDate(this);
                    if (!due.HasValue) return;
                    string route = SelectedRouteCode(), scopeText = SelectedRouteLabel();
                    List<string> created;
                    int skipped;
                    using (var tx = new GiaoDichNghiepVu())
                    {
                        var scopePending = NghiepVuChinh.QueryPendingContracts(month, year, route, tx);
                        skipped = scopePending.AsEnumerable().Count(r => !Convert.ToBoolean(r["DuDieuKien"]));
                        created = NghiepVuChinh.CreateInvoicesByScope(tx, month, year, due.Value, route, false);
                        tx.Commit();
                    }
                    focusInvoice = created.FirstOrDefault();
                    tabDanhSach.SelectedTab = tabHoaDon;
                    statusNote = string.Format("Đã lập {0} hóa đơn nháp ({1}){2}",
                        created.Count, scopeText, skipped > 0 ? "; bỏ qua " + skipped + " hợp đồng chưa chốt đủ đồng hồ." : ".");
                }
                else if (action == "route_issue")
                {
                    string route = SelectedRouteCode(), scopeText = SelectedRouteLabel();
                    if (MessageBox.Show(this, "Phát hành toàn bộ hóa đơn nháp còn hạn thanh toán của phạm vi: " + scopeText + "?", "Phát hành theo tuyến/kỳ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    int issued;
                    using (var tx = new GiaoDichNghiepVu())
                    {
                        issued = NghiepVuChinh.IssueInvoicesByScope(tx, month, year, route);
                        tx.Commit();
                    }
                    tabDanhSach.SelectedTab = tabHoaDon;
                    statusNote = string.Format("Đã phát hành {0} hóa đơn ({1}).", issued, scopeText);
                }
                else
                {
                    if (tabDanhSach.SelectedTab != tabHoaDon) tabDanhSach.SelectedTab = tabHoaDon;
                    var row = HydroScreen.Selected(dgvList);
                    if (row == null) throw new InvalidOperationException("Chọn hóa đơn cần xử lý ở tab 'Hóa đơn trong kỳ'.");
                    string maHD = Convert.ToString(row["MaHoaDon"]);
                    if (action == "issue")
                    {
                        if (MessageBox.Show(this, "Phát hành hóa đơn " + maHD + " và ghi nhận công nợ?", "Phát hành", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;
                        using (var tx = new GiaoDichNghiepVu()) { NghiepVuChinh.Issue(tx, maHD); tx.Commit(); }
                        focusInvoice = maHD;
                        statusNote = "Đã phát hành hóa đơn " + maHD + ". Có thể xuất Hóa đơn GTGT.";
                    }
                    else
                    {
                        string reason = NghiepVuUI.Prompt(this, "Hủy hóa đơn nháp", "Nhập lý do; hóa đơn đã phát hành phải xử lý qua ticket.");
                        if (reason == null) return;
                        using (var tx = new GiaoDichNghiepVu()) { NghiepVuChinh.CancelInvoice(tx, maHD, reason); tx.Commit(); }
                        statusNote = "Đã hủy hóa đơn " + maHD + ".";
                    }
                }

                await LoadDataAsync(focusInvoice);
                lblStatus.Text = statusNote;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintOfficialInvoice()
        {
            try
            {
                if (tabDanhSach.SelectedTab != tabHoaDon)
                {
                    tabDanhSach.SelectedTab = tabHoaDon;
                    throw new InvalidOperationException("Chọn hóa đơn đã phát hành ở tab 'Hóa đơn trong kỳ' để xuất Hóa đơn GTGT.");
                }
                var row = HydroScreen.Selected(dgvList);
                if (row == null) throw new InvalidOperationException("Chọn hóa đơn đã phát hành ở tab 'Hóa đơn trong kỳ' để xuất Hóa đơn GTGT.");
                string maHD = Convert.ToString(row["MaHoaDon"]);
                using (var viewer = new frmXemBaoCaoCrystal(BaoCaoDichVu.TaoReportHoaDon(maHD), "Hóa đơn GTGT tiền nước — " + maHD, "HoaDonGTGT_" + maHD))
                    viewer.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Xuất Hóa đơn GTGT", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void PrintNotice()
        {
            try
            {
                if (tabDanhSach.SelectedTab != tabHoaDon)
                {
                    tabDanhSach.SelectedTab = tabHoaDon;
                    throw new InvalidOperationException("Chọn hóa đơn ở tab 'Hóa đơn trong kỳ' để in giấy báo.");
                }
                var row = HydroScreen.Selected(dgvList);
                if (row == null) throw new InvalidOperationException("Chọn hóa đơn cần in giấy báo.");
                string maHD = Convert.ToString(row["MaHoaDon"]);
                using (var viewer = new frmXemBaoCaoCrystal(BaoCaoDichVu.TaoReportGiayBao(maHD), "Giấy báo tiền nước — " + maHD, "GiayBao_" + maHD))
                    viewer.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "In giấy báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private SqlParameter[] Period(DateTime date)
        {
            return new[] { new SqlParameter("@month", date.Month), new SqlParameter("@year", date.Year) };
        }

        private async Task LoadDataAsync(string selectInvoiceId = null)
        {
            if (loading) return;
            if (!HydroScreen.CanReadFinance) { lblStatus.Text = "Tài khoản không có quyền xem hóa đơn."; return; }
            loading = true; btnRefresh.Enabled = dtpKy.Enabled = false; lblStatus.Text = "Đang tải hóa đơn...";
            try
            {
                DateTime period = dtpKy.Value;
                string oldRoute = SelectedRouteCode();

                var routeTable = await HydroScreen.ReadAsync("SELECT MaTuyen, TenTuyen FROM TuyenNuoc ORDER BY MaTuyen");
                var allRow = routeTable.NewRow();
                allRow["MaTuyen"] = "";
                allRow["TenTuyen"] = "Tất cả tuyến";
                routeTable.Rows.InsertAt(allRow, 0);

                var bills = await HydroScreen.ReadAsync(@"
                    SELECT h.*, k.HoTen, hd.MaTuyen, t.TenTuyen,
                           CASE WHEN h.TrangThai IN(N'Nháp',N'Đã hủy') THEN 0 ELSE h.TongTienThanhToan-h.SoTienDaThu END AS ConNo
                    FROM HoaDon h
                    JOIN KhachHang k ON h.MaKH = k.MaKH
                    JOIN HopDong hd ON hd.MaHopDong = h.MaHopDong
                    JOIN TuyenNuoc t ON t.MaTuyen = hd.MaTuyen
                    WHERE h.KyThang = @month AND h.KyNam = @year
                    ORDER BY h.MaHoaDon", Period(period));

                var pendingContracts = await Task.Run(() => NghiepVuChinh.QueryPendingContracts(period.Month, period.Year));
                if (IsDisposed || Disposing) return;

                syncing = true;
                cboTuyen.DataSource = routeTable;
                cboTuyen.ValueMember = "MaTuyen";
                cboTuyen.DisplayMember = "TenTuyen";
                if (routeTable.AsEnumerable().Any(r => Convert.ToString(r["MaTuyen"]) == oldRoute))
                    cboTuyen.SelectedValue = oldRoute;
                syncing = false;

                invoices = bills;
                pending = pendingContracts;
                ApplyFilter(selectInvoiceId);
                if (!string.IsNullOrEmpty(selectInvoiceId) && tabDanhSach.SelectedTab == tabHoaDon)
                    await ShowInvoiceAsync();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                invoices = pending = null;
                dgvList.DataSource = dgvChoLap.DataSource = null;
                cboKhachHangChoLap.DataSource = null;
                ClearDetail();
                lblStatus.Text = HydroScreen.Failure(ex);
                lblChoLap.Text = lblStatus.Text;
            }
            finally
            {
                loading = false;
                if (!IsDisposed) btnRefresh.Enabled = dtpKy.Enabled = true;
            }
        }

        private void ApplyFilter(string selectInvoiceId = null)
        {
            if (IsDisposed || Disposing) return;
            selectedKey = null;
            ClearDetail();

            string route = SelectedRouteCode();
            string status = cboFilter.SelectedItem == null ? "Tất cả" : Convert.ToString(cboFilter.SelectedItem);

            var bills = HydroScreen.FilterView(invoices, txtSearch.Text, r =>
                (route.Length == 0 || Convert.ToString(r["MaTuyen"]) == route) &&
                (status == "Tất cả" || Convert.ToString(r["TrangThai"]) == status));
            var readings = HydroScreen.FilterView(pending, txtSearch.Text, r =>
                route.Length == 0 || Convert.ToString(r["MaTuyen"]) == route);

            if (!ReferenceEquals(dgvList.DataSource, bills)) dgvList.DataSource = bills;
            if (!ReferenceEquals(dgvChoLap.DataSource, readings)) dgvChoLap.DataSource = readings;

            if (pending != null && readings != null)
            {
                var ready = pending.Clone();
                foreach (DataRowView drv in readings)
                    if (Convert.ToBoolean(drv.Row["DuDieuKien"])) ready.ImportRow(drv.Row);

                syncing = true;
                if (cboKhachHangChoLap.BindingContext == null) cboKhachHangChoLap.BindingContext = BindingContext;
                cboKhachHangChoLap.DataSource = ready;
                cboKhachHangChoLap.ValueMember = "MaHopDong";
                cboKhachHangChoLap.DisplayMember = "HienThi";
                cboKhachHangChoLap.SelectedIndex = -1;
                syncing = false;

                lblChoLap.Text = string.Format("Đủ chỉ số sẵn sàng lập: {0} khách hàng / {1} hợp đồng chưa lập HĐ trong phạm vi.",
                    ready.Rows.Count, readings.Count);
            }
            else
            {
                lblChoLap.Text = "Chưa tải dữ liệu.";
            }

            lblStatus.Text = HydroScreen.CountText(bills);

            if (!string.IsNullOrEmpty(selectInvoiceId))
            {
                for (int i = 0; i < dgvList.Rows.Count; i++)
                {
                    var drv = dgvList.Rows[i].DataBoundItem as DataRowView;
                    if (drv != null && Convert.ToString(drv.Row["MaHoaDon"]) == selectInvoiceId)
                    {
                        dgvList.ClearSelection();
                        dgvList.Rows[i].Selected = true;
                        if (dgvList.Columns.Count > 0) dgvList.CurrentCell = dgvList.Rows[i].Cells[0];
                        break;
                    }
                }
            }

            if (tabDanhSach.SelectedTab == tabChoLap)
                PreviewSelectedGridRow();
        }

        private void SelectPendingFromCombo()
        {
            if (IsDisposed || Disposing || cboKhachHangChoLap.SelectedIndex < 0 || cboKhachHangChoLap.SelectedValue == null) return;
            string contract = Convert.ToString(cboKhachHangChoLap.SelectedValue);
            syncing = true;
            for (int i = 0; i < dgvChoLap.Rows.Count; i++)
            {
                var drv = dgvChoLap.Rows[i].DataBoundItem as DataRowView;
                if (drv != null && Convert.ToString(drv.Row["MaHopDong"]) == contract)
                {
                    dgvChoLap.ClearSelection();
                    dgvChoLap.Rows[i].Selected = true;
                    if (dgvChoLap.Columns.Count > 0) dgvChoLap.CurrentCell = dgvChoLap.Rows[i].Cells[0];
                    break;
                }
            }
            syncing = false;
            ShowPendingContractPreview(contract);
        }

        private void PreviewSelectedGridRow()
        {
            if (IsDisposed || Disposing || syncing) return;
            var row = HydroScreen.Selected(dgvChoLap);
            if (row == null) { ClearDetail(); return; }
            string contract = Convert.ToString(row["MaHopDong"]);
            bool ready = Convert.ToBoolean(row["DuDieuKien"]);
            syncing = true;
            if (ready && cboKhachHangChoLap.DataSource != null)
                cboKhachHangChoLap.SelectedValue = contract;
            else
                cboKhachHangChoLap.SelectedIndex = -1;
            syncing = false;

            if (!ready)
            {
                selectedKey = "PENDING:" + contract;
                ClearDetail();
                lblSelected.Text = row["MaKH"] + " - " + row["HoTen"] + " (" + contract + ") — " + row["TrangThai"];
                lblDue.Text = "Cần ghi & chốt đủ chỉ số mọi đồng hồ của hợp đồng trước khi lập hóa đơn.";
                return;
            }
            ShowPendingContractPreview(contract);
        }

        private void ShowPendingContractPreview(string contract)
        {
            if (string.IsNullOrWhiteSpace(contract)) return;
            string key = "PREVIEW:" + contract + ":" + dtpKy.Value.ToString("yyyyMM");
            if (key == selectedKey) return;
            selectedKey = key;
            ClearDetail();
            try
            {
                var p = NghiepVuChinh.PreviewContract(contract, dtpKy.Value.Month, dtpKy.Value.Year);
                dgvDetail.DataSource = p.Lines;
                lblSelected.Text = string.Format("Tạm tính: {0} - {1} ({2} | {3} | {4})",
                    p.MaKH, p.HoTen, p.MaHopDong, p.TenLoaiKH, HydroTheme.FormatM3(p.Volume));
                lblTotal.Text = "Tổng tạm tính: " + HydroTheme.FormatVnd(p.Total);
                lblTax.Text = "Nước: " + HydroTheme.FormatVnd(p.Water) + " | VAT (" + p.VatRate.ToString("0.##") + "%): " + HydroTheme.FormatVnd(p.Vat) + " | BVMT (" + p.FeeRate.ToString("0.##") + "%): " + HydroTheme.FormatVnd(p.Fee);
                lblPaid.Text = "Hệ số định mức: " + p.Factor.ToString("0.##") + " | Chưa phát hành công nợ";
                lblDue.Text = "Trạng thái: Sẵn sàng lập hóa đơn kỳ " + dtpKy.Value.ToString("MM/yyyy");
            }
            catch (Exception ex)
            {
                lblSelected.Text = "Chưa thể tạm tính " + contract + ": " + ex.Message;
            }
        }

        private void ClearDetail()
        {
            if (IsDisposed || Disposing) return;
            ++detailVersion;
            dgvDetail.DataSource = null;
            lblSelected.Text = "Chọn hóa đơn hoặc khách hàng chờ lập để xem chi tiết bậc thang lũy tiến";
            lblTotal.Text = "Tổng thanh toán: — ₫";
            lblTax.Text = "Tiền nước: — ₫  |  Thuế & phí: — ₫";
            lblPaid.Text = "Đã thu: — ₫  |  Còn phải thu: — ₫";
            lblDue.Text = "Hạn thanh toán: —";
        }

        private async Task ShowInvoiceAsync()
        {
            if (IsDisposed || Disposing) return;
            var row = HydroScreen.Selected(dgvList);
            string key = row == null ? null : Convert.ToString(row["MaHoaDon"]);
            if (key == selectedKey) return;
            selectedKey = key;
            ClearDetail();
            if (row == null) return;
            int version = detailVersion;
            lblSelected.Text = row["MaHoaDon"] + "  |  " + row["HoTen"] + "  |  " + row["TenTuyen"];
            lblTotal.Text = "Tổng: " + HydroTheme.FormatVnd((decimal)row["TongTienThanhToan"]);
            lblTax.Text = "Nước: " + HydroTheme.FormatVnd((decimal)row["TienNuocTruocThue"]) + " | Thuế/phí: " + HydroTheme.FormatVnd((decimal)row["TienVAT"] + (decimal)row["TienPhiBVMT"]);
            lblPaid.Text = "Đã thu: " + HydroTheme.FormatVnd((decimal)row["SoTienDaThu"]) + " | Nợ: " + HydroTheme.FormatVnd((decimal)row["ConNo"]);
            lblDue.Text = "Hạn thu: " + ((DateTime)row["HanThanhToan"]).ToString("dd/MM/yyyy") + " | " + row["TrangThai"];
            try
            {
                var detail = await HydroScreen.ReadAsync("SELECT TenBac,SoM3Tinh,DonGiaApDung,ThanhTien FROM ChiTietHoaDon WHERE MaHoaDon=@id ORDER BY BacThu", new SqlParameter("@id", row["MaHoaDon"]));
                if (!IsDisposed && version == detailVersion) dgvDetail.DataSource = detail;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && version == detailVersion) lblSelected.Text = HydroScreen.Failure(ex);
            }
        }
    }
}
