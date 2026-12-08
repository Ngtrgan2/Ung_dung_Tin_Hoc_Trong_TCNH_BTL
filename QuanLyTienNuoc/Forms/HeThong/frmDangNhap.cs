using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmDangNhap : Form
    {
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;
        private const string SamplePasswordHash = "$2a$11$SampleHashForPassword123456_______________________";

        public frmDangNhap()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this);
            CauHinhKhungNhapLieu(pnlTaiKhoanBox, txtTaiKhoan);
            CauHinhKhungNhapLieu(pnlMatKhauBox, txtMatKhau);
        }

        private static void CauHinhKhungNhapLieu(Panel khung, TextBox oNhap)
        {
            if (khung == null || oNhap == null)
            {
                return;
            }

            HydroTheme.EnableDoubleBuffer(khung);
            khung.Cursor = Cursors.IBeam;
            khung.Click += (s, e) => oNhap.Focus();
            khung.Paint += (s, e) =>
            {
                Color mauVien = oNhap.Focused ? HydroTheme.WaterOcean : HydroTheme.BorderControl;
                using (Pen borderPen = new Pen(mauVien, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, khung.Width - 1, khung.Height - 1);
                }
            };

            oNhap.Enter += (s, e) => khung.Invalidate();
            oNhap.Leave += (s, e) => khung.Invalidate();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTaiKhoan.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaiKhoan.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                KetNoi db = new KetNoi();
                const string sql = @"
                    SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.MaNV,
                           tk.SoLanDangNhapSai, tk.KhoaDenLuc, tk.TrangThai,
                           nv.HoTen, nv.TrangThai AS TrangThaiNV
                    FROM TaiKhoan tk
                    LEFT JOIN NhanVien nv ON tk.MaNV = nv.MaNV
                    WHERE tk.TenDangNhap = @TenDangNhap";

                DataTable dt = db.ExecuteQuery(sql, new SqlParameter("@TenDangNhap", tenDangNhap));

                if (dt.Rows.Count == 0)
                {
                    GhiNhatKy(db, null, tenDangNhap, "Đăng nhập thất bại (không tồn tại tài khoản)", null);
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }

                DataRow row = dt.Rows[0];
                int maTK = Convert.ToInt32(row["MaTK"]);
                string hoTen = row["HoTen"] != DBNull.Value ? row["HoTen"].ToString() : tenDangNhap;
                bool trangThaiTK = Convert.ToBoolean(row["TrangThai"]);
                bool trangThaiNV = row["TrangThaiNV"] == DBNull.Value || Convert.ToBoolean(row["TrangThaiNV"]);

                if (!trangThaiTK || !trangThaiNV)
                {
                    GhiNhatKy(db, maTK, hoTen, "Đăng nhập bị từ chối (tài khoản bị khóa)", maTK.ToString());
                    MessageBox.Show("Tài khoản đã bị khóa hoặc ngừng hoạt động. Vui lòng liên hệ Quản trị viên!", "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                bool hetHanTamKhoa = false;
                if (row["KhoaDenLuc"] != DBNull.Value)
                {
                    DateTime khoaDenLuc = Convert.ToDateTime(row["KhoaDenLuc"]);
                    if (khoaDenLuc > DateTime.Now)
                    {
                        MessageBox.Show(
                            $"Tài khoản đang tạm khóa do nhập sai mật khẩu nhiều lần.\nVui lòng thử lại sau {khoaDenLuc:HH:mm:ss dd/MM/yyyy}!",
                            "Tạm khóa đăng nhập",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    hetHanTamKhoa = true;
                }

                string matKhauHash = row["MatKhauHash"].ToString();
                if (!XacThucMatKhau(matKhau, matKhauHash, out bool canNangCapHash))
                {
                    int soLanSaiCu = hetHanTamKhoa ? 0 : Convert.ToInt32(row["SoLanDangNhapSai"]);
                    XuLyDangNhapSai(db, maTK, hoTen, soLanSaiCu + 1);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                if (canNangCapHash)
                {
                    string hashMoi = BamMatKhau(matKhau);
                    db.ExecuteNonQuery(
                        "UPDATE TaiKhoan SET SoLanDangNhapSai = 0, KhoaDenLuc = NULL, MatKhauHash = @HashMoi WHERE MaTK = @MaTK",
                        new SqlParameter("@HashMoi", hashMoi),
                        new SqlParameter("@MaTK", maTK));
                }
                else
                {
                    db.ExecuteNonQuery(
                        "UPDATE TaiKhoan SET SoLanDangNhapSai = 0, KhoaDenLuc = NULL WHERE MaTK = @MaTK",
                        new SqlParameter("@MaTK", maTK));
                }

                PhienDangNhap.MaTK = maTK;
                PhienDangNhap.TenDangNhap = row["TenDangNhap"].ToString();
                PhienDangNhap.VaiTro = row["VaiTro"].ToString();
                PhienDangNhap.MaNV = row["MaNV"] != DBNull.Value ? row["MaNV"].ToString() : null;
                PhienDangNhap.HoTen = hoTen;

                GhiNhatKy(db, maTK, hoTen, "Đăng nhập hệ thống thành công", maTK.ToString());

                this.Hide();
                frmMain mainForm = new frmMain();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu:\n" + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XuLyDangNhapSai(KetNoi db, int maTK, string nguoiThucHien, int soLanSai)
        {
            if (soLanSai >= MaxFailedAttempts)
            {
                db.ExecuteNonQuery(
                    "UPDATE TaiKhoan SET SoLanDangNhapSai = @SoLanSai, KhoaDenLuc = DATEADD(MINUTE, @SoPhut, GETDATE()) WHERE MaTK = @MaTK",
                    new SqlParameter("@SoLanSai", soLanSai),
                    new SqlParameter("@SoPhut", LockoutMinutes),
                    new SqlParameter("@MaTK", maTK));

                GhiNhatKy(db, maTK, nguoiThucHien, $"Đăng nhập thất bại {soLanSai} lần - tạm khóa {LockoutMinutes} phút", maTK.ToString());
                MessageBox.Show(
                    $"Bạn đã nhập sai mật khẩu {MaxFailedAttempts} lần liên tiếp. Tài khoản bị tạm khóa {LockoutMinutes} phút!",
                    "Tạm khóa tài khoản",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                db.ExecuteNonQuery(
                    "UPDATE TaiKhoan SET SoLanDangNhapSai = @SoLanSai, KhoaDenLuc = NULL WHERE MaTK = @MaTK",
                    new SqlParameter("@SoLanSai", soLanSai),
                    new SqlParameter("@MaTK", maTK));

                GhiNhatKy(db, maTK, nguoiThucHien, $"Đăng nhập thất bại (lần {soLanSai}/{MaxFailedAttempts})", maTK.ToString());
                MessageBox.Show(
                    $"Tên đăng nhập hoặc mật khẩu không đúng! (Còn {MaxFailedAttempts - soLanSai} lần thử)",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static string BamMatKhau(string matKhau, int iterations = 10000)
        {
            byte[] salt = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                return $"PBKDF2${iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
            }
        }

        internal static bool KiemTraMatKhau(string matKhauNhap, string matKhauLuu)
        {
            bool canNangCap;
            return XacThucMatKhau(matKhauNhap, matKhauLuu, out canNangCap);
        }

        private static bool XacThucMatKhau(string matKhauNhap, string matKhauLuu, out bool canNangCapHash)
        {
            canNangCapHash = false;
            if (string.IsNullOrEmpty(matKhauLuu))
            {
                return false;
            }

            if (matKhauLuu.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                string[] parts = matKhauLuu.Split('$');
                if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations) || iterations <= 0)
                {
                    return false;
                }

                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expectedHash = Convert.FromBase64String(parts[3]);

                    using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhauNhap, salt, iterations, HashAlgorithmName.SHA256))
                    {
                        byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                        int diff = actualHash.Length ^ expectedHash.Length;
                        for (int i = 0; i < actualHash.Length && i < expectedHash.Length; i++)
                        {
                            diff |= actualHash[i] ^ expectedHash[i];
                        }
                        return diff == 0;
                    }
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            // shortcut: hỗ trợ hash mẫu trong 02_SampleData.sql (mật khẩu 123456) và tự nâng cấp lên PBKDF2 ngay lần đăng nhập đầu
            if (matKhauLuu == SamplePasswordHash)
            {
                if (matKhauNhap == "123456")
                {
                    canNangCapHash = true;
                    return true;
                }
                return false;
            }

            if (!matKhauLuu.StartsWith("$2", StringComparison.Ordinal) && string.Equals(matKhauNhap, matKhauLuu, StringComparison.Ordinal))
            {
                canNangCapHash = true;
                return true;
            }

            return false;
        }

        private static void GhiNhatKy(KetNoi db, int? maTK, string nguoiThucHien, string hanhDong, string maBanGhi)
        {
            try
            {
                const string sqlLog = @"
                    INSERT INTO NhatKyHeThong (MaTK, NguoiThucHien, DiaChiIP, HanhDong, TenBang, MaBanGhi)
                    VALUES (@MaTK, @NguoiThucHien, @DiaChiIP, @HanhDong, 'TaiKhoan', @MaBanGhi)";

                db.ExecuteNonQuery(
                    sqlLog,
                    new SqlParameter("@MaTK", (object)maTK ?? DBNull.Value),
                    new SqlParameter("@NguoiThucHien", nguoiThucHien),
                    new SqlParameter("@DiaChiIP", LayDiaChiIP()),
                    new SqlParameter("@HanhDong", hanhDong),
                    new SqlParameter("@MaBanGhi", (object)maBanGhi ?? DBNull.Value));
            }
            catch
            {
                // Không chặn luồng thông báo đăng nhập nếu ghi log phụ thất bại
            }
        }

        private static string LayDiaChiIP()
        {
            try
            {
                foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch
            {
            }
            return "127.0.0.1";
        }

        private void lblBrandFooter_Click(object sender, EventArgs e)
        {

        }
    }

    public static class PhienDangNhap
    {
        public static int MaTK { get; set; }
        public static string TenDangNhap { get; set; }
        public static string VaiTro { get; set; }
        public static string MaNV { get; set; }
        public static string HoTen { get; set; }

        public static void XoaPhien()
        {
            MaTK = 0;
            TenDangNhap = null;
            VaiTro = null;
            MaNV = null;
            HoTen = null;
        }
    }
}
