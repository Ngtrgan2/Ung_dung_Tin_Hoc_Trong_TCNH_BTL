using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyTienNuoc.Forms.DanhMuc;
using QuanLyTienNuoc.Forms.NghiepVu;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmMain : Form
    {
        private Form _formHienTai;
        private ToolStripMenuItem _menuDangChon;
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public frmMain()
        {
            InitializeComponent();
            DoubleBuffered = true;
            CauHinhGiaoDienHeThong();
            var support = new ToolStripMenuItem("Hỗ trợ / Nhật ký");
            support.Click += (s, e) => MoFormTrongPanel(new frmHoTro(), "Hỗ trợ nghiệp vụ / Nhật ký hệ thống", support);
            Menu.Items.Add(support);
            KhoiTaoTimKiemChucNang(support);
        }

        private void KhoiTaoTimKiemChucNang(ToolStripMenuItem supportMenu)
        {
            var cbo = new ComboBox
            {
                Name = "cboTimChucNang",
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Font = new System.Drawing.Font("Segoe UI", 9.25F),
                Width = 260,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cbo.Location = new System.Drawing.Point(btnQuayVeTongQuan.Left - cbo.Width - 12, (lblDuongDan.Height - cbo.Height) / 2);
            var map = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase)
            {
                { "Bàn làm việc Tổng quan", () => btnQuayVeTongQuan.PerformClick() },
                { "Báo cáo - Thống kê", () => MoFormTrongPanel(new frmBaoCao(), "Báo cáo - Thống kê", null) },
                { "Cấu hình đơn giá & Thuế/Phí", () => MoFormTrongPanel(new frmCauHinhGia(), "Hệ thống / Cấu hình đơn giá & Thuế/Phí", null) },
                { "Đồng hồ nước", () => MoFormTrongPanel(new frmDongHo(), "Danh mục / Quản lý Đồng hồ nước", null) },
                { "Ghi & Chốt chỉ số nước", () => MoFormTrongPanel(new frmChiSoNuoc(), "Nghiệp vụ / Ghi & Chốt chỉ số nước", null) },
                { "Hóa đơn (Lập & Quản lý)", () => MoFormTrongPanel(new frmHoaDon(), "Nghiệp vụ / Lập & Quản lý Hóa đơn", null) },
                { "Hỗ trợ nghiệp vụ / Nhật ký", () => MoFormTrongPanel(new frmHoTro(), "Hỗ trợ nghiệp vụ / Nhật ký hệ thống", supportMenu) },
                { "Khách hàng & Hợp đồng", () => MoFormTrongPanel(new frmKhachHang(), "Danh mục / Quản lý Khách hàng", null) },
                { "Nhân viên", () => MoFormTrongPanel(new frmNhanVien(), "Danh mục / Quản lý Nhân viên", null) },
                { "Tài khoản hệ thống", () => MoFormTrongPanel(new frmTaiKhoan(), "Hệ thống / Quản lý Tài khoản", null) },
                { "Thu tiền nước", () => MoFormTrongPanel(new frmThuTien(), "Nghiệp vụ / Thu tiền nước", null) },
                { "Tra cứu lịch sử", () => MoFormTrongPanel(new frmTraCuu(), "Nghiệp vụ / Tra cứu lịch sử", null) },
                { "Tuyến cấp nước", () => MoFormTrongPanel(new frmTuyenNuoc(), "Danh mục / Quản lý Tuyến cấp nước", null) }
            };
            foreach (var k in map.Keys) cbo.Items.Add(k);
            Action openSelected = () =>
            {
                string key = cbo.Text.Trim();
                if (map.TryGetValue(key, out var act)) { act(); cbo.Text = ""; }
            };
            cbo.SelectionChangeCommitted += (s, e) => BeginInvoke(new Action(() => { if (cbo.SelectedItem != null) { cbo.Text = cbo.SelectedItem.ToString(); openSelected(); } }));
            cbo.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; openSelected(); } };
            lblDuongDan.Parent.Controls.Add(cbo);
            cbo.BringToFront();
            cbo.HandleCreated += (s, e) => SendMessage(cbo.Handle, 0x1703, IntPtr.Zero, "Tìm kiếm chức năng...");
            if (cbo.IsHandleCreated) SendMessage(cbo.Handle, 0x1703, IntPtr.Zero, "Tìm kiếm chức năng...");
        }

        private void CauHinhGiaoDienHeThong()
        {
            Menu.Renderer = new HydroMenuRenderer(this);
            PhienLamViec.Renderer = new ToolStripProfessionalRenderer(new HydroStatusColorTable());

            TatVienAnhMenuCon(thôngTinToolStripMenuItem);
            TatVienAnhMenuCon(quảnLýĐịaBànToolStripMenuItem);
            TatVienAnhMenuCon(quảnLýKháchHàngToolStripMenuItem);
        }

        private static void TatVienAnhMenuCon(ToolStripMenuItem menuCha)
        {
            if (menuCha.DropDown is ToolStripDropDownMenu dropDown)
            {
                dropDown.ShowImageMargin = false;
                dropDown.BackColor = Color.White;
                dropDown.Padding = new Padding(4, 4, 4, 4);
            }
        }

        internal bool LaMenuDangChon(ToolStripItem item)
        {
            return item != null && ReferenceEquals(item, _menuDangChon);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            CapNhatThongTinPhien();
            ApDungPhanQuyen();
            CapNhatDongHo();
            MoManHinhTongQuan();
        }

        private void CapNhatThongTinPhien()
        {
            if (!string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap))
            {
                string hoTen = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                    ? PhienDangNhap.HoTen
                    : PhienDangNhap.TenDangNhap;
                string maNV = !string.IsNullOrWhiteSpace(PhienDangNhap.MaNV)
                    ? $" ({PhienDangNhap.MaNV})"
                    : string.Empty;

                TenNguoiDung.Text = $"Người dùng: {hoTen}{maNV}";
                lblVaiTroStatus.Text = $"Vai trò: {ChuyenTenVaiTro(PhienDangNhap.VaiTro)}";
            }
            else
            {
                TenNguoiDung.Text = "Người dùng: Quản trị viên (Chế độ thử nghiệm)";
                lblVaiTroStatus.Text = "Vai trò: Toàn quyền hệ thống";
            }
        }

        private static string ChuyenTenVaiTro(string maVaiTro)
        {
            switch (maVaiTro)
            {
                case "Admin":
                    return "Quản trị hệ thống";
                case "GhiChiSo":
                    return "Nhân viên ghi chỉ số";
                case "KeToan":
                    return "Kế toán - Thu ngân";
                case "LanhDao":
                    return "Ban lãnh đạo";
                default:
                    return string.IsNullOrWhiteSpace(maVaiTro) ? "Toàn quyền" : maVaiTro;
            }
        }

        private void ApDungPhanQuyen()
        {
            string vaiTro = PhienDangNhap.VaiTro;
            if (string.IsNullOrWhiteSpace(vaiTro) || string.Equals(vaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool laGhiChiSo = string.Equals(vaiTro, "GhiChiSo", StringComparison.OrdinalIgnoreCase);
            bool laKeToan = string.Equals(vaiTro, "KeToan", StringComparison.OrdinalIgnoreCase);
            bool laLanhDao = string.Equals(vaiTro, "LanhDao", StringComparison.OrdinalIgnoreCase);

            quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Enabled = false;
            cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Enabled = laKeToan || laLanhDao;
            nhânViênToolStripMenuItem.Enabled = laLanhDao;

            chỉSốNướcToolStripMenuItem.Enabled = laGhiChiSo || laKeToan;
            hoáĐơnToolStripMenuItem.Enabled = laKeToan || laLanhDao;
            thuTiềnToolStripMenuItem.Enabled = laKeToan;
            báoCáoThốngKêToolStripMenuItem.Enabled = laGhiChiSo || laKeToan || laLanhDao;
        }

        private void CapNhatDongHo()
        {
            DateTime now = DateTime.Now;
            lblThoiGianStatus.Text = $"Kỳ hiện tại: {now:MM/yyyy}   |   {now:HH:mm:ss - dd/MM/yyyy}";
        }

        private void tmrDongHo_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        public void MoManHinhTongQuan()
        {
            frmTongQuan formTongQuan = new frmTongQuan();
            formTongQuan.YeuCauDieuHuong = XuLyDieuHuongTuTongQuan;
            MoFormTrongPanel(formTongQuan, "Bàn làm việc Tổng quan", tongQuanToolStripMenuItem, laTongQuan: true);
        }

        private void XuLyDieuHuongTuTongQuan(string maChucNang)
        {
            switch (maChucNang)
            {
                case "ChiSoNuoc":
                    if (chỉSốNướcToolStripMenuItem.Enabled)
                    {
                        chỉSốNướcToolStripMenuItem_Click(this, EventArgs.Empty);
                    }
                    else
                    {
                        ThongBaoKhongDuQuyen();
                    }
                    break;

                case "HoaDon":
                    if (hoáĐơnToolStripMenuItem.Enabled)
                    {
                        hoáĐơnToolStripMenuItem_Click(this, EventArgs.Empty);
                    }
                    else
                    {
                        ThongBaoKhongDuQuyen();
                    }
                    break;

                case "ThuTien":
                    if (thuTiềnToolStripMenuItem.Enabled)
                    {
                        thuTiềnToolStripMenuItem_Click(this, EventArgs.Empty);
                    }
                    else
                    {
                        ThongBaoKhongDuQuyen();
                    }
                    break;

                case "BaoCao":
                    if (báoCáoThốngKêToolStripMenuItem.Enabled)
                    {
                        báoCáoThốngKêToolStripMenuItem_Click(this, EventArgs.Empty);
                    }
                    else
                    {
                        ThongBaoKhongDuQuyen();
                    }
                    break;

                case "KhachHang":
                    kháchHàngToolStripMenuItem_Click(this, EventArgs.Empty);
                    break;
            }
        }

        private static void ThongBaoKhongDuQuyen()
        {
            MessageBox.Show(
                "Tài khoản hiện tại không được phân quyền thực hiện chức năng này.",
                "Giới hạn phân quyền",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void MoFormTrongPanel(Form formCon, string duongDan, ToolStripMenuItem menuNhom, bool laTongQuan = false)
        {
            if (formCon == null)
            {
                return;
            }

            pnlMain.SuspendLayout();
            try
            {
                if (_formHienTai != null)
                {
                    pnlMain.Controls.Remove(_formHienTai);
                    _formHienTai.Close();
                    _formHienTai.Dispose();
                    _formHienTai = null;
                }

                _formHienTai = formCon;
                formCon.TopLevel = false;
                formCon.FormBorderStyle = FormBorderStyle.None;
                formCon.Dock = DockStyle.Fill;

                pnlMain.Controls.Clear();
                pnlMain.Controls.Add(formCon);
                formCon.Show();
                formCon.BringToFront();

                lblDuongDan.Text = duongDan;
                btnQuayVeTongQuan.Visible = !laTongQuan;
                _menuDangChon = menuNhom;
                Menu.Invalidate();

                lblTrangThaiHeThong.Text = $"Đang làm việc tại: {duongDan.Replace("&", "&&")}";
            }
            finally
            {
                pnlMain.ResumeLayout(true);
            }
        }

        private void tongQuanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoManHinhTongQuan();
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmTaiKhoan(),
                "Hệ thống  /  Đổi mật khẩu cá nhân",
                thôngTinToolStripMenuItem);
        }

        private void quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmTaiKhoan(),
                "Hệ thống  /  Quản lý tài khoản & Phân quyền",
                thôngTinToolStripMenuItem);
        }

        private void cấuHìnhĐơnGiáThuếPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmCauHinhGia(),
                "Hệ thống  /  Cấu hình đơn giá & Thuế/Phí",
                thôngTinToolStripMenuItem);
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi phiên làm việc hiện tại không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                PhienDangNhap.XoaPhien();
                Application.Restart();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đóng phần mềm Quản Lý Thu Tiền Nước Sạch?",
                "Xác nhận thoát hệ thống",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmKhachHang(),
                "Danh mục  /  Quản lý Khách hàng",
                quảnLýĐịaBànToolStripMenuItem);
        }

        private void đồngHồToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmDongHo(),
                "Danh mục  /  Quản lý Đồng hồ nước",
                quảnLýĐịaBànToolStripMenuItem);
        }

        private void tuyếnNướcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmTuyenNuoc(),
                "Danh mục  /  Quản lý Tuyến cấp nước",
                quảnLýĐịaBànToolStripMenuItem);
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmNhanVien(),
                "Danh mục  /  Quản lý Nhân viên",
                quảnLýĐịaBànToolStripMenuItem);
        }

        private void chỉSốNướcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmChiSoNuoc(),
                "Nghiệp vụ  /  Ghi & Chốt chỉ số nước",
                quảnLýKháchHàngToolStripMenuItem);
        }

        private void hoáĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmHoaDon(),
                "Nghiệp vụ  /  Lập & Quản lý Hóa đơn",
                quảnLýKháchHàngToolStripMenuItem);
        }

        private void thuTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmThuTien(),
                "Nghiệp vụ  /  Thu tiền & Gạch nợ",
                quảnLýKháchHàngToolStripMenuItem);
        }

        private void traCứuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmTraCuu(),
                "Nghiệp vụ  /  Tra cứu lịch sử & Công nợ",
                quảnLýKháchHàngToolStripMenuItem);
        }

        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(
                new frmBaoCao(),
                "Báo cáo - Thống kê  /  Tổng hợp doanh thu & Sản lượng",
                báoCáoThốngKêToolStripMenuItem);
        }

        private void pnlHeaderBar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen borderPen = new Pen(Color.FromArgb(220, 227, 236), 1f))
            {
                e.Graphics.DrawLine(borderPen, 0, pnlHeaderBar.Height - 1, pnlHeaderBar.Width, pnlHeaderBar.Height - 1);
            }
        }

        private void PhienLamViec_Paint(object sender, PaintEventArgs e)
        {
            using (Pen borderPen = new Pen(Color.FromArgb(203, 213, 225), 1f))
            {
                e.Graphics.DrawLine(borderPen, 0, 0, PhienLamViec.Width, 0);
            }
        }

        private void quảnLýĐịaBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
        }

        private void statusStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void toolStripStatusLabel1_Click_1(object sender, EventArgs e)
        {
        }

        private sealed class HydroMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly frmMain _owner;

            public HydroMenuRenderer(frmMain owner)
                : base(new HydroMenuColorTable())
            {
                _owner = owner;
                RoundedEdges = false;
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                bool isTopLevel = e.ToolStrip is MenuStrip;
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);

                if (isTopLevel)
                {
                    bool isActive = _owner.LaMenuDangChon(e.Item);
                    bool isHot = e.Item.Selected || e.Item.Pressed;

                    if (isHot)
                    {
                        using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(30, 73, 118)))
                        {
                            e.Graphics.FillRectangle(hoverBrush, rect);
                        }
                    }
                    else if (isActive)
                    {
                        using (SolidBrush activeBrush = new SolidBrush(Color.FromArgb(23, 59, 94)))
                        {
                            e.Graphics.FillRectangle(activeBrush, rect);
                        }
                    }

                    if (isActive || e.Item.Pressed)
                    {
                        using (SolidBrush indicatorBrush = new SolidBrush(Color.FromArgb(56, 189, 248)))
                        {
                            e.Graphics.FillRectangle(indicatorBrush, 8, rect.Height - 3, Math.Max(12, rect.Width - 16), 3);
                        }
                    }
                }
                else
                {
                    Rectangle itemRect = new Rectangle(2, 1, Math.Max(1, rect.Width - 4), Math.Max(1, rect.Height - 2));
                    if (!e.Item.Enabled)
                    {
                        return;
                    }

                    if (e.Item.Selected)
                    {
                        using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(224, 242, 254)))
                        using (Pen borderPen = new Pen(Color.FromArgb(186, 230, 253)))
                        {
                            e.Graphics.FillRectangle(hoverBrush, itemRect);
                            e.Graphics.DrawRectangle(borderPen, itemRect.X, itemRect.Y, itemRect.Width - 1, itemRect.Height - 1);
                        }
                    }
                }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.ToolStrip is MenuStrip)
                {
                    e.TextColor = e.Item.Enabled
                        ? Color.FromArgb(248, 250, 252)
                        : Color.FromArgb(148, 163, 184);
                }
                else
                {
                    if (!e.Item.Enabled)
                    {
                        e.TextColor = Color.FromArgb(148, 163, 184);
                    }
                    else if (e.Item.Selected && e.Item.ForeColor != Color.FromArgb(185, 28, 28))
                    {
                        e.TextColor = Color.FromArgb(3, 105, 161);
                    }
                }

                base.OnRenderItemText(e);
            }
        }

        private sealed class HydroMenuColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Color.FromArgb(15, 41, 66);
            public override Color MenuStripGradientEnd => Color.FromArgb(15, 41, 66);
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color MenuBorder => Color.FromArgb(203, 213, 225);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(224, 242, 254);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(30, 73, 118);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(30, 73, 118);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(23, 59, 94);
            public override Color MenuItemPressedGradientMiddle => Color.FromArgb(23, 59, 94);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(23, 59, 94);
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color SeparatorDark => Color.FromArgb(226, 232, 240);
            public override Color SeparatorLight => Color.White;
        }

        private sealed class HydroStatusColorTable : ProfessionalColorTable
        {
            public override Color StatusStripGradientBegin => Color.FromArgb(248, 250, 252);
            public override Color StatusStripGradientEnd => Color.FromArgb(248, 250, 252);
            public override Color SeparatorDark => Color.FromArgb(203, 213, 225);
            public override Color SeparatorLight => Color.Transparent;
        }
    }
}
