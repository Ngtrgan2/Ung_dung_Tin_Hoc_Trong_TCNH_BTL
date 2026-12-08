using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.DanhMuc
{
    public partial class frmNhanVien : Form
    {
        private DataTable data;
        private bool loading;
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
            btnNew.Click += (s, e) => { dgvList.ClearSelection(); HydroScreen.Fill(fields, null); lblEditor.Text = "Nhập hồ sơ mới"; };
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
            var row = HydroScreen.Selected(dgvList); HydroScreen.Fill(fields, row);
            lblEditor.Text = row == null ? "Thông tin hồ sơ" : "Chi tiết hồ sơ đang chọn";
        }
    }
}
