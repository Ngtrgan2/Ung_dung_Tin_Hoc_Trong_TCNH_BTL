namespace QuanLyTienNuoc.Forms.HeThong
{
    partial class frmDangNhap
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
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.tlpBrand = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBrandAccent = new System.Windows.Forms.Panel();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandFooter = new System.Windows.Forms.Label();
            this.pnlLoginForm = new System.Windows.Forms.Panel();
            this.tlpLoginForm = new System.Windows.Forms.TableLayoutPanel();
            this.lbltieude = new System.Windows.Forms.Label();
            this.LBLTAIKHOAN = new System.Windows.Forms.Label();
            this.pnlTaiKhoanBox = new System.Windows.Forms.Panel();
            this.txtTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMatkhau = new System.Windows.Forms.Label();
            this.pnlMatKhauBox = new System.Windows.Forms.Panel();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.tlpMain.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.tlpBrand.SuspendLayout();
            this.pnlLoginForm.SuspendLayout();
            this.tlpLoginForm.SuspendLayout();
            this.pnlTaiKhoanBox.SuspendLayout();
            this.pnlMatKhauBox.SuspendLayout();
            this.tlpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.White;
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpMain.Controls.Add(this.pnlBrand, 0, 0);
            this.tlpMain.Controls.Add(this.pnlLoginForm, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(820, 460);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.pnlBrand.Controls.Add(this.tlpBrand);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Padding = new System.Windows.Forms.Padding(32);
            this.pnlBrand.Size = new System.Drawing.Size(344, 460);
            this.pnlBrand.TabIndex = 0;
            // 
            // tlpBrand
            // 
            this.tlpBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.tlpBrand.ColumnCount = 1;
            this.tlpBrand.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBrand.Controls.Add(this.pnlBrandAccent, 0, 0);
            this.tlpBrand.Controls.Add(this.lblBrandTitle, 0, 1);
            this.tlpBrand.Controls.Add(this.lblBrandFooter, 0, 3);
            this.tlpBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBrand.Location = new System.Drawing.Point(32, 32);
            this.tlpBrand.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBrand.Name = "tlpBrand";
            this.tlpBrand.RowCount = 4;
            this.tlpBrand.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrand.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrand.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBrand.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrand.Size = new System.Drawing.Size(280, 396);
            this.tlpBrand.TabIndex = 0;
            // 
            // pnlBrandAccent
            // 
            this.pnlBrandAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.pnlBrandAccent.Location = new System.Drawing.Point(0, 12);
            this.pnlBrandAccent.Margin = new System.Windows.Forms.Padding(0, 12, 0, 22);
            this.pnlBrandAccent.Name = "pnlBrandAccent";
            this.pnlBrandAccent.Size = new System.Drawing.Size(48, 3);
            this.pnlBrandAccent.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(0, 37);
            this.lblBrandTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(228, 56);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Text = "HỆ THỐNG QUẢN LÝ\r\nTHU TIỀN NƯỚC SẠCH";
            // 
            // lblBrandFooter
            // 
            this.lblBrandFooter.AutoSize = true;
            this.lblBrandFooter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this.lblBrandFooter.Location = new System.Drawing.Point(0, 381);
            this.lblBrandFooter.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblBrandFooter.Name = "lblBrandFooter";
            this.lblBrandFooter.Size = new System.Drawing.Size(165, 15);
            this.lblBrandFooter.TabIndex = 3;
            this.lblBrandFooter.Text = "Phiên bản Doanh nghiệp 2026";
            this.lblBrandFooter.Click += new System.EventHandler(this.lblBrandFooter_Click);
            // 
            // pnlLoginForm
            // 
            this.pnlLoginForm.BackColor = System.Drawing.Color.White;
            this.pnlLoginForm.Controls.Add(this.tlpLoginForm);
            this.pnlLoginForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoginForm.Location = new System.Drawing.Point(344, 0);
            this.pnlLoginForm.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLoginForm.Name = "pnlLoginForm";
            this.pnlLoginForm.Padding = new System.Windows.Forms.Padding(40, 44, 40, 44);
            this.pnlLoginForm.Size = new System.Drawing.Size(476, 460);
            this.pnlLoginForm.TabIndex = 1;
            // 
            // tlpLoginForm
            // 
            this.tlpLoginForm.BackColor = System.Drawing.Color.White;
            this.tlpLoginForm.ColumnCount = 1;
            this.tlpLoginForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoginForm.Controls.Add(this.lbltieude, 0, 0);
            this.tlpLoginForm.Controls.Add(this.LBLTAIKHOAN, 0, 2);
            this.tlpLoginForm.Controls.Add(this.pnlTaiKhoanBox, 0, 3);
            this.tlpLoginForm.Controls.Add(this.lblMatkhau, 0, 4);
            this.tlpLoginForm.Controls.Add(this.pnlMatKhauBox, 0, 5);
            this.tlpLoginForm.Controls.Add(this.chkHienMatKhau, 0, 6);
            this.tlpLoginForm.Controls.Add(this.tlpButtons, 0, 7);
            this.tlpLoginForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoginForm.Location = new System.Drawing.Point(40, 44);
            this.tlpLoginForm.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLoginForm.Name = "tlpLoginForm";
            this.tlpLoginForm.RowCount = 9;
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpLoginForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoginForm.Size = new System.Drawing.Size(396, 372);
            this.tlpLoginForm.TabIndex = 0;
            // 
            // lbltieude
            // 
            this.lbltieude.AutoSize = true;
            this.lbltieude.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltieude.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lbltieude.Location = new System.Drawing.Point(0, 0);
            this.lbltieude.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lbltieude.Name = "lbltieude";
            this.lbltieude.Size = new System.Drawing.Size(206, 28);
            this.lbltieude.TabIndex = 0;
            this.lbltieude.Text = "Đăng nhập hệ thống";
            // 
            // LBLTAIKHOAN
            // 
            this.LBLTAIKHOAN.AutoSize = true;
            this.LBLTAIKHOAN.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLTAIKHOAN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.LBLTAIKHOAN.Location = new System.Drawing.Point(0, 34);
            this.LBLTAIKHOAN.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.LBLTAIKHOAN.Name = "LBLTAIKHOAN";
            this.LBLTAIKHOAN.Size = new System.Drawing.Size(99, 17);
            this.LBLTAIKHOAN.TabIndex = 2;
            this.LBLTAIKHOAN.Text = "Tên đăng nhập";
            // 
            // pnlTaiKhoanBox
            // 
            this.pnlTaiKhoanBox.BackColor = System.Drawing.Color.White;
            this.pnlTaiKhoanBox.Controls.Add(this.txtTaiKhoan);
            this.pnlTaiKhoanBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTaiKhoanBox.Location = new System.Drawing.Point(0, 57);
            this.pnlTaiKhoanBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.pnlTaiKhoanBox.Name = "pnlTaiKhoanBox";
            this.pnlTaiKhoanBox.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
            this.pnlTaiKhoanBox.Size = new System.Drawing.Size(396, 36);
            this.pnlTaiKhoanBox.TabIndex = 3;
            // 
            // txtTaiKhoan
            // 
            this.txtTaiKhoan.BackColor = System.Drawing.Color.White;
            this.txtTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTaiKhoan.Location = new System.Drawing.Point(12, 8);
            this.txtTaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.txtTaiKhoan.Name = "txtTaiKhoan";
            this.txtTaiKhoan.Size = new System.Drawing.Size(372, 18);
            this.txtTaiKhoan.TabIndex = 0;
            // 
            // lblMatkhau
            // 
            this.lblMatkhau.AutoSize = true;
            this.lblMatkhau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatkhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatkhau.Location = new System.Drawing.Point(0, 109);
            this.lblMatkhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblMatkhau.Name = "lblMatkhau";
            this.lblMatkhau.Size = new System.Drawing.Size(66, 17);
            this.lblMatkhau.TabIndex = 4;
            this.lblMatkhau.Text = "Mật khẩu";
            // 
            // pnlMatKhauBox
            // 
            this.pnlMatKhauBox.BackColor = System.Drawing.Color.White;
            this.pnlMatKhauBox.Controls.Add(this.txtMatKhau);
            this.pnlMatKhauBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMatKhauBox.Location = new System.Drawing.Point(0, 132);
            this.pnlMatKhauBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlMatKhauBox.Name = "pnlMatKhauBox";
            this.pnlMatKhauBox.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
            this.pnlMatKhauBox.Size = new System.Drawing.Size(396, 36);
            this.pnlMatKhauBox.TabIndex = 5;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BackColor = System.Drawing.Color.White;
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMatKhau.Location = new System.Drawing.Point(12, 8);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(372, 18);
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // chkHienMatKhau
            // 
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkHienMatKhau.Location = new System.Drawing.Point(0, 180);
            this.chkHienMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 24);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(110, 21);
            this.chkHienMatKhau.TabIndex = 6;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            // 
            // tlpButtons
            // 
            this.tlpButtons.ColumnCount = 2;
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpButtons.Controls.Add(this.btnDangNhap, 0, 0);
            this.tlpButtons.Controls.Add(this.btnThoat, 1, 0);
            this.tlpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpButtons.Location = new System.Drawing.Point(0, 225);
            this.tlpButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tlpButtons.Name = "tlpButtons";
            this.tlpButtons.RowCount = 1;
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtons.Size = new System.Drawing.Size(396, 38);
            this.tlpButtons.TabIndex = 7;
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(0, 0);
            this.btnDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(235, 38);
            this.btnDangNhap.TabIndex = 0;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThoat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnThoat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnThoat.Location = new System.Drawing.Point(245, 0);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(0);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(151, 38);
            this.btnThoat.TabIndex = 1;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(820, 460);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống - Quản Lý Thu Tiền Nước Sạch";
            this.Load += new System.EventHandler(this.frmDangNhap_Load);
            this.tlpMain.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.tlpBrand.ResumeLayout(false);
            this.tlpBrand.PerformLayout();
            this.pnlLoginForm.ResumeLayout(false);
            this.tlpLoginForm.ResumeLayout(false);
            this.tlpLoginForm.PerformLayout();
            this.pnlTaiKhoanBox.ResumeLayout(false);
            this.pnlTaiKhoanBox.PerformLayout();
            this.pnlMatKhauBox.ResumeLayout(false);
            this.pnlMatKhauBox.PerformLayout();
            this.tlpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.TableLayoutPanel tlpBrand;
        private System.Windows.Forms.Panel pnlBrandAccent;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandFooter;
        private System.Windows.Forms.Panel pnlLoginForm;
        private System.Windows.Forms.TableLayoutPanel tlpLoginForm;
        private System.Windows.Forms.Label lbltieude;
        private System.Windows.Forms.Label LBLTAIKHOAN;
        private System.Windows.Forms.Panel pnlTaiKhoanBox;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.Label lblMatkhau;
        private System.Windows.Forms.Panel pnlMatKhauBox;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.TableLayoutPanel tlpButtons;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
    }
}
