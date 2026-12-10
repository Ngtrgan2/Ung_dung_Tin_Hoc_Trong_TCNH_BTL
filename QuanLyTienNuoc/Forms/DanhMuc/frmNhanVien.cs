using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.DanhMuc
{
    public partial class frmNhanVien : Form
    {
        private DataTable data;
        private DataRow original;
        private bool loading;
        private bool CanEdit { get { return PhienDangNhap.VaiTro == "Admin"; } }
        private readonly Dictionary<string, Control> fields;
        public frmNhanVien()
        {
            InitializeComponent();
            fields = new Dictionary<string, Control> { { "MaNV", txtMaNV },
                { "HoTen", txtHoTen },
                { "ChucVu", cboChucVu },
                { "TrangThai", cboTrangThai },
                { "SoDienThoai", txtSoDienThoai },
                { "Email", txtEmail } };
            HydroScreen.Prepare(this);
            cboFilter.SelectedIndex = 0;

            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnReset.Click += (s, e) => { txtSearch.Clear(); cboFilter.SelectedIndex = 0; ApplyFilter(); };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cboFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvList.SelectionChanged += (s, e) => ShowSelected();
            btnNew.Click += (s, e) => { dgvList.ClearSelection(); original = null; HydroScreen.Fill(fields, null); txtMaNV.ReadOnly = false; lblEditor.Text = "Nhập hồ sơ mới"; };
            btnSave.Click += async (s, e) => await SaveAsync(false);
            btnStop.Click += async (s, e) => await SaveAsync(true);
            btnSave.Enabled = btnStop.Enabled = btnNew.Enabled = CanEdit;
            txtMaNV.MaxLength = 20; txtHoTen.MaxLength = 100; txtSoDienThoai.MaxLength = 20; txtEmail.MaxLength = 100;
            lblEditorNote.Text = CanEdit ? "Lưu hồ sơ nhân viên hoặc ngừng dùng khi nhân viên nghỉ việc." : "Tài khoản hiện tại chỉ có quyền xem danh mục nhân viên.";
        }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.CanReadStaff) { lblStatus.Text = "Tài khoản không có quyền xem danh mục này."; return; }
            loading = true; btnRefresh.Enabled = false; lblStatus.Text = "Đang tải danh mục...";
            try
            {
                var result = await HydroScreen.ReadAsync(@"SELECT MaNV,HoTen,ChucVu,SoDienThoai,Email,CASE WHEN TrangThai=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TrangThai FROM NhanVien ORDER BY MaNV", HydroScreen.Scope());
                if (IsDisposed || Disposing) return;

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
            var row = HydroScreen.Selected(dgvList); original = row; HydroScreen.Fill(fields, row);
            txtMaNV.ReadOnly = row != null;
            lblEditor.Text = row == null ? "Thông tin hồ sơ" : "Chi tiết hồ sơ đang chọn";
        }
        private async Task SaveAsync(bool stop)
        {
            if (loading || !CanEdit) return;
            if (stop && (original == null || MessageBox.Show(this, "Ngừng dùng nhân viên đang chọn?", "Nhân viên", MessageBoxButtons.YesNo) != DialogResult.Yes)) return;
            try
            {
                using (var tx = new GiaoDichNghiepVu())
                {
                    DanhMucNghiepVu.SaveStaff(tx, original, txtMaNV.Text.Trim(), txtHoTen.Text.Trim(), cboChucVu.Text.Trim(), txtSoDienThoai.Text.Trim(), txtEmail.Text.Trim(), !stop && cboTrangThai.SelectedIndex == 0);
                    tx.Commit();
                }
                await LoadDataAsync(); lblStatus.Text = "Đã lưu hồ sơ nhân viên.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể lưu nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
