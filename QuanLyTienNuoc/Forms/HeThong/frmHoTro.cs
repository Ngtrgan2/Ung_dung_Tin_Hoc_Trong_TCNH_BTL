using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmHoTro : Form
    {
        private DataRow selected;
        private bool Admin { get { return PhienDangNhap.VaiTro == "Admin"; } }
        public frmHoTro()
        {
            InitializeComponent(); HydroScreen.Prepare(this);
            cboType.SelectedIndex = cboStatus.SelectedIndex = 0;
            btnRefresh.Click += (s,e) => Run(Reload);
            btnNew.Click += (s,e) => { grid.ClearSelection(); selected = null; txtTitle.Clear(); txtBody.Clear(); txtObject.Clear(); txtFeedback.Clear(); };
            btnSend.Click += (s,e) => Run(() => { using(var tx = new GiaoDichNghiepVu()) { HoTroNghiepVu.Send(tx,cboType.Text,"",txtObject.Text.Trim(),txtTitle.Text,txtBody.Text); tx.Commit(); } Reload(); });
            btnProcess.Enabled = cboStatus.Enabled = Admin;
            txtFeedback.ReadOnly = !Admin;
            btnProcess.Click += (s,e) => Run(() => {
                if (MessageBox.Show(this,"Cập nhật yêu cầu? Trạng thái Xong sẽ thực hiện nghiệp vụ ghi trên loại yêu cầu trong cùng giao dịch.","Xử lý yêu cầu",MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                using(var tx = new GiaoDichNghiepVu()) { HoTroNghiepVu.Process(tx,selected,cboStatus.Text,txtFeedback.Text); tx.Commit(); } Reload(); });
            grid.SelectionChanged += (s,e) => {
                selected = HydroScreen.Selected(grid); if(selected == null) return;
                txtTitle.Text = Convert.ToString(selected["TieuDe"]); txtBody.Text = Convert.ToString(selected["NoiDung"]); txtObject.Text = Convert.ToString(selected["MaDoiTuong"]);
                string type = Convert.ToString(selected["LoaiYeuCau"]);
                if (!cboType.Items.Contains(type)) cboType.Items.Add(type);
                cboType.SelectedItem = type; txtFeedback.Text = Convert.ToString(selected["PhanHoiXuLy"]);
            };
            btnRead.Click += (s,e) => Run(() => { var r=HydroScreen.Selected(notices); if(r==null)return; using(var tx=new GiaoDichNghiepVu()) { NghiepVuChinh.Require(tx,"Admin","KeToan","GhiChiSo","LanhDao"); tx.Execute("UPDATE ThongBao SET DaDoc=1 WHERE MaThongBao=@p0 AND MaTKNguoiNhan=@p1",r["MaThongBao"],PhienDangNhap.MaTK);tx.Commit(); } Reload(); });
            if(!Admin) tabs.TabPages.Remove(logTab);
            Load += (s,e) => { if(!HydroScreen.IsDesigner) Run(Reload); };
        }
        private void Run(Action action) { try { action(); } catch(Exception ex) { MessageBox.Show(this,ex.Message,"Hỗ trợ nghiệp vụ",MessageBoxButtons.OK,MessageBoxIcon.Warning); } }
        private void Reload()
        {
            using(var tx = new GiaoDichNghiepVu())
            {
                NghiepVuChinh.Require(tx,"Admin","KeToan","GhiChiSo","LanhDao");
                grid.DataSource=tx.Query("SELECT y.*,t.TenDangNhap AS NguoiGui FROM YeuCauHoTro y JOIN TaiKhoan t ON t.MaTK=y.MaTKNguoiGui WHERE @p0=1 OR y.MaTKNguoiGui=@p1 ORDER BY y.NgayTao DESC",Admin,PhienDangNhap.MaTK);
                notices.DataSource=tx.Query("SELECT MaThongBao,TieuDe,NoiDung,DaDoc,NgayTao FROM ThongBao WHERE MaTKNguoiNhan=@p0 ORDER BY NgayTao DESC",PhienDangNhap.MaTK);
                if(Admin) logs.DataSource=tx.Query("SELECT TOP 1000 ThoiGian,NguoiThucHien,HanhDong,TenBang,MaBanGhi,DuLieuCu,DuLieuMoi FROM NhatKyHeThong WHERE ThoiGian>=@p0 AND ThoiGian<@p1 AND (@p2='' OR NguoiThucHien LIKE @p3 OR MaBanGhi LIKE @p3 OR HanhDong LIKE @p3) ORDER BY MaLog DESC",from.Value.Date,to.Value.Date.AddDays(1),txtSearch.Text.Trim(),"%"+txtSearch.Text.Trim()+"%");
            }
            Translate(grid); Translate(notices); Translate(logs);
        }
        private static void Translate(DataGridView g)
        {
            string[] keys={"MaTicket","MaTKNguoiGui","MaTKNguoiXuLy","LoaiYeuCau","LoaiDoiTuong","MaDoiTuong","TieuDe","NoiDung","TrangThai","PhanHoiXuLy","NgayTao","NgayHoanThanh","NguoiGui","MaThongBao","DaDoc","ThoiGian","NguoiThucHien","HanhDong","TenBang","MaBanGhi","DuLieuCu","DuLieuMoi"};
            string[] labels={"Mã ticket","TK gửi","TK xử lý","Loại yêu cầu","Đối tượng","Mã chứng từ","Tiêu đề","Nội dung","Trạng thái","Phản hồi","Ngày tạo","Hoàn thành","Người gửi","Mã thông báo","Đã đọc","Thời gian","Người thực hiện","Thao tác","Bảng","Mã bản ghi","Dữ liệu trước","Dữ liệu sau"};
            for(int i=0;i<keys.Length;i++) if(g.Columns.Contains(keys[i]))g.Columns[keys[i]].HeaderText=labels[i];
        }
    }
}
