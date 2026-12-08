using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmBaoCao : Form
    {
        private DataTable invoices;
        private bool loading;
        private decimal collectionRate;
        private readonly DataGridView overdueGrid = new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells };
        private readonly DataGridView collectedGrid = new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells };
        private DataTable overdue, collected;
        public frmBaoCao()
        {
            InitializeComponent(); HydroScreen.Prepare(this); dtpKy.Value = DateTime.Today;
            pnlProgressTrack.Resize += (s, e) => UpdateProgress();
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            dtpKy.ValueChanged += async (s, e) => await LoadDataAsync();
            cboFilter.SelectedIndexChanged += (s, e) => { if (!loading) DisplayReport(); };
            btnReset.Click += (s, e) => { if (cboFilter.Items.Count > 0) cboFilter.SelectedIndex = 0; };
            var debtPage=new TabPage("Nợ quá hạn đến hôm nay"); debtPage.Controls.Add(overdueGrid); tabReports.TabPages.Add(debtPage);
            var paidPage=new TabPage("Tiền thực thu trong tháng"); paidPage.Controls.Add(collectedGrid); tabReports.TabPages.Add(paidPage);
            HydroTheme.FormatDataGridView(overdueGrid); HydroTheme.FormatDataGridView(collectedGrid);
            var bar=NghiepVuUI.Toolbar(this);
            NghiepVuUI.Action(bar,"Xuất báo cáo đang xem (CSV)",(s,e)=> {
                try {
                    DataGridView grid=tabReports.SelectedIndex==0?dgvList:tabReports.SelectedIndex==1?dgvLoai:tabReports.SelectedIndex==2?overdueGrid:collectedGrid;
                    var source=grid.DataSource as DataTable; if(source==null)throw new InvalidOperationException("Chưa có dữ liệu báo cáo.");
                    var output=source.Copy(); foreach(DataGridViewColumn c in grid.Columns) if(output.Columns.Contains(c.DataPropertyName))output.Columns[c.DataPropertyName].ColumnName=c.HeaderText;
                    NghiepVuUI.Export(this,output,"BaoCao_"+dtpKy.Value.ToString("yyyyMM"));
                } catch(Exception ex){MessageBox.Show(this,ex.Message,"Xuất báo cáo");}
            });
        }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.CanReadFinance) { lblStatus.Text = "Tài khoản không có quyền xem báo cáo."; return; }
            loading = true; btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = false; lblStatus.Text = "Đang tổng hợp dữ liệu...";
            try
            {
                var routes = await HydroScreen.ReadAsync("SELECT MaTuyen,TenTuyen FROM TuyenNuoc ORDER BY TenTuyen");
                var rows = await HydroScreen.ReadAsync(@"SELECT hd.MaHoaDon,t.MaTuyen,t.TenTuyen,l.TenLoaiKH,hd.TongSanLuongM3,hd.TongTienThanhToan,hd.SoTienDaThu
                    FROM HoaDon hd JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen JOIN LoaiKhachHang l ON l.MaLoaiKH=h.MaLoaiKH
                    WHERE hd.KyThang=@month AND hd.KyNam=@year AND hd.TrangThai IN(N'Chưa thanh toán',N'Thanh toán một phần',N'Đã thanh toán')", new SqlParameter("@month", dtpKy.Value.Month), new SqlParameter("@year", dtpKy.Value.Year));
                var overdueRows = await HydroScreen.ReadAsync(@"SELECT t.MaTuyen AS [Mã tuyến],t.TenTuyen AS [Tuyến],hd.MaHoaDon AS [Hóa đơn],k.HoTen AS [Khách hàng],hd.KyThang AS [Tháng],hd.KyNam AS [Năm],hd.HanThanhToan AS [Hạn thu],DATEDIFF(day,hd.HanThanhToan,CAST(GETDATE() AS date)) AS [Ngày quá hạn],hd.TongTienThanhToan-hd.SoTienDaThu AS [Còn nợ (đ)]
                    FROM HoaDon hd JOIN KhachHang k ON k.MaKH=hd.MaKH JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen
                    WHERE hd.TrangThai IN(N'Chưa thanh toán',N'Thanh toán một phần') AND hd.HanThanhToan<CAST(GETDATE() AS date) ORDER BY hd.HanThanhToan");
                var collectedRows = await HydroScreen.ReadAsync(@"SELECT t.MaTuyen AS [Mã tuyến],t.TenTuyen AS [Tuyến],p.MaPhieuThu AS [Phiếu thu],p.MaHoaDon AS [Hóa đơn],k.HoTen AS [Khách hàng],p.NgayThu AS [Ngày thu],p.HinhThucTT AS [Hình thức],p.SoTienThu AS [Thực thu (đ)]
                    FROM PhieuThu p JOIN HoaDon hd ON hd.MaHoaDon=p.MaHoaDon JOIN KhachHang k ON k.MaKH=hd.MaKH JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen
                    WHERE p.TrangThai=N'Hợp lệ' AND p.NgayThu>=@start AND p.NgayThu<@end ORDER BY p.NgayThu", new SqlParameter("@start",new DateTime(dtpKy.Value.Year,dtpKy.Value.Month,1)),new SqlParameter("@end",new DateTime(dtpKy.Value.Year,dtpKy.Value.Month,1).AddMonths(1)));
                if (IsDisposed || Disposing) return;
                overdue=overdueRows; collected=collectedRows;
                string old = Convert.ToString(cboFilter.SelectedValue); var all = routes.NewRow(); all["MaTuyen"] = ""; all["TenTuyen"] = "Tất cả tuyến"; routes.Rows.InsertAt(all, 0);
                cboFilter.DisplayMember = "TenTuyen"; cboFilter.ValueMember = "MaTuyen"; cboFilter.DataSource = routes;
                cboFilter.SelectedValue = routes.AsEnumerable().Any(r => Convert.ToString(r["MaTuyen"]) == old) ? old : "";
                invoices = rows; DisplayReport();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) { invoices = overdue = collected = null; dgvList.DataSource = dgvLoai.DataSource = overdueGrid.DataSource = collectedGrid.DataSource = null; lblIssued.Text = lblPaid.Text = lblDebt.Text = "— ₫"; lblVolume.Text = "— m³"; collectionRate = 0; UpdateProgress(); lblProgress.Text = "Tỷ lệ thu hồi: —"; lblStatus.Text = HydroScreen.Failure(ex); }
            }
            finally { loading = false; if (!IsDisposed) btnRefresh.Enabled = dtpKy.Enabled = cboFilter.Enabled = true; }
        }
        private void DisplayReport()
        {
            if (IsDisposed || Disposing) return;
            if (invoices == null) return;
            string route = Convert.ToString(cboFilter.SelectedValue);
            overdueGrid.DataSource = HydroScreen.Filter(overdue,"",r=>string.IsNullOrEmpty(route)||Convert.ToString(r["Mã tuyến"])==route);
            collectedGrid.DataSource = HydroScreen.Filter(collected,"",r=>string.IsNullOrEmpty(route)||Convert.ToString(r["Mã tuyến"])==route);
            var rows = invoices.AsEnumerable().Where(r => string.IsNullOrEmpty(route) || Convert.ToString(r["MaTuyen"]) == route).ToArray();
            decimal total = rows.Sum(r => (decimal)r["TongTienThanhToan"]), paid = rows.Sum(r => (decimal)r["SoTienDaThu"]);
            lblIssued.Text = HydroTheme.FormatVnd(total); lblPaid.Text = HydroTheme.FormatVnd(paid); lblDebt.Text = HydroTheme.FormatVnd(total-paid); lblVolume.Text = HydroTheme.FormatM3(rows.Sum(r => (long)(int)r["TongSanLuongM3"]));
            decimal rate = total == 0 ? 0 : paid / total * 100;
            collectionRate = Math.Min(100, Math.Max(0, rate)); UpdateProgress(); lblProgress.Text = "Tỷ lệ thu hồi: " + rate.ToString("N1", HydroTheme.ViCulture) + "%";
            dgvList.DataSource = GroupRows(rows, "TenTuyen"); dgvLoai.DataSource = GroupRows(rows, "TenLoaiKH");
            lblStatus.Text = rows.Length + " hóa đơn kỳ " + dtpKy.Value.ToString("MM/yyyy") + ". Không gồm nháp/đã hủy; số đã thu tính đến hiện tại, không phải riêng tiền thu trong tháng.";
        }
        private void UpdateProgress() { pnlProgressFill.Width = (int)(pnlProgressTrack.ClientSize.Width * collectionRate / 100); }
        private static DataTable GroupRows(DataRow[] rows, string key)
        {
            var table = new DataTable(); table.Columns.Add("Nhom"); table.Columns.Add("SoHoaDon", typeof(int)); table.Columns.Add("SanLuong", typeof(long));
            foreach (string field in new[] { "TongTien", "DaThu", "ConNo" }) table.Columns.Add(field, typeof(decimal));
            foreach (var group in rows.GroupBy(r => Convert.ToString(r[key])))
            {
                decimal total = group.Sum(r => (decimal)r["TongTienThanhToan"]), paid = group.Sum(r => (decimal)r["SoTienDaThu"]);
                table.Rows.Add(group.Key, group.Count(), group.Sum(r => (long)(int)r["TongSanLuongM3"]), total, paid, total-paid);
            }
            return table;
        }
    }
}
