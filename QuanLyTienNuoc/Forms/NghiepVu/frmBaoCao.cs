using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.Reports;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmBaoCao : Form
    {
        private readonly Dictionary<string, DataGridView> _grids = new Dictionary<string, DataGridView>();
        private readonly Dictionary<string, KetQuaBaoCao> _reports = new Dictionary<string, KetQuaBaoCao>();
        private DataTable _financeInvoices;
        private bool _loading;
        private decimal _collectionRate;

        private string CurrentRole
        {
            get { return string.IsNullOrWhiteSpace(PhienDangNhap.VaiTro) ? "Admin" : PhienDangNhap.VaiTro; }
        }

        private bool IsFinanceRole
        {
            get { return CurrentRole == "Admin" || CurrentRole == "LanhDao" || CurrentRole == "KeToan"; }
        }

        public frmBaoCao()
        {
            InitializeComponent();
            HydroScreen.Prepare(this);
            dtpKy.Value = DateTime.Today;

            ConfigureActorTabs();
            ConfigureExportToolbar();

            pnlProgressTrack.Resize += (s, e) => UpdateProgress();
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            dtpKy.ValueChanged += async (s, e) => await LoadDataAsync();
            cboFilter.SelectedIndexChanged += async (s, e) => { if (!_loading) await ReloadReportsOnlyAsync(); };
            btnReset.Click += (s, e) => { if (cboFilter.Items.Count > 0) cboFilter.SelectedIndex = 0; };
            tabReports.SelectedIndexChanged += (s, e) => UpdateStatusForActiveTab();
        }

        private void ConfigureActorTabs()
        {
            string role = CurrentRole;
            lblTitle.Text = "Báo cáo & kết xuất — " + BaoCaoDichVu.LayTenVaiTroHienThi(role);
            lblSubtitle.Text = role == "GhiChiSo"
                ? "Tổng hợp và kết xuất bảng kê chỉ số nước, sản lượng và lịch kiểm định đồng hồ thuộc tuyến phụ trách."
                : role == "Admin"
                    ? "Trung tâm báo cáo toàn hệ thống: doanh thu, công nợ, chỉ số đồng hồ, nhật ký kiểm toán và yêu cầu hỗ trợ."
                    : "Tổng hợp hóa đơn theo kỳ, đối chiếu doanh thu thực thu, sản lượng và xuất báo cáo Crystal Reports.";

            tabReports.TabPages.Clear();
            _grids.Clear();

            List<LoaiBaoCaoTacNhan> allowed = BaoCaoDichVu.LayDanhSachTheoVaiTro(role);
            foreach (LoaiBaoCaoTacNhan item in allowed)
            {
                TabPage page = new TabPage(ShortTabTitle(item.MaBaoCao))
                {
                    Tag = item,
                    BackColor = System.Drawing.Color.White,
                    Padding = new Padding(12)
                };

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                HydroTheme.FormatDataGridView(grid);
                grid.CellFormatting += Grid_CellFormatting;

                page.Controls.Add(grid);
                tabReports.TabPages.Add(page);
                _grids[item.MaBaoCao] = grid;
            }

            HydroTheme.StyleTabControl(tabReports, role == "Admin" ? 132 : 180, 34);

            if (!IsFinanceRole)
            {
                labelIssued.Text = "Đồng hồ đã ghi kỳ";
                labelPaid.Text = "Chỉ số đã chốt / HĐ";
                labelDebt.Text = "Đồng hồ sắp kiểm định";
                labelVolume.Text = "Sản lượng ghi nhận";
            }
        }

        private static string ShortTabTitle(string code)
        {
            switch (code)
            {
                case "DOANH_THU_TUYEN": return "Doanh thu tuyến";
                case "DOANH_THU_LOAI_KH": return "Theo đối tượng";
                case "NO_QUA_HAN": return "Nợ quá hạn";
                case "BANG_KE_HOA_DON": return "Bảng kê hóa đơn";
                case "BANG_KE_PHIEU_THU": return "Phiếu thu tháng";
                case "CHI_SO_SAN_LUONG": return "Chỉ số & sản lượng";
                case "DONG_HO_KIEM_DINH": return "Đồng hồ kiểm định";
                case "NHAT_KY_HE_THONG": return "Nhật ký kiểm toán";
                case "YEU_CAU_HO_TRO": return "Ticket hỗ trợ";
                default: return code;
            }
        }

        private void ConfigureExportToolbar()
        {
            ToolStrip bar = NghiepVuUI.Toolbar(this);
            NghiepVuUI.Action(bar, "Xem & In Crystal Report", (s, e) => PreviewActiveCrystal());
            NghiepVuUI.Action(bar, "Xuất PDF", (s, e) => ExportActiveCrystal(ExportFormatType.PortableDocFormat));
            NghiepVuUI.Action(bar, "Xuất Excel (.xls)", (s, e) => ExportActiveCrystal(ExportFormatType.Excel));
            NghiepVuUI.Action(bar, "Xuất Word (.doc)", (s, e) => ExportActiveCrystal(ExportFormatType.WordForWindows));
            NghiepVuUI.Action(bar, "Xuất CSV (UTF-8)", (s, e) => ExportActiveCsv());
        }

        private KetQuaBaoCao GetActiveReport()
        {
            if (tabReports.SelectedTab == null || !(tabReports.SelectedTab.Tag is LoaiBaoCaoTacNhan item))
            {
                throw new InvalidOperationException("Chọn một loại báo cáo cần xuất.");
            }

            KetQuaBaoCao report;
            if (!_reports.TryGetValue(item.MaBaoCao, out report) || report == null)
            {
                throw new InvalidOperationException("Chưa có dữ liệu báo cáo. Nhấn Làm mới sau khi kết nối SQL Server.");
            }

            return report;
        }

        private void PreviewActiveCrystal()
        {
            try
            {
                KetQuaBaoCao report = GetActiveReport();
                using (var viewer = new frmXemBaoCaoCrystal(BaoCaoDichVu.TaoReportDocument(report), report.TieuDe, report.TenTepGoiY))
                {
                    viewer.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Xem Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportActiveCrystal(ExportFormatType format)
        {
            try
            {
                BaoCaoDichVu.XuatCrystalRaTep(this, GetActiveReport(), format);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportActiveCsv()
        {
            try
            {
                BaoCaoDichVu.XuatCsv(this, GetActiveReport());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadDataAsync()
        {
            if (_loading) return;
            if (!HydroScreen.HasSession && !string.IsNullOrWhiteSpace(PhienDangNhap.VaiTro))
            {
                lblStatus.Text = "Tài khoản không có quyền xem báo cáo.";
                return;
            }

            _loading = true;
            btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = false;
            lblStatus.Text = "Đang tổng hợp dữ liệu báo cáo...";

            try
            {
                bool recorder = CurrentRole == "GhiChiSo";
                DataTable routes = await HydroScreen.ReadAsync(
                    "SELECT MaTuyen, TenTuyen FROM TuyenNuoc WHERE (@scope = 0 OR MaNVPhuTrach = @nv) ORDER BY TenTuyen",
                    new SqlParameter("@scope", recorder),
                    new SqlParameter("@nv", (object)PhienDangNhap.MaNV ?? DBNull.Value));

                if (IsDisposed || Disposing) return;

                string oldRoute = Convert.ToString(cboFilter.SelectedValue);
                DataRow all = routes.NewRow();
                all["MaTuyen"] = "";
                all["TenTuyen"] = recorder ? "Tất cả tuyến phụ trách" : "Tất cả tuyến";
                routes.Rows.InsertAt(all, 0);

                cboFilter.DisplayMember = "TenTuyen";
                cboFilter.ValueMember = "MaTuyen";
                cboFilter.DataSource = routes;
                cboFilter.SelectedValue = routes.AsEnumerable().Any(r => Convert.ToString(r["MaTuyen"]) == oldRoute) ? oldRoute : "";

                await BuildRoleReportsAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    _reports.Clear();
                    foreach (DataGridView g in _grids.Values) g.DataSource = null;
                    lblIssued.Text = lblPaid.Text = lblDebt.Text = IsFinanceRole ? "— ₫" : "—";
                    lblVolume.Text = "— m³";
                    _collectionRate = 0;
                    UpdateProgress();
                    lblProgress.Text = IsFinanceRole ? "Tỷ lệ thu hồi: —" : "Tỷ lệ chốt chỉ số: —";
                    lblStatus.Text = HydroScreen.Failure(ex);
                }
            }
            finally
            {
                _loading = false;
                if (!IsDisposed) btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = true;
            }
        }

        private async Task ReloadReportsOnlyAsync()
        {
            if (_loading) return;
            _loading = true;
            btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = false;
            try
            {
                await BuildRoleReportsAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) lblStatus.Text = HydroScreen.Failure(ex);
            }
            finally
            {
                _loading = false;
                if (!IsDisposed) btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = true;
            }
        }

        private async Task BuildRoleReportsAsync()
        {
            int month = dtpKy.Value.Month;
            int year = dtpKy.Value.Year;
            string routeId = Convert.ToString(cboFilter.SelectedValue);
            string routeName = cboFilter.Text;
            string[] codes = _grids.Keys.ToArray();

            var built = await Task.Run(() =>
            {
                var dict = new Dictionary<string, KetQuaBaoCao>();
                foreach (string code in codes)
                {
                    dict[code] = BaoCaoDichVu.TaoBaoCao(code, month, year, routeId, string.IsNullOrEmpty(routeId) ? "" : routeName);
                }
                return dict;
            });

            if (IsDisposed || Disposing) return;

            _reports.Clear();
            foreach (var kv in built)
            {
                _reports[kv.Key] = kv.Value;
                DataGridView grid = _grids[kv.Key];
                grid.DataSource = kv.Value.BangHienThi;
                FormatBoundColumns(grid);
            }

            if (IsFinanceRole)
            {
                _financeInvoices = await HydroScreen.ReadAsync(@"
                    SELECT hd.TongSanLuongM3, hd.TongTienThanhToan, hd.SoTienDaThu
                    FROM HoaDon hd
                    INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                    WHERE hd.KyThang = @m AND hd.KyNam = @y
                      AND hd.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần', N'Đã thanh toán')
                      AND (@r = '' OR h.MaTuyen = @r)",
                    new SqlParameter("@m", month),
                    new SqlParameter("@y", year),
                    new SqlParameter("@r", routeId ?? ""));

                if (IsDisposed || Disposing) return;
                UpdateFinanceKpis();
            }
            else
            {
                UpdateRecorderKpis();
            }

            UpdateStatusForActiveTab();
        }

        private void UpdateFinanceKpis()
        {
            DataRow[] rows = _financeInvoices == null ? new DataRow[0] : _financeInvoices.Select();
            decimal total = rows.Sum(r => Convert.ToDecimal(r["TongTienThanhToan"]));
            decimal paid = rows.Sum(r => Convert.ToDecimal(r["SoTienDaThu"]));
            long vol = rows.Sum(r => Convert.ToInt64(r["TongSanLuongM3"]));

            lblIssued.Text = HydroTheme.FormatVnd(total);
            lblPaid.Text = HydroTheme.FormatVnd(paid);
            lblDebt.Text = HydroTheme.FormatVnd(total - paid);
            lblVolume.Text = HydroTheme.FormatM3(vol);

            decimal rate = total == 0 ? 0 : paid / total * 100m;
            _collectionRate = Math.Min(100m, Math.Max(0m, rate));
            UpdateProgress();
            lblProgress.Text = "Tỷ lệ thu hồi: " + rate.ToString("N1", HydroTheme.ViCulture) + "%";
        }

        private void UpdateRecorderKpis()
        {
            KetQuaBaoCao chiSo;
            _reports.TryGetValue("CHI_SO_SAN_LUONG", out chiSo);
            DataTable dtCS = chiSo != null ? chiSo.BangHienThi : null;
            int totalRead = dtCS == null ? 0 : dtCS.Rows.Count;
            int sealedCount = dtCS == null ? 0 : dtCS.AsEnumerable().Count(r =>
            {
                string tt = Convert.ToString(r["Trạng thái"]);
                return tt == "Đã chốt" || tt == "Đã lập HĐ";
            });
            long vol = dtCS == null ? 0 : dtCS.AsEnumerable().Sum(r => Convert.ToInt64(r["Sản lượng (m³)"]));

            KetQuaBaoCao dongHo;
            _reports.TryGetValue("DONG_HO_KIEM_DINH", out dongHo);
            DataTable dtDH = dongHo != null ? dongHo.BangHienThi : null;
            DateTime moc90 = DateTime.Today.AddDays(90);
            int dueInspect = dtDH == null ? 0 : dtDH.AsEnumerable().Count(r =>
                Convert.ToString(r["Trạng thái"]) == "Hoạt động" &&
                r["Hạn kiểm định"] != DBNull.Value &&
                Convert.ToDateTime(r["Hạn kiểm định"]) <= moc90);

            lblIssued.Text = HydroTheme.FormatNumber(totalRead);
            lblPaid.Text = HydroTheme.FormatNumber(sealedCount);
            lblDebt.Text = HydroTheme.FormatNumber(dueInspect);
            lblVolume.Text = HydroTheme.FormatM3(vol);

            decimal rate = totalRead == 0 ? 0 : (decimal)sealedCount / totalRead * 100m;
            _collectionRate = Math.Min(100m, Math.Max(0m, rate));
            UpdateProgress();
            lblProgress.Text = "Tỷ lệ chốt chỉ số: " + rate.ToString("N1", HydroTheme.ViCulture) + "%";
        }

        private static void FormatBoundColumns(DataGridView grid)
        {
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (c.HeaderText.Contains("₫") || c.HeaderText.Contains("m³") || c.HeaderText.Contains("Số ") || c.HeaderText.Contains("Chỉ số") || c.HeaderText.Contains("quá hạn"))
                {
                    c.DefaultCellStyle.Format = "N0";
                    c.DefaultCellStyle.FormatProvider = HydroTheme.ViCulture;
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (c.ValueType == typeof(DateTime))
                {
                    c.DefaultCellStyle.Format = c.HeaderText.Contains("Thời gian") || c.HeaderText.Contains("Ngày thu") || c.HeaderText.Contains("Ngày tạo")
                        ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                c.DefaultCellStyle.NullValue = "—";
            }
        }

        private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid != null && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].HeaderText == "Trạng thái")
            {
                HydroTheme.ApplyStatusFormatting(e, Convert.ToString(e.Value));
            }
        }

        private void UpdateStatusForActiveTab()
        {
            if (tabReports.SelectedTab == null || !(tabReports.SelectedTab.Tag is LoaiBaoCaoTacNhan item)) return;
            KetQuaBaoCao report;
            if (_reports.TryGetValue(item.MaBaoCao, out report) && report != null)
            {
                lblStatus.Text = "[" + item.NhomTacNhan + "] " + report.TongKet;
            }
        }

        private void UpdateProgress()
        {
            pnlProgressFill.Width = (int)(pnlProgressTrack.ClientSize.Width * _collectionRate / 100m);
        }
    }
}
