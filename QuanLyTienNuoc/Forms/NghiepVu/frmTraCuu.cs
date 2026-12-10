using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmTraCuu : Form
    {
        private DataTable customers;
        private bool loading;
        private string selectedKey;
        private int historyVersion;
        public frmTraCuu()
        {
            InitializeComponent(); HydroScreen.Prepare(this); cboFilter.SelectedIndex = 0;
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnReset.Click += (s, e) => { txtSearch.Clear(); cboFilter.SelectedIndex = 0; };
            txtSearch.TextChanged += (s, e) => ApplyFilter(); cboFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvList.CellClick += async (s, e) => { if (e.RowIndex >= 0) await LoadHistoryAsync(); };
            dgvList.KeyUp += async (s, e) => await LoadHistoryAsync();
            var bar = NghiepVuUI.Toolbar(this);
            NghiepVuUI.Action(bar, "Xuất danh sách KH (CSV)", (s, e) => ExportGrid(dgvList, "TraCuu_KhachHang"));
            NghiepVuUI.Action(bar, "Xuất lịch sử đang chọn (CSV)", (s, e) => ExportGrid(tabHistory.SelectedIndex == 0 ? dgvChiSo : tabHistory.SelectedIndex == 1 ? dgvHoaDon : dgvPhieuThu, "TraCuu_LichSu_" + (selectedKey ?? "KH")));
        }
        private void ExportGrid(DataGridView grid, string name)
        {
            try
            {
                DataTable dt = grid.DataSource is DataView dv ? dv.ToTable() : grid.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0) throw new InvalidOperationException("Chưa có dữ liệu để xuất.");
                DataTable copy = dt.Copy();
                foreach (DataGridViewColumn c in grid.Columns) if (copy.Columns.Contains(c.DataPropertyName)) copy.Columns[c.DataPropertyName].ColumnName = c.HeaderText;
                NghiepVuUI.Export(this, copy, name);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Xuất tra cứu", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.HasSession) { lblStatus.Text = "Đăng nhập để tra cứu hồ sơ."; return; }
            loading = true; btnRefresh.Enabled = false; lblStatus.Text = "Đang tải hồ sơ khách hàng...";
            try
            {
                var result = await HydroScreen.ReadAsync(@"SELECT k.MaKH,k.HoTen,k.CCCD_MST,k.SoDienThoai,k.DiaChiLienHe,
                    ISNULL((SELECT SUM(hd.TongTienThanhToan-hd.SoTienDaThu) FROM HoaDon hd JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen
                    WHERE hd.MaKH=k.MaKH AND hd.TrangThai IN(N'Chưa thanh toán',N'Thanh toán một phần') AND (@scope=0 OR t.MaNVPhuTrach=@nv)),0) AS ConNo
                    FROM KhachHang k WHERE @scope=0 OR EXISTS(SELECT 1 FROM HopDong h JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE h.MaKH=k.MaKH AND t.MaNVPhuTrach=@nv) ORDER BY k.MaKH", HydroScreen.Scope());
                if (IsDisposed || Disposing) return; customers = result; ApplyFilter();
            }
            catch (Exception ex) { if (!IsDisposed) { customers = null; dgvList.DataSource = null; ClearHistory(); lblStatus.Text = HydroScreen.Failure(ex); } }
            finally { loading = false; if (!IsDisposed) btnRefresh.Enabled = true; }
        }
        private void ApplyFilter()
        {
            if (IsDisposed || Disposing) return;
            selectedKey = null; ClearHistory();
            int mode = cboFilter.SelectedIndex;
            var result = HydroScreen.FilterView(customers, txtSearch.Text, r => mode <= 0 || (mode == 1 ? (decimal)r["ConNo"] > 0 : (decimal)r["ConNo"] == 0)); if (!ReferenceEquals(dgvList.DataSource, result)) dgvList.DataSource = result; lblStatus.Text = HydroScreen.CountText(result);
        }
        private void ClearHistory()
        {
            if (IsDisposed || Disposing) return; ++historyVersion; tabChiSo.Text = "Lịch sử chỉ số"; tabCongNo.Text = "Hóa đơn & công nợ"; tabPhieuThu.Text = "Lịch sử thu tiền"; dgvChiSo.DataSource = dgvHoaDon.DataSource = dgvPhieuThu.DataSource = null; lblSelected.Text = "Chọn khách hàng để xem lịch sử giao dịch."; }
        private SqlParameter[] HistoryParameters(object id)
        { var p = HydroScreen.Scope(); return new[] { p[0], p[1], new SqlParameter("@id", id) }; }
        private async Task LoadHistoryAsync()
        {
            if (IsDisposed || Disposing) return;
            var row = HydroScreen.Selected(dgvList);
            string key = row == null ? null : Convert.ToString(row["MaKH"]);
            if (key == selectedKey) return;
            selectedKey = key; ClearHistory(); if (row == null) return;
            int version = historyVersion; object id = row["MaKH"];
            lblSelected.Text = row["HoTen"] + "  |  Còn phải thu: " + HydroTheme.FormatVnd((decimal)row["ConNo"]) + (HydroScreen.IsRecorder ? " (trong tuyến phụ trách)" : "");
            try
            {
                var meters = await HydroScreen.ReadAsync(@"SELECT CONCAT(c.KyThang,'/',c.KyNam) AS Ky,c.MaDongHo,c.ChiSoCu,c.ChiSoMoi,c.SanLuongM3,c.TrangThai
                    FROM ChiSoNuoc c JOIN HopDong h ON h.MaHopDong=c.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE h.MaKH=@id AND (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY c.KyNam DESC,c.KyThang DESC", HistoryParameters(id));
                var bills = await HydroScreen.ReadAsync(@"SELECT hd.MaHoaDon,CONCAT(hd.KyThang,'/',hd.KyNam) AS Ky,hd.TongTienThanhToan,hd.SoTienDaThu,
                    CASE WHEN hd.TrangThai IN(N'Nháp',N'Đã hủy') THEN 0 ELSE hd.TongTienThanhToan-hd.SoTienDaThu END AS ConNo,hd.TrangThai
                    FROM HoaDon hd JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE hd.MaKH=@id AND (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY hd.KyNam DESC,hd.KyThang DESC", HistoryParameters(id));
                var receipts = await HydroScreen.ReadAsync(@"SELECT p.MaPhieuThu,p.MaHoaDon,p.NgayThu,p.SoTienThu,p.HinhThucTT,p.TrangThai FROM PhieuThu p JOIN HoaDon hd ON hd.MaHoaDon=p.MaHoaDon
                    JOIN HopDong h ON h.MaHopDong=hd.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE hd.MaKH=@id AND (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY p.NgayThu DESC", HistoryParameters(id));
                if (IsDisposed || version != historyVersion) return;
                dgvChiSo.DataSource = meters; dgvHoaDon.DataSource = bills; dgvPhieuThu.DataSource = receipts;
                tabChiSo.Text = "Lịch sử chỉ số (" + meters.Rows.Count + ")"; tabCongNo.Text = "Hóa đơn & công nợ (" + bills.Rows.Count + ")"; tabPhieuThu.Text = "Lịch sử thu tiền (" + receipts.Rows.Count + ")";
            }
            catch (Exception ex) { if (!IsDisposed && version == historyVersion) lblSelected.Text = HydroScreen.Failure(ex); }
        }
    }
}
