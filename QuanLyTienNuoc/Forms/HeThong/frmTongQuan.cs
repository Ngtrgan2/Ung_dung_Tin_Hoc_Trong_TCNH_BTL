using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmTongQuan : Form
    {
        private static readonly CultureInfo ViCulture = new CultureInfo("vi-VN");
        private float _tyLeThuHoi = 0f;

        public Action<string> YeuCauDieuHuong { get; set; }

        public frmTongQuan()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BatChongNhayBangDuLieu(dgvHoaDonChuaThu);
            CauHinhCotBangCongNo();
            GanSuKienTheThongKe();
        }

        private static void BatChongNhayBangDuLieu(DataGridView grid)
        {
            PropertyInfo prop = typeof(DataGridView).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(grid, true, null);
        }

        private void CauHinhCotBangCongNo()
        {
            dgvHoaDonChuaThu.AutoGenerateColumns = false;
            dgvHoaDonChuaThu.Columns.Clear();

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaHoaDon",
                DataPropertyName = "MaHoaDon",
                HeaderText = "Mã HĐ",
                FillWeight = 16.5F
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKhachHang",
                DataPropertyName = "HoTen",
                HeaderText = "Khách hàng",
                FillWeight = 24.5F
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKyThu",
                DataPropertyName = "KyHienThi",
                HeaderText = "Kỳ",
                FillWeight = 9.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } }
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSanLuong",
                DataPropertyName = "TongSanLuongM3",
                HeaderText = "Sản lượng",
                FillWeight = 13.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "#,##0 'm³'"
                },
                HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleRight } }
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colConPhaiThu",
                DataPropertyName = "ConPhaiThu",
                HeaderText = "Còn phải thu",
                FillWeight = 16.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
                },
                HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleRight } }
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHanThanhToan",
                DataPropertyName = "HanThanhToan",
                HeaderText = "Hạn TT",
                FillWeight = 13.5F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "dd/MM/yyyy"
                },
                HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } }
            });

            dgvHoaDonChuaThu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 20F
            });
        }

        private void GanSuKienTheThongKe()
        {
            DangKyTheTuongTac(pnlKhachHang, "KhachHang");
            DangKyTheTuongTac(pnlHoaDon, "ThuTien");
            DangKyTheTuongTac(pnlSanLuong, "ChiSoNuoc");
            DangKyTheTuongTac(pnlDoanhThu, "HoaDon");
        }

        private void DangKyTheTuongTac(Panel cardPanel, string maChucNang)
        {
            EventHandler onClick = (s, e) => YeuCauDieuHuong?.Invoke(maChucNang);
            EventHandler onEnter = (s, e) => cardPanel.BackColor = Color.FromArgb(248, 250, 252);
            EventHandler onLeave = (s, e) =>
            {
                Point pt = cardPanel.PointToClient(Cursor.Position);
                if (!cardPanel.ClientRectangle.Contains(pt))
                {
                    cardPanel.BackColor = Color.White;
                }
            };

            GanDeQuySuKienCon(cardPanel, onClick, onEnter, onLeave);
        }

        private static void GanDeQuySuKienCon(Control root, EventHandler onClick, EventHandler onEnter, EventHandler onLeave)
        {
            root.Cursor = Cursors.Hand;
            root.Click += onClick;
            root.MouseEnter += onEnter;
            root.MouseLeave += onLeave;

            foreach (Control child in root.Controls)
            {
                GanDeQuySuKienCon(child, onClick, onEnter, onLeave);
            }
        }

        private void frmTongQuan_Load(object sender, EventArgs e)
        {
            CapNhatLoiChaoNguoiDung();
            TaiDuLieuTongQuan();
        }

        private void CapNhatLoiChaoNguoiDung()
        {
            string tenNguoiDung = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                ? PhienDangNhap.HoTen
                : (!string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap) ? PhienDangNhap.TenDangNhap : "Quản trị viên");

            lblTieuDePhu.Text = $"Xin chào, {tenNguoiDung} — Theo dõi chỉ số nước, phát hành hóa đơn và thu hồi công nợ";
        }

        public void TaiDuLieuTongQuan()
        {
            DateTime now = DateTime.Now;
            int kyThangChiSo = now.Month;
            int kyNamChiSo = now.Year;
            int kyThangHoaDon = now.Month;
            int kyNamHoaDon = now.Year;

            try
            {
                KetNoi db = new KetNoi();

                // 1. Xác định kỳ ghi chỉ số mới nhất và kỳ hóa đơn phát hành mới nhất
                DataTable dtKyChiSo = db.ExecuteQuery(
                    "SELECT TOP 1 KyThang, KyNam FROM ChiSoNuoc ORDER BY KyNam DESC, KyThang DESC");
                if (dtKyChiSo.Rows.Count > 0)
                {
                    kyThangChiSo = Convert.ToInt32(dtKyChiSo.Rows[0]["KyThang"]);
                    kyNamChiSo = Convert.ToInt32(dtKyChiSo.Rows[0]["KyNam"]);
                }

                DataTable dtKyHoaDon = db.ExecuteQuery(
                    "SELECT TOP 1 KyThang, KyNam FROM HoaDon WHERE TrangThai <> N'Đã hủy' ORDER BY KyNam DESC, KyThang DESC");
                if (dtKyHoaDon.Rows.Count > 0)
                {
                    kyThangHoaDon = Convert.ToInt32(dtKyHoaDon.Rows[0]["KyThang"]);
                    kyNamHoaDon = Convert.ToInt32(dtKyHoaDon.Rows[0]["KyNam"]);
                }

                lblKyHienTai.Text = $"Kỳ làm việc: {kyThangChiSo:00}/{kyNamChiSo}";

                // 2. Thẻ Khách hàng & Hợp đồng
                int tongKhachHang = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM KhachHang WHERE TrangThai = N'Đang hoạt động'") ?? 0);
                int tongHopDong = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM HopDong WHERE TrangThai = N'Đang hiệu lực'") ?? 0);

                label1.Text = $"{DinhDangSoNguyen(tongKhachHang)} KH";
                lblPhuKhachHang.Text = $"{DinhDangSoNguyen(tongHopDong)} hợp đồng đang hiệu lực";

                // 3. Thẻ Hóa đơn chưa thu đủ & Tổng dư nợ
                DataTable dtCongNo = db.ExecuteQuery(@"
                    SELECT COUNT(*) AS SoLuongNo,
                           ISNULL(SUM(TongTienThanhToan - SoTienDaThu), 0) AS TongConPhaiThu
                    FROM HoaDon
                    WHERE TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')");

                int soHoaDonChuaThu = 0;
                decimal tongConPhaiThu = 0m;
                if (dtCongNo.Rows.Count > 0)
                {
                    soHoaDonChuaThu = Convert.ToInt32(dtCongNo.Rows[0]["SoLuongNo"]);
                    tongConPhaiThu = Convert.ToDecimal(dtCongNo.Rows[0]["TongConPhaiThu"]);
                }

                lblSoHoaDon.Text = $"{DinhDangSoNguyen(soHoaDonChuaThu)} HĐ";
                lblPhuHoaDon.Text = soHoaDonChuaThu > 0
                    ? $"Còn phải thu: {DinhDangTien(tongConPhaiThu)}"
                    : "Không có công nợ tồn đọng";
                lblSoHoaDon.ForeColor = soHoaDonChuaThu > 0
                    ? Color.FromArgb(180, 83, 9)
                    : Color.FromArgb(21, 128, 61);
                lblPhuHoaDon.ForeColor = lblSoHoaDon.ForeColor;

                // 4. Thẻ Sản lượng nước của kỳ ghi số mới nhất
                DataTable dtSanLuong = db.ExecuteQuery(@"
                    SELECT ISNULL(SUM(SanLuongM3), 0) AS TongM3,
                           COUNT(*) AS SoDongHoDaGhi
                    FROM ChiSoNuoc
                    WHERE KyThang = @Thang AND KyNam = @Nam",
                    new SqlParameter("@Thang", kyThangChiSo),
                    new SqlParameter("@Nam", kyNamChiSo));

                int tongSanLuong = 0;
                int soDongHoDaGhi = 0;
                if (dtSanLuong.Rows.Count > 0)
                {
                    tongSanLuong = Convert.ToInt32(dtSanLuong.Rows[0]["TongM3"]);
                    soDongHoDaGhi = Convert.ToInt32(dtSanLuong.Rows[0]["SoDongHoDaGhi"]);
                }

                lblSoSanLuong.Text = $"{DinhDangSoNguyen(tongSanLuong)} m³";
                lblPhuSanLuong.Text = $"Kỳ {kyThangChiSo:00}/{kyNamChiSo}: {DinhDangSoNguyen(soDongHoDaGhi)} đồng hồ đã ghi";

                // 5. Thẻ Doanh thu phát hành & Tỷ lệ thực thu kỳ hóa đơn gần nhất
                DataTable dtDoanhThu = db.ExecuteQuery(@"
                    SELECT ISNULL(SUM(TongTienThanhToan), 0) AS TongPhatHanh,
                           ISNULL(SUM(SoTienDaThu), 0) AS TongDaThu,
                           SUM(CASE WHEN TrangThai = N'Đã thanh toán' THEN 1 ELSE 0 END) AS SoDaTatToan
                    FROM HoaDon
                    WHERE KyThang = @Thang AND KyNam = @Nam AND TrangThai NOT IN (N'Nháp', N'Đã hủy')",
                    new SqlParameter("@Thang", kyThangHoaDon),
                    new SqlParameter("@Nam", kyNamHoaDon));

                decimal tongPhatHanh = 0m;
                decimal tongDaThu = 0m;
                int soDaTatToan = 0;
                if (dtDoanhThu.Rows.Count > 0)
                {
                    tongPhatHanh = Convert.ToDecimal(dtDoanhThu.Rows[0]["TongPhatHanh"]);
                    tongDaThu = Convert.ToDecimal(dtDoanhThu.Rows[0]["TongDaThu"]);
                    if (dtDoanhThu.Rows[0]["SoDaTatToan"] != DBNull.Value)
                    {
                        soDaTatToan = Convert.ToInt32(dtDoanhThu.Rows[0]["SoDaTatToan"]);
                    }
                }

                lblDoanhThu.Text = $"Doanh thu kỳ {kyThangHoaDon:00}/{kyNamHoaDon}";
                lblSoDoanhThu.Text = DinhDangTien(tongPhatHanh);
                lblPhuDoanhThu.Text = $"Đã thực thu: {DinhDangTien(tongDaThu)}";

                // 6. Khối Tiến độ chu kỳ thu ngân
                _tyLeThuHoi = tongPhatHanh > 0m
                    ? (float)Math.Min(100m, Math.Round((tongDaThu / tongPhatHanh) * 100m, 1))
                    : 0f;
                lblMoTaTienDo.Text = $"Tỷ lệ thu hồi doanh thu kỳ {kyThangHoaDon:00}/{kyNamHoaDon}";
                lblTyLeThu.Text = $"{_tyLeThuHoi:0.#}%";
                pnlThanhTienDo.Invalidate();

                int chiSoChoLap = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM ChiSoNuoc WHERE MaHoaDon IS NULL") ?? 0);
                int ticketChoXuLy = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM YeuCauHoTro WHERE TrangThai = N'Chờ xử lý'") ?? 0);

                lblChiSoChoLap.Text = $"{DinhDangSoNguyen(chiSoChoLap)} đồng hồ";
                lblHoaDonDaThu.Text = $"{DinhDangSoNguyen(soDaTatToan)} hóa đơn";
                lblTicketChoXuLy.Text = $"{DinhDangSoNguyen(ticketChoXuLy)} yêu cầu";

                // 7. Bảng danh sách hóa đơn cần đôn đốc thu
                DataTable dtDanhSachNo = db.ExecuteQuery(@"
                    SELECT TOP 15
                           hd.MaHoaDon,
                           kh.HoTen,
                           RIGHT('0' + CAST(hd.KyThang AS VARCHAR(2)), 2) + '/' + CAST(hd.KyNam AS VARCHAR(4)) AS KyHienThi,
                           hd.TongSanLuongM3,
                           (hd.TongTienThanhToan - hd.SoTienDaThu) AS ConPhaiThu,
                           hd.HanThanhToan,
                           hd.TrangThai
                    FROM HoaDon hd
                    INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                    WHERE hd.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')
                    ORDER BY hd.HanThanhToan ASC, (hd.TongTienThanhToan - hd.SoTienDaThu) DESC");

                dgvHoaDonChuaThu.DataSource = dtDanhSachNo;
                dgvHoaDonChuaThu.ClearSelection();

                bool coCongNo = dtDanhSachNo.Rows.Count > 0;
                dgvHoaDonChuaThu.Visible = coCongNo;
                lblBangRong.Visible = !coCongNo;
                if (!coCongNo)
                {
                    lblBangRong.Text = "Tất cả hóa đơn đã phát hành đều đã tất toán — không có công nợ tồn đọng.";
                }
            }
            catch
            {
                HienThiTrangThaiChuaKetNoi(now);
            }
        }

        private void HienThiTrangThaiChuaKetNoi(DateTime now)
        {
            lblKyHienTai.Text = $"Kỳ làm việc: {now:MM/yyyy}";
            _tyLeThuHoi = 0f;
            pnlThanhTienDo.Invalidate();

            dgvHoaDonChuaThu.DataSource = null;
            dgvHoaDonChuaThu.Visible = false;
            lblBangRong.Visible = true;
            lblBangRong.Text = "Chưa kết nối được SQL Server (QuanLyTienNuoc). Nhấn 'Làm mới số liệu' sau khi bật dịch vụ CSDL.";
        }

        private static string DinhDangSoNguyen(long value)
        {
            return value.ToString("#,##0", ViCulture);
        }

        private static string DinhDangTien(decimal value)
        {
            return string.Format(ViCulture, "{0:#,##0} ₫", value);
        }

        private void dgvHoaDonChuaThu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }

            string colName = dgvHoaDonChuaThu.Columns[e.ColumnIndex].Name;
            if (colName == "colConPhaiThu" && decimal.TryParse(e.Value.ToString(), out decimal soTien))
            {
                e.Value = DinhDangTien(soTien);
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                e.FormattingApplied = true;
            }
            else if (colName == "colTrangThai")
            {
                string trangThai = e.Value.ToString();
                if (string.Equals(trangThai, "Chưa thanh toán", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
                }
                else if (string.Equals(trangThai, "Thanh toán một phần", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(3, 105, 161);
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
                }
            }
            else if (colName == "colHanThanhToan" && e.Value is DateTime hanTT)
            {
                if (hanTT.Date < DateTime.Today)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
                }
            }
        }

        private void dgvHoaDonChuaThu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                YeuCauDieuHuong?.Invoke("ThuTien");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieuTongQuan();
        }

        private void CardSurface_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                using (Pen borderPen = new Pen(Color.FromArgb(220, 227, 236), 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                }
            }
        }

        private void KpiCard_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                Color accentColor = Color.FromArgb(3, 105, 161);
                if (ctl.Tag is string hex && !string.IsNullOrWhiteSpace(hex))
                {
                    accentColor = ColorTranslator.FromHtml(hex);
                }

                using (SolidBrush topBarBrush = new SolidBrush(accentColor))
                using (Pen borderPen = new Pen(Color.FromArgb(220, 227, 236), 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                    e.Graphics.FillRectangle(topBarBrush, 1, 1, Math.Max(1, ctl.Width - 2), 3);
                }
            }
        }

        private void lblKyHienTai_Paint(object sender, PaintEventArgs e)
        {
            using (Pen borderPen = new Pen(Color.FromArgb(186, 230, 253), 1f))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, lblKyHienTai.Width - 1, lblKyHienTai.Height - 1);
            }
        }

        private void pnlVungBang_Paint(object sender, PaintEventArgs e)
        {
            using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, pnlVungBang.Width - 1, pnlVungBang.Height - 1);
            }
        }

        private void pnlThanhTienDo_Paint(object sender, PaintEventArgs e)
        {
            Rectangle trackRect = pnlThanhTienDo.ClientRectangle;
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                e.Graphics.FillRectangle(trackBrush, trackRect);
            }

            if (_tyLeThuHoi > 0f && trackRect.Width > 0)
            {
                int fillWidth = Math.Max(4, (int)Math.Round(trackRect.Width * (_tyLeThuHoi / 100f)));
                fillWidth = Math.Min(trackRect.Width, fillWidth);
                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(3, 105, 161)))
                {
                    e.Graphics.FillRectangle(fillBrush, 0, 0, fillWidth, trackRect.Height);
                }
            }
        }

        private void pnlKhachHang_Paint(object sender, PaintEventArgs e)
        {
            KpiCard_Paint(sender, e);
        }

        private void lblTieuDePhu_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            YeuCauDieuHuong?.Invoke("ChiSoNuoc");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            YeuCauDieuHuong?.Invoke("HoaDon");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            YeuCauDieuHuong?.Invoke("ThuTien");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            YeuCauDieuHuong?.Invoke("BaoCao");
        }

        private void tlpCardDoanhThu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
