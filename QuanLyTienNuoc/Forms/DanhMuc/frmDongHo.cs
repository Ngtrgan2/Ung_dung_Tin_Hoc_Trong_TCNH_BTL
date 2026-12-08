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
    public partial class frmDongHo : Form
    {
        private DataTable data;
        private bool loading;
        private DataRow original;
        private bool CanEdit { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "GhiChiSo"; } }
        private readonly Dictionary<string, Control> fields;
        public frmDongHo()
        {
            InitializeComponent();
            fields = new Dictionary<string, Control> { { "MaDongHo", txtMaDongHo },
                { "SoSeri", txtSoSeri },
                { "MaHopDong", txtMaHopDong },
                { "TrangThai", cboTrangThai },
                { "ChiSoBanDau", numChiSoBanDau },
                { "HeSoQuayVong", numHeSoQuayVong },
                { "NgayLapDat", dtpNgayLapDat },
                { "HanKiemDinh", dtpHanKiemDinh },
                { "NgayThaoGo", dtpNgayThaoGo },
                { "ChiSoCuoiCung", numChiSoCuoiCung } };
            HydroScreen.Prepare(this);
            cboFilter.SelectedIndex = 0;
            numHeSoQuayVong.Value = 10000;
            Load += async (s, e) => { if (!HydroScreen.IsDesigner) await LoadDataAsync(); };
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnReset.Click += (s, e) => { txtSearch.Clear(); cboFilter.SelectedIndex = 0; ApplyFilter(); };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cboFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvList.SelectionChanged += (s, e) => ShowSelected();
            btnNew.Click += (s, e) => { dgvList.ClearSelection(); original = null; HydroScreen.Fill(fields, null); txtMaDongHo.ReadOnly = false; numHeSoQuayVong.Value = 10000; dtpNgayLapDat.Checked = true; lblEditor.Text = "Nhập hồ sơ mới"; };
            btnSave.Click += async (s, e) => await SaveAsync();
            btnStop.Click += (s, e) => { if (original == null) return; cboTrangThai.SelectedItem = "Đã thay thế"; dtpNgayThaoGo.Checked = true; dtpNgayThaoGo.Value = DateTime.Today; lblEditorNote.Text = "Nhập chỉ số cuối đã chốt, chọn ngày tháo rồi nhấn Lưu hồ sơ."; };
            btnSave.Enabled = btnStop.Enabled = btnNew.Enabled = CanEdit;
            txtMaDongHo.MaxLength = 20; txtSoSeri.MaxLength = 50; txtMaHopDong.MaxLength = 25;
            dtpNgayLapDat.ShowCheckBox = false;
            lblEditorNote.Text = "Thay đồng hồ: chốt chỉ số cuối → lưu ngày tháo → nhập đồng hồ mới cùng hợp đồng.";
        }
        private async Task LoadDataAsync()
        {
            if (loading) return;
            if (!HydroScreen.HasSession) { lblStatus.Text = "Tài khoản không có quyền xem danh mục này."; return; }
            loading = true; btnRefresh.Enabled = false; lblStatus.Text = "Đang tải danh mục...";
            try
            {
                var result = await HydroScreen.ReadAsync(@"SELECT d.*,k.HoTen FROM DongHo d JOIN HopDong h ON h.MaHopDong=d.MaHopDong JOIN KhachHang k ON k.MaKH=h.MaKH JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY d.MaDongHo", HydroScreen.Scope());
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
            original = row; txtMaDongHo.ReadOnly = row != null;
            lblEditor.Text = row == null ? "Thông tin hồ sơ" : "Chi tiết hồ sơ đang chọn";
        }
        private async Task SaveAsync()
        {
            if (loading || !CanEdit) return;
            try
            {
                using (var tx = new GiaoDichNghiepVu())
                {
                    DanhMucNghiepVu.SaveMeter(tx, original, txtMaDongHo.Text.Trim(), txtSoSeri.Text.Trim(), txtMaHopDong.Text.Trim(), (int)numChiSoBanDau.Value, (int)numHeSoQuayVong.Value,
                        dtpNgayLapDat.Value.Date, dtpHanKiemDinh.Checked ? (DateTime?)dtpHanKiemDinh.Value.Date : null, dtpNgayThaoGo.Checked ? (DateTime?)dtpNgayThaoGo.Value.Date : null, (int)numChiSoCuoiCung.Value, Convert.ToString(cboTrangThai.SelectedItem));
                    tx.Commit();
                }
                await LoadDataAsync(); lblStatus.Text = "Đã lưu hồ sơ đồng hồ.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể lưu đồng hồ", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
