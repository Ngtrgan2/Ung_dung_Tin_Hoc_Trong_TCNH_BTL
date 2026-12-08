using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.DanhMuc
{
    public partial class frmKhachHang : Form
    {
        private DataTable _dtKhachHang;
        private DataTable _dtHopDong;
        private DataTable _dtKhachHangCombo;
        private bool _dangKhoiTaoBoLoc;
        private string _maKHDangChon = string.Empty;
        private string _maHopDongDangChon = string.Empty;

        public frmKhachHang()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this);
            HydroTheme.StyleTabControl(tabKhachHang, 220, 36);
            HydroTheme.FormatDataGridView(dgvKhachHang);
            HydroTheme.FormatDataGridView(dgvHopDong);

            CauHinhDanhMucTinh();
            CauHinhCotBangKhachHang();
            CauHinhCotBangHopDong();
        }

        private void CauHinhDanhMucTinh()
        {
            _dangKhoiTaoBoLoc = true;

            cboTrangThaiKH.Items.Clear();
            cboTrangThaiKH.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng giao dịch" });
            cboTrangThaiKH.SelectedIndex = 0;

            cboLocTrangThaiKH.Items.Clear();
            cboLocTrangThaiKH.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang hoạt động", "Ngừng giao dịch" });
            cboLocTrangThaiKH.SelectedIndex = 0;

            cboTrangThaiHD.Items.Clear();
            cboTrangThaiHD.Items.AddRange(new object[] { "Đang hiệu lực", "Tạm ngừng", "Đã thanh lý" });
            cboTrangThaiHD.SelectedIndex = 0;

            cboLocTrangThaiHD.Items.Clear();
            cboLocTrangThaiHD.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang hiệu lực", "Tạm ngừng", "Đã thanh lý" });
            cboLocTrangThaiHD.SelectedIndex = 0;

            dtpNgayKy.Value = DateTime.Today;
            dtpNgayThanhLy.Value = DateTime.Today;
            dtpNgayThanhLy.Enabled = false;

            _dangKhoiTaoBoLoc = false;
        }

        private void CauHinhCotBangKhachHang()
        {
            dgvKhachHang.AutoGenerateColumns = false;
            dgvKhachHang.Columns.Clear();

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaKH",
                DataPropertyName = "MaKH",
                HeaderText = "Mã KH",
                FillWeight = 11F
            });

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Họ tên / Tên đơn vị",
                FillWeight = 23F
            });

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCCCD_MST",
                DataPropertyName = "CCCD_MST",
                HeaderText = "CCCD / MST",
                FillWeight = 14F
            });

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoDienThoai",
                DataPropertyName = "SoDienThoai",
                HeaderText = "Điện thoại",
                FillWeight = 13F
            });

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiaChiLienHe",
                DataPropertyName = "DiaChiLienHe",
                HeaderText = "Địa chỉ liên hệ",
                FillWeight = 24F
            });

            DataGridViewTextBoxColumn colSoHD = new DataGridViewTextBoxColumn
            {
                Name = "colSoHopDong",
                DataPropertyName = "SoHopDong",
                HeaderText = "Số HĐ",
                FillWeight = 9F
            };
            colSoHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoHD.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvKhachHang.Columns.Add(colSoHD);

            dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThaiKH",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 15F
            });
        }

        private void CauHinhCotBangHopDong()
        {
            dgvHopDong.AutoGenerateColumns = false;
            dgvHopDong.Columns.Clear();

            dgvHopDong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaHopDong",
                DataPropertyName = "MaHopDong",
                HeaderText = "Mã hợp đồng",
                FillWeight = 15.5F
            });

            dgvHopDong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKhachHangHD",
                DataPropertyName = "KhachHangHienThi",
                HeaderText = "Khách hàng",
                FillWeight = 22F
            });

            dgvHopDong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenTuyen",
                DataPropertyName = "TenTuyen",
                HeaderText = "Tuyến nước",
                FillWeight = 16F
            });

            DataGridViewTextBoxColumn colLoai = new DataGridViewTextBoxColumn
            {
                Name = "colMaLoaiKH",
                DataPropertyName = "MaLoaiKH",
                HeaderText = "Loại",
                FillWeight = 7.5F
            };
            colLoai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHopDong.Columns.Add(colLoai);

            dgvHopDong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiaChiSuDung",
                DataPropertyName = "DiaChiSuDung",
                HeaderText = "Địa chỉ sử dụng",
                FillWeight = 21F
            });

            DataGridViewTextBoxColumn colNK = new DataGridViewTextBoxColumn
            {
                Name = "colSoNhanKhau",
                DataPropertyName = "SoNhanKhau",
                HeaderText = "NK",
                FillWeight = 6.5F
            };
            colNK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colNK.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHopDong.Columns.Add(colNK);

            DataGridViewTextBoxColumn colNgayKy = new DataGridViewTextBoxColumn
            {
                Name = "colNgayKy",
                DataPropertyName = "NgayKy",
                HeaderText = "Ngày ký",
                FillWeight = 11.5F
            };
            colNgayKy.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNgayKy.DefaultCellStyle.Format = "dd/MM/yyyy";
            colNgayKy.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHopDong.Columns.Add(colNgayKy);

            dgvHopDong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThaiHD",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 14.5F
            });
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            TaiToanBoDuLieu();
            DatLaiFormKhachHang();
            DatLaiFormHopDong();
        }

        private void TaiToanBoDuLieu()
        {
            try
            {
                KetNoi db = new KetNoi();
                TaiDanhMucThamChieu(db);
                TaiDanhSachKhachHang(db);
                TaiDanhSachHopDong(db);
                CapNhatBadgeTongQuan();
            }
            catch
            {
                HienThiTrangThaiChuaKetNoi();
            }
        }

        private void TaiDanhMucThamChieu(KetNoi db)
        {
            _dangKhoiTaoBoLoc = true;
            try
            {
                string maKHDangChonCombo = cboKhachHangHD.SelectedValue != null ? cboKhachHangHD.SelectedValue.ToString() : string.Empty;
                string maTuyenDangChonCombo = cboTuyenNuocHD.SelectedValue != null ? cboTuyenNuocHD.SelectedValue.ToString() : string.Empty;
                string maLoaiDangChonCombo = cboLoaiKhachHangHD.SelectedValue != null ? cboLoaiKhachHangHD.SelectedValue.ToString() : string.Empty;
                string maTuyenLoc = cboLocTuyenHD.SelectedValue != null ? cboLocTuyenHD.SelectedValue.ToString() : string.Empty;

                _dtKhachHangCombo = db.ExecuteQuery(@"
                    SELECT MaKH,
                           HoTen,
                           DiaChiLienHe,
                           TrangThai,
                           (MaKH + N' - ' + HoTen) AS HienThi
                    FROM KhachHang
                    ORDER BY CASE WHEN TrangThai = N'Đang hoạt động' THEN 0 ELSE 1 END, MaKH ASC");

                cboKhachHangHD.DataSource = _dtKhachHangCombo;
                cboKhachHangHD.DisplayMember = "HienThi";
                cboKhachHangHD.ValueMember = "MaKH";
                if (!string.IsNullOrEmpty(maKHDangChonCombo))
                {
                    cboKhachHangHD.SelectedValue = maKHDangChonCombo;
                }

                DataTable dtTuyen = db.ExecuteQuery(@"
                    SELECT MaTuyen,
                           TenTuyen,
                           (MaTuyen + N' - ' + TenTuyen) AS HienThi
                    FROM TuyenNuoc
                    ORDER BY CASE WHEN TrangThai = 1 THEN 0 ELSE 1 END, MaTuyen ASC");

                cboTuyenNuocHD.DataSource = dtTuyen;
                cboTuyenNuocHD.DisplayMember = "HienThi";
                cboTuyenNuocHD.ValueMember = "MaTuyen";
                if (!string.IsNullOrEmpty(maTuyenDangChonCombo))
                {
                    cboTuyenNuocHD.SelectedValue = maTuyenDangChonCombo;
                }

                DataTable dtTuyenLoc = new DataTable();
                dtTuyenLoc.Columns.Add("MaTuyen", typeof(string));
                dtTuyenLoc.Columns.Add("HienThi", typeof(string));
                dtTuyenLoc.Rows.Add(string.Empty, "Tất cả tuyến nước");
                foreach (DataRow row in dtTuyen.Rows)
                {
                    dtTuyenLoc.Rows.Add(row["MaTuyen"].ToString(), row["HienThi"].ToString());
                }

                cboLocTuyenHD.DataSource = dtTuyenLoc;
                cboLocTuyenHD.DisplayMember = "HienThi";
                cboLocTuyenHD.ValueMember = "MaTuyen";
                if (!string.IsNullOrEmpty(maTuyenLoc))
                {
                    cboLocTuyenHD.SelectedValue = maTuyenLoc;
                }
                else
                {
                    cboLocTuyenHD.SelectedIndex = 0;
                }

                DataTable dtLoai = db.ExecuteQuery(@"
                    SELECT MaLoaiKH,
                           TenLoaiKH,
                           (MaLoaiKH + N' - ' + TenLoaiKH) AS HienThi
                    FROM LoaiKhachHang
                    ORDER BY CASE MaLoaiKH WHEN 'SH' THEN 0 WHEN 'HC' THEN 1 WHEN 'SX' THEN 2 ELSE 3 END, MaLoaiKH ASC");

                cboLoaiKhachHangHD.DataSource = dtLoai;
                cboLoaiKhachHangHD.DisplayMember = "HienThi";
                cboLoaiKhachHangHD.ValueMember = "MaLoaiKH";
                if (!string.IsNullOrEmpty(maLoaiDangChonCombo))
                {
                    cboLoaiKhachHangHD.SelectedValue = maLoaiDangChonCombo;
                }
            }
            finally
            {
                _dangKhoiTaoBoLoc = false;
            }
        }

        private void TaiDanhSachKhachHang(KetNoi db)
        {
            _dtKhachHang = db.ExecuteQuery(@"
                SELECT kh.MaKH,
                       kh.HoTen,
                       kh.CCCD_MST,
                       kh.DiaChiLienHe,
                       kh.SoDienThoai,
                       kh.Email,
                       kh.TrangThai,
                       (SELECT COUNT(*) FROM HopDong hd WHERE hd.MaKH = kh.MaKH) AS SoHopDong
                FROM KhachHang kh
                ORDER BY kh.MaKH ASC");

            ApDungBoLocKhachHang();
        }

        private void TaiDanhSachHopDong(KetNoi db)
        {
            _dtHopDong = db.ExecuteQuery(@"
                SELECT hd.MaHopDong,
                       hd.MaKH,
                       kh.HoTen,
                       (hd.MaKH + N' - ' + kh.HoTen) AS KhachHangHienThi,
                       hd.MaTuyen,
                       ISNULL(tn.TenTuyen, hd.MaTuyen) AS TenTuyen,
                       hd.MaLoaiKH,
                       ISNULL(lk.TenLoaiKH, hd.MaLoaiKH) AS TenLoaiKH,
                       hd.DiaChiSuDung,
                       hd.SoNhanKhau,
                       hd.HeSoDinhMuc,
                       hd.NgayKy,
                       hd.NgayThanhLy,
                       hd.TrangThai
                FROM HopDong hd
                INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                LEFT JOIN TuyenNuoc tn ON hd.MaTuyen = tn.MaTuyen
                LEFT JOIN LoaiKhachHang lk ON hd.MaLoaiKH = lk.MaLoaiKH
                ORDER BY hd.NgayKy DESC, hd.MaHopDong DESC");

            ApDungBoLocHopDong();
        }

        private void CapNhatBadgeTongQuan()
        {
            int tongKH = _dtKhachHang != null ? _dtKhachHang.Rows.Count : 0;
            int tongHD = _dtHopDong != null ? _dtHopDong.Rows.Count : 0;
            lblBadgeTong.Text = string.Format(
                "{0} khách hàng  |  {1} hợp đồng",
                HydroTheme.FormatNumber(tongKH),
                HydroTheme.FormatNumber(tongHD));
        }

        private void HienThiTrangThaiChuaKetNoi()
        {
            _dtKhachHang = null;
            _dtHopDong = null;
            lblBadgeTong.Text = "0 khách hàng  |  0 hợp đồng";

            dgvKhachHang.DataSource = null;
            dgvKhachHang.Visible = false;
            lblEmptyKH.Visible = true;
            lblEmptyKH.Text = "Chưa kết nối được SQL Server (QuanLyTienNuoc). Nhấn 'Làm mới' sau khi bật dịch vụ CSDL.";
            lblKetQuaKH.Text = "Chưa có kết nối CSDL";

            dgvHopDong.DataSource = null;
            dgvHopDong.Visible = false;
            lblEmptyHD.Visible = true;
            lblEmptyHD.Text = "Chưa kết nối được SQL Server (QuanLyTienNuoc). Nhấn 'Làm mới' sau khi bật dịch vụ CSDL.";
            lblKetQuaHD.Text = "Chưa có kết nối CSDL";
        }

        private void ApDungBoLocKhachHang()
        {
            if (_dtKhachHang == null)
            {
                return;
            }

            DataView dv = new DataView(_dtKhachHang);
            string tuKhoa = LamSachChuoiLoc(txtTimKH.Text);
            string locTrangThai = cboLocTrangThaiKH.SelectedIndex > 0 && cboLocTrangThaiKH.SelectedItem != null
                ? LamSachChuoiLoc(cboLocTrangThaiKH.SelectedItem.ToString())
                : string.Empty;

            string bieuThuc = "1 = 1";
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                bieuThuc += string.Format(
                    " AND (MaKH LIKE '%{0}%' OR HoTen LIKE '%{0}%' OR ISNULL(CCCD_MST, '') LIKE '%{0}%' OR ISNULL(SoDienThoai, '') LIKE '%{0}%' OR DiaChiLienHe LIKE '%{0}%')",
                    tuKhoa);
            }

            if (!string.IsNullOrEmpty(locTrangThai))
            {
                bieuThuc += string.Format(" AND TrangThai = '{0}'", locTrangThai);
            }

            dv.RowFilter = bieuThuc;
            dgvKhachHang.DataSource = dv;
            dgvKhachHang.ClearSelection();

            bool coDuLieu = dv.Count > 0;
            dgvKhachHang.Visible = coDuLieu;
            lblEmptyKH.Visible = !coDuLieu;
            if (!coDuLieu)
            {
                lblEmptyKH.Text = "Không tìm thấy hồ sơ khách hàng phù hợp với điều kiện lọc.";
            }

            lblKetQuaKH.Text = string.Format("Hiển thị {0}/{1} khách hàng", dv.Count, _dtKhachHang.Rows.Count);
        }

        private void ApDungBoLocHopDong()
        {
            if (_dtHopDong == null)
            {
                return;
            }

            DataView dv = new DataView(_dtHopDong);
            string tuKhoa = LamSachChuoiLoc(txtTimHD.Text);
            string maTuyen = cboLocTuyenHD.SelectedValue != null
                ? LamSachChuoiLoc(cboLocTuyenHD.SelectedValue.ToString())
                : string.Empty;
            string locTrangThai = cboLocTrangThaiHD.SelectedIndex > 0 && cboLocTrangThaiHD.SelectedItem != null
                ? LamSachChuoiLoc(cboLocTrangThaiHD.SelectedItem.ToString())
                : string.Empty;

            string bieuThuc = "1 = 1";
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                bieuThuc += string.Format(
                    " AND (MaHopDong LIKE '%{0}%' OR MaKH LIKE '%{0}%' OR HoTen LIKE '%{0}%' OR DiaChiSuDung LIKE '%{0}%')",
                    tuKhoa);
            }

            if (!string.IsNullOrEmpty(maTuyen))
            {
                bieuThuc += string.Format(" AND MaTuyen = '{0}'", maTuyen);
            }

            if (!string.IsNullOrEmpty(locTrangThai))
            {
                bieuThuc += string.Format(" AND TrangThai = '{0}'", locTrangThai);
            }

            dv.RowFilter = bieuThuc;
            dgvHopDong.DataSource = dv;
            dgvHopDong.ClearSelection();

            bool coDuLieu = dv.Count > 0;
            dgvHopDong.Visible = coDuLieu;
            lblEmptyHD.Visible = !coDuLieu;
            if (!coDuLieu)
            {
                lblEmptyHD.Text = "Không tìm thấy hợp đồng cấp nước phù hợp với điều kiện lọc.";
            }

            lblKetQuaHD.Text = string.Format("Hiển thị {0}/{1} hợp đồng", dv.Count, _dtHopDong.Rows.Count);
        }

        private static string LamSachChuoiLoc(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            return input.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        private string SinhMaKhachHangGoiY()
        {
            int maxSo = 0;
            if (_dtKhachHang != null)
            {
                foreach (DataRow row in _dtKhachHang.Rows)
                {
                    string ma = Convert.ToString(row["MaKH"]).Trim();
                    if (ma.StartsWith("KH", StringComparison.OrdinalIgnoreCase) && ma.Length > 2)
                    {
                        int so;
                        if (int.TryParse(ma.Substring(2), out so) && so > maxSo)
                        {
                            maxSo = so;
                        }
                    }
                }
            }

            try
            {
                KetNoi db = new KetNoi();
                object val = db.ExecuteScalar(@"
                    SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaKH, 3, 18) AS INT)), 0)
                    FROM KhachHang
                    WHERE MaKH LIKE 'KH%'");
                int dbMax = Convert.ToInt32(val ?? 0);
                if (dbMax > maxSo)
                {
                    maxSo = dbMax;
                }
            }
            catch
            {
            }

            return string.Format("KH{0:000}", maxSo + 1);
        }

        private string SinhMaHopDongGoiY()
        {
            int nam = DateTime.Now.Year;
            string tienTo = string.Format("HDG-{0}-", nam);
            int maxSo = 0;

            if (_dtHopDong != null)
            {
                foreach (DataRow row in _dtHopDong.Rows)
                {
                    string ma = Convert.ToString(row["MaHopDong"]).Trim();
                    if (ma.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase) && ma.Length > tienTo.Length)
                    {
                        int so;
                        if (int.TryParse(ma.Substring(tienTo.Length), out so) && so > maxSo)
                        {
                            maxSo = so;
                        }
                    }
                }
            }

            try
            {
                KetNoi db = new KetNoi();
                object val = db.ExecuteScalar(@"
                    SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaHopDong, LEN(@TienTo) + 1, 15) AS INT)), 0)
                    FROM HopDong
                    WHERE MaHopDong LIKE @Mau",
                    new SqlParameter("@TienTo", tienTo),
                    new SqlParameter("@Mau", tienTo + "%"));
                int dbMax = Convert.ToInt32(val ?? 0);
                if (dbMax > maxSo)
                {
                    maxSo = dbMax;
                }
            }
            catch
            {
            }

            return string.Format("{0}{1:000}", tienTo, maxSo + 1);
        }

        private void DatLaiFormKhachHang()
        {
            _maKHDangChon = string.Empty;
            txtMaKH.ReadOnly = false;
            txtMaKH.BackColor = Color.White;
            txtMaKH.Text = SinhMaKhachHangGoiY();
            txtHoTen.Text = string.Empty;
            txtCCCD_MST.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtDiaChiLienHe.Text = string.Empty;
            cboTrangThaiKH.SelectedIndex = 0;

            if (dgvKhachHang.DataSource != null)
            {
                dgvKhachHang.ClearSelection();
            }
        }

        private void DatLaiFormHopDong(bool xoaBoLocTimKiem = false)
        {
            _maHopDongDangChon = string.Empty;
            txtMaHopDong.ReadOnly = false;
            txtMaHopDong.BackColor = Color.White;
            txtMaHopDong.Text = SinhMaHopDongGoiY();

            if (cboKhachHangHD.Items.Count > 0 && cboKhachHangHD.SelectedIndex < 0)
            {
                cboKhachHangHD.SelectedIndex = 0;
            }

            if (cboTuyenNuocHD.Items.Count > 0 && cboTuyenNuocHD.SelectedIndex < 0)
            {
                cboTuyenNuocHD.SelectedIndex = 0;
            }

            if (cboLoaiKhachHangHD.Items.Count > 0 && cboLoaiKhachHangHD.SelectedIndex < 0)
            {
                cboLoaiKhachHangHD.SelectedIndex = 0;
            }

            txtDiaChiSuDung.Text = LayDiaChiLienHeKhachHangDangChon();
            numSoNhanKhau.Value = 4;
            numHeSoDinhMuc.Value = 1.00M;
            dtpNgayKy.Value = DateTime.Today;
            chkCoThanhLy.Checked = false;
            dtpNgayThanhLy.Value = DateTime.Today;
            dtpNgayThanhLy.Enabled = false;
            cboTrangThaiHD.SelectedIndex = 0;

            if (xoaBoLocTimKiem)
            {
                _dangKhoiTaoBoLoc = true;
                txtTimHD.Text = string.Empty;
                if (cboLocTuyenHD.Items.Count > 0)
                {
                    cboLocTuyenHD.SelectedIndex = 0;
                }
                cboLocTrangThaiHD.SelectedIndex = 0;
                _dangKhoiTaoBoLoc = false;
                ApDungBoLocHopDong();
            }

            if (dgvHopDong.DataSource != null)
            {
                dgvHopDong.ClearSelection();
            }
        }

        private string LayDiaChiLienHeKhachHangDangChon()
        {
            if (cboKhachHangHD.SelectedItem is DataRowView drv && drv.Row.Table.Columns.Contains("DiaChiLienHe"))
            {
                return Convert.ToString(drv["DiaChiLienHe"]).Trim();
            }

            return string.Empty;
        }

        private void btnLamMoiHeader_Click(object sender, EventArgs e)
        {
            TaiToanBoDuLieu();
        }

        private void btnSinhMaKH_Click(object sender, EventArgs e)
        {
            _maKHDangChon = string.Empty;
            txtMaKH.ReadOnly = false;
            txtMaKH.BackColor = Color.White;
            txtMaKH.Text = SinhMaKhachHangGoiY();
            txtHoTen.Focus();
        }

        private void btnLamMoiNhapKH_Click(object sender, EventArgs e)
        {
            DatLaiFormKhachHang();
            txtHoTen.Focus();
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim().ToUpperInvariant();
            string hoTen = txtHoTen.Text.Trim();
            string cccd = txtCCCD_MST.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim();
            string diaChi = txtDiaChiLienHe.Text.Trim();
            string trangThai = cboTrangThaiKH.SelectedItem != null
                ? cboTrangThaiKH.SelectedItem.ToString()
                : "Đang hoạt động";

            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng nhập Mã khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ tên hoặc Tên đơn vị khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show("Vui lòng nhập Địa chỉ liên hệ của khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChiLienHe.Focus();
                return;
            }

            try
            {
                KetNoi db = new KetNoi();

                int tonTaiMa = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM KhachHang WHERE MaKH = @MaKH",
                    new SqlParameter("@MaKH", maKH)) ?? 0);
                if (tonTaiMa > 0)
                {
                    MessageBox.Show(
                        string.Format("Mã khách hàng '{0}' đã tồn tại trong hệ thống. Vui lòng nhấn 'Gợi ý' để lấy mã mới hoặc dùng nút 'Cập nhật'.", maKH),
                        "Trùng mã khách hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(cccd))
                {
                    object maKHTrung = db.ExecuteScalar(
                        "SELECT TOP 1 MaKH FROM KhachHang WHERE CCCD_MST = @CCCD",
                        new SqlParameter("@CCCD", cccd));
                    if (maKHTrung != null && maKHTrung != DBNull.Value)
                    {
                        MessageBox.Show(
                            string.Format("Số CCCD / Mã số thuế '{0}' đã được đăng ký cho khách hàng '{1}'.", cccd, maKHTrung),
                            "Trùng định danh CCCD / MST",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        txtCCCD_MST.Focus();
                        return;
                    }
                }

                const string sqlInsert = @"
                    INSERT INTO KhachHang (MaKH, HoTen, CCCD_MST, DiaChiLienHe, SoDienThoai, Email, TrangThai)
                    VALUES (@MaKH, @HoTen, @CCCD_MST, @DiaChiLienHe, @SoDienThoai, @Email, @TrangThai)";

                db.ExecuteNonQuery(
                    sqlInsert,
                    new SqlParameter("@MaKH", maKH),
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@CCCD_MST", string.IsNullOrEmpty(cccd) ? (object)DBNull.Value : cccd),
                    new SqlParameter("@DiaChiLienHe", diaChi),
                    new SqlParameter("@SoDienThoai", string.IsNullOrEmpty(sdt) ? (object)DBNull.Value : sdt),
                    new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                    new SqlParameter("@TrangThai", trangThai));

                HydroTheme.GhiNhatKyHeThong(
                    db,
                    "Thêm mới hồ sơ khách hàng",
                    "KhachHang",
                    maKH,
                    null,
                    string.Format("HoTen={0}; CCCD_MST={1}; TrangThai={2}", hoTen, cccd, trangThai));

                TaiToanBoDuLieu();
                DatLaiFormKhachHang();

                MessageBox.Show(
                    string.Format("Đã thêm hồ sơ khách hàng '{0} - {1}' thành công.", maKH, hoTen),
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm hồ sơ khách hàng. Chi tiết lỗi: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatKH_Click(object sender, EventArgs e)
        {
            string maKH = !string.IsNullOrEmpty(_maKHDangChon) ? _maKHDangChon : txtMaKH.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật từ bảng danh sách.", "Chưa chọn bản ghi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            string cccd = txtCCCD_MST.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim();
            string diaChi = txtDiaChiLienHe.Text.Trim();
            string trangThai = cboTrangThaiKH.SelectedItem != null
                ? cboTrangThaiKH.SelectedItem.ToString()
                : "Đang hoạt động";

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ tên hoặc Tên đơn vị khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show("Vui lòng nhập Địa chỉ liên hệ của khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChiLienHe.Focus();
                return;
            }

            try
            {
                KetNoi db = new KetNoi();

                DataTable dtCu = db.ExecuteQuery(
                    "SELECT HoTen, CCCD_MST, TrangThai FROM KhachHang WHERE MaKH = @MaKH",
                    new SqlParameter("@MaKH", maKH));
                if (dtCu.Rows.Count == 0)
                {
                    MessageBox.Show(
                        string.Format("Không tìm thấy mã khách hàng '{0}' để cập nhật. Vui lòng chọn từ danh sách.", maKH),
                        "Không tìm thấy bản ghi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(cccd))
                {
                    object maKHTrung = db.ExecuteScalar(
                        "SELECT TOP 1 MaKH FROM KhachHang WHERE CCCD_MST = @CCCD AND MaKH <> @MaKH",
                        new SqlParameter("@CCCD", cccd),
                        new SqlParameter("@MaKH", maKH));
                    if (maKHTrung != null && maKHTrung != DBNull.Value)
                    {
                        MessageBox.Show(
                            string.Format("Số CCCD / Mã số thuế '{0}' đã thuộc về khách hàng '{1}'.", cccd, maKHTrung),
                            "Trùng định danh CCCD / MST",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        txtCCCD_MST.Focus();
                        return;
                    }
                }

                string duLieuCu = string.Format(
                    "HoTen={0}; CCCD_MST={1}; TrangThai={2}",
                    dtCu.Rows[0]["HoTen"],
                    dtCu.Rows[0]["CCCD_MST"],
                    dtCu.Rows[0]["TrangThai"]);

                const string sqlUpdate = @"
                    UPDATE KhachHang
                    SET HoTen = @HoTen,
                        CCCD_MST = @CCCD_MST,
                        DiaChiLienHe = @DiaChiLienHe,
                        SoDienThoai = @SoDienThoai,
                        Email = @Email,
                        TrangThai = @TrangThai
                    WHERE MaKH = @MaKH";

                db.ExecuteNonQuery(
                    sqlUpdate,
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@CCCD_MST", string.IsNullOrEmpty(cccd) ? (object)DBNull.Value : cccd),
                    new SqlParameter("@DiaChiLienHe", diaChi),
                    new SqlParameter("@SoDienThoai", string.IsNullOrEmpty(sdt) ? (object)DBNull.Value : sdt),
                    new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                    new SqlParameter("@TrangThai", trangThai),
                    new SqlParameter("@MaKH", maKH));

                HydroTheme.GhiNhatKyHeThong(
                    db,
                    "Cập nhật hồ sơ khách hàng",
                    "KhachHang",
                    maKH,
                    duLieuCu,
                    string.Format("HoTen={0}; CCCD_MST={1}; TrangThai={2}", hoTen, cccd, trangThai));

                TaiToanBoDuLieu();

                MessageBox.Show(
                    string.Format("Đã cập nhật hồ sơ khách hàng '{0}' thành công.", maKH),
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật khách hàng. Chi tiết lỗi: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnQuanLyHopDongKH_Click(object sender, EventArgs e)
        {
            ChuyenSangHopDongCuaKhachHang();
        }

        private void ChuyenSangHopDongCuaKhachHang()
        {
            string maKH = !string.IsNullOrEmpty(_maKHDangChon) ? _maKHDangChon : txtMaKH.Text.Trim();
            if (string.IsNullOrEmpty(_maKHDangChon) && dgvKhachHang.CurrentRow != null)
            {
                DataRowView drv = dgvKhachHang.CurrentRow.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    maKH = Convert.ToString(drv["MaKH"]);
                }
            }

            if (string.IsNullOrWhiteSpace(maKH) || (_dtKhachHang != null && _dtKhachHang.Select(string.Format("MaKH = '{0}'", LamSachChuoiLoc(maKH))).Length == 0))
            {
                MessageBox.Show(
                    "Vui lòng chọn một khách hàng trong bảng danh sách trước khi chuyển sang quản lý hợp đồng.",
                    "Chưa chọn khách hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            tabKhachHang.SelectedTab = tabHopDong;

            _dangKhoiTaoBoLoc = true;
            if (cboLocTuyenHD.Items.Count > 0)
            {
                cboLocTuyenHD.SelectedIndex = 0;
            }
            cboLocTrangThaiHD.SelectedIndex = 0;
            txtTimHD.Text = maKH;
            _dangKhoiTaoBoLoc = false;

            ApDungBoLocHopDong();

            DatLaiFormHopDong(false);
            if (cboKhachHangHD.DataSource != null)
            {
                cboKhachHangHD.SelectedValue = maKH;
                txtDiaChiSuDung.Text = LayDiaChiLienHeKhachHangDangChon();
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKhachHang.Rows.Count)
            {
                return;
            }

            DataRowView drv = dgvKhachHang.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null)
            {
                return;
            }

            _maKHDangChon = Convert.ToString(drv["MaKH"]);
            txtMaKH.Text = _maKHDangChon;
            txtMaKH.ReadOnly = true;
            txtMaKH.BackColor = HydroTheme.SurfaceSubtle;

            txtHoTen.Text = Convert.ToString(drv["HoTen"]);
            txtCCCD_MST.Text = drv["CCCD_MST"] == DBNull.Value ? string.Empty : Convert.ToString(drv["CCCD_MST"]);
            txtSoDienThoai.Text = drv["SoDienThoai"] == DBNull.Value ? string.Empty : Convert.ToString(drv["SoDienThoai"]);
            txtEmail.Text = drv["Email"] == DBNull.Value ? string.Empty : Convert.ToString(drv["Email"]);
            txtDiaChiLienHe.Text = Convert.ToString(drv["DiaChiLienHe"]);

            string trangThai = Convert.ToString(drv["TrangThai"]);
            int idx = cboTrangThaiKH.Items.IndexOf(trangThai);
            cboTrangThaiKH.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void dgvKhachHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvKhachHang_CellClick(sender, e);
                ChuyenSangHopDongCuaKhachHang();
            }
        }

        private void dgvKhachHang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
            {
                return;
            }

            string colName = dgvKhachHang.Columns[e.ColumnIndex].Name;
            if (colName == "colTrangThaiKH")
            {
                HydroTheme.ApplyStatusFormatting(e, Convert.ToString(e.Value));
            }
            else if ((colName == "colCCCD_MST" || colName == "colSoDienThoai") && (e.Value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(e.Value))))
            {
                e.Value = "—";
                e.CellStyle.ForeColor = HydroTheme.InkCaption;
                e.FormattingApplied = true;
            }
        }

        private void txtTimKH_TextChanged(object sender, EventArgs e)
        {
            if (!_dangKhoiTaoBoLoc)
            {
                ApDungBoLocKhachHang();
            }
        }

        private void cboLocTrangThaiKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangKhoiTaoBoLoc)
            {
                ApDungBoLocKhachHang();
            }
        }

        private void btnSinhMaHD_Click(object sender, EventArgs e)
        {
            _maHopDongDangChon = string.Empty;
            txtMaHopDong.ReadOnly = false;
            txtMaHopDong.BackColor = Color.White;
            txtMaHopDong.Text = SinhMaHopDongGoiY();
        }

        private void cboKhachHangHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangKhoiTaoBoLoc)
            {
                return;
            }

            if (string.IsNullOrEmpty(_maHopDongDangChon))
            {
                string diaChi = LayDiaChiLienHeKhachHangDangChon();
                if (!string.IsNullOrEmpty(diaChi))
                {
                    txtDiaChiSuDung.Text = diaChi;
                }
            }
        }

        private void chkCoThanhLy_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayThanhLy.Enabled = chkCoThanhLy.Checked;
        }

        private void cboTrangThaiHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangKhoiTaoBoLoc || cboTrangThaiHD.SelectedItem == null)
            {
                return;
            }

            if (string.Equals(cboTrangThaiHD.SelectedItem.ToString(), "Đã thanh lý", StringComparison.OrdinalIgnoreCase))
            {
                chkCoThanhLy.Checked = true;
                if (dtpNgayThanhLy.Value.Date < dtpNgayKy.Value.Date)
                {
                    dtpNgayThanhLy.Value = DateTime.Today >= dtpNgayKy.Value.Date ? DateTime.Today : dtpNgayKy.Value.Date;
                }
            }
        }

        private void btnLamMoiHD_Click(object sender, EventArgs e)
        {
            DatLaiFormHopDong(true);
        }

        private void btnKyHopDong_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHopDong.Text.Trim().ToUpperInvariant();
            string maKH = cboKhachHangHD.SelectedValue != null ? cboKhachHangHD.SelectedValue.ToString() : string.Empty;
            string maTuyen = cboTuyenNuocHD.SelectedValue != null ? cboTuyenNuocHD.SelectedValue.ToString() : string.Empty;
            string maLoai = cboLoaiKhachHangHD.SelectedValue != null ? cboLoaiKhachHangHD.SelectedValue.ToString() : string.Empty;
            string diaChiSD = txtDiaChiSuDung.Text.Trim();
            int soNhanKhau = Convert.ToInt32(numSoNhanKhau.Value);
            decimal heSo = numHeSoDinhMuc.Value;
            DateTime ngayKy = dtpNgayKy.Value.Date;
            bool coThanhLy = chkCoThanhLy.Checked;
            DateTime ngayThanhLy = dtpNgayThanhLy.Value.Date;
            string trangThai = cboTrangThaiHD.SelectedItem != null ? cboTrangThaiHD.SelectedItem.ToString() : "Đang hiệu lực";

            if (!KiemTraDuLieuHopDong(maHD, maKH, maTuyen, maLoai, diaChiSD, ngayKy, coThanhLy, ngayThanhLy))
            {
                return;
            }

            try
            {
                KetNoi db = new KetNoi();

                int tonTai = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM HopDong WHERE MaHopDong = @MaHopDong",
                    new SqlParameter("@MaHopDong", maHD)) ?? 0);
                if (tonTai > 0)
                {
                    MessageBox.Show(
                        string.Format("Mã hợp đồng '{0}' đã tồn tại. Vui lòng nhấn 'Gợi ý' để sinh mã mới hoặc chọn 'Cập nhật hợp đồng'.", maHD),
                        "Trùng mã hợp đồng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                const string sqlInsert = @"
                    INSERT INTO HopDong (
                        MaHopDong, MaKH, MaTuyen, MaLoaiKH, DiaChiSuDung,
                        SoNhanKhau, HeSoDinhMuc, NgayKy, NgayThanhLy, TrangThai
                    )
                    VALUES (
                        @MaHopDong, @MaKH, @MaTuyen, @MaLoaiKH, @DiaChiSuDung,
                        @SoNhanKhau, @HeSoDinhMuc, @NgayKy, @NgayThanhLy, @TrangThai
                    )";

                db.ExecuteNonQuery(
                    sqlInsert,
                    new SqlParameter("@MaHopDong", maHD),
                    new SqlParameter("@MaKH", maKH),
                    new SqlParameter("@MaTuyen", maTuyen),
                    new SqlParameter("@MaLoaiKH", maLoai),
                    new SqlParameter("@DiaChiSuDung", diaChiSD),
                    new SqlParameter("@SoNhanKhau", soNhanKhau),
                    new SqlParameter("@HeSoDinhMuc", heSo),
                    new SqlParameter("@NgayKy", ngayKy),
                    new SqlParameter("@NgayThanhLy", coThanhLy ? (object)ngayThanhLy : DBNull.Value),
                    new SqlParameter("@TrangThai", trangThai));

                HydroTheme.GhiNhatKyHeThong(
                    db,
                    "Ký hợp đồng cấp nước mới",
                    "HopDong",
                    maHD,
                    null,
                    string.Format("MaKH={0}; MaTuyen={1}; MaLoaiKH={2}; TrangThai={3}", maKH, maTuyen, maLoai, trangThai));

                TaiToanBoDuLieu();
                DatLaiFormHopDong(false);

                MessageBox.Show(
                    string.Format("Đã ký hợp đồng cấp nước '{0}' cho khách hàng '{1}' thành công.", maHD, maKH),
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu hợp đồng mới. Chi tiết lỗi: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatHD_Click(object sender, EventArgs e)
        {
            string maHD = !string.IsNullOrEmpty(_maHopDongDangChon) ? _maHopDongDangChon : txtMaHopDong.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần cập nhật từ bảng danh sách.", "Chưa chọn hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = cboKhachHangHD.SelectedValue != null ? cboKhachHangHD.SelectedValue.ToString() : string.Empty;
            string maTuyen = cboTuyenNuocHD.SelectedValue != null ? cboTuyenNuocHD.SelectedValue.ToString() : string.Empty;
            string maLoai = cboLoaiKhachHangHD.SelectedValue != null ? cboLoaiKhachHangHD.SelectedValue.ToString() : string.Empty;
            string diaChiSD = txtDiaChiSuDung.Text.Trim();
            int soNhanKhau = Convert.ToInt32(numSoNhanKhau.Value);
            decimal heSo = numHeSoDinhMuc.Value;
            DateTime ngayKy = dtpNgayKy.Value.Date;
            bool coThanhLy = chkCoThanhLy.Checked;
            DateTime ngayThanhLy = dtpNgayThanhLy.Value.Date;
            string trangThai = cboTrangThaiHD.SelectedItem != null ? cboTrangThaiHD.SelectedItem.ToString() : "Đang hiệu lực";

            if (!KiemTraDuLieuHopDong(maHD, maKH, maTuyen, maLoai, diaChiSD, ngayKy, coThanhLy, ngayThanhLy))
            {
                return;
            }

            try
            {
                KetNoi db = new KetNoi();

                DataTable dtCu = db.ExecuteQuery(
                    "SELECT MaKH, MaTuyen, MaLoaiKH, TrangThai FROM HopDong WHERE MaHopDong = @MaHopDong",
                    new SqlParameter("@MaHopDong", maHD));
                if (dtCu.Rows.Count == 0)
                {
                    MessageBox.Show(
                        string.Format("Không tìm thấy hợp đồng '{0}' trong cơ sở dữ liệu.", maHD),
                        "Không tìm thấy hợp đồng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string duLieuCu = string.Format(
                    "MaKH={0}; MaTuyen={1}; MaLoaiKH={2}; TrangThai={3}",
                    dtCu.Rows[0]["MaKH"],
                    dtCu.Rows[0]["MaTuyen"],
                    dtCu.Rows[0]["MaLoaiKH"],
                    dtCu.Rows[0]["TrangThai"]);

                const string sqlUpdate = @"
                    UPDATE HopDong
                    SET MaKH = @MaKH,
                        MaTuyen = @MaTuyen,
                        MaLoaiKH = @MaLoaiKH,
                        DiaChiSuDung = @DiaChiSuDung,
                        SoNhanKhau = @SoNhanKhau,
                        HeSoDinhMuc = @HeSoDinhMuc,
                        NgayKy = @NgayKy,
                        NgayThanhLy = @NgayThanhLy,
                        TrangThai = @TrangThai
                    WHERE MaHopDong = @MaHopDong";

                db.ExecuteNonQuery(
                    sqlUpdate,
                    new SqlParameter("@MaKH", maKH),
                    new SqlParameter("@MaTuyen", maTuyen),
                    new SqlParameter("@MaLoaiKH", maLoai),
                    new SqlParameter("@DiaChiSuDung", diaChiSD),
                    new SqlParameter("@SoNhanKhau", soNhanKhau),
                    new SqlParameter("@HeSoDinhMuc", heSo),
                    new SqlParameter("@NgayKy", ngayKy),
                    new SqlParameter("@NgayThanhLy", coThanhLy ? (object)ngayThanhLy : DBNull.Value),
                    new SqlParameter("@TrangThai", trangThai),
                    new SqlParameter("@MaHopDong", maHD));

                HydroTheme.GhiNhatKyHeThong(
                    db,
                    "Cập nhật hợp đồng cấp nước",
                    "HopDong",
                    maHD,
                    duLieuCu,
                    string.Format("MaKH={0}; MaTuyen={1}; MaLoaiKH={2}; TrangThai={3}", maKH, maTuyen, maLoai, trangThai));

                TaiToanBoDuLieu();

                MessageBox.Show(
                    string.Format("Đã cập nhật hợp đồng '{0}' thành công.", maHD),
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật hợp đồng. Chi tiết lỗi: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool KiemTraDuLieuHopDong(
            string maHD,
            string maKH,
            string maTuyen,
            string maLoai,
            string diaChiSD,
            DateTime ngayKy,
            bool coThanhLy,
            DateTime ngayThanhLy)
        {
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng nhập Mã hợp đồng cấp nước.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHopDong.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn Chủ hộ / Khách hàng ký hợp đồng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHangHD.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(maTuyen))
            {
                MessageBox.Show("Vui lòng chọn Tuyến cấp nước.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTuyenNuocHD.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(maLoai))
            {
                MessageBox.Show("Vui lòng chọn Đối tượng giá (Loại khách hàng).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiKhachHangHD.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(diaChiSD))
            {
                MessageBox.Show("Vui lòng nhập Địa chỉ lắp đặt sử dụng nước.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChiSuDung.Focus();
                return false;
            }

            if (coThanhLy && ngayThanhLy.Date < ngayKy.Date)
            {
                MessageBox.Show(
                    "Ngày thanh lý hợp đồng phải lớn hơn hoặc bằng ngày ký hợp đồng.",
                    "Dữ liệu ngày không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpNgayThanhLy.Focus();
                return false;
            }

            return true;
        }

        private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHopDong.Rows.Count)
            {
                return;
            }

            DataRowView drv = dgvHopDong.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null)
            {
                return;
            }

            _dangKhoiTaoBoLoc = true;
            try
            {
                _maHopDongDangChon = Convert.ToString(drv["MaHopDong"]);
                txtMaHopDong.Text = _maHopDongDangChon;
                txtMaHopDong.ReadOnly = true;
                txtMaHopDong.BackColor = HydroTheme.SurfaceSubtle;

                if (cboKhachHangHD.DataSource != null)
                {
                    cboKhachHangHD.SelectedValue = Convert.ToString(drv["MaKH"]);
                }

                if (cboTuyenNuocHD.DataSource != null)
                {
                    cboTuyenNuocHD.SelectedValue = Convert.ToString(drv["MaTuyen"]);
                }

                if (cboLoaiKhachHangHD.DataSource != null)
                {
                    cboLoaiKhachHangHD.SelectedValue = Convert.ToString(drv["MaLoaiKH"]);
                }

                txtDiaChiSuDung.Text = Convert.ToString(drv["DiaChiSuDung"]);

                int soNK = Convert.ToInt32(drv["SoNhanKhau"]);
                if (soNK >= numSoNhanKhau.Minimum && soNK <= numSoNhanKhau.Maximum)
                {
                    numSoNhanKhau.Value = soNK;
                }

                decimal heSo = Convert.ToDecimal(drv["HeSoDinhMuc"]);
                if (heSo >= numHeSoDinhMuc.Minimum && heSo <= numHeSoDinhMuc.Maximum)
                {
                    numHeSoDinhMuc.Value = heSo;
                }

                if (drv["NgayKy"] != DBNull.Value)
                {
                    dtpNgayKy.Value = Convert.ToDateTime(drv["NgayKy"]);
                }

                if (drv["NgayThanhLy"] != DBNull.Value)
                {
                    chkCoThanhLy.Checked = true;
                    dtpNgayThanhLy.Enabled = true;
                    dtpNgayThanhLy.Value = Convert.ToDateTime(drv["NgayThanhLy"]);
                }
                else
                {
                    chkCoThanhLy.Checked = false;
                    dtpNgayThanhLy.Enabled = false;
                    dtpNgayThanhLy.Value = DateTime.Today >= dtpNgayKy.Value.Date ? DateTime.Today : dtpNgayKy.Value.Date;
                }

                string trangThai = Convert.ToString(drv["TrangThai"]);
                int idx = cboTrangThaiHD.Items.IndexOf(trangThai);
                cboTrangThaiHD.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                _dangKhoiTaoBoLoc = false;
            }
        }

        private void dgvHopDong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
            {
                return;
            }

            if (dgvHopDong.Columns[e.ColumnIndex].Name == "colTrangThaiHD")
            {
                HydroTheme.ApplyStatusFormatting(e, Convert.ToString(e.Value));
            }
        }

        private void txtTimHD_TextChanged(object sender, EventArgs e)
        {
            if (!_dangKhoiTaoBoLoc)
            {
                ApDungBoLocHopDong();
            }
        }

        private void cboLocTuyenHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangKhoiTaoBoLoc)
            {
                ApDungBoLocHopDong();
            }
        }

        private void cboLocTrangThaiHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangKhoiTaoBoLoc)
            {
                ApDungBoLocHopDong();
            }
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            HydroTheme.PaintCard(sender, e);
        }

        private void Badge_Paint(object sender, PaintEventArgs e)
        {
            HydroTheme.PaintBadge(sender, e);
        }

        private void GridFrame_Paint(object sender, PaintEventArgs e)
        {
            HydroTheme.PaintGridFrame(sender, e);
        }
    }
}
