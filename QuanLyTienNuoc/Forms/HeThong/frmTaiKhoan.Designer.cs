namespace QuanLyTienNuoc.Forms.HeThong
{
    partial class frmTaiKhoan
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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.tlpHeaderTitles = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlPhienBadge = new System.Windows.Forms.Panel();
            this.lblTaiKhoanHienTai = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.tabTaiKhoan = new System.Windows.Forms.TabControl();
            this.tabQuanLyTK = new System.Windows.Forms.TabPage();
            this.tlpQuanLyTK = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFormTK = new System.Windows.Forms.Panel();
            this.tlpFormTK = new System.Windows.Forms.TableLayoutPanel();
            this.tlpFormHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeForm = new System.Windows.Forms.Label();
            this.lblCheDoForm = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhauTK = new System.Windows.Forms.Label();
            this.tlpMatKhauTK = new System.Windows.Forms.TableLayoutPanel();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhauTK = new System.Windows.Forms.CheckBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.lblTrangThaiDuLieu = new System.Windows.Forms.Label();
            this.tlpNutFormTK = new System.Windows.Forms.TableLayoutPanel();
            this.btnTaoTaiKhoan = new System.Windows.Forms.Button();
            this.btnCapNhatPhanQuyen = new System.Windows.Forms.Button();
            this.btnMoKhoaDatLaiMK = new System.Windows.Forms.Button();
            this.btnLamMoiForm = new System.Windows.Forms.Button();
            this.pnlDanhSachTK = new System.Windows.Forms.Panel();
            this.tlpDanhSachTK = new System.Windows.Forms.TableLayoutPanel();
            this.tlpBangHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeBang = new System.Windows.Forms.Label();
            this.lblTongTaiKhoan = new System.Windows.Forms.Label();
            this.tlpLocTK = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocVaiTro = new System.Windows.Forms.Label();
            this.cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this.pnlGridTK = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
            this.tabDoiMatKhau = new System.Windows.Forms.TabPage();
            this.tlpDoiMatKhauOuter = new System.Windows.Forms.TableLayoutPanel();
            this.pnlDoiMatKhau = new System.Windows.Forms.Panel();
            this.tlpDoiMatKhauForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeDoiMK = new System.Windows.Forms.Label();
            this.lblThongTinDoiMK = new System.Windows.Forms.Label();
            this.lblMatKhauHienTai = new System.Windows.Forms.Label();
            this.txtMatKhauHienTai = new System.Windows.Forms.TextBox();
            this.lblMatKhauMoi = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblXacNhanMatKhau = new System.Windows.Forms.Label();
            this.txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhauDoi = new System.Windows.Forms.CheckBox();
            this.tlpNutDoiMK = new System.Windows.Forms.TableLayoutPanel();
            this.btnLuuMatKhauMoi = new System.Windows.Forms.Button();
            this.btnNhapLaiDoiMK = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.tlpHeaderTitles.SuspendLayout();
            this.pnlPhienBadge.SuspendLayout();
            this.tabTaiKhoan.SuspendLayout();
            this.tabQuanLyTK.SuspendLayout();
            this.tlpQuanLyTK.SuspendLayout();
            this.pnlFormTK.SuspendLayout();
            this.tlpFormTK.SuspendLayout();
            this.tlpFormHeader.SuspendLayout();
            this.tlpMatKhauTK.SuspendLayout();
            this.tlpNutFormTK.SuspendLayout();
            this.pnlDanhSachTK.SuspendLayout();
            this.tlpDanhSachTK.SuspendLayout();
            this.tlpBangHeader.SuspendLayout();
            this.tlpLocTK.SuspendLayout();
            this.pnlGridTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.tabDoiMatKhau.SuspendLayout();
            this.tlpDoiMatKhauOuter.SuspendLayout();
            this.pnlDoiMatKhau.SuspendLayout();
            this.tlpDoiMatKhauForm.SuspendLayout();
            this.tlpNutDoiMK.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tabTaiKhoan, 0, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(22, 16, 22, 18);
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1280, 652);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(22, 16);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlHeader.Size = new System.Drawing.Size(1236, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 3;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeader.Controls.Add(this.tlpHeaderTitles, 0, 0);
            this.tlpHeader.Controls.Add(this.pnlPhienBadge, 1, 0);
            this.tlpHeader.Controls.Add(this.btnLamMoi, 2, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(18, 12);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1200, 56);
            this.tlpHeader.TabIndex = 0;
            // 
            // tlpHeaderTitles
            // 
            this.tlpHeaderTitles.ColumnCount = 1;
            this.tlpHeaderTitles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderTitles.Controls.Add(this.lblTieuDe, 0, 0);
            this.tlpHeaderTitles.Controls.Add(this.lblMoTa, 0, 1);
            this.tlpHeaderTitles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderTitles.Location = new System.Drawing.Point(0, 0);
            this.tlpHeaderTitles.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderTitles.Name = "tlpHeaderTitles";
            this.tlpHeaderTitles.RowCount = 2;
            this.tlpHeaderTitles.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHeaderTitles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderTitles.Size = new System.Drawing.Size(879, 56);
            this.tlpHeaderTitles.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 2);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(340, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý tài khoản & Bảo mật đăng nhập";
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMoTa.Location = new System.Drawing.Point(0, 29);
            this.lblMoTa.Margin = new System.Windows.Forms.Padding(0);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(519, 17);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Quản trị danh sách tài khoản nhân sự, phân quyền vai trò truy cập và bảo mật mật " +
    "khẩu";
            // 
            // pnlPhienBadge
            // 
            this.pnlPhienBadge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlPhienBadge.AutoSize = true;
            this.pnlPhienBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.pnlPhienBadge.Controls.Add(this.lblTaiKhoanHienTai);
            this.pnlPhienBadge.Location = new System.Drawing.Point(889, 12);
            this.pnlPhienBadge.Margin = new System.Windows.Forms.Padding(10, 0, 12, 0);
            this.pnlPhienBadge.Name = "pnlPhienBadge";
            this.pnlPhienBadge.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlPhienBadge.Size = new System.Drawing.Size(195, 31);
            this.pnlPhienBadge.TabIndex = 1;
            // 
            // lblTaiKhoanHienTai
            // 
            this.lblTaiKhoanHienTai.AutoSize = true;
            this.lblTaiKhoanHienTai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaiKhoanHienTai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.lblTaiKhoanHienTai.Location = new System.Drawing.Point(12, 8);
            this.lblTaiKhoanHienTai.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaiKhoanHienTai.Name = "lblTaiKhoanHienTai";
            this.lblTaiKhoanHienTai.Size = new System.Drawing.Size(171, 15);
            this.lblTaiKhoanHienTai.TabIndex = 0;
            this.lblTaiKhoanHienTai.Text = "Phiên đăng nhập: Quản trị viên";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnLamMoi.Location = new System.Drawing.Point(1096, 11);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(0);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(104, 34);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // tabTaiKhoan
            // 
            this.tabTaiKhoan.Controls.Add(this.tabQuanLyTK);
            this.tabTaiKhoan.Controls.Add(this.tabDoiMatKhau);
            this.tabTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabTaiKhoan.Location = new System.Drawing.Point(22, 108);
            this.tabTaiKhoan.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.SelectedIndex = 0;
            this.tabTaiKhoan.Size = new System.Drawing.Size(1236, 526);
            this.tabTaiKhoan.TabIndex = 1;
            // 
            // tabQuanLyTK
            // 
            this.tabQuanLyTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabQuanLyTK.Controls.Add(this.tlpQuanLyTK);
            this.tabQuanLyTK.Location = new System.Drawing.Point(4, 26);
            this.tabQuanLyTK.Margin = new System.Windows.Forms.Padding(0);
            this.tabQuanLyTK.Name = "tabQuanLyTK";
            this.tabQuanLyTK.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tabQuanLyTK.Size = new System.Drawing.Size(1228, 496);
            this.tabQuanLyTK.TabIndex = 0;
            this.tabQuanLyTK.Text = "Danh sách tài khoản & Phân quyền";
            // 
            // tlpQuanLyTK
            // 
            this.tlpQuanLyTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tlpQuanLyTK.ColumnCount = 2;
            this.tlpQuanLyTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpQuanLyTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpQuanLyTK.Controls.Add(this.pnlFormTK, 0, 0);
            this.tlpQuanLyTK.Controls.Add(this.pnlDanhSachTK, 1, 0);
            this.tlpQuanLyTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpQuanLyTK.Location = new System.Drawing.Point(0, 10);
            this.tlpQuanLyTK.Margin = new System.Windows.Forms.Padding(0);
            this.tlpQuanLyTK.Name = "tlpQuanLyTK";
            this.tlpQuanLyTK.RowCount = 1;
            this.tlpQuanLyTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpQuanLyTK.Size = new System.Drawing.Size(1228, 486);
            this.tlpQuanLyTK.TabIndex = 0;
            // 
            // pnlFormTK
            // 
            this.pnlFormTK.BackColor = System.Drawing.Color.White;
            this.pnlFormTK.Controls.Add(this.tlpFormTK);
            this.pnlFormTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormTK.Location = new System.Drawing.Point(0, 0);
            this.pnlFormTK.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlFormTK.Name = "pnlFormTK";
            this.pnlFormTK.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.pnlFormTK.Size = new System.Drawing.Size(421, 486);
            this.pnlFormTK.TabIndex = 0;
            // 
            // tlpFormTK
            // 
            this.tlpFormTK.ColumnCount = 1;
            this.tlpFormTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormTK.Controls.Add(this.tlpFormHeader, 0, 0);
            this.tlpFormTK.Controls.Add(this.lblTenDangNhap, 0, 1);
            this.tlpFormTK.Controls.Add(this.txtTenDangNhap, 0, 2);
            this.tlpFormTK.Controls.Add(this.lblMatKhauTK, 0, 3);
            this.tlpFormTK.Controls.Add(this.tlpMatKhauTK, 0, 4);
            this.tlpFormTK.Controls.Add(this.lblVaiTro, 0, 5);
            this.tlpFormTK.Controls.Add(this.cboVaiTro, 0, 6);
            this.tlpFormTK.Controls.Add(this.lblNhanVien, 0, 7);
            this.tlpFormTK.Controls.Add(this.cboNhanVien, 0, 8);
            this.tlpFormTK.Controls.Add(this.chkTrangThai, 0, 9);
            this.tlpFormTK.Controls.Add(this.lblTrangThaiDuLieu, 0, 10);
            this.tlpFormTK.Controls.Add(this.tlpNutFormTK, 0, 11);
            this.tlpFormTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFormTK.Location = new System.Drawing.Point(18, 14);
            this.tlpFormTK.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFormTK.Name = "tlpFormTK";
            this.tlpFormTK.RowCount = 13;
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormTK.Size = new System.Drawing.Size(385, 458);
            this.tlpFormTK.TabIndex = 0;
            // 
            // tlpFormHeader
            // 
            this.tlpFormHeader.ColumnCount = 2;
            this.tlpFormHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFormHeader.Controls.Add(this.lblTieuDeForm, 0, 0);
            this.tlpFormHeader.Controls.Add(this.lblCheDoForm, 1, 0);
            this.tlpFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpFormHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpFormHeader.Name = "tlpFormHeader";
            this.tlpFormHeader.RowCount = 1;
            this.tlpFormHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFormHeader.Size = new System.Drawing.Size(385, 22);
            this.tlpFormHeader.TabIndex = 0;
            // 
            // lblTieuDeForm
            // 
            this.lblTieuDeForm.AutoSize = true;
            this.lblTieuDeForm.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDeForm.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeForm.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDeForm.Name = "lblTieuDeForm";
            this.lblTieuDeForm.Size = new System.Drawing.Size(143, 20);
            this.lblTieuDeForm.TabIndex = 0;
            this.lblTieuDeForm.Text = "Thông tin tài khoản";
            // 
            // lblCheDoForm
            // 
            this.lblCheDoForm.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCheDoForm.AutoSize = true;
            this.lblCheDoForm.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheDoForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblCheDoForm.Location = new System.Drawing.Point(291, 3);
            this.lblCheDoForm.Margin = new System.Windows.Forms.Padding(0);
            this.lblCheDoForm.Name = "lblCheDoForm";
            this.lblCheDoForm.Size = new System.Drawing.Size(94, 15);
            this.lblCheDoForm.TabIndex = 1;
            this.lblCheDoForm.Text = "Chế độ: Tạo mới";
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTenDangNhap.Location = new System.Drawing.Point(0, 34);
            this.lblTenDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(102, 15);
            this.lblTenDangNhap.TabIndex = 1;
            this.lblTenDangNhap.Text = "Tên đăng nhập (*)";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDangNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTenDangNhap.Location = new System.Drawing.Point(0, 53);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtTenDangNhap.MaxLength = 50;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(385, 24);
            this.txtTenDangNhap.TabIndex = 2;
            // 
            // lblMatKhauTK
            // 
            this.lblMatKhauTK.AutoSize = true;
            this.lblMatKhauTK.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhauTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhauTK.Location = new System.Drawing.Point(0, 87);
            this.lblMatKhauTK.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMatKhauTK.Name = "lblMatKhauTK";
            this.lblMatKhauTK.Size = new System.Drawing.Size(173, 15);
            this.lblMatKhauTK.TabIndex = 3;
            this.lblMatKhauTK.Text = "Mật khẩu (tạo mới / đặt lại MK)";
            // 
            // tlpMatKhauTK
            // 
            this.tlpMatKhauTK.ColumnCount = 2;
            this.tlpMatKhauTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMatKhauTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpMatKhauTK.Controls.Add(this.txtMatKhau, 0, 0);
            this.tlpMatKhauTK.Controls.Add(this.chkHienMatKhauTK, 1, 0);
            this.tlpMatKhauTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpMatKhauTK.Location = new System.Drawing.Point(0, 106);
            this.tlpMatKhauTK.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpMatKhauTK.Name = "tlpMatKhauTK";
            this.tlpMatKhauTK.RowCount = 1;
            this.tlpMatKhauTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMatKhauTK.Size = new System.Drawing.Size(385, 25);
            this.tlpMatKhauTK.TabIndex = 4;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMatKhau.Location = new System.Drawing.Point(0, 0);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(326, 24);
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // chkHienMatKhauTK
            // 
            this.chkHienMatKhauTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkHienMatKhauTK.AutoSize = true;
            this.chkHienMatKhauTK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhauTK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhauTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkHienMatKhauTK.Location = new System.Drawing.Point(334, 3);
            this.chkHienMatKhauTK.Margin = new System.Windows.Forms.Padding(0);
            this.chkHienMatKhauTK.Name = "chkHienMatKhauTK";
            this.chkHienMatKhauTK.Size = new System.Drawing.Size(51, 19);
            this.chkHienMatKhauTK.TabIndex = 1;
            this.chkHienMatKhauTK.Text = "Hiện";
            this.chkHienMatKhauTK.UseVisualStyleBackColor = true;
            this.chkHienMatKhauTK.CheckedChanged += new System.EventHandler(this.chkHienMatKhauTK_CheckedChanged);
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblVaiTro.Location = new System.Drawing.Point(0, 141);
            this.lblVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(123, 15);
            this.lblVaiTro.TabIndex = 5;
            this.lblVaiTro.Text = "Vai trò phân quyền (*)";
            // 
            // cboVaiTro
            // 
            this.cboVaiTro.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Items.AddRange(new object[] {
            "Admin",
            "GhiChiSo",
            "KeToan",
            "LanhDao"});
            this.cboVaiTro.Location = new System.Drawing.Point(0, 160);
            this.cboVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Size = new System.Drawing.Size(385, 25);
            this.cboVaiTro.TabIndex = 6;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNhanVien.Location = new System.Drawing.Point(0, 195);
            this.lblNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(102, 15);
            this.lblNhanVien.TabIndex = 7;
            this.lblNhanVien.Text = "Nhân viên liên kết";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(0, 214);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(385, 25);
            this.cboNhanVien.TabIndex = 8;
            // 
            // chkTrangThai
            // 
            this.chkTrangThai.AutoSize = true;
            this.chkTrangThai.Checked = true;
            this.chkTrangThai.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTrangThai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkTrangThai.Location = new System.Drawing.Point(0, 249);
            this.chkTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.Size = new System.Drawing.Size(292, 21);
            this.chkTrangThai.TabIndex = 9;
            this.chkTrangThai.Text = "Hoạt động (cho phép đăng nhập hệ thống)";
            this.chkTrangThai.UseVisualStyleBackColor = true;
            // 
            // lblTrangThaiDuLieu
            // 
            this.lblTrangThaiDuLieu.AutoSize = true;
            this.lblTrangThaiDuLieu.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThaiDuLieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTrangThaiDuLieu.Location = new System.Drawing.Point(0, 280);
            this.lblTrangThaiDuLieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblTrangThaiDuLieu.MaximumSize = new System.Drawing.Size(385, 0);
            this.lblTrangThaiDuLieu.Name = "lblTrangThaiDuLieu";
            this.lblTrangThaiDuLieu.Size = new System.Drawing.Size(359, 15);
            this.lblTrangThaiDuLieu.TabIndex = 10;
            this.lblTrangThaiDuLieu.Text = "Mỗi nhân viên chỉ gắn tối đa 1 tài khoản đang hoạt động cùng lúc.";
            // 
            // tlpNutFormTK
            // 
            this.tlpNutFormTK.ColumnCount = 2;
            this.tlpNutFormTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNutFormTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNutFormTK.Controls.Add(this.btnTaoTaiKhoan, 0, 0);
            this.tlpNutFormTK.Controls.Add(this.btnCapNhatPhanQuyen, 1, 0);
            this.tlpNutFormTK.Controls.Add(this.btnMoKhoaDatLaiMK, 0, 1);
            this.tlpNutFormTK.Controls.Add(this.btnLamMoiForm, 1, 1);
            this.tlpNutFormTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutFormTK.Location = new System.Drawing.Point(0, 307);
            this.tlpNutFormTK.Margin = new System.Windows.Forms.Padding(0);
            this.tlpNutFormTK.Name = "tlpNutFormTK";
            this.tlpNutFormTK.RowCount = 2;
            this.tlpNutFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNutFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNutFormTK.Size = new System.Drawing.Size(385, 80);
            this.tlpNutFormTK.TabIndex = 11;
            // 
            // btnTaoTaiKhoan
            // 
            this.btnTaoTaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnTaoTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaoTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTaoTaiKhoan.FlatAppearance.BorderSize = 0;
            this.btnTaoTaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnTaoTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoTaiKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btnTaoTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.btnTaoTaiKhoan.Margin = new System.Windows.Forms.Padding(0, 0, 5, 6);
            this.btnTaoTaiKhoan.Name = "btnTaoTaiKhoan";
            this.btnTaoTaiKhoan.Size = new System.Drawing.Size(187, 34);
            this.btnTaoTaiKhoan.TabIndex = 0;
            this.btnTaoTaiKhoan.Text = "Tạo tài khoản";
            this.btnTaoTaiKhoan.UseVisualStyleBackColor = false;
            this.btnTaoTaiKhoan.Click += new System.EventHandler(this.btnTaoTaiKhoan_Click);
            // 
            // btnCapNhatPhanQuyen
            // 
            this.btnCapNhatPhanQuyen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnCapNhatPhanQuyen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatPhanQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCapNhatPhanQuyen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCapNhatPhanQuyen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnCapNhatPhanQuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatPhanQuyen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatPhanQuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnCapNhatPhanQuyen.Location = new System.Drawing.Point(197, 0);
            this.btnCapNhatPhanQuyen.Margin = new System.Windows.Forms.Padding(5, 0, 0, 6);
            this.btnCapNhatPhanQuyen.Name = "btnCapNhatPhanQuyen";
            this.btnCapNhatPhanQuyen.Size = new System.Drawing.Size(188, 34);
            this.btnCapNhatPhanQuyen.TabIndex = 1;
            this.btnCapNhatPhanQuyen.Text = "Cập nhật phân quyền";
            this.btnCapNhatPhanQuyen.UseVisualStyleBackColor = false;
            this.btnCapNhatPhanQuyen.Click += new System.EventHandler(this.btnCapNhatPhanQuyen_Click);
            // 
            // btnMoKhoaDatLaiMK
            // 
            this.btnMoKhoaDatLaiMK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnMoKhoaDatLaiMK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoKhoaDatLaiMK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoKhoaDatLaiMK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnMoKhoaDatLaiMK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnMoKhoaDatLaiMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKhoaDatLaiMK.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoKhoaDatLaiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnMoKhoaDatLaiMK.Location = new System.Drawing.Point(0, 40);
            this.btnMoKhoaDatLaiMK.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnMoKhoaDatLaiMK.Name = "btnMoKhoaDatLaiMK";
            this.btnMoKhoaDatLaiMK.Size = new System.Drawing.Size(187, 40);
            this.btnMoKhoaDatLaiMK.TabIndex = 2;
            this.btnMoKhoaDatLaiMK.Text = "Mở khóa / Đặt lại MK";
            this.btnMoKhoaDatLaiMK.UseVisualStyleBackColor = false;
            this.btnMoKhoaDatLaiMK.Click += new System.EventHandler(this.btnMoKhoaDatLaiMK_Click);
            // 
            // btnLamMoiForm
            // 
            this.btnLamMoiForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnLamMoiForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLamMoiForm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLamMoiForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnLamMoiForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoiForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnLamMoiForm.Location = new System.Drawing.Point(197, 40);
            this.btnLamMoiForm.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnLamMoiForm.Name = "btnLamMoiForm";
            this.btnLamMoiForm.Size = new System.Drawing.Size(188, 40);
            this.btnLamMoiForm.TabIndex = 3;
            this.btnLamMoiForm.Text = "Làm mới form";
            this.btnLamMoiForm.UseVisualStyleBackColor = false;
            this.btnLamMoiForm.Click += new System.EventHandler(this.btnLamMoiForm_Click);
            // 
            // pnlDanhSachTK
            // 
            this.pnlDanhSachTK.BackColor = System.Drawing.Color.White;
            this.pnlDanhSachTK.Controls.Add(this.tlpDanhSachTK);
            this.pnlDanhSachTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSachTK.Location = new System.Drawing.Point(437, 0);
            this.pnlDanhSachTK.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlDanhSachTK.Name = "pnlDanhSachTK";
            this.pnlDanhSachTK.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.pnlDanhSachTK.Size = new System.Drawing.Size(791, 486);
            this.pnlDanhSachTK.TabIndex = 1;
            // 
            // tlpDanhSachTK
            // 
            this.tlpDanhSachTK.ColumnCount = 1;
            this.tlpDanhSachTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDanhSachTK.Controls.Add(this.tlpBangHeader, 0, 0);
            this.tlpDanhSachTK.Controls.Add(this.tlpLocTK, 0, 1);
            this.tlpDanhSachTK.Controls.Add(this.pnlGridTK, 0, 2);
            this.tlpDanhSachTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDanhSachTK.Location = new System.Drawing.Point(18, 14);
            this.tlpDanhSachTK.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDanhSachTK.Name = "tlpDanhSachTK";
            this.tlpDanhSachTK.RowCount = 3;
            this.tlpDanhSachTK.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDanhSachTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpDanhSachTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDanhSachTK.Size = new System.Drawing.Size(755, 458);
            this.tlpDanhSachTK.TabIndex = 0;
            // 
            // tlpBangHeader
            // 
            this.tlpBangHeader.ColumnCount = 2;
            this.tlpBangHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBangHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBangHeader.Controls.Add(this.lblTieuDeBang, 0, 0);
            this.tlpBangHeader.Controls.Add(this.lblTongTaiKhoan, 1, 0);
            this.tlpBangHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpBangHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpBangHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlpBangHeader.Name = "tlpBangHeader";
            this.tlpBangHeader.RowCount = 1;
            this.tlpBangHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBangHeader.Size = new System.Drawing.Size(755, 22);
            this.tlpBangHeader.TabIndex = 0;
            // 
            // lblTieuDeBang
            // 
            this.lblTieuDeBang.AutoSize = true;
            this.lblTieuDeBang.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeBang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDeBang.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeBang.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDeBang.Name = "lblTieuDeBang";
            this.lblTieuDeBang.Size = new System.Drawing.Size(214, 20);
            this.lblTieuDeBang.TabIndex = 0;
            this.lblTieuDeBang.Text = "Danh sách tài khoản hệ thống";
            // 
            // lblTongTaiKhoan
            // 
            this.lblTongTaiKhoan.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTongTaiKhoan.AutoSize = true;
            this.lblTongTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTongTaiKhoan.Location = new System.Drawing.Point(690, 3);
            this.lblTongTaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.lblTongTaiKhoan.Name = "lblTongTaiKhoan";
            this.lblTongTaiKhoan.Size = new System.Drawing.Size(65, 15);
            this.lblTongTaiKhoan.TabIndex = 1;
            this.lblTongTaiKhoan.Text = "0 tài khoản";
            // 
            // tlpLocTK
            // 
            this.tlpLocTK.ColumnCount = 4;
            this.tlpLocTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpLocTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpLocTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpLocTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpLocTK.Controls.Add(this.lblTimKiem, 0, 0);
            this.tlpLocTK.Controls.Add(this.txtTimKiem, 1, 0);
            this.tlpLocTK.Controls.Add(this.lblLocVaiTro, 2, 0);
            this.tlpLocTK.Controls.Add(this.cboLocVaiTro, 3, 0);
            this.tlpLocTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLocTK.Location = new System.Drawing.Point(0, 30);
            this.tlpLocTK.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlpLocTK.Name = "tlpLocTK";
            this.tlpLocTK.RowCount = 1;
            this.tlpLocTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLocTK.Size = new System.Drawing.Size(755, 30);
            this.tlpLocTK.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTimKiem.Location = new System.Drawing.Point(0, 7);
            this.lblTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(60, 15);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTimKiem.Location = new System.Drawing.Point(68, 3);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(377, 24);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblLocVaiTro
            // 
            this.lblLocVaiTro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLocVaiTro.AutoSize = true;
            this.lblLocVaiTro.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLocVaiTro.Location = new System.Drawing.Point(461, 7);
            this.lblLocVaiTro.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblLocVaiTro.Name = "lblLocVaiTro";
            this.lblLocVaiTro.Size = new System.Drawing.Size(44, 15);
            this.lblLocVaiTro.TabIndex = 2;
            this.lblLocVaiTro.Text = "Vai trò:";
            // 
            // cboLocVaiTro
            // 
            this.cboLocVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLocVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboLocVaiTro.FormattingEnabled = true;
            this.cboLocVaiTro.Items.AddRange(new object[] {
            "Tất cả vai trò",
            "Admin",
            "GhiChiSo",
            "KeToan",
            "LanhDao"});
            this.cboLocVaiTro.Location = new System.Drawing.Point(513, 2);
            this.cboLocVaiTro.Margin = new System.Windows.Forms.Padding(0);
            this.cboLocVaiTro.Name = "cboLocVaiTro";
            this.cboLocVaiTro.Size = new System.Drawing.Size(242, 23);
            this.cboLocVaiTro.TabIndex = 3;
            this.cboLocVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboLocVaiTro_SelectedIndexChanged);
            // 
            // pnlGridTK
            // 
            this.pnlGridTK.BackColor = System.Drawing.Color.White;
            this.pnlGridTK.Controls.Add(this.dgvTaiKhoan);
            this.pnlGridTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridTK.Location = new System.Drawing.Point(0, 68);
            this.pnlGridTK.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGridTK.Name = "pnlGridTK";
            this.pnlGridTK.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridTK.Size = new System.Drawing.Size(755, 390);
            this.pnlGridTK.TabIndex = 2;
            // 
            // dgvTaiKhoan
            // 
            this.dgvTaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.Location = new System.Drawing.Point(1, 1);
            this.dgvTaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.Size = new System.Drawing.Size(753, 388);
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);
            this.dgvTaiKhoan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTaiKhoan_CellFormatting);
            // 
            // tabDoiMatKhau
            // 
            this.tabDoiMatKhau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabDoiMatKhau.Controls.Add(this.tlpDoiMatKhauOuter);
            this.tabDoiMatKhau.Location = new System.Drawing.Point(4, 26);
            this.tabDoiMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.tabDoiMatKhau.Name = "tabDoiMatKhau";
            this.tabDoiMatKhau.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.tabDoiMatKhau.Size = new System.Drawing.Size(1228, 496);
            this.tabDoiMatKhau.TabIndex = 1;
            this.tabDoiMatKhau.Text = "Đổi mật khẩu cá nhân";
            // 
            // tlpDoiMatKhauOuter
            // 
            this.tlpDoiMatKhauOuter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tlpDoiMatKhauOuter.ColumnCount = 3;
            this.tlpDoiMatKhauOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDoiMatKhauOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 560F));
            this.tlpDoiMatKhauOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDoiMatKhauOuter.Controls.Add(this.pnlDoiMatKhau, 1, 0);
            this.tlpDoiMatKhauOuter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDoiMatKhauOuter.Location = new System.Drawing.Point(0, 14);
            this.tlpDoiMatKhauOuter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDoiMatKhauOuter.Name = "tlpDoiMatKhauOuter";
            this.tlpDoiMatKhauOuter.RowCount = 2;
            this.tlpDoiMatKhauOuter.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDoiMatKhauOuter.Size = new System.Drawing.Size(1228, 482);
            this.tlpDoiMatKhauOuter.TabIndex = 0;
            // 
            // pnlDoiMatKhau
            // 
            this.pnlDoiMatKhau.AutoSize = true;
            this.pnlDoiMatKhau.BackColor = System.Drawing.Color.White;
            this.pnlDoiMatKhau.Controls.Add(this.tlpDoiMatKhauForm);
            this.pnlDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDoiMatKhau.Location = new System.Drawing.Point(334, 0);
            this.pnlDoiMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDoiMatKhau.Name = "pnlDoiMatKhau";
            this.pnlDoiMatKhau.Padding = new System.Windows.Forms.Padding(28, 22, 28, 24);
            this.pnlDoiMatKhau.Size = new System.Drawing.Size(560, 350);
            this.pnlDoiMatKhau.TabIndex = 0;
            // 
            // tlpDoiMatKhauForm
            // 
            this.tlpDoiMatKhauForm.AutoSize = true;
            this.tlpDoiMatKhauForm.ColumnCount = 1;
            this.tlpDoiMatKhauForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDoiMatKhauForm.Controls.Add(this.lblTieuDeDoiMK, 0, 0);
            this.tlpDoiMatKhauForm.Controls.Add(this.lblThongTinDoiMK, 0, 1);
            this.tlpDoiMatKhauForm.Controls.Add(this.lblMatKhauHienTai, 0, 2);
            this.tlpDoiMatKhauForm.Controls.Add(this.txtMatKhauHienTai, 0, 3);
            this.tlpDoiMatKhauForm.Controls.Add(this.lblMatKhauMoi, 0, 4);
            this.tlpDoiMatKhauForm.Controls.Add(this.txtMatKhauMoi, 0, 5);
            this.tlpDoiMatKhauForm.Controls.Add(this.lblXacNhanMatKhau, 0, 6);
            this.tlpDoiMatKhauForm.Controls.Add(this.txtXacNhanMatKhau, 0, 7);
            this.tlpDoiMatKhauForm.Controls.Add(this.chkHienMatKhauDoi, 0, 8);
            this.tlpDoiMatKhauForm.Controls.Add(this.tlpNutDoiMK, 0, 9);
            this.tlpDoiMatKhauForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDoiMatKhauForm.Location = new System.Drawing.Point(28, 22);
            this.tlpDoiMatKhauForm.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDoiMatKhauForm.Name = "tlpDoiMatKhauForm";
            this.tlpDoiMatKhauForm.RowCount = 10;
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpDoiMatKhauForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpDoiMatKhauForm.Size = new System.Drawing.Size(504, 304);
            this.tlpDoiMatKhauForm.TabIndex = 0;
            // 
            // lblTieuDeDoiMK
            // 
            this.lblTieuDeDoiMK.AutoSize = true;
            this.lblTieuDeDoiMK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDeDoiMK.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeDoiMK.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTieuDeDoiMK.Name = "lblTieuDeDoiMK";
            this.lblTieuDeDoiMK.Size = new System.Drawing.Size(263, 21);
            this.lblTieuDeDoiMK.TabIndex = 0;
            this.lblTieuDeDoiMK.Text = "Đổi mật khẩu đăng nhập cá nhân";
            // 
            // lblThongTinDoiMK
            // 
            this.lblThongTinDoiMK.AutoSize = true;
            this.lblThongTinDoiMK.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblThongTinDoiMK.Location = new System.Drawing.Point(0, 25);
            this.lblThongTinDoiMK.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.lblThongTinDoiMK.MaximumSize = new System.Drawing.Size(504, 0);
            this.lblThongTinDoiMK.Name = "lblThongTinDoiMK";
            this.lblThongTinDoiMK.Size = new System.Drawing.Size(495, 17);
            this.lblThongTinDoiMK.TabIndex = 1;
            this.lblThongTinDoiMK.Text = "Cập nhật mật khẩu mới chuẩn băm PBKDF2-SHA256 cho tài khoản đang đăng nhập.";
            // 
            // lblMatKhauHienTai
            // 
            this.lblMatKhauHienTai.AutoSize = true;
            this.lblMatKhauHienTai.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhauHienTai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhauHienTai.Location = new System.Drawing.Point(0, 58);
            this.lblMatKhauHienTai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblMatKhauHienTai.Name = "lblMatKhauHienTai";
            this.lblMatKhauHienTai.Size = new System.Drawing.Size(115, 15);
            this.lblMatKhauHienTai.TabIndex = 2;
            this.lblMatKhauHienTai.Text = "Mật khẩu hiện tại (*)";
            // 
            // txtMatKhauHienTai
            // 
            this.txtMatKhauHienTai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhauHienTai.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMatKhauHienTai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhauHienTai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMatKhauHienTai.Location = new System.Drawing.Point(0, 78);
            this.txtMatKhauHienTai.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtMatKhauHienTai.MaxLength = 100;
            this.txtMatKhauHienTai.Name = "txtMatKhauHienTai";
            this.txtMatKhauHienTai.Size = new System.Drawing.Size(504, 25);
            this.txtMatKhauHienTai.TabIndex = 3;
            this.txtMatKhauHienTai.UseSystemPasswordChar = true;
            // 
            // lblMatKhauMoi
            // 
            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhauMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhauMoi.Location = new System.Drawing.Point(0, 115);
            this.lblMatKhauMoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(191, 15);
            this.lblMatKhauMoi.TabIndex = 4;
            this.lblMatKhauMoi.Text = "Mật khẩu mới (tối thiểu 6 ký tự) (*)";
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhauMoi.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhauMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMatKhauMoi.Location = new System.Drawing.Point(0, 135);
            this.txtMatKhauMoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtMatKhauMoi.MaxLength = 100;
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(504, 25);
            this.txtMatKhauMoi.TabIndex = 5;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            // 
            // lblXacNhanMatKhau
            // 
            this.lblXacNhanMatKhau.AutoSize = true;
            this.lblXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXacNhanMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblXacNhanMatKhau.Location = new System.Drawing.Point(0, 172);
            this.lblXacNhanMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            this.lblXacNhanMatKhau.Size = new System.Drawing.Size(149, 15);
            this.lblXacNhanMatKhau.TabIndex = 6;
            this.lblXacNhanMatKhau.Text = "Xác nhận mật khẩu mới (*)";
            // 
            // txtXacNhanMatKhau
            // 
            this.txtXacNhanMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtXacNhanMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXacNhanMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtXacNhanMatKhau.Location = new System.Drawing.Point(0, 192);
            this.txtXacNhanMatKhau.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtXacNhanMatKhau.MaxLength = 100;
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new System.Drawing.Size(504, 25);
            this.txtXacNhanMatKhau.TabIndex = 7;
            this.txtXacNhanMatKhau.UseSystemPasswordChar = true;
            // 
            // chkHienMatKhauDoi
            // 
            this.chkHienMatKhauDoi.AutoSize = true;
            this.chkHienMatKhauDoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhauDoi.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhauDoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.chkHienMatKhauDoi.Location = new System.Drawing.Point(0, 229);
            this.chkHienMatKhauDoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.chkHienMatKhauDoi.Name = "chkHienMatKhauDoi";
            this.chkHienMatKhauDoi.Size = new System.Drawing.Size(110, 21);
            this.chkHienMatKhauDoi.TabIndex = 8;
            this.chkHienMatKhauDoi.Text = "Hiện mật khẩu";
            this.chkHienMatKhauDoi.UseVisualStyleBackColor = true;
            this.chkHienMatKhauDoi.CheckedChanged += new System.EventHandler(this.chkHienMatKhauDoi_CheckedChanged);
            // 
            // tlpNutDoiMK
            // 
            this.tlpNutDoiMK.ColumnCount = 3;
            this.tlpNutDoiMK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
            this.tlpNutDoiMK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpNutDoiMK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutDoiMK.Controls.Add(this.btnLuuMatKhauMoi, 0, 0);
            this.tlpNutDoiMK.Controls.Add(this.btnNhapLaiDoiMK, 1, 0);
            this.tlpNutDoiMK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutDoiMK.Location = new System.Drawing.Point(0, 268);
            this.tlpNutDoiMK.Margin = new System.Windows.Forms.Padding(0);
            this.tlpNutDoiMK.Name = "tlpNutDoiMK";
            this.tlpNutDoiMK.RowCount = 1;
            this.tlpNutDoiMK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutDoiMK.Size = new System.Drawing.Size(504, 36);
            this.tlpNutDoiMK.TabIndex = 9;
            // 
            // btnLuuMatKhauMoi
            // 
            this.btnLuuMatKhauMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.btnLuuMatKhauMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuMatKhauMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuMatKhauMoi.FlatAppearance.BorderSize = 0;
            this.btnLuuMatKhauMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(89)))), ((int)(((byte)(133)))));
            this.btnLuuMatKhauMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuMatKhauMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuMatKhauMoi.ForeColor = System.Drawing.Color.White;
            this.btnLuuMatKhauMoi.Location = new System.Drawing.Point(0, 0);
            this.btnLuuMatKhauMoi.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnLuuMatKhauMoi.Name = "btnLuuMatKhauMoi";
            this.btnLuuMatKhauMoi.Size = new System.Drawing.Size(175, 36);
            this.btnLuuMatKhauMoi.TabIndex = 0;
            this.btnLuuMatKhauMoi.Text = "Lưu mật khẩu mới";
            this.btnLuuMatKhauMoi.UseVisualStyleBackColor = false;
            this.btnLuuMatKhauMoi.Click += new System.EventHandler(this.btnLuuMatKhauMoi_Click);
            // 
            // btnNhapLaiDoiMK
            // 
            this.btnNhapLaiDoiMK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnNhapLaiDoiMK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapLaiDoiMK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapLaiDoiMK.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNhapLaiDoiMK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.btnNhapLaiDoiMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapLaiDoiMK.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhapLaiDoiMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(66)))));
            this.btnNhapLaiDoiMK.Location = new System.Drawing.Point(185, 0);
            this.btnNhapLaiDoiMK.Margin = new System.Windows.Forms.Padding(0);
            this.btnNhapLaiDoiMK.Name = "btnNhapLaiDoiMK";
            this.btnNhapLaiDoiMK.Size = new System.Drawing.Size(120, 36);
            this.btnNhapLaiDoiMK.TabIndex = 1;
            this.btnNhapLaiDoiMK.Text = "Nhập lại";
            this.btnNhapLaiDoiMK.UseVisualStyleBackColor = false;
            this.btnNhapLaiDoiMK.Click += new System.EventHandler(this.btnNhapLaiDoiMK_Click);
            // 
            // frmTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1280, 652);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTaiKhoan";
            this.Text = "Quản lý tài khoản & Bảo mật đăng nhập";
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.tlpHeaderTitles.ResumeLayout(false);
            this.tlpHeaderTitles.PerformLayout();
            this.pnlPhienBadge.ResumeLayout(false);
            this.pnlPhienBadge.PerformLayout();
            this.tabTaiKhoan.ResumeLayout(false);
            this.tabQuanLyTK.ResumeLayout(false);
            this.tlpQuanLyTK.ResumeLayout(false);
            this.pnlFormTK.ResumeLayout(false);
            this.tlpFormTK.ResumeLayout(false);
            this.tlpFormTK.PerformLayout();
            this.tlpFormHeader.ResumeLayout(false);
            this.tlpFormHeader.PerformLayout();
            this.tlpMatKhauTK.ResumeLayout(false);
            this.tlpMatKhauTK.PerformLayout();
            this.tlpNutFormTK.ResumeLayout(false);
            this.pnlDanhSachTK.ResumeLayout(false);
            this.tlpDanhSachTK.ResumeLayout(false);
            this.tlpBangHeader.ResumeLayout(false);
            this.tlpBangHeader.PerformLayout();
            this.tlpLocTK.ResumeLayout(false);
            this.tlpLocTK.PerformLayout();
            this.pnlGridTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.tabDoiMatKhau.ResumeLayout(false);
            this.tlpDoiMatKhauOuter.ResumeLayout(false);
            this.tlpDoiMatKhauOuter.PerformLayout();
            this.pnlDoiMatKhau.ResumeLayout(false);
            this.pnlDoiMatKhau.PerformLayout();
            this.tlpDoiMatKhauForm.ResumeLayout(false);
            this.tlpDoiMatKhauForm.PerformLayout();
            this.tlpNutDoiMK.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeaderTitles;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Panel pnlPhienBadge;
        private System.Windows.Forms.Label lblTaiKhoanHienTai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.TabControl tabTaiKhoan;
        private System.Windows.Forms.TabPage tabQuanLyTK;
        private System.Windows.Forms.TableLayoutPanel tlpQuanLyTK;
        private System.Windows.Forms.Panel pnlFormTK;
        private System.Windows.Forms.TableLayoutPanel tlpFormTK;
        private System.Windows.Forms.TableLayoutPanel tlpFormHeader;
        private System.Windows.Forms.Label lblTieuDeForm;
        private System.Windows.Forms.Label lblCheDoForm;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhauTK;
        private System.Windows.Forms.TableLayoutPanel tlpMatKhauTK;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhauTK;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.Label lblTrangThaiDuLieu;
        private System.Windows.Forms.TableLayoutPanel tlpNutFormTK;
        private System.Windows.Forms.Button btnTaoTaiKhoan;
        private System.Windows.Forms.Button btnCapNhatPhanQuyen;
        private System.Windows.Forms.Button btnMoKhoaDatLaiMK;
        private System.Windows.Forms.Button btnLamMoiForm;
        private System.Windows.Forms.Panel pnlDanhSachTK;
        private System.Windows.Forms.TableLayoutPanel tlpDanhSachTK;
        private System.Windows.Forms.TableLayoutPanel tlpBangHeader;
        private System.Windows.Forms.Label lblTieuDeBang;
        private System.Windows.Forms.Label lblTongTaiKhoan;
        private System.Windows.Forms.TableLayoutPanel tlpLocTK;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocVaiTro;
        private System.Windows.Forms.ComboBox cboLocVaiTro;
        private System.Windows.Forms.Panel pnlGridTK;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;
        private System.Windows.Forms.TabPage tabDoiMatKhau;
        private System.Windows.Forms.TableLayoutPanel tlpDoiMatKhauOuter;
        private System.Windows.Forms.Panel pnlDoiMatKhau;
        private System.Windows.Forms.TableLayoutPanel tlpDoiMatKhauForm;
        private System.Windows.Forms.Label lblTieuDeDoiMK;
        private System.Windows.Forms.Label lblThongTinDoiMK;
        private System.Windows.Forms.Label lblMatKhauHienTai;
        private System.Windows.Forms.TextBox txtMatKhauHienTai;
        private System.Windows.Forms.Label lblMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label lblXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhauDoi;
        private System.Windows.Forms.TableLayoutPanel tlpNutDoiMK;
        private System.Windows.Forms.Button btnLuuMatKhauMoi;
        private System.Windows.Forms.Button btnNhapLaiDoiMK;
    }
}
