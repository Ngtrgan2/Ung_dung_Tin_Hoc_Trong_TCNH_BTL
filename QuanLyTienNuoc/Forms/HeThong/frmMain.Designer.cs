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

        private void InitializeComponent()
        {
            this.Menu = new System.Windows.Forms.MenuStrip();
            this.thôngTinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đổiMậtKhẩuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýĐịaBànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đồngHồToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tuyếnNướcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýKháchHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chỉSốNướcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hoáĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thuTiềnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.traCứuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoThốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PhienLamViec = new System.Windows.Forms.StatusStrip();
            this.TenNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.Menu.SuspendLayout();
            this.PhienLamViec.SuspendLayout();
            this.SuspendLayout();
            // 
            // Menu
            // 
            this.Menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thôngTinToolStripMenuItem,
            this.quảnLýĐịaBànToolStripMenuItem,
            this.quảnLýKháchHàngToolStripMenuItem,
            this.báoCáoThốngKêToolStripMenuItem});
            this.Menu.Location = new System.Drawing.Point(0, 0);
            this.Menu.Name = "Menu";
            this.Menu.Size = new System.Drawing.Size(800, 24);
            this.Menu.TabIndex = 0;
            this.Menu.Text = "menuStrip1";
            // 
            // thôngTinToolStripMenuItem
            // 
            this.thôngTinToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đổiMậtKhẩuToolStripMenuItem,
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem,
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.thôngTinToolStripMenuItem.Name = "thôngTinToolStripMenuItem";
            this.thôngTinToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.thôngTinToolStripMenuItem.Text = "Hệ Thống";
            // 
            // đổiMậtKhẩuToolStripMenuItem
            // 
            this.đổiMậtKhẩuToolStripMenuItem.Name = "đổiMậtKhẩuToolStripMenuItem";
            this.đổiMậtKhẩuToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.đổiMậtKhẩuToolStripMenuItem.Text = "Đổi Mật Khẩu";
            // 
            // quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem
            // 
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Name = "quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem";
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Text = "Quản lý tài khoản & Phân quyền";
            this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem.Click += new System.EventHandler(this.quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem_Click);
            // 
            // cấuHìnhĐơnGiáThuếPhíToolStripMenuItem
            // 
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Name = "cấuHìnhĐơnGiáThuếPhíToolStripMenuItem";
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.cấuHìnhĐơnGiáThuếPhíToolStripMenuItem.Text = "Cấu hình đơn giá & Thuế/Phí";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // quảnLýĐịaBànToolStripMenuItem
            // 
            this.quảnLýĐịaBànToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đồngHồToolStripMenuItem,
            this.kháchHàngToolStripMenuItem,
            this.nhânViênToolStripMenuItem,
            this.tuyếnNướcToolStripMenuItem});
            this.quảnLýĐịaBànToolStripMenuItem.Name = "quảnLýĐịaBànToolStripMenuItem";
            this.quảnLýĐịaBànToolStripMenuItem.Size = new System.Drawing.Size(74, 20);
            this.quảnLýĐịaBànToolStripMenuItem.Text = "Danh Mục";
            this.quảnLýĐịaBànToolStripMenuItem.Click += new System.EventHandler(this.quảnLýĐịaBànToolStripMenuItem_Click);
            // 
            // đồngHồToolStripMenuItem
            // 
            this.đồngHồToolStripMenuItem.Name = "đồngHồToolStripMenuItem";
            this.đồngHồToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.đồngHồToolStripMenuItem.Text = "Đồng hồ";
            // 
            // kháchHàngToolStripMenuItem
            // 
            this.kháchHàngToolStripMenuItem.Name = "kháchHàngToolStripMenuItem";
            this.kháchHàngToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.kháchHàngToolStripMenuItem.Text = "Khách Hàng";
            // 
            // nhânViênToolStripMenuItem
            // 
            this.nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            this.nhânViênToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.nhânViênToolStripMenuItem.Text = "Nhân Viên";
            // 
            // tuyếnNướcToolStripMenuItem
            // 
            this.tuyếnNướcToolStripMenuItem.Name = "tuyếnNướcToolStripMenuItem";
            this.tuyếnNướcToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.tuyếnNướcToolStripMenuItem.Text = "Tuyến Nước";
            // 
            // quảnLýKháchHàngToolStripMenuItem
            // 
            this.quảnLýKháchHàngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chỉSốNướcToolStripMenuItem,
            this.hoáĐơnToolStripMenuItem,
            this.thuTiềnToolStripMenuItem,
            this.traCứuToolStripMenuItem});
            this.quảnLýKháchHàngToolStripMenuItem.Name = "quảnLýKháchHàngToolStripMenuItem";
            this.quảnLýKháchHàngToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.quảnLýKháchHàngToolStripMenuItem.Text = "Nghiệp Vụ";
            // 
            // chỉSốNướcToolStripMenuItem
            // 
            this.chỉSốNướcToolStripMenuItem.Name = "chỉSốNướcToolStripMenuItem";
            this.chỉSốNướcToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.chỉSốNướcToolStripMenuItem.Text = "Chỉ số Nước";
            // 
            // hoáĐơnToolStripMenuItem
            // 
            this.hoáĐơnToolStripMenuItem.Name = "hoáĐơnToolStripMenuItem";
            this.hoáĐơnToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.hoáĐơnToolStripMenuItem.Text = "Hoá Đơn";
            // 
            // thuTiềnToolStripMenuItem
            // 
            this.thuTiềnToolStripMenuItem.Name = "thuTiềnToolStripMenuItem";
            this.thuTiềnToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.thuTiềnToolStripMenuItem.Text = "Thu Tiền";
            // 
            // traCứuToolStripMenuItem
            // 
            this.traCứuToolStripMenuItem.Name = "traCứuToolStripMenuItem";
            this.traCứuToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.traCứuToolStripMenuItem.Text = "Tra Cứu";
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            this.báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            this.báoCáoThốngKêToolStripMenuItem.Size = new System.Drawing.Size(123, 20);
            this.báoCáoThốngKêToolStripMenuItem.Text = "Báo Cáo - Thống kê";
            this.báoCáoThốngKêToolStripMenuItem.Click += new System.EventHandler(this.báoCáoThốngKêToolStripMenuItem_Click);
            // 
            // PhienLamViec
            // 
            this.PhienLamViec.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TenNguoiDung});
            this.PhienLamViec.Location = new System.Drawing.Point(0, 428);
            this.PhienLamViec.Name = "PhienLamViec";
            this.PhienLamViec.Size = new System.Drawing.Size(800, 22);
            this.PhienLamViec.TabIndex = 1;
            this.PhienLamViec.Text = "statusStrip1";
            // 
            // TenNguoiDung
            // 
            this.TenNguoiDung.Name = "TenNguoiDung";
            this.TenNguoiDung.Size = new System.Drawing.Size(118, 17);
            this.TenNguoiDung.Text = "toolStripStatusLabel1";
            this.TenNguoiDung.Click += new System.EventHandler(this.toolStripStatusLabel1_Click_1);
            // 
            // pnlMain
            // 
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 24);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(800, 404);
            this.pnlMain.TabIndex = 2;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.PhienLamViec);
            this.Controls.Add(this.Menu);
            this.MainMenuStrip = this.Menu;
            this.Name = "frmMain";
            this.Text = "QUẢN LÝ THU TIỀN NƯỚC-NHÀ MÁY THUỶ ĐIỆN KHÔNG HOÀ BÌNH";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Menu.ResumeLayout(false);
            this.Menu.PerformLayout();
            this.PhienLamViec.ResumeLayout(false);
            this.PhienLamViec.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip Menu;
        private System.Windows.Forms.ToolStripMenuItem thôngTinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýĐịaBànToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýKháchHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đổiMậtKhẩuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýTàiKhoảnPhânQuyềnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cấuHìnhĐơnGiáThuếPhíToolStripMenuItem;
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
        private System.Windows.Forms.StatusStrip PhienLamViec;
        private System.Windows.Forms.ToolStripStatusLabel TenNguoiDung;
        private System.Windows.Forms.Panel pnlMain;
    }
}