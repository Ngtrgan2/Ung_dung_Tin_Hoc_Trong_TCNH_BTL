using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.Forms.DanhMuc
{
    public partial class frmTuyenNuoc : Form
    {
        private DataTable data;
        private bool loading;
        private DataRow original;
        private bool CanEdit { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "GhiChiSo"; } }
        private readonly Dictionary<string, Control> fields;
        public frmTuyenNuoc()
        {
            InitializeComponent();
            fields = new Dictionary<string, Control> { { "MaTuyen", txtMaTuyen },
                { "TenTuyen", txtTenTuyen },
                { "KhuVuc", txtKhuVuc },
                { "MaNVPhuTrach", cboMaNVPhuTrach },
                { "TrangThai", cboTrangThai },
                { "SoHopDong", txtSoHopDong } };
            HydroScreen.Prepare(this);
            cboFilter.SelectedIndex = 0;
            txtSoHopDong.ReadOnly = true;
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnReset.Click += (s, e) => { txtSearch.Clear(); cboFilter.SelectedIndex = 0; ApplyFilter(); };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cboFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvList.SelectionChanged += (s, e) => ShowSelected();
            btnNew.Click += (s, e) => { dgvList.ClearSelection(); original = null; HydroScreen.Fill(fields, null); txtMaTuyen.ReadOnly = false; cboMaNVPhuTrach.SelectedValue = PhienDangNhap.MaNV ?? ""; lblEditor.Text = "Nhập hồ sơ mới"; };
            btnSave.Click += async (s, e) => await SaveAsync(false);
            btnStop.Click += async (s, e) => await SaveAsync(true);
            btnSave.Enabled = btnStop.Enabled = btnNew.Enabled = CanEdit;
            txtMaTuyen.MaxLength = 20; txtTenTuyen.MaxLength = txtKhuVuc.MaxLength = 100;
            lblEditorNote.Text = "Lưu hồ sơ và phân công tuyến. Ngừng tuyến khi không còn hợp đồng hiệu lực.";
        }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.HasSession) { lblStatus.Text = "Tài khoản không có quyền xem danh mục này."; return; }
            loading = true; btnRefresh.Enabled = false; lblStatus.Text = "Đang tải danh mục...";
            try
            {
                var result = await HydroScreen.ReadAsync(@"SELECT t.MaTuyen,t.TenTuyen,t.KhuVuc,t.MaNVPhuTrach,n.HoTen AS NhanVien,CASE WHEN t.TrangThai=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TrangThai,(SELECT COUNT(*) FROM HopDong h WHERE h.MaTuyen=t.MaTuyen AND h.TrangThai=N'Đang hiệu lực') AS SoHopDong FROM TuyenNuoc t LEFT JOIN NhanVien n ON n.MaNV=t.MaNVPhuTrach WHERE (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY t.MaTuyen", HydroScreen.Scope());
                if (IsDisposed || Disposing) return;

                var staff = await HydroScreen.ReadAsync("SELECT MaNV,HoTen FROM NhanVien WHERE TrangThai=1 OR MaNV IN (SELECT MaNVPhuTrach FROM TuyenNuoc)");
                if (IsDisposed || Disposing) return;
                var blank = staff.NewRow(); blank["MaNV"] = ""; blank["HoTen"] = "Chưa phân công"; staff.Rows.InsertAt(blank, 0);
                cboMaNVPhuTrach.DisplayMember = "HoTen"; cboMaNVPhuTrach.ValueMember = "MaNV"; cboMaNVPhuTrach.DataSource = staff;
                data = result; ApplyFilter();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                data = null; dgvList.DataSource = null; HydroScreen.Fill(fields, null); lblStatus.Text = HydroScreen.Failure(ex);
            }
            finally { loading = false; if (!IsDisposed) btnRefresh.Enabled = true; }
        }
        private void ApplyFilter()
        {
            if (IsDisposed || Disposing) return;
            string status = Convert.ToString(cboFilter.SelectedItem);
            var result = HydroScreen.Filter(data, txtSearch.Text, r => status == "Tất cả" || Convert.ToString(r["TrangThai"]) == status);
            dgvList.DataSource = result; lblStatus.Text = HydroScreen.CountText(result);
            lblCount.Text = result == null ? "Danh sách hồ sơ" : "Danh sách hồ sơ · " + result.Rows.Count;
            ShowSelected();
        }
        private void ShowSelected()
        {
            if (IsDisposed || Disposing) return;
            var row = HydroScreen.Selected(dgvList); HydroScreen.Fill(fields, row);
            original = row; txtMaTuyen.ReadOnly = row != null;
            lblEditor.Text = row == null ? "Thông tin hồ sơ" : "Chi tiết hồ sơ đang chọn";
        }
        private async Task SaveAsync(bool stop)
        {
            if (loading || !CanEdit) return;
            if (stop && (original == null || MessageBox.Show(this, "Ngừng hoạt động tuyến đang chọn?", "Tuyến nước", MessageBoxButtons.YesNo) != DialogResult.Yes)) return;
            try
            {
                using (var tx = new GiaoDichNghiepVu())
                {
                    DanhMucNghiepVu.SaveRoute(tx, original, txtMaTuyen.Text.Trim(), txtTenTuyen.Text.Trim(), txtKhuVuc.Text.Trim(), Convert.ToString(cboMaNVPhuTrach.SelectedValue), !stop && cboTrangThai.SelectedIndex == 0);
                    tx.Commit();
                }
                await LoadDataAsync(); lblStatus.Text = "Đã lưu tuyến cấp nước.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể lưu tuyến", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
