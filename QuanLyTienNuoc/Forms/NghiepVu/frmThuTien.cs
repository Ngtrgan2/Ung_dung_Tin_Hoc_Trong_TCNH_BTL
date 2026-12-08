using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmThuTien : Form
    {
        private bool _dangTaiDuLieu;
        private string _maHoaDonDangChon;
        private string _maKHDangChon;
        private string _tenKHDangChon;
        private decimal _tongTienHDDangChon;
        private decimal _daThuHDDangChon;
        private decimal _conPhaiThuDangChon;

        private string _maPhieuThuDangChon;
        private string _maHDPhieuDangChon;
        private string _trangThaiPhieuDangChon;
        private decimal _soTienPhieuDangChon;

        public frmThuTien()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this);
            DangKySuKienGiaoDien();
            CauHinhBangDuLieu();
            KhoiTaoDanhMucBoLoc();
            btnHuyPhieuThu.Text = "Đề nghị hủy";
            var printBar = NghiepVuUI.Toolbar(this);
            NghiepVuUI.Action(printBar, "In phiếu thu đang chọn", (s, e) => PrintReceipt());
            DatLaiQuayThu();
        }

        private void DangKySuKienGiaoDien()
        {
            pnlHeader.Paint += HydroTheme.PaintCard;
            pnlCardHoaDonNo.Paint += HydroTheme.PaintCard;
            pnlCardPhieuThu.Paint += HydroTheme.PaintCard;
            pnlCardQuayThu.Paint += HydroTheme.PaintCard;

            lblBadgeTomTat.Paint += HydroTheme.PaintBadge;

            pnlKhungHoaDonNo.Paint += HydroTheme.PaintGridFrame;
            pnlKhungPhieuThu.Paint += HydroTheme.PaintGridFrame;
            tlpThongTinHD.Paint += HydroTheme.PaintGridFrame;
        }

        private void CauHinhBangDuLieu()
        {
            HydroTheme.FormatDataGridView(dgvHoaDonNo);
            HydroTheme.FormatDataGridView(dgvPhieuThu);

            CauHinhCotHoaDonNo();
            CauHinhCotPhieuThu();
        }

        private void CauHinhCotHoaDonNo()
        {
            dgvHoaDonNo.AutoGenerateColumns = false;
            dgvHoaDonNo.Columns.Clear();

            dgvHoaDonNo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaHoaDon",
                DataPropertyName = "MaHoaDon",
                HeaderText = "Mã HĐ",
                FillWeight = 15.5F
            });

            dgvHoaDonNo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Khách hàng",
                FillWeight = 22F
            });

            DataGridViewTextBoxColumn colKy = new DataGridViewTextBoxColumn
            {
                Name = "colKy",
                DataPropertyName = "Ky",
                HeaderText = "Kỳ",
                FillWeight = 8.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            colKy.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHoaDonNo.Columns.Add(colKy);

            DataGridViewTextBoxColumn colTongTien = new DataGridViewTextBoxColumn
            {
                Name = "colTongTienThanhToan",
                DataPropertyName = "TongTienThanhToan",
                HeaderText = "Tổng tiền",
                FillWeight = 13.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };
            colTongTien.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDonNo.Columns.Add(colTongTien);

            DataGridViewTextBoxColumn colDaThu = new DataGridViewTextBoxColumn
            {
                Name = "colSoTienDaThu",
                DataPropertyName = "SoTienDaThu",
                HeaderText = "Đã thu",
                FillWeight = 12.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };
            colDaThu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDonNo.Columns.Add(colDaThu);

            DataGridViewTextBoxColumn colConPhaiThu = new DataGridViewTextBoxColumn
            {
                Name = "colConPhaiThu",
                DataPropertyName = "ConPhaiThu",
                HeaderText = "Còn phải thu",
                FillWeight = 14.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                    ForeColor = HydroTheme.DebtAmber
                }
            };
            colConPhaiThu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDonNo.Columns.Add(colConPhaiThu);

            DataGridViewTextBoxColumn colHanTT = new DataGridViewTextBoxColumn
            {
                Name = "colHanThanhToan",
                DataPropertyName = "HanThanhToan",
                HeaderText = "Hạn TT",
                FillWeight = 12F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "dd/MM/yyyy"
                }
            };
            colHanTT.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHoaDonNo.Columns.Add(colHanTT);

            dgvHoaDonNo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 17.5F
            });
        }

        private void CauHinhCotPhieuThu()
        {
            dgvPhieuThu.AutoGenerateColumns = false;
            dgvPhieuThu.Columns.Clear();

            dgvPhieuThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaPhieuThu",
                DataPropertyName = "MaPhieuThu",
                HeaderText = "Mã phiếu",
                FillWeight = 15F
            });

            dgvPhieuThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPTMaHoaDon",
                DataPropertyName = "MaHoaDon",
                HeaderText = "Mã HĐ",
                FillWeight = 15F
            });

            DataGridViewTextBoxColumn colNgayThu = new DataGridViewTextBoxColumn
            {
                Name = "colNgayThu",
                DataPropertyName = "NgayThu",
                HeaderText = "Ngày thu",
                FillWeight = 16F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "dd/MM/yyyy HH:mm"
                }
            };
            colNgayThu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPhieuThu.Columns.Add(colNgayThu);

            DataGridViewTextBoxColumn colSoTienThu = new DataGridViewTextBoxColumn
            {
                Name = "colSoTienThu",
                DataPropertyName = "SoTienThu",
                HeaderText = "Số tiền thu",
                FillWeight = 14.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
                }
            };
            colSoTienThu.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPhieuThu.Columns.Add(colSoTienThu);

            DataGridViewTextBoxColumn colHinhThuc = new DataGridViewTextBoxColumn
            {
                Name = "colHinhThucTT",
                DataPropertyName = "HinhThucTT",
                HeaderText = "Hình thức",
                FillWeight = 12.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            colHinhThuc.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPhieuThu.Columns.Add(colHinhThuc);

            dgvPhieuThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaGiaoDich",
                DataPropertyName = "MaGiaoDich",
                HeaderText = "Mã giao dịch",
                FillWeight = 15F
            });

            dgvPhieuThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPTTrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 11.5F
            });

            dgvPhieuThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLyDoHuy",
                DataPropertyName = "LyDoHuy",
                HeaderText = "Lý do hủy",
                FillWeight = 17.5F
            });
        }

        private void KhoiTaoDanhMucBoLoc()
        {
            _dangTaiDuLieu = true;
            try
            {
                cboLocTrangThaiNo.Items.Clear();
                cboLocTrangThaiNo.Items.Add("Tất cả còn nợ");
                cboLocTrangThaiNo.Items.Add("Chưa thanh toán");
                cboLocTrangThaiNo.Items.Add("Thanh toán một phần");
                cboLocTrangThaiNo.SelectedIndex = 0;

                cboHinhThucTT.Items.Clear();
                cboHinhThucTT.Items.Add("Tiền mặt");
                cboHinhThucTT.Items.Add("Chuyển khoản");
                cboHinhThucTT.Items.Add("VietQR");
                cboHinhThucTT.SelectedIndex = 0;
            }
            finally
            {
                _dangTaiDuLieu = false;
            }
        }

        private void frmThuTien_Load(object sender, EventArgs e)
        {
            TaiToanBoDuLieu(null);
        }

        private void TaiToanBoDuLieu(string uuTienChonMaHD)
        {
            try
            {
                KetNoi db = new KetNoi();
                CapNhatBadgeTongCongNo(db);
                TaiDanhSachHoaDonNo(db, uuTienChonMaHD);
                TaiDanhSachPhieuThu(db);
            }
            catch
            {
                HienThiTrangThaiChuaKetNoi();
            }
        }

        private void CapNhatBadgeTongCongNo(KetNoi db)
        {
            DataTable dt = db.ExecuteQuery(@"
                SELECT COUNT(*) AS SoHDNo,
                       ISNULL(SUM(TongTienThanhToan - SoTienDaThu), 0) AS TongConNo
                FROM HoaDon
                WHERE TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')");

            int soHDNo = 0;
            decimal tongConNo = 0m;
            if (dt.Rows.Count > 0)
            {
                soHDNo = Convert.ToInt32(dt.Rows[0]["SoHDNo"]);
                tongConNo = Convert.ToDecimal(dt.Rows[0]["TongConNo"]);
            }

            lblBadgeTomTat.Text = string.Format(
                HydroTheme.ViCulture,
                "Cần thu: {0} HĐ  |  {1}",
                HydroTheme.FormatNumber(soHDNo),
                HydroTheme.FormatVnd(tongConNo));
        }

        private void TaiDanhSachHoaDonNo(KetNoi db, string uuTienChonMaHD)
        {
            string tuKhoa = txtTimHoaDon.Text.Trim();
            string locTrangThai = cboLocTrangThaiNo.SelectedItem != null
                ? cboLocTrangThaiNo.SelectedItem.ToString()
                : "Tất cả còn nợ";

            List<SqlParameter> dsThamSo = new List<SqlParameter>();
            string sql = @"
                SELECT hd.MaHoaDon,
                       hd.MaKH,
                       kh.HoTen,
                       ISNULL(kh.SoDienThoai, '') AS SoDienThoai,
                       RIGHT('0' + CAST(hd.KyThang AS VARCHAR(2)), 2) + '/' + CAST(hd.KyNam AS VARCHAR(4)) AS Ky,
                       hd.TongTienThanhToan,
                       hd.SoTienDaThu,
                       (hd.TongTienThanhToan - hd.SoTienDaThu) AS ConPhaiThu,
                       hd.HanThanhToan,
                       hd.TrangThai
                FROM HoaDon hd
                INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                WHERE hd.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')";

            if (locTrangThai == "Chưa thanh toán" || locTrangThai == "Thanh toán một phần")
            {
                sql += " AND hd.TrangThai = @TrangThaiLoc";
                dsThamSo.Add(new SqlParameter("@TrangThaiLoc", locTrangThai));
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql += @" AND (
                    hd.MaHoaDon LIKE @TuKhoa
                    OR hd.MaKH LIKE @TuKhoa
                    OR kh.HoTen LIKE @TuKhoa
                    OR ISNULL(kh.SoDienThoai, '') LIKE @TuKhoa
                )";
                dsThamSo.Add(new SqlParameter("@TuKhoa", "%" + tuKhoa + "%"));
            }

            sql += " ORDER BY hd.HanThanhToan ASC, (hd.TongTienThanhToan - hd.SoTienDaThu) DESC, hd.MaHoaDon ASC";

            DataTable dt = db.ExecuteQuery(sql, dsThamSo.ToArray());

            _dangTaiDuLieu = true;
            try
            {
                dgvHoaDonNo.DataSource = dt;
                lblDemHDNo.Text = string.Format(HydroTheme.ViCulture, "{0} hóa đơn còn nợ", dt.Rows.Count);

                bool coDuLieu = dt.Rows.Count > 0;
                dgvHoaDonNo.Visible = coDuLieu;
                lblRongHoaDonNo.Visible = !coDuLieu;
                if (!coDuLieu)
                {
                    lblRongHoaDonNo.Text = "Không có hóa đơn còn nợ phù hợp với điều kiện tìm kiếm.";
                }
            }
            finally
            {
                _dangTaiDuLieu = false;
            }

            if (dt.Rows.Count > 0)
            {
                int dongChon = 0;
                string mucTieu = !string.IsNullOrWhiteSpace(uuTienChonMaHD) ? uuTienChonMaHD : _maHoaDonDangChon;
                if (!string.IsNullOrWhiteSpace(mucTieu))
                {
                    for (int i = 0; i < dgvHoaDonNo.Rows.Count; i++)
                    {
                        object val = dgvHoaDonNo.Rows[i].Cells["colMaHoaDon"].Value;
                        if (val != null && string.Equals(val.ToString(), mucTieu, StringComparison.OrdinalIgnoreCase))
                        {
                            dongChon = i;
                            break;
                        }
                    }
                }

                dgvHoaDonNo.ClearSelection();
                dgvHoaDonNo.Rows[dongChon].Selected = true;
                if (dgvHoaDonNo.Columns.Count > 0)
                {
                    dgvHoaDonNo.CurrentCell = dgvHoaDonNo.Rows[dongChon].Cells[0];
                }
                DoHoaDonChonSangQuayThu();
            }
            else
            {
                DatLaiQuayThu();
            }
        }

        private void TaiDanhSachPhieuThu(KetNoi db)
        {
            bool xemTatCa = chkXemTatCaPhieuThu.Checked;
            string sql;
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (xemTatCa)
            {
                lblTieuDePhieuThu.Text = "Lịch sử phiếu thu (30 phiếu gần nhất)";
                sql = @"
                    SELECT TOP 30
                           pt.MaPhieuThu,
                           pt.MaHoaDon,
                           pt.NgayThu,
                           pt.SoTienThu,
                           pt.HinhThucTT,
                           ISNULL(pt.MaGiaoDich, '') AS MaGiaoDich,
                           pt.TrangThai,
                           ISNULL(pt.LyDoHuy, '') AS LyDoHuy
                    FROM PhieuThu pt
                    ORDER BY pt.NgayThu DESC, pt.MaPhieuThu DESC";
            }
            else if (!string.IsNullOrWhiteSpace(_maHoaDonDangChon))
            {
                lblTieuDePhieuThu.Text = "Lịch sử phiếu thu — " + _maHoaDonDangChon;
                sql = @"
                    SELECT pt.MaPhieuThu,
                           pt.MaHoaDon,
                           pt.NgayThu,
                           pt.SoTienThu,
                           pt.HinhThucTT,
                           ISNULL(pt.MaGiaoDich, '') AS MaGiaoDich,
                           pt.TrangThai,
                           ISNULL(pt.LyDoHuy, '') AS LyDoHuy
                    FROM PhieuThu pt
                    WHERE pt.MaHoaDon = @MaHoaDon
                    ORDER BY pt.NgayThu DESC, pt.MaPhieuThu DESC";
                thamSo.Add(new SqlParameter("@MaHoaDon", _maHoaDonDangChon));
            }
            else
            {
                lblTieuDePhieuThu.Text = "Lịch sử phiếu thu (30 phiếu gần nhất)";
                sql = @"
                    SELECT TOP 30
                           pt.MaPhieuThu,
                           pt.MaHoaDon,
                           pt.NgayThu,
                           pt.SoTienThu,
                           pt.HinhThucTT,
                           ISNULL(pt.MaGiaoDich, '') AS MaGiaoDich,
                           pt.TrangThai,
                           ISNULL(pt.LyDoHuy, '') AS LyDoHuy
                    FROM PhieuThu pt
                    ORDER BY pt.NgayThu DESC, pt.MaPhieuThu DESC";
            }

            DataTable dt = db.ExecuteQuery(sql, thamSo.ToArray());

            _dangTaiDuLieu = true;
            try
            {
                dgvPhieuThu.DataSource = dt;
                bool coPhieu = dt.Rows.Count > 0;
                dgvPhieuThu.Visible = coPhieu;
                lblRongPhieuThu.Visible = !coPhieu;
                if (!coPhieu)
                {
                    lblRongPhieuThu.Text = xemTatCa
                        ? "Chưa có phiếu thu nào được ghi nhận trong hệ thống."
                        : "Hóa đơn đang chọn chưa phát sinh phiếu thu nào.";
                }
            }
            finally
            {
                _dangTaiDuLieu = false;
            }

            if (dt.Rows.Count > 0)
            {
                dgvPhieuThu.ClearSelection();
                dgvPhieuThu.Rows[0].Selected = true;
                if (dgvPhieuThu.Columns.Count > 0)
                {
                    dgvPhieuThu.CurrentCell = dgvPhieuThu.Rows[0].Cells[0];
                }
                CapNhatPhieuThuDangChon();
            }
            else
            {
                DatLaiPhieuThuDangChon();
            }
        }

        private void HienThiTrangThaiChuaKetNoi()
        {
            lblBadgeTomTat.Text = "Chưa kết nối CSDL";
            lblDemHDNo.Text = "0 hóa đơn";

            dgvHoaDonNo.DataSource = null;
            dgvHoaDonNo.Visible = false;
            lblRongHoaDonNo.Visible = true;
            lblRongHoaDonNo.Text = "Chưa kết nối được SQL Server (QuanLyTienNuoc). Nhấn 'Làm mới' sau khi bật dịch vụ CSDL.";

            dgvPhieuThu.DataSource = null;
            dgvPhieuThu.Visible = false;
            lblRongPhieuThu.Visible = true;
            lblRongPhieuThu.Text = "Dữ liệu lịch sử phiếu thu sẽ hiển thị ngay khi kết nối CSDL.";

            DatLaiQuayThu();
            DatLaiPhieuThuDangChon();
        }

        private void DatLaiQuayThu()
        {
            _maHoaDonDangChon = null;
            _maKHDangChon = null;
            _tenKHDangChon = null;
            _tongTienHDDangChon = 0m;
            _daThuHDDangChon = 0m;
            _conPhaiThuDangChon = 0m;

            lblMaHDChon.Text = "Chưa chọn hóa đơn";
            lblTenKHChon.Text = "—";
            lblTongTienHD.Text = "0 ₫";
            lblDaThuHD.Text = "0 ₫";
            lblConPhaiThu.Text = "0 ₫";

            numSoTienThu.Value = 0m;
            txtMaGiaoDich.Clear();
            txtGhiChuThu.Clear();
            btnXacNhanThu.Enabled = false;
            btnDienDu100.Enabled = false;
        }

        private void DatLaiPhieuThuDangChon()
        {
            _maPhieuThuDangChon = null;
            _maHDPhieuDangChon = null;
            _trangThaiPhieuDangChon = null;
            _soTienPhieuDangChon = 0m;
            lblPhieuDangChon.Text = "Chưa chọn phiếu thu";
            lblPhieuDangChon.ForeColor = HydroTheme.InkCaption;
            btnHuyPhieuThu.Enabled = false;
        }

        private void DoHoaDonChonSangQuayThu()
        {
            if (dgvHoaDonNo.CurrentRow == null || dgvHoaDonNo.CurrentRow.DataBoundItem == null)
            {
                DatLaiQuayThu();
                return;
            }

            DataRowView drv = dgvHoaDonNo.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
            {
                DatLaiQuayThu();
                return;
            }

            DataRow row = drv.Row;
            _maHoaDonDangChon = row["MaHoaDon"].ToString();
            _maKHDangChon = row["MaKH"].ToString();
            _tenKHDangChon = row["HoTen"].ToString();
            string ky = row["Ky"].ToString();

            _tongTienHDDangChon = Convert.ToDecimal(row["TongTienThanhToan"]);
            _daThuHDDangChon = Convert.ToDecimal(row["SoTienDaThu"]);
            _conPhaiThuDangChon = Convert.ToDecimal(row["ConPhaiThu"]);

            lblMaHDChon.Text = string.Format("{0}  (Kỳ {1})", _maHoaDonDangChon, ky);
            lblTenKHChon.Text = string.Format("{0} ({1})", _tenKHDangChon, _maKHDangChon);
            lblTongTienHD.Text = HydroTheme.FormatVnd(_tongTienHDDangChon);
            lblDaThuHD.Text = HydroTheme.FormatVnd(_daThuHDDangChon);
            lblConPhaiThu.Text = HydroTheme.FormatVnd(_conPhaiThuDangChon);

            decimal giaTriDien = _conPhaiThuDangChon;
            if (giaTriDien < numSoTienThu.Minimum)
            {
                giaTriDien = numSoTienThu.Minimum;
            }
            if (giaTriDien > numSoTienThu.Maximum)
            {
                giaTriDien = numSoTienThu.Maximum;
            }
            numSoTienThu.Value = giaTriDien;

            btnXacNhanThu.Enabled = _conPhaiThuDangChon > 0m;
            btnDienDu100.Enabled = _conPhaiThuDangChon > 0m;
        }

        private void CapNhatPhieuThuDangChon()
        {
            if (dgvPhieuThu.CurrentRow == null || dgvPhieuThu.CurrentRow.DataBoundItem == null)
            {
                DatLaiPhieuThuDangChon();
                return;
            }

            DataRowView drv = dgvPhieuThu.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
            {
                DatLaiPhieuThuDangChon();
                return;
            }

            DataRow row = drv.Row;
            _maPhieuThuDangChon = row["MaPhieuThu"].ToString();
            _maHDPhieuDangChon = row["MaHoaDon"].ToString();
            _trangThaiPhieuDangChon = row["TrangThai"].ToString();
            _soTienPhieuDangChon = Convert.ToDecimal(row["SoTienThu"]);

            bool hopLe = string.Equals(_trangThaiPhieuDangChon, "Hợp lệ", StringComparison.OrdinalIgnoreCase);
            lblPhieuDangChon.Text = string.Format("{0} ({1})", _maPhieuThuDangChon, _trangThaiPhieuDangChon);
            lblPhieuDangChon.ForeColor = hopLe ? HydroTheme.HydroNavy : HydroTheme.DangerCrimson;
            btnHuyPhieuThu.Enabled = hopLe;
        }

        private void dgvHoaDonNo_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }

            DoHoaDonChonSangQuayThu();
            if (!chkXemTatCaPhieuThu.Checked)
            {
                try
                {
                    KetNoi db = new KetNoi();
                    TaiDanhSachPhieuThu(db);
                }
                catch
                {
                }
            }
        }

        private void dgvHoaDonNo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _dangTaiDuLieu)
            {
                return;
            }

            DoHoaDonChonSangQuayThu();
        }

        private void dgvPhieuThu_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }

            CapNhatPhieuThuDangChon();
        }

        private void dgvPhieuThu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _dangTaiDuLieu)
            {
                return;
            }

            CapNhatPhieuThuDangChon();
        }

        private void dgvHoaDonNo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }

            string colName = dgvHoaDonNo.Columns[e.ColumnIndex].Name;
            if (colName == "colTongTienThanhToan" || colName == "colSoTienDaThu" || colName == "colConPhaiThu")
            {
                decimal soTien;
                if (decimal.TryParse(e.Value.ToString(), out soTien))
                {
                    e.Value = HydroTheme.FormatVnd(soTien);
                    if (colName == "colConPhaiThu")
                    {
                        e.CellStyle.ForeColor = HydroTheme.DebtAmber;
                    }
                    else if (colName == "colSoTienDaThu" && soTien > 0m)
                    {
                        e.CellStyle.ForeColor = HydroTheme.RevenueEmerald;
                    }
                    e.FormattingApplied = true;
                }
            }
            else if (colName == "colHanThanhToan" && e.Value is DateTime)
            {
                DateTime hanTT = (DateTime)e.Value;
                if (hanTT.Date < DateTime.Today)
                {
                    e.CellStyle.ForeColor = HydroTheme.DangerCrimson;
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
                }
            }
            else if (colName == "colTrangThai")
            {
                HydroTheme.ApplyStatusFormatting(e, e.Value.ToString());
            }
        }

        private void dgvPhieuThu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }

            string colName = dgvPhieuThu.Columns[e.ColumnIndex].Name;
            if (colName == "colSoTienThu")
            {
                decimal soTien;
                if (decimal.TryParse(e.Value.ToString(), out soTien))
                {
                    e.Value = HydroTheme.FormatVnd(soTien);
                    e.FormattingApplied = true;
                }
            }
            else if (colName == "colPTTrangThai")
            {
                HydroTheme.ApplyStatusFormatting(e, e.Value.ToString());
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiToanBoDuLieu(_maHoaDonDangChon);
        }

        private void btnLocHoaDon_Click(object sender, EventArgs e)
        {
            TaiToanBoDuLieu(_maHoaDonDangChon);
        }

        private void txtTimHoaDon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiToanBoDuLieu(_maHoaDonDangChon);
            }
        }

        private void cboLocTrangThaiNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }

            TaiToanBoDuLieu(_maHoaDonDangChon);
        }

        private void chkXemTatCaPhieuThu_CheckedChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }

            try
            {
                KetNoi db = new KetNoi();
                TaiDanhSachPhieuThu(db);
            }
            catch
            {
            }
        }

        private void btnDienDu100_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maHoaDonDangChon) || _conPhaiThuDangChon <= 0m)
            {
                return;
            }

            decimal giaTri = _conPhaiThuDangChon;
            if (giaTri > numSoTienThu.Maximum)
            {
                giaTri = numSoTienThu.Maximum;
            }
            numSoTienThu.Value = giaTri;
            numSoTienThu.Focus();
        }

        private void cboHinhThucTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            string hinhThuc = cboHinhThucTT.SelectedItem != null ? cboHinhThucTT.SelectedItem.ToString() : "Tiền mặt";
            bool laTienMat = string.Equals(hinhThuc, "Tiền mặt", StringComparison.OrdinalIgnoreCase);
            lblNhanMaGiaoDich.Text = laTienMat ? "Mã giao dịch (tùy chọn)" : "Mã giao dịch / Tham chiếu";
        }

        private void btnXacNhanThu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_maHoaDonDangChon)) throw new InvalidOperationException("Chọn hóa đơn còn nợ.");
                string method = Convert.ToString(cboHinhThucTT.SelectedItem);
                if (MessageBox.Show(this, "Xác nhận thu " + HydroTheme.FormatVnd(numSoTienThu.Value) + "?" + (method == "Tiền mặt" ? "" : " Chỉ xác nhận sau khi đã đối chiếu giao dịch ngân hàng thành công."), "Thu tiền", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                string id;
                using (var tx = new GiaoDichNghiepVu())
                {
                    id = NghiepVuChinh.Collect(tx, _maHoaDonDangChon, numSoTienThu.Value, method, txtMaGiaoDich.Text, txtGhiChuThu.Text);
                    tx.Commit();
                }
                txtMaGiaoDich.Clear(); txtGhiChuThu.Clear(); chkXemTatCaPhieuThu.Checked = true; TaiToanBoDuLieu(null);
                MessageBox.Show(this, "Đã lập phiếu thu " + id + ". Chọn phiếu trong lịch sử để in.", "Thu tiền thành công");
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không thể thu tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnHuyPhieuThu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_maPhieuThuDangChon) || _trangThaiPhieuDangChon != "Hợp lệ") throw new InvalidOperationException("Chọn phiếu thu hợp lệ cần đề nghị hủy.");
                string reason = NghiepVuChinh.Required(txtLyDoHuyPhieu.Text, 255, "Lý do đề nghị hủy");
                if (MessageBox.Show(this, "Gửi yêu cầu hủy phiếu thu cho Admin? Phiếu vẫn hợp lệ cho đến khi yêu cầu được xử lý.", "Gửi ticket", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                using (var tx = new GiaoDichNghiepVu())
                {
                    HoTroNghiepVu.Send(tx, "Hủy phiếu thu", "PhieuThu", _maPhieuThuDangChon, "Đề nghị hủy phiếu thu " + _maPhieuThuDangChon, reason);
                    tx.Commit();
                }
                MessageBox.Show(this, "Đã gửi yêu cầu. Theo dõi trong Hỗ trợ / Nhật ký.", "Yêu cầu hỗ trợ");
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Yêu cầu hủy phiếu"); }
        }

        private void PrintReceipt()
        {
            try
            {
                if (string.IsNullOrEmpty(_maPhieuThuDangChon)) throw new InvalidOperationException("Chọn phiếu thu cần in.");
                var rows = new KetNoi().ExecuteQuery(@"SELECT p.*,k.HoTen,k.DiaChiLienHe,n.HoTen AS NguoiThu FROM PhieuThu p JOIN HoaDon h ON h.MaHoaDon=p.MaHoaDon JOIN KhachHang k ON k.MaKH=h.MaKH JOIN NhanVien n ON n.MaNV=p.MaNVThu WHERE p.MaPhieuThu=@id",new SqlParameter("@id",_maPhieuThuDangChon));
                if(rows.Rows.Count==0)throw new InvalidOperationException("Không tìm thấy phiếu thu.");
                var r=rows.Rows[0];
                if(Convert.ToString(r["TrangThai"])!="Hợp lệ")throw new InvalidOperationException("Phiếu thu đã hủy, không thể in xác nhận thanh toán.");
                bool cash=Convert.ToString(r["HinhThucTT"])=="Tiền mặt";
                string body=(cash?"PHIẾU THU TIỀN NƯỚC":"GIẤY XÁC NHẬN THANH TOÁN TIỀN NƯỚC")+"\nMã phiếu: "+r["MaPhieuThu"]+"\nHóa đơn: "+r["MaHoaDon"]+"\nNgày thu: "+((DateTime)r["NgayThu"]).ToString("dd/MM/yyyy HH:mm")+"\nKhách hàng: "+r["HoTen"]+"\nĐịa chỉ: "+r["DiaChiLienHe"]+"\nSố tiền: "+HydroTheme.FormatVnd((decimal)r["SoTienThu"])+"\nHình thức: "+r["HinhThucTT"]+"\nMã giao dịch: "+r["MaGiaoDich"]+"\nNgười thu: "+r["NguoiThu"]+"\nGhi chú: "+r["GhiChu"]+"\n\nNgười nộp tiền                         Người thu tiền\n(Ký, ghi rõ họ tên)                    (Ký, ghi rõ họ tên)\n\n\n";
                NghiepVuUI.Print(this,"Phiếu thu tiền nước",cash?"LIÊN 1: GIAO KHÁCH HÀNG\n"+body+"\nLIÊN 2: LƯU KẾ TOÁN\n"+body:body);
            }
            catch(Exception ex){MessageBox.Show(this,ex.Message,"In phiếu thu");}
        }
    }
}
