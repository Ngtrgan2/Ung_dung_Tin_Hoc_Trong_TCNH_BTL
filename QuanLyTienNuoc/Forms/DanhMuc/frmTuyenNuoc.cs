using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        private bool showingCustomers;
        private ComboBox cboKhuVuc;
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
            dgvList.CellClick += (s, e) => { if (e.RowIndex >= 0 && e.ColumnIndex >= 0) ShowRouteCustomers(e.RowIndex); };
            dgvList.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.Handled = e.SuppressKeyPress = true;
                if (dgvList.CurrentRow != null) ShowRouteCustomers(dgvList.CurrentRow.Index);
            };
            btnNew.Click += (s, e) => { dgvList.ClearSelection(); original = null; HydroScreen.Fill(fields, null); txtMaTuyen.ReadOnly = false; txtMaTuyen.Text = NextRouteCode(); cboKhuVuc.Text = ""; cboMaNVPhuTrach.SelectedValue = PhienDangNhap.MaNV ?? ""; lblEditor.Text = "Nhập hồ sơ mới"; };
            btnSave.Click += async (s, e) => await SaveAsync(false);
            btnStop.Click += async (s, e) => await SaveAsync(true);
            btnSave.Enabled = btnStop.Enabled = btnNew.Enabled = CanEdit;
            txtMaTuyen.MaxLength = 20; txtTenTuyen.MaxLength = txtKhuVuc.MaxLength = 100;
            cboKhuVuc = new ComboBox
            {
                Name = "cboKhuVuc",
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Font = txtKhuVuc.Font,
                Dock = txtKhuVuc.Dock,
                Margin = txtKhuVuc.Margin,
                Location = txtKhuVuc.Location,
                Size = txtKhuVuc.Size
            };
            cboKhuVuc.Items.AddRange(new object[]
            {
                "Phường Hoàn Kiếm", "Phường Cửa Nam", "Phường Ba Đình", "Phường Ngọc Hà", "Phường Giảng Võ",
                "Phường Hai Bà Trưng", "Phường Vĩnh Tuy", "Phường Bạch Mai", "Phường Đống Đa", "Phường Kim Liên",
                "Phường Văn Miếu - Quốc Tử Giám", "Phường Láng", "Phường Ô Chợ Dừa", "Phường Hồng Hà",
                "Phường Lĩnh Nam", "Phường Hoàng Mai", "Phường Vĩnh Hưng", "Phường Tương Mai", "Phường Định Công",
                "Phường Hoàng Liệt", "Phường Yên Sở", "Phường Thanh Xuân", "Phường Khương Đình", "Phường Phương Liệt",
                "Phường Cầu Giấy", "Phường Nghĩa Đô", "Phường Yên Hòa", "Phường Tây Hồ", "Phường Phú Thượng",
                "Phường Tây Tựu", "Phường Phú Diễn", "Phường Xuân Đỉnh", "Phường Đông Ngạc", "Phường Thượng Cát",
                "Phường Từ Liêm", "Phường Xuân Phương", "Phường Tây Mỗ", "Phường Đại Mỗ",
                "Phường Long Biên", "Phường Bồ Đề", "Phường Việt Hưng", "Phường Phúc Lợi",
                "Phường Hà Đông", "Phường Dương Nội", "Phường Yên Nghĩa", "Phường Phú Lương", "Phường Kiến Hưng",
                "Phường Thanh Liệt", "Phường Chương Mỹ", "Phường Sơn Tây", "Phường Tùng Thiện"
            });
            cboKhuVuc.TextChanged += (s, e) => { txtKhuVuc.Text = cboKhuVuc.Text; };
            var kvParent = txtKhuVuc.Parent;
            if (kvParent is TableLayoutPanel kvTlp)
            {
                var pos = kvTlp.GetPositionFromControl(txtKhuVuc);
                kvTlp.Controls.Add(cboKhuVuc, pos.Column, pos.Row);
            }
            else if (kvParent != null)
            {
                kvParent.Controls.Add(cboKhuVuc);
            }
            txtKhuVuc.Visible = false;
            lblEditorNote.Text = "Lưu hồ sơ và phân công tuyến. Ngừng tuyến khi mọi hợp đồng đã thanh lý.";
            lblSubtitle.Text = "Bấm vào một tuyến trong danh sách để xem các hộ đăng ký cấp nước.";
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

                var staff = await HydroScreen.ReadAsync("SELECT MaNV,HoTen FROM NhanVien WHERE TrangThai=1 AND ChucVu=N'Ghi chỉ số' AND EXISTS(SELECT 1 FROM TaiKhoan tk WHERE tk.MaNV=NhanVien.MaNV AND tk.VaiTro='GhiChiSo' AND tk.TrangThai=1)");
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
        private string NextRouteCode()
        {
            if (data == null || data.Rows.Count == 0) return "T01";
            string last = data.AsEnumerable().Select(r => Convert.ToString(r["MaTuyen"])).Where(s => !string.IsNullOrEmpty(s)).OrderBy(s => s).LastOrDefault();
            if (string.IsNullOrEmpty(last)) return "T01";
            var m = System.Text.RegularExpressions.Regex.Match(last, @"^(.*?)(\d+)$");
            if (!m.Success) return "T01";
            long num = long.Parse(m.Groups[2].Value) + 1;
            return m.Groups[1].Value + num.ToString().PadLeft(m.Groups[2].Value.Length, '0');
        }
        private void ShowSelected()
        {
            if (IsDisposed || Disposing) return;
            var row = HydroScreen.Selected(dgvList); HydroScreen.Fill(fields, row);
            original = row; txtMaTuyen.ReadOnly = row != null;
            cboKhuVuc.Text = txtKhuVuc.Text;
            lblEditor.Text = row == null ? "Thông tin hồ sơ" : "Chi tiết hồ sơ đang chọn";
        }
        private void ShowRouteCustomers(int rowIndex)
        {
            if (loading || showingCustomers || !HydroScreen.HasSession || rowIndex < 0 || rowIndex >= dgvList.Rows.Count) return;
            var selected = dgvList.Rows[rowIndex].DataBoundItem as DataRowView;
            if (selected == null) return;
            showingCustomers = true;
            try
            {
                using (var dialog = new frmHoDangKyTuyen(Convert.ToString(selected["MaTuyen"]), Convert.ToString(selected["TenTuyen"])))
                    dialog.ShowDialog(this);
            }
            finally { showingCustomers = false; }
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
