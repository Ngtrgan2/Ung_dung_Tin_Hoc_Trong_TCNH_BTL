using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmTaiKhoan : Form
    {
        private readonly bool _chiDoiMatKhau;
        private int _maTKDangChon = 0;
        private DataTable _dtTaiKhoanGoc;
        private bool _dangNapDuLieu = false;

        public frmTaiKhoan()
            : this(false)
        {
        }

        public frmTaiKhoan(bool chiDoiMatKhau)
        {
            InitializeComponent();
            _chiDoiMatKhau = chiDoiMatKhau;

            HydroTheme.ApplyFormDefaults(this);
            HydroTheme.StyleTabControl(tabTaiKhoan, 230, 36);
            HydroTheme.FormatDataGridView(dgvTaiKhoan);

            GanSuKienKhungThe();
            CauHinhCotBangTaiKhoan();
        }

        private void GanSuKienKhungThe()
        {
            pnlHeader.Paint += HydroTheme.PaintCard;
            pnlPhienBadge.Paint += HydroTheme.PaintBadge;
            pnlFormTK.Paint += HydroTheme.PaintCard;
            pnlDanhSachTK.Paint += HydroTheme.PaintCard;
            pnlGridTK.Paint += HydroTheme.PaintGridFrame;
            pnlDoiMatKhau.Paint += HydroTheme.PaintCard;
        }

        private void CauHinhCotBangTaiKhoan()
        {
            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.Columns.Clear();

            DataGridViewTextBoxColumn colMaTK = new DataGridViewTextBoxColumn
            {
                Name = "colMaTK",
                DataPropertyName = "MaTK",
                HeaderText = "Mã TK",
                FillWeight = 9F
            };
            colMaTK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaTK.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTaiKhoan.Columns.Add(colMaTK);

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenDangNhap",
                DataPropertyName = "TenDangNhap",
                HeaderText = "Tên đăng nhập",
                FillWeight = 18F
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Nhân viên liên kết",
                FillWeight = 27F
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colVaiTro",
                DataPropertyName = "VaiTro",
                HeaderText = "Vai trò",
                FillWeight = 14F
            });

            DataGridViewTextBoxColumn colSoLanSai = new DataGridViewTextBoxColumn
            {
                Name = "colSoLanDangNhapSai",
                DataPropertyName = "SoLanDangNhapSai",
                HeaderText = "Số lần sai",
                FillWeight = 11F
            };
            colSoLanSai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLanSai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTaiKhoan.Columns.Add(colSoLanSai);

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThaiHienThi",
                DataPropertyName = "TrangThaiHienThi",
                HeaderText = "Trạng thái",
                FillWeight = 21F
            });
        }

        private bool LaQuanTriVien()
        {
            return string.IsNullOrWhiteSpace(PhienDangNhap.VaiTro) ||
                   string.Equals(PhienDangNhap.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            _dangNapDuLieu = true;
            try
            {
                if (cboVaiTro.Items.Count > 0 && cboVaiTro.SelectedIndex < 0)
                {
                    cboVaiTro.SelectedIndex = 0;
                }

                if (cboLocVaiTro.Items.Count > 0)
                {
                    cboLocVaiTro.SelectedIndex = 0;
                }
            }
            finally
            {
                _dangNapDuLieu = false;
            }

            CapNhatNhanPhienDangNhap();
            ApDungPhanQuyenTab();
            NapDuLieuBanDau();

            if (_chiDoiMatKhau || !LaQuanTriVien())
            {
                tabTaiKhoan.SelectedTab = tabDoiMatKhau;
            }
        }

        private void CapNhatNhanPhienDangNhap()
        {
            if (!string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap))
            {
                string hoTen = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                    ? PhienDangNhap.HoTen
                    : PhienDangNhap.TenDangNhap;
                string vaiTro = !string.IsNullOrWhiteSpace(PhienDangNhap.VaiTro)
                    ? PhienDangNhap.VaiTro
                    : "Admin";

                lblTaiKhoanHienTai.Text = string.Format("Đang đăng nhập: {0} ({1})", PhienDangNhap.TenDangNhap, vaiTro);
                lblThongTinDoiMK.Text = string.Format(
                    "Tài khoản hiện tại: {0} - {1}. Mật khẩu mới được mã hóa một chiều PBKDF2-SHA256.",
                    PhienDangNhap.TenDangNhap,
                    hoTen);
            }
            else
            {
                lblTaiKhoanHienTai.Text = "Đang đăng nhập: Chế độ thử nghiệm";
                lblThongTinDoiMK.Text = "Cập nhật mật khẩu mới chuẩn băm PBKDF2-SHA256 cho tài khoản đang đăng nhập.";
            }
        }

        private void ApDungPhanQuyenTab()
        {
            if (!LaQuanTriVien())
            {
                txtTenDangNhap.Enabled = false;
                txtMatKhau.Enabled = false;
                chkHienMatKhauTK.Enabled = false;
                cboVaiTro.Enabled = false;
                cboNhanVien.Enabled = false;
                chkTrangThai.Enabled = false;
                btnTaoTaiKhoan.Enabled = false;
                btnCapNhatPhanQuyen.Enabled = false;
                btnMoKhoaDatLaiMK.Enabled = false;
                btnLamMoiForm.Enabled = false;

                lblCheDoForm.Text = "Chỉ xem";
                lblCheDoForm.ForeColor = HydroTheme.DebtAmber;
                lblTrangThaiDuLieu.Text = "Tài khoản hiện tại không thuộc nhóm Admin nên thao tác chỉnh sửa phân quyền đã được khóa.";
                lblTrangThaiDuLieu.ForeColor = HydroTheme.DebtAmber;
            }
        }

        private void NapDuLieuBanDau()
        {
            try
            {
                KetNoi db = new KetNoi();
                NapDanhSachNhanVien(db);
                NapDanhSachTaiKhoan(db);

                if (LaQuanTriVien())
                {
                    DatLaiFormTaiKhoan();
                    lblTrangThaiDuLieu.Text = "Mỗi nhân viên chỉ gắn tối đa 1 tài khoản đang hoạt động cùng lúc.";
                    lblTrangThaiDuLieu.ForeColor = HydroTheme.InkMuted;
                }
            }
            catch
            {
                KhoiTaoDanhSachNhanVienMacDinh();
                _dtTaiKhoanGoc = TaoBangTaiKhoanRong();
                dgvTaiKhoan.DataSource = _dtTaiKhoanGoc;
                lblTongTaiKhoan.Text = "0 tài khoản";
                lblTrangThaiDuLieu.Text = "Chưa kết nối được SQL Server. Vui lòng kiểm tra dịch vụ CSDL và bấm Làm mới.";
                lblTrangThaiDuLieu.ForeColor = HydroTheme.DebtAmber;
            }
        }

        private static DataTable TaoBangTaiKhoanRong()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaTK", typeof(int));
            dt.Columns.Add("TenDangNhap", typeof(string));
            dt.Columns.Add("VaiTro", typeof(string));
            dt.Columns.Add("MaNV", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("SoLanDangNhapSai", typeof(int));
            dt.Columns.Add("KhoaDenLuc", typeof(DateTime));
            dt.Columns.Add("TrangThai", typeof(bool));
            dt.Columns.Add("TrangThaiHienThi", typeof(string));
            return dt;
        }

        private void KhoiTaoDanhSachNhanVienMacDinh()
        {
            DataTable dtNV = new DataTable();
            dtNV.Columns.Add("MaNV", typeof(string));
            dtNV.Columns.Add("HienThi", typeof(string));
            dtNV.Rows.Add(string.Empty, "-- Không gắn nhân viên --");

            cboNhanVien.DataSource = dtNV;
            cboNhanVien.DisplayMember = "HienThi";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void NapDanhSachNhanVien(KetNoi db)
        {
            const string sql = @"
                SELECT MaNV, HoTen, ChucVu, TrangThai
                FROM NhanVien
                ORDER BY TrangThai DESC, MaNV ASC";

            DataTable dtQuery = db.ExecuteQuery(sql);

            DataTable dtNV = new DataTable();
            dtNV.Columns.Add("MaNV", typeof(string));
            dtNV.Columns.Add("HienThi", typeof(string));
            dtNV.Rows.Add(string.Empty, "-- Không gắn nhân viên --");

            foreach (DataRow row in dtQuery.Rows)
            {
                string maNV = row["MaNV"].ToString();
                string hoTen = row["HoTen"].ToString();
                string chucVu = row["ChucVu"].ToString();
                bool hoatDong = Convert.ToBoolean(row["TrangThai"]);
                string hauTo = hoatDong ? string.Empty : " [Ngừng HĐ]";

                dtNV.Rows.Add(maNV, string.Format("{0} - {1} ({2}){3}", maNV, hoTen, chucVu, hauTo));
            }

            cboNhanVien.DataSource = dtNV;
            cboNhanVien.DisplayMember = "HienThi";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void NapDanhSachTaiKhoan(KetNoi db)
        {
            const string sql = @"
                SELECT tk.MaTK,
                       tk.TenDangNhap,
                       tk.VaiTro,
                       tk.MaNV,
                       CASE
                           WHEN nv.HoTen IS NOT NULL THEN nv.HoTen + N' (' + tk.MaNV + N')'
                           ELSE N'Chưa gắn nhân viên'
                       END AS HoTen,
                       tk.SoLanDangNhapSai,
                       tk.KhoaDenLuc,
                       tk.TrangThai,
                       CASE
                           WHEN tk.TrangThai = 0 OR (nv.TrangThai IS NOT NULL AND nv.TrangThai = 0) THEN N'Đã khóa'
                           WHEN tk.KhoaDenLuc IS NOT NULL AND tk.KhoaDenLuc > GETDATE() THEN N'Tạm khóa'
                           ELSE N'Đang hoạt động'
                       END AS TrangThaiHienThi
                FROM TaiKhoan tk
                LEFT JOIN NhanVien nv ON tk.MaNV = nv.MaNV
                ORDER BY tk.MaTK ASC";

            _dtTaiKhoanGoc = db.ExecuteQuery(sql);
            ApDungBoLocDanhSach();
        }

        private void ApDungBoLocDanhSach()
        {
            if (_dtTaiKhoanGoc == null)
            {
                return;
            }

            DataView dv = new DataView(_dtTaiKhoanGoc);
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");
            string locVaiTro = cboLocVaiTro.SelectedIndex > 0 && cboLocVaiTro.SelectedItem != null
                ? cboLocVaiTro.SelectedItem.ToString().Replace("'", "''")
                : string.Empty;

            string dieuKien = string.Empty;
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                dieuKien = string.Format(
                    "(TenDangNhap LIKE '%{0}%' OR HoTen LIKE '%{0}%' OR VaiTro LIKE '%{0}%')",
                    tuKhoa);
            }

            if (!string.IsNullOrEmpty(locVaiTro))
            {
                if (!string.IsNullOrEmpty(dieuKien))
                {
                    dieuKien += " AND ";
                }
                dieuKien += string.Format("VaiTro = '{0}'", locVaiTro);
            }

            dv.RowFilter = dieuKien;
            dgvTaiKhoan.DataSource = dv;
            lblTongTaiKhoan.Text = string.Format("{0} tài khoản", dv.Count);
        }

        private void DatLaiFormTaiKhoan()
        {
            _maTKDangChon = 0;
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            txtTenDangNhap.BackColor = Color.White;

            txtMatKhau.Clear();
            if (cboVaiTro.Items.Count > 0)
            {
                cboVaiTro.SelectedIndex = 0;
            }

            if (cboNhanVien.Items.Count > 0)
            {
                cboNhanVien.SelectedIndex = 0;
            }

            chkTrangThai.Checked = true;

            if (LaQuanTriVien())
            {
                lblCheDoForm.Text = "Chế độ: Tạo mới";
                lblCheDoForm.ForeColor = HydroTheme.WaterOcean;
                btnTaoTaiKhoan.Enabled = true;
                btnCapNhatPhanQuyen.Enabled = false;
                btnMoKhoaDatLaiMK.Enabled = false;
            }

            dgvTaiKhoan.ClearSelection();
        }

        private string LayMaNVDangChon()
        {
            if (cboNhanVien.SelectedValue == null || cboNhanVien.SelectedValue == DBNull.Value)
            {
                return null;
            }

            string maNV = cboNhanVien.SelectedValue.ToString().Trim();
            return string.IsNullOrEmpty(maNV) ? null : maNV;
        }

        private static bool KiemTraRangBuocNhanVienHoatDong(KetNoi db, string maNV, int maTKBoQua, out string tenDangNhapTrung)
        {
            tenDangNhapTrung = null;
            if (string.IsNullOrWhiteSpace(maNV))
            {
                return true;
            }

            const string sql = @"
                SELECT TOP 1 TenDangNhap
                FROM TaiKhoan
                WHERE MaNV = @MaNV
                  AND TrangThai = 1
                  AND (@MaTKBoQua = 0 OR MaTK <> @MaTKBoQua)";

            object kq = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@MaTKBoQua", maTKBoQua));

            if (kq != null && kq != DBNull.Value)
            {
                tenDangNhapTrung = kq.ToString();
                return false;
            }

            return true;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapDuLieuBanDau();
        }

        private void chkHienMatKhauTK_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhauTK.Checked;
        }

        private void btnLamMoiForm_Click(object sender, EventArgs e)
        {
            DatLaiFormTaiKhoan();
            txtTenDangNhap.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!_dangNapDuLieu)
            {
                ApDungBoLocDanhSach();
            }
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangNapDuLieu)
            {
                ApDungBoLocDanhSach();
            }
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvTaiKhoan.Columns[e.ColumnIndex].Name;
            if (colName == "colTrangThaiHienThi" && e.Value != null)
            {
                string status = e.Value.ToString().Trim();
                if (status == "Tạm khóa")
                {
                    e.CellStyle.ForeColor = HydroTheme.DebtAmber;
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
                }
                else
                {
                    HydroTheme.ApplyStatusFormatting(e, status);
                }
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem == null)
            {
                return;
            }

            DataRowView drv = dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null)
            {
                return;
            }

            _maTKDangChon = Convert.ToInt32(drv["MaTK"]);
            txtTenDangNhap.Text = drv["TenDangNhap"].ToString();
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.BackColor = HydroTheme.SurfaceSubtle;
            txtMatKhau.Clear();

            string vaiTro = drv["VaiTro"].ToString();
            if (cboVaiTro.Items.Contains(vaiTro))
            {
                cboVaiTro.SelectedItem = vaiTro;
            }

            string maNV = drv["MaNV"] != DBNull.Value ? drv["MaNV"].ToString() : string.Empty;
            cboNhanVien.SelectedValue = maNV;
            if (cboNhanVien.SelectedIndex < 0 && cboNhanVien.Items.Count > 0)
            {
                cboNhanVien.SelectedIndex = 0;
            }

            chkTrangThai.Checked = Convert.ToBoolean(drv["TrangThai"]);

            if (LaQuanTriVien())
            {
                lblCheDoForm.Text = string.Format("Đang chọn: #{0}", _maTKDangChon);
                lblCheDoForm.ForeColor = HydroTheme.HydroNavy;
                btnTaoTaiKhoan.Enabled = false;
                btnCapNhatPhanQuyen.Enabled = true;
                btnMoKhoaDatLaiMK.Enabled = true;
            }
        }

        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!LaQuanTriVien())
            {
                MessageBox.Show("Chỉ Quản trị viên (Admin) mới có quyền tạo tài khoản mới.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string vaiTro = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : string.Empty;
            string maNV = LayMaNVDangChon();
            bool trangThai = chkTrangThai.Checked;

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (!Regex.IsMatch(tenDangNhap, "^[a-zA-Z0-9._-]{3,50}$"))
            {
                MessageBox.Show(
                    "Tên đăng nhập phải từ 3 đến 50 ký tự, viết liền không dấu (chỉ gồm chữ cái, chữ số, dấu chấm, gạch ngang hoặc gạch dưới).",
                    "Định dạng chưa hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            {
                MessageBox.Show("Mật khẩu khởi tạo phải có tối thiểu 6 ký tự!", "Mật khẩu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            if (string.IsNullOrEmpty(vaiTro))
            {
                MessageBox.Show("Vui lòng chọn vai trò phân quyền!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaiTro.Focus();
                return;
            }

            try
            {
                KetNoi db = new KetNoi();

                int tonTaiTen = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(1) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap",
                    new SqlParameter("@TenDangNhap", tenDangNhap)));

                if (tonTaiTen > 0)
                {
                    MessageBox.Show(
                        string.Format("Tên đăng nhập '{0}' đã tồn tại trên hệ thống. Vui lòng chọn tên khác!", tenDangNhap),
                        "Trùng tên đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                if (trangThai && !string.IsNullOrEmpty(maNV))
                {
                    string tkTrung;
                    if (!KiemTraRangBuocNhanVienHoatDong(db, maNV, 0, out tkTrung))
                    {
                        MessageBox.Show(
                            string.Format("Nhân viên '{0}' hiện đã được gắn với tài khoản đang hoạt động '{1}'.\nTheo quy tắc bảo mật, mỗi nhân viên chỉ được gắn tối đa 1 tài khoản hoạt động.", maNV, tkTrung),
                            "Ràng buộc nhân sự - tài khoản",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        cboNhanVien.Focus();
                        return;
                    }
                }

                string matKhauHash = frmDangNhap.BamMatKhau(matKhau);
                const string sqlInsert = @"
                    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV, SoLanDangNhapSai, KhoaDenLuc, TrangThai)
                    OUTPUT INSERTED.MaTK
                    VALUES (@TenDangNhap, @MatKhauHash, @VaiTro, @MaNV, 0, NULL, @TrangThai)";

                object maTKMoiObj = db.ExecuteScalar(
                    sqlInsert,
                    new SqlParameter("@TenDangNhap", tenDangNhap),
                    new SqlParameter("@MatKhauHash", matKhauHash),
                    new SqlParameter("@VaiTro", vaiTro),
                    new SqlParameter("@MaNV", (object)maNV ?? DBNull.Value),
                    new SqlParameter("@TrangThai", trangThai));

                string maTKMoi = maTKMoiObj != null ? maTKMoiObj.ToString() : tenDangNhap;
                string duLieuMoi = string.Format("TenDangNhap={0}; VaiTro={1}; MaNV={2}; TrangThai={3}", tenDangNhap, vaiTro, maNV ?? "NULL", trangThai ? 1 : 0);
                HydroTheme.GhiNhatKyHeThong(db, "Tạo mới tài khoản đăng nhập", "TaiKhoan", maTKMoi, null, duLieuMoi);

                NapDanhSachTaiKhoan(db);
                DatLaiFormTaiKhoan();

                MessageBox.Show(
                    string.Format("Đã tạo thành công tài khoản '{0}' với vai trò '{1}'.", tenDangNhap, vaiTro),
                    "Tạo tài khoản thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo tài khoản:\n" + ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatPhanQuyen_Click(object sender, EventArgs e)
        {
            if (!LaQuanTriVien())
            {
                MessageBox.Show("Chỉ Quản trị viên (Admin) mới có quyền cập nhật phân quyền.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_maTKDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để cập nhật!", "Chưa chọn tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string vaiTroMoi = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : string.Empty;
            string maNVMoi = LayMaNVDangChon();
            bool trangThaiMoi = chkTrangThai.Checked;

            if (string.IsNullOrEmpty(vaiTroMoi))
            {
                MessageBox.Show("Vui lòng chọn vai trò phân quyền!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (PhienDangNhap.MaTK > 0 && _maTKDangChon == PhienDangNhap.MaTK)
            {
                if (!trangThaiMoi)
                {
                    MessageBox.Show("Bạn không thể tự khóa tài khoản đang đăng nhập của chính mình!", "Thao tác bị chặn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.Equals(vaiTroMoi, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bạn không thể tự hạ quyền Admin của tài khoản đang trực tiếp đăng nhập!", "Thao tác bị chặn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                KetNoi db = new KetNoi();

                if (trangThaiMoi && !string.IsNullOrEmpty(maNVMoi))
                {
                    string tkTrung;
                    if (!KiemTraRangBuocNhanVienHoatDong(db, maNVMoi, _maTKDangChon, out tkTrung))
                    {
                        MessageBox.Show(
                            string.Format("Nhân viên '{0}' hiện đã gắn với tài khoản đang hoạt động '{1}'.\nVui lòng khóa hoặc gỡ liên kết tài khoản cũ trước khi gán.", maNVMoi, tkTrung),
                            "Ràng buộc nhân sự - tài khoản",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                DataTable dtCu = db.ExecuteQuery(
                    "SELECT TenDangNhap, VaiTro, MaNV, TrangThai FROM TaiKhoan WHERE MaTK = @MaTK",
                    new SqlParameter("@MaTK", _maTKDangChon));

                if (dtCu.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản cần cập nhật trên cơ sở dữ liệu.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow rowCu = dtCu.Rows[0];
                string duLieuCu = string.Format(
                    "VaiTro={0}; MaNV={1}; TrangThai={2}",
                    rowCu["VaiTro"],
                    rowCu["MaNV"] != DBNull.Value ? rowCu["MaNV"].ToString() : "NULL",
                    Convert.ToBoolean(rowCu["TrangThai"]) ? 1 : 0);

                const string sqlUpdate = @"
                    UPDATE TaiKhoan
                    SET VaiTro = @VaiTro,
                        MaNV = @MaNV,
                        TrangThai = @TrangThai,
                        SoLanDangNhapSai = CASE WHEN @TrangThai = 1 THEN 0 ELSE SoLanDangNhapSai END,
                        KhoaDenLuc = CASE WHEN @TrangThai = 1 THEN NULL ELSE KhoaDenLuc END
                    WHERE MaTK = @MaTK";

                db.ExecuteNonQuery(
                    sqlUpdate,
                    new SqlParameter("@VaiTro", vaiTroMoi),
                    new SqlParameter("@MaNV", (object)maNVMoi ?? DBNull.Value),
                    new SqlParameter("@TrangThai", trangThaiMoi),
                    new SqlParameter("@MaTK", _maTKDangChon));

                string duLieuMoi = string.Format("VaiTro={0}; MaNV={1}; TrangThai={2}", vaiTroMoi, maNVMoi ?? "NULL", trangThaiMoi ? 1 : 0);
                HydroTheme.GhiNhatKyHeThong(db, "Cập nhật phân quyền tài khoản", "TaiKhoan", _maTKDangChon.ToString(), duLieuCu, duLieuMoi);

                NapDanhSachTaiKhoan(db);
                DatLaiFormTaiKhoan();

                MessageBox.Show("Đã cập nhật thông tin phân quyền và trạng thái tài khoản thành công.", "Cập nhật thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật phân quyền:\n" + ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoKhoaDatLaiMK_Click(object sender, EventArgs e)
        {
            if (!LaQuanTriVien())
            {
                MessageBox.Show("Chỉ Quản trị viên (Admin) mới có quyền mở khóa hoặc đặt lại mật khẩu.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_maTKDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách trước!", "Chưa chọn tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhauNhap = txtMatKhau.Text;
            bool coDatLaiMatKhau = false;
            string matKhauMoiSeDat = null;

            if (!string.IsNullOrEmpty(matKhauNhap))
            {
                if (matKhauNhap.Length < 6)
                {
                    MessageBox.Show("Mật khẩu đặt lại phải có tối thiểu 6 ký tự!", "Mật khẩu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    string.Format("Xác nhận mở khóa và đặt lại mật khẩu mới cho tài khoản '{0}'?", tenDangNhap),
                    "Xác nhận đặt lại mật khẩu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                {
                    return;
                }

                coDatLaiMatKhau = true;
                matKhauMoiSeDat = matKhauNhap;
            }
            else
            {
                DialogResult luaChon = MessageBox.Show(
                    string.Format(
                        "Bạn chưa nhập mật khẩu mới cho tài khoản '{0}'.\n\n- Chọn Yes: Mở khóa tài khoản và đặt lại mật khẩu mặc định '123456'\n- Chọn No: Chỉ mở khóa đăng nhập và giữ nguyên mật khẩu hiện có\n- Chọn Cancel: Hủy thao tác",
                        tenDangNhap),
                    "Mở khóa / Đặt lại mật khẩu",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (luaChon == DialogResult.Cancel)
                {
                    return;
                }

                if (luaChon == DialogResult.Yes)
                {
                    coDatLaiMatKhau = true;
                    matKhauMoiSeDat = "123456";
                }
            }

            try
            {
                KetNoi db = new KetNoi();

                DataTable dtTK = db.ExecuteQuery(
                    "SELECT MaNV, TrangThai FROM TaiKhoan WHERE MaTK = @MaTK",
                    new SqlParameter("@MaTK", _maTKDangChon));

                if (dtTK.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản trên cơ sở dữ liệu.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string maNVHienTai = dtTK.Rows[0]["MaNV"] != DBNull.Value ? dtTK.Rows[0]["MaNV"].ToString() : null;
                if (!string.IsNullOrEmpty(maNVHienTai))
                {
                    string tkTrung;
                    if (!KiemTraRangBuocNhanVienHoatDong(db, maNVHienTai, _maTKDangChon, out tkTrung))
                    {
                        MessageBox.Show(
                            string.Format("Không thể kích hoạt lại tài khoản này vì nhân viên '{0}' đang gắn với một tài khoản hoạt động khác ('{1}').", maNVHienTai, tkTrung),
                            "Ràng buộc nhân sự - tài khoản",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (coDatLaiMatKhau)
                {
                    string hashMoi = frmDangNhap.BamMatKhau(matKhauMoiSeDat);
                    db.ExecuteNonQuery(
                        "UPDATE TaiKhoan SET MatKhauHash = @HashMoi, SoLanDangNhapSai = 0, KhoaDenLuc = NULL, TrangThai = 1 WHERE MaTK = @MaTK",
                        new SqlParameter("@HashMoi", hashMoi),
                        new SqlParameter("@MaTK", _maTKDangChon));

                    HydroTheme.GhiNhatKyHeThong(
                        db,
                        "Mở khóa và đặt lại mật khẩu tài khoản",
                        "TaiKhoan",
                        _maTKDangChon.ToString(),
                        null,
                        "TenDangNhap=" + tenDangNhap + "; TrangThai=1; DatLaiMK=PBKDF2");
                }
                else
                {
                    db.ExecuteNonQuery(
                        "UPDATE TaiKhoan SET SoLanDangNhapSai = 0, KhoaDenLuc = NULL, TrangThai = 1 WHERE MaTK = @MaTK",
                        new SqlParameter("@MaTK", _maTKDangChon));

                    HydroTheme.GhiNhatKyHeThong(
                        db,
                        "Mở khóa tài khoản đăng nhập",
                        "TaiKhoan",
                        _maTKDangChon.ToString(),
                        null,
                        "TenDangNhap=" + tenDangNhap + "; TrangThai=1; SoLanDangNhapSai=0");
                }

                NapDanhSachTaiKhoan(db);
                DatLaiFormTaiKhoan();

                string thongDiep = coDatLaiMatKhau
                    ? string.Format("Đã mở khóa và đặt lại mật khẩu cho tài khoản '{0}' thành công.", tenDangNhap)
                    : string.Format("Đã mở khóa đăng nhập cho tài khoản '{0}' thành công.", tenDangNhap);

                MessageBox.Show(thongDiep, "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở khóa / đặt lại mật khẩu:\n" + ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkHienMatKhauDoi_CheckedChanged(object sender, EventArgs e)
        {
            bool anMatKhau = !chkHienMatKhauDoi.Checked;
            txtMatKhauHienTai.UseSystemPasswordChar = anMatKhau;
            txtMatKhauMoi.UseSystemPasswordChar = anMatKhau;
            txtXacNhanMatKhau.UseSystemPasswordChar = anMatKhau;
        }

        private void btnNhapLaiDoiMK_Click(object sender, EventArgs e)
        {
            txtMatKhauHienTai.Clear();
            txtMatKhauMoi.Clear();
            txtXacNhanMatKhau.Clear();
            txtMatKhauHienTai.Focus();
        }

        private void btnLuuMatKhauMoi_Click(object sender, EventArgs e)
        {
            if (PhienDangNhap.MaTK <= 0 && string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap))
            {
                MessageBox.Show(
                    "Hiện chưa ghi nhận phiên tài khoản đăng nhập. Vui lòng đăng nhập bằng tài khoản cá nhân để thực hiện đổi mật khẩu!",
                    "Chưa có phiên đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string matKhauHienTai = txtMatKhauHienTai.Text;
            string matKhauMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhanMatKhau.Text;

            if (string.IsNullOrEmpty(matKhauHienTai))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauHienTai.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhauMoi) || matKhauMoi.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có tối thiểu 6 ký tự!", "Mật khẩu mới chưa đạt yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            if (!string.Equals(matKhauMoi, xacNhan, StringComparison.Ordinal))
            {
                MessageBox.Show("Xác nhận mật khẩu mới không khớp!", "Sai xác nhận mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtXacNhanMatKhau.Focus();
                return;
            }

            if (string.Equals(matKhauHienTai, matKhauMoi, StringComparison.Ordinal))
            {
                MessageBox.Show("Mật khẩu mới phải khác với mật khẩu hiện tại!", "Trùng mật khẩu cũ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            try
            {
                KetNoi db = new KetNoi();
                DataTable dt;

                if (PhienDangNhap.MaTK > 0)
                {
                    dt = db.ExecuteQuery(
                        "SELECT MaTK, TenDangNhap, MatKhauHash FROM TaiKhoan WHERE MaTK = @MaTK",
                        new SqlParameter("@MaTK", PhienDangNhap.MaTK));
                }
                else
                {
                    dt = db.ExecuteQuery(
                        "SELECT MaTK, TenDangNhap, MatKhauHash FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap",
                        new SqlParameter("@TenDangNhap", PhienDangNhap.TenDangNhap));
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin tài khoản hiện tại trong cơ sở dữ liệu!", "Lỗi tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int maTK = Convert.ToInt32(dt.Rows[0]["MaTK"]);
                string matKhauLuu = dt.Rows[0]["MatKhauHash"].ToString();

                if (!frmDangNhap.KiemTraMatKhau(matKhauHienTai, matKhauLuu))
                {
                    MessageBox.Show("Mật khẩu hiện tại không chính xác!", "Xác thực thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauHienTai.SelectAll();
                    txtMatKhauHienTai.Focus();
                    return;
                }

                string hashMoi = frmDangNhap.BamMatKhau(matKhauMoi);
                db.ExecuteNonQuery(
                    "UPDATE TaiKhoan SET MatKhauHash = @HashMoi, SoLanDangNhapSai = 0, KhoaDenLuc = NULL WHERE MaTK = @MaTK",
                    new SqlParameter("@HashMoi", hashMoi),
                    new SqlParameter("@MaTK", maTK));

                HydroTheme.GhiNhatKyHeThong(db, "Đổi mật khẩu cá nhân", "TaiKhoan", maTK.ToString(), null, "CapNhatMatKhau=PBKDF2");

                txtMatKhauHienTai.Clear();
                txtMatKhauMoi.Clear();
                txtXacNhanMatKhau.Clear();

                MessageBox.Show("Đổi mật khẩu cá nhân thành công! Mật khẩu mới sẽ có hiệu lực từ lần đăng nhập kế tiếp.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu mật khẩu mới:\n" + ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
