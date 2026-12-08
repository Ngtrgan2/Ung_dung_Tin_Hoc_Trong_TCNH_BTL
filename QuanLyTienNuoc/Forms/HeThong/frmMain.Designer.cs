namespace QuanLyTienNuoc.Forms.HeThong
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Menu = new System.Windows.Forms.MenuStrip();
            this.tongQuanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đổiMậtKhẩuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sepHeThong = new System.Windows.Forms.ToolStripSeparator();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýĐịaBànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đồngHồToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tuyếnNướcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chỉSốNướcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hoáĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thuTiềnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.traCứuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoThốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeaderBar = new System.Windows.Forms.Panel();
            this.tlpHeaderBar = new System.Windows.Forms.TableLayoutPanel();
            this.lblDuongDan = new System.Windows.Forms.Label();
            this.btnQuayVeTongQuan = new System.Windows.Forms.Button();
            this.PhienLamViec = new System.Windows.Forms.StatusStrip();
            this.TenNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblVaiTroStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTrangThaiHeThong = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblThoiGianStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tmrDongHo = new System.Windows.Forms.Timer(this.components);
            this.Menu.SuspendLayout();
            this.pnlHeaderBar.SuspendLayout();
            this.tlpHeaderBar.SuspendLayout();
            this.PhienLamViec.SuspendLayout();
            this.SuspendLayout();
            // 
            // Menu
            // 
            this.Menu.AutoSize = false;
            this.Menu.BackColor = System.Drawing.Color.Blue;
            this.Menu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Menu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tongQuanToolStripMenuItem,
            this.thôngTinToolStripMenuItem,
            this.quảnLýĐịaBànToolStripMenuItem,
            this.quảnLýKháchHàngToolStripMenuItem,
            this.báoCáoThốngKêToolStripMenuItem});
            this.Menu.Location = new System.Drawing.Point(0, 0);
            this.Menu.Name = "Menu";
            this.Menu.Padding = new System.Windows.Forms.Padding(16, 4, 16, 4);
            this.Menu.Size = new System.Drawing.Size(1280, 38);
            this.Menu.TabIndex = 0;
            this.Menu.Text = "Thanh điều hướng chính";
            // 
            // tongQuanToolStripMenuItem
            // 
            this.tongQuanToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tongQuanToolStripMenuItem.Name = "tongQuanToolStripMenuItem";
            this.tongQuanToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.tongQuanToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.tongQuanToolStripMenuItem.Size = new System.Drawing.Size(100, 30);
            this.tongQuanToolStripMenuItem.Text = "Tổng Quan";
            this.tongQuanToolStripMenuItem.Click += new System.EventHandler(this.tongQuanToolStripMenuItem_Click);
            // 
            // thôngTinToolStripMenuItem
            // 
            this.thôngTinToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đổiMậtKhẩuToolStripMenuItem,
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem,
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem,
            this.sepHeThong,
            this.đăngXuấtToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.thôngTinToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.thôngTinToolStripMenuItem.Name = "thôngTinToolStripMenuItem";
            this.thôngTinToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.thôngTinToolStripMenuItem.Size = new System.Drawing.Size(92, 30);
            this.thôngTinToolStripMenuItem.Text = "Hệ Thống";
            // 
            // đổiMậtKhẩuToolStripMenuItem
            // 
            this.đổiMậtKhẩuToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.đổiMậtKhẩuToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.đổiMậtKhẩuToolStripMenuItem.Name = "đổiMậtKhẩuToolStripMenuItem";
            this.đổiMậtKhẩuToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.đổiMậtKhẩuToolStripMenuItem.Size = new System.Drawing.Size(264, 28);
            this.đổiMậtKhẩuToolStripMenuItem.Text = "Đổi mật khẩu cá nhân";
            this.đổiMậtKhẩuToolStripMenuItem.Click += new System.EventHandler(this.đổiMậtKhẩuToolStripMenuItem_Click);
            // 
            // quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem
            // 
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Name = "quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem";
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Size = new System.Drawing.Size(264, 28);
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Text = "Quản lý tài khoản & Phân quyền";
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Click += new System.EventHandler(this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem_Click);
            // 
            // cấuHìnhĐơnGiáThuếPhíToolStripMenuItem
            // 
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Name = "cấuHìnhĐơnGiáThuếPhíToolStripMenuItem";
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Size = new System.Drawing.Size(264, 28);
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Text = "Cấu hình đơn giá & Thuế/Phí";
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Click += new System.EventHandler(this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem_Click);
            // 
            // sepHeThong
            // 
            this.sepHeThong.Name = "sepHeThong";
            this.sepHeThong.Size = new System.Drawing.Size(249, 6);
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.đăngXuấtToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(264, 28);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất phiên làm việc";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(264, 28);
            this.exitToolStripMenuItem.Text = "Thoát hệ thống";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // quảnLýĐịaBànToolStripMenuItem
            // 
            this.quảnLýĐịaBànToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kháchHàngToolStripMenuItem,
            this.đồngHồToolStripMenuItem,
            this.tuyếnNướcToolStripMenuItem,
            this.nhânViênToolStripMenuItem});
            this.quảnLýĐịaBànToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.quảnLýĐịaBànToolStripMenuItem.Name = "quảnLýĐịaBànToolStripMenuItem";
            this.quảnLýĐịaBànToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.quảnLýĐịaBànToolStripMenuItem.Size = new System.Drawing.Size(94, 30);
            this.quảnLýĐịaBànToolStripMenuItem.Text = "Danh Mục";
            this.quảnLýĐịaBànToolStripMenuItem.Click += new System.EventHandler(this.quảnLýĐịaBànToolStripMenuItem_Click);
            // 
            // kháchHàngToolStripMenuItem
            // 
            this.kháchHàngToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kháchHàngToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            this.kháchHàngToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.kháchHàngToolStripMenuItem.Size = new System.Drawing.Size(228, 28);
            this.kháchHàngToolStripMenuItem.Text = "Quản lý Khách hàng";
            this.kháchHàngToolStripMenuItem.Click += new System.EventHandler(this.kháchHàngToolStripMenuItem_Click);
            // 
            // đồngHồToolStripMenuItem
            // 
            this.đồngHồToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.đồngHồToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.đồngHồToolStripMenuItem.Name = "đồngHồToolStripMenuItem";
            this.đồngHồToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.đồngHồToolStripMenuItem.Size = new System.Drawing.Size(228, 28);
            this.đồngHồToolStripMenuItem.Text = "Quản lý Đồng hồ nước";
            this.đồngHồToolStripMenuItem.Click += new System.EventHandler(this.đồngHồToolStripMenuItem_Click);
            // 
            // tuyếnNướcToolStripMenuItem
            // 
            this.tuyếnNướcToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tuyếnNướcToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tuyếnNướcToolStripMenuItem.Name = "tuyếnNướcToolStripMenuItem";
            this.tuyếnNướcToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.tuyếnNướcToolStripMenuItem.Size = new System.Drawing.Size(228, 28);
            this.tuyếnNướcToolStripMenuItem.Text = "Quản lý Tuyến cấp nước";
            this.tuyếnNướcToolStripMenuItem.Click += new System.EventHandler(this.tuyếnNướcToolStripMenuItem_Click);
            // 
            // nhânViênToolStripMenuItem
            // 
            this.nhânViênToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nhânViênToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            this.nhânViênToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.nhânViênToolStripMenuItem.Size = new System.Drawing.Size(228, 28);
            this.nhânViênToolStripMenuItem.Text = "Quản lý Nhân viên";
            this.nhânViênToolStripMenuItem.Click += new System.EventHandler(this.nhânViênToolStripMenuItem_Click);
            // 
            // quảnLýKháchHàngToolStripMenuItem
            // 
            this.quảnLýKháchHàngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chỉSốNướcToolStripMenuItem,
            this.hoáĐơnToolStripMenuItem,
            this.thuTiềnToolStripMenuItem,
            this.traCứuToolStripMenuItem});
            this.quảnLýKháchHàngToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.quảnLýKháchHàngToolStripMenuItem.Name = "quảnLýKháchHàngToolStripMenuItem";
            this.quảnLýKháchHàngToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.quảnLýKháchHàngToolStripMenuItem.Size = new System.Drawing.Size(96, 30);
            this.quảnLýKháchHàngToolStripMenuItem.Text = "Nghiệp Vụ";
            // 
            // chỉSốNướcToolStripMenuItem
            // 
            this.chỉSốNướcToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chỉSốNướcToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chỉSốNướcToolStripMenuItem.Name = "chỉSốNướcToolStripMenuItem";
            this.chỉSốNướcToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.chỉSốNướcToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.chỉSốNướcToolStripMenuItem.Text = "Ghi & Chốt chỉ số nước";
            this.chỉSốNướcToolStripMenuItem.Click += new System.EventHandler(this.chỉSốNướcToolStripMenuItem_Click);
            // 
            // hoáĐơnToolStripMenuItem
            // 
            this.hoáĐơnToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hoáĐơnToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.hoáĐơnToolStripMenuItem.Name = "hoáĐơnToolStripMenuItem";
            this.hoáĐơnToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.hoáĐơnToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.hoáĐơnToolStripMenuItem.Text = "Lập & Quản lý Hóa đơn";
            this.hoáĐơnToolStripMenuItem.Click += new System.EventHandler(this.hoáĐơnToolStripMenuItem_Click);
            // 
            // thuTiềnToolStripMenuItem
            // 
            this.thuTiềnToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thuTiềnToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.thuTiềnToolStripMenuItem.Name = "thuTiềnToolStripMenuItem";
            this.thuTiềnToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.thuTiềnToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.thuTiềnToolStripMenuItem.Text = "Thu tiền & Gạch nợ";
            this.thuTiềnToolStripMenuItem.Click += new System.EventHandler(this.thuTiềnToolStripMenuItem_Click);
            // 
            // traCứuToolStripMenuItem
            // 
            this.traCứuToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.traCứuToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.traCứuToolStripMenuItem.Name = "traCứuToolStripMenuItem";
            this.traCứuToolStripMenuItem.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.traCứuToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.traCứuToolStripMenuItem.Text = "Tra cứu lịch sử & Công nợ";
            this.traCứuToolStripMenuItem.Click += new System.EventHandler(this.traCứuToolStripMenuItem_Click);
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            this.báoCáoThốngKêToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            this.báoCáoThốngKêToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.báoCáoThốngKêToolStripMenuItem.Size = new System.Drawing.Size(153, 30);
            this.báoCáoThốngKêToolStripMenuItem.Text = "Báo Cáo - Thống Kê";
            this.báoCáoThốngKêToolStripMenuItem.Click += new System.EventHandler(this.báoCáoThốngKêToolStripMenuItem_Click);
            // 
            // pnlHeaderBar
            // 
            this.pnlHeaderBar.BackColor = System.Drawing.Color.White;
            this.pnlHeaderBar.Controls.Add(this.tlpHeaderBar);
            this.pnlHeaderBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderBar.Location = new System.Drawing.Point(0, 38);
            this.pnlHeaderBar.Name = "pnlHeaderBar";
            this.pnlHeaderBar.Size = new System.Drawing.Size(1280, 42);
            this.pnlHeaderBar.TabIndex = 3;
            this.pnlHeaderBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeaderBar_Paint);
            // 
            // tlpHeaderBar
            // 
            this.tlpHeaderBar.ColumnCount = 2;
            this.tlpHeaderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderBar.Controls.Add(this.lblDuongDan, 0, 0);
            this.tlpHeaderBar.Controls.Add(this.btnQuayVeTongQuan, 1, 0);
            this.tlpHeaderBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderBar.Location = new System.Drawing.Point(0, 0);
            this.tlpHeaderBar.Name = "tlpHeaderBar";
            this.tlpHeaderBar.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.tlpHeaderBar.RowCount = 1;
            this.tlpHeaderBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderBar.Size = new System.Drawing.Size(1280, 42);
            this.tlpHeaderBar.TabIndex = 0;
            // 
            // lblDuongDan
            // 
            this.lblDuongDan.AutoSize = true;
            this.lblDuongDan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDuongDan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuongDan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDuongDan.Location = new System.Drawing.Point(27, 0);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new System.Drawing.Size(1062, 42);
            this.lblDuongDan.TabIndex = 0;
            this.lblDuongDan.Text = "Bàn làm việc Tổng quan";
            this.lblDuongDan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDuongDan.UseMnemonic = false;
            // 
            // btnQuayVeTongQuan
            // 
            this.btnQuayVeTongQuan.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnQuayVeTongQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnQuayVeTongQuan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuayVeTongQuan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnQuayVeTongQuan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnQuayVeTongQuan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuayVeTongQuan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuayVeTongQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnQuayVeTongQuan.Location = new System.Drawing.Point(1100, 7);
            this.btnQuayVeTongQuan.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnQuayVeTongQuan.Name = "btnQuayVeTongQuan";
            this.btnQuayVeTongQuan.Size = new System.Drawing.Size(156, 28);
            this.btnQuayVeTongQuan.TabIndex = 1;
            this.btnQuayVeTongQuan.Text = "Về Bàn làm việc";
            this.btnQuayVeTongQuan.UseVisualStyleBackColor = false;
            this.btnQuayVeTongQuan.Visible = false;
            this.btnQuayVeTongQuan.Click += new System.EventHandler(this.tongQuanToolStripMenuItem_Click);
            // 
            // PhienLamViec
            // 
            this.PhienLamViec.AutoSize = false;
            this.PhienLamViec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.PhienLamViec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PhienLamViec.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TenNguoiDung,
            this.lblVaiTroStatus,
            this.lblTrangThaiHeThong,
            this.lblThoiGianStatus});
            this.PhienLamViec.Location = new System.Drawing.Point(0, 712);
            this.PhienLamViec.Name = "PhienLamViec";
            this.PhienLamViec.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.PhienLamViec.Size = new System.Drawing.Size(1280, 28);
            this.PhienLamViec.SizingGrip = false;
            this.PhienLamViec.TabIndex = 1;
            this.PhienLamViec.Text = "Thanh trạng thái phiên làm việc";
            this.PhienLamViec.Paint += new System.Windows.Forms.PaintEventHandler(this.PhienLamViec_Paint);
            // 
            // TenNguoiDung
            // 
            this.TenNguoiDung.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TenNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.TenNguoiDung.Margin = new System.Windows.Forms.Padding(12, 3, 14, 2);
            this.TenNguoiDung.Name = "TenNguoiDung";
            this.TenNguoiDung.Size = new System.Drawing.Size(145, 23);
            this.TenNguoiDung.Text = "Người dùng: Quản trị viên";
            this.TenNguoiDung.Click += new System.EventHandler(this.toolStripStatusLabel1_Click_1);
            // 
            // lblVaiTroStatus
            // 
            this.lblVaiTroStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblVaiTroStatus.Margin = new System.Windows.Forms.Padding(4, 3, 16, 2);
            this.lblVaiTroStatus.Name = "lblVaiTroStatus";
            this.lblVaiTroStatus.Size = new System.Drawing.Size(107, 23);
            this.lblVaiTroStatus.Text = "Vai trò: Toàn quyền";
            // 
            // lblTrangThaiHeThong
            // 
            this.lblTrangThaiHeThong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTrangThaiHeThong.Margin = new System.Windows.Forms.Padding(4, 3, 4, 2);
            this.lblTrangThaiHeThong.Name = "lblTrangThaiHeThong";
            this.lblTrangThaiHeThong.Size = new System.Drawing.Size(761, 23);
            this.lblTrangThaiHeThong.Spring = true;
            this.lblTrangThaiHeThong.Text = "Hệ thống sẵn sàng";
            this.lblTrangThaiHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblThoiGianStatus
            // 
            this.lblThoiGianStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblThoiGianStatus.Margin = new System.Windows.Forms.Padding(12, 3, 12, 2);
            this.lblThoiGianStatus.Name = "lblThoiGianStatus";
            this.lblThoiGianStatus.Size = new System.Drawing.Size(165, 23);
            this.lblThoiGianStatus.Text = "Kỳ hiện tại: 12/2026  |  08:00:00";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 80);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1280, 632);
            this.pnlMain.TabIndex = 2;
            // 
            // tmrDongHo
            // 
            this.tmrDongHo.Enabled = true;
            this.tmrDongHo.Interval = 1000;
            this.tmrDongHo.Tick += new System.EventHandler(this.tmrDongHo_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1280, 740);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeaderBar);
            this.Controls.Add(this.PhienLamViec);
            this.Controls.Add(this.Menu);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.Menu;
            this.MinimumSize = new System.Drawing.Size(1120, 720);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG QUẢN LÝ THU TIỀN NƯỚC SẠCH";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Menu.ResumeLayout(false);
            this.Menu.PerformLayout();
            this.pnlHeaderBar.ResumeLayout(false);
            this.tlpHeaderBar.ResumeLayout(false);
            this.tlpHeaderBar.PerformLayout();
            this.PhienLamViec.ResumeLayout(false);
            this.PhienLamViec.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private new System.Windows.Forms.MenuStrip Menu;
        private System.Windows.Forms.ToolStripMenuItem tongQuanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýĐịaBànToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýKháchHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đổiMậtKhẩuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cấuHìnhĐơnGiáThuếPhíToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator sepHeThong;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đồngHồToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kháchHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhânViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tuyếnNướcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chỉSốNướcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hoáĐơnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thuTiềnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem traCứuToolStripMenuItem;
        private System.Windows.Forms.Panel pnlHeaderBar;
        private System.Windows.Forms.TableLayoutPanel tlpHeaderBar;
        private System.Windows.Forms.Label lblDuongDan;
        private System.Windows.Forms.Button btnQuayVeTongQuan;
        private System.Windows.Forms.StatusStrip PhienLamViec;
        private System.Windows.Forms.ToolStripStatusLabel TenNguoiDung;
        private System.Windows.Forms.ToolStripStatusLabel lblVaiTroStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblTrangThaiHeThong;
        private System.Windows.Forms.ToolStripStatusLabel lblThoiGianStatus;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Timer tmrDongHo;
    }
}
