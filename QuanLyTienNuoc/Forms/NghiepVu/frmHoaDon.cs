using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using System.Linq;
using System.Text;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmHoaDon : Form
    {
        private DataTable invoices, pending;
        private int detailVersion;
        private bool loading;
        private string selectedKey;
        public frmHoaDon()
        {
            InitializeComponent(); HydroScreen.Prepare(this); dtpKy.Value = DateTime.Today;
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            dtpKy.ValueChanged += async (s, e) => await LoadDataAsync();
            btnReset.Click += (s, e) => txtSearch.Clear();
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            dgvList.CellClick += async (s, e) => { if (e.RowIndex >= 0) await ShowInvoiceAsync(); };
            dgvList.KeyUp += async (s, e) => await ShowInvoiceAsync();
            bool write = PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "KeToan";
            btnCreate.Enabled = btnIssue.Enabled = btnCancel.Enabled = write;
            btnCreate.Click += async (s, e) => await InvoiceAction("create");
            btnIssue.Click += async (s, e) => await InvoiceAction("issue");
            btnCancel.Click += async (s, e) => await InvoiceAction("cancel");
            lblActionNote.Text = "Lập nháp theo hợp đồng; kiểm tra chi tiết rồi phát hành. Giá áp dụng phải bao phủ toàn kỳ.";
            var bar = NghiepVuUI.Toolbar(this);
            if (write) NghiepVuUI.Action(bar, "Lập nháp toàn kỳ", async (s, e) => await InvoiceAction("all"));
            NghiepVuUI.Action(bar, "In giấy báo tiền nước", (s, e) => PrintInvoice());
        }
        private async Task InvoiceAction(string action)
        {
            if (loading) return;
            try
            {
                var row = HydroScreen.Selected(action == "create" ? dgvChoLap : dgvList);
                if (action != "all" && row == null) throw new InvalidOperationException("Chọn chỉ số chờ lập hoặc hóa đơn cần xử lý.");
                DateTime? due = null; string reason = null;
                if (action == "create" || action == "all") { due = NghiepVuUI.DueDate(this); if (!due.HasValue) return; }
                if (action == "cancel") { reason = NghiepVuUI.Prompt(this, "Hủy hóa đơn nháp", "Nhập lý do; hóa đơn đã phát hành phải xử lý qua ticket."); if (reason == null) return; }
                if (action == "issue" && MessageBox.Show(this, "Phát hành hóa đơn đang chọn và ghi nhận công nợ?", "Phát hành", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                int count = 0;
                using (var tx = new GiaoDichNghiepVu())
                {
                    if (action == "create" || action == "all")
                    {
                        var contracts = action == "all" ? tx.Query("SELECT DISTINCT MaHopDong FROM ChiSoNuoc WHERE KyThang=@p0 AND KyNam=@p1 AND TrangThai=N'Đã chốt' AND MaHoaDon IS NULL", dtpKy.Value.Month, dtpKy.Value.Year).AsEnumerable().Select(r => Convert.ToString(r["MaHopDong"])).ToArray() : new[] { Convert.ToString(row["MaHopDong"]) };
                        if (contracts.Length == 0) throw new InvalidOperationException("Không có chỉ số đã chốt chờ lập.");
                        foreach (string contract in contracts) { NghiepVuChinh.CreateInvoice(tx, contract, dtpKy.Value.Month, dtpKy.Value.Year, due.Value); count++; }
                    }
                    else if (action == "issue") NghiepVuChinh.Issue(tx, Convert.ToString(row["MaHoaDon"]));
                    else NghiepVuChinh.CancelInvoice(tx, Convert.ToString(row["MaHoaDon"]), reason);
                    tx.Commit();
                }
                await LoadDataAsync(); lblStatus.Text = count > 0 ? "Đã lập " + count + " hóa đơn nháp. Chọn từng hóa đơn để kiểm tra và phát hành." : "Đã cập nhật hóa đơn.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void PrintInvoice()
        {
            try
            {
                var row = HydroScreen.Selected(dgvList); if (row == null) throw new InvalidOperationException("Chọn hóa đơn cần in.");
                var db = new KetNoi();
                var bill = db.ExecuteQuery(@"SELECT hd.*,k.HoTen,h.DiaChiSuDung FROM HoaDon hd JOIN KhachHang k ON k.MaKH=hd.MaKH JOIN HopDong h ON h.MaHopDong=hd.MaHopDong WHERE MaHoaDon=@id", new SqlParameter("@id", row["MaHoaDon"])).Rows[0];
                if (Convert.ToString(bill["TrangThai"]) == "Đã hủy") throw new InvalidOperationException("Không in giấy báo cho hóa đơn đã hủy.");
                var text = new StringBuilder("GIẤY BÁO TIỀN NƯỚC\n");
                text.AppendLine("Mã: " + bill["MaHoaDon"] + "    Kỳ: " + bill["KyThang"] + "/" + bill["KyNam"]);
                text.AppendLine("Trạng thái: " + bill["TrangThai"] + (Convert.ToString(bill["TrangThai"]) == "Nháp" ? " — BẢN KIỂM TRA, CHƯA PHÁT HÀNH" : ""));
                text.AppendLine("Khách hàng: " + bill["HoTen"] + "\nĐịa chỉ: " + bill["DiaChiSuDung"] + "\nSản lượng: " + bill["TongSanLuongM3"] + " m³\n");
                foreach (DataRow line in db.ExecuteQuery("SELECT * FROM ChiTietHoaDon WHERE MaHoaDon=@id ORDER BY BacThu", new SqlParameter("@id", row["MaHoaDon"])).Rows)
                    text.AppendLine(line["TenBac"] + ": " + line["SoM3Tinh"] + " m³ × " + HydroTheme.FormatVnd((decimal)line["DonGiaApDung"]) + " = " + HydroTheme.FormatVnd((decimal)line["ThanhTien"]));
                foreach (string field in new[] { "TienNuocTruocThue", "TienVAT", "TienPhiBVMT", "TongTienThanhToan", "SoTienDaThu" })
                    text.AppendLine((field == "TienNuocTruocThue" ? "Tiền nước" : field == "TienVAT" ? "Thuế GTGT" : field == "TienPhiBVMT" ? "Phí BVMT" : field == "TongTienThanhToan" ? "Tổng thanh toán" : "Đã thu") + ": " + HydroTheme.FormatVnd((decimal)bill[field]));
                text.AppendLine("Còn phải thu: " + HydroTheme.FormatVnd((decimal)bill["TongTienThanhToan"] - (decimal)bill["SoTienDaThu"]));
                text.AppendLine("Hạn thanh toán: " + ((DateTime)bill["HanThanhToan"]).ToString("dd/MM/yyyy"));
                NghiepVuUI.Print(this, "Giấy báo tiền nước", text.ToString());
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "In giấy báo"); }
        }
        private SqlParameter[] Period(DateTime date)
        { return new[] { new SqlParameter("@month", date.Month), new SqlParameter("@year", date.Year) }; }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.CanReadFinance) { lblStatus.Text = "Tài khoản không có quyền xem hóa đơn."; return; }
            loading = true; btnRefresh.Enabled = dtpKy.Enabled = false; lblStatus.Text = "Đang tải hóa đơn...";
            try
            {
                DateTime period = dtpKy.Value;
                var bills = await HydroScreen.ReadAsync(@"SELECT h.*,k.HoTen,CASE WHEN h.TrangThai IN(N'Nháp',N'Đã hủy') THEN 0 ELSE h.TongTienThanhToan-h.SoTienDaThu END AS ConNo
                    FROM HoaDon h JOIN KhachHang k ON h.MaKH=k.MaKH WHERE h.KyThang=@month AND h.KyNam=@year ORDER BY h.MaHoaDon", Period(period));
                var readings = await HydroScreen.ReadAsync(@"SELECT c.MaChiSo,c.MaHopDong,k.HoTen,t.TenTuyen,c.SanLuongM3,c.TrangThai
                    FROM ChiSoNuoc c JOIN HopDong h ON h.MaHopDong=c.MaHopDong JOIN KhachHang k ON k.MaKH=h.MaKH JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen
                    WHERE c.KyThang=@month AND c.KyNam=@year AND c.TrangThai=N'Đã chốt' AND c.MaHoaDon IS NULL ORDER BY c.MaHopDong", Period(period));
                if (IsDisposed || Disposing) return; invoices = bills; pending = readings; ApplyFilter();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                invoices = pending = null; dgvList.DataSource = dgvChoLap.DataSource = null; ClearDetail(); lblStatus.Text = HydroScreen.Failure(ex); lblChoLap.Text = lblStatus.Text;
            }
            finally { loading = false; if (!IsDisposed) btnRefresh.Enabled = dtpKy.Enabled = true; }
        }
        private void ApplyFilter()
        {
            if (IsDisposed || Disposing) return;
            selectedKey = null; ClearDetail();
            var bills = HydroScreen.FilterView(invoices, txtSearch.Text, r => true);
            var readings = HydroScreen.FilterView(pending, txtSearch.Text, r => true);
            if (!ReferenceEquals(dgvList.DataSource, bills)) dgvList.DataSource = bills;
            if (!ReferenceEquals(dgvChoLap.DataSource, readings)) dgvChoLap.DataSource = readings;
            lblStatus.Text = HydroScreen.CountText(bills); lblChoLap.Text = readings == null ? "Chưa tải dữ liệu." : readings.Count + " chỉ số đã chốt, chưa liên kết hóa đơn.";
        }
        private void ClearDetail()
        {
            if (IsDisposed || Disposing) return;
            ++detailVersion; dgvDetail.DataSource = null; lblSelected.Text = "Chọn hóa đơn để xem chi tiết tính tiền";
            lblTotal.Text = "Tổng thanh toán: — ₫"; lblTax.Text = "Tiền nước: — ₫  |  Thuế & phí: — ₫"; lblPaid.Text = "Đã thu: — ₫  |  Còn phải thu: — ₫"; lblDue.Text = "Hạn thanh toán: —";
        }
        private async Task ShowInvoiceAsync()
        {
            if (IsDisposed || Disposing) return;
            var row = HydroScreen.Selected(dgvList);
            string key = row == null ? null : Convert.ToString(row["MaHoaDon"]);
            if (key == selectedKey) return;
            selectedKey = key; ClearDetail(); if (row == null) return;
            int version = detailVersion;
            lblSelected.Text = row["MaHoaDon"] + "  |  " + row["HoTen"];
            lblTotal.Text = "Tổng: " + HydroTheme.FormatVnd((decimal)row["TongTienThanhToan"]);
            lblTax.Text = "Nước: " + HydroTheme.FormatVnd((decimal)row["TienNuocTruocThue"]) + " | Thuế/phí: " + HydroTheme.FormatVnd((decimal)row["TienVAT"] + (decimal)row["TienPhiBVMT"]);
            lblPaid.Text = "Đã thu: " + HydroTheme.FormatVnd((decimal)row["SoTienDaThu"]) + " | Nợ: " + HydroTheme.FormatVnd((decimal)row["ConNo"]);
            lblDue.Text = "Hạn thu: " + ((DateTime)row["HanThanhToan"]).ToString("dd/MM/yyyy") + " | " + row["TrangThai"];
            try
            {
                var detail = await HydroScreen.ReadAsync("SELECT TenBac,SoM3Tinh,DonGiaApDung,ThanhTien FROM ChiTietHoaDon WHERE MaHoaDon=@id ORDER BY BacThu", new SqlParameter("@id", row["MaHoaDon"]));
                if (!IsDisposed && version == detailVersion) dgvDetail.DataSource = detail;
            }
            catch (Exception ex) { if (!IsDisposed && version == detailVersion) lblSelected.Text = HydroScreen.Failure(ex); }
        }
    }
}
