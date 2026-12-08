using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.HeThong
{
    public partial class frmCauHinhGia : Form
    {
        private bool loading = true;
        private int dotId, bacId;
        private bool draft, connected;
        private DataTable tiers, taxes;
        private bool CanEdit { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "KeToan"; } }
        private bool CanApprove { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "LanhDao"; } }
        public frmCauHinhGia()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this);
            HydroTheme.StyleTabControl(tabCauHinhGia);
            foreach (var p in new[] { pnlHeader, pnlDotBangGia, pnlFormBacThang, pnlBangBacThang, pnlFormThuePhi, pnlBangThuePhi }) p.Paint += HydroTheme.PaintCard;
            pnlBadgeDotGia.Paint += HydroTheme.PaintBadge;
            pnlGridBacThang.Paint += HydroTheme.PaintGridFrame;
            pnlGridThuePhi.Paint += HydroTheme.PaintGridFrame;
            ConfigureGrid(dgvBacThang, new[] { "TenLoaiKH", "BacThu", "TenBac", "TuM3", "DenM3", "DinhMucM3", "DonGia" },
                new[] { "Đối tượng giá", "Bậc", "Tên bậc", "Từ m³", "Đến m³", "Định mức m³", "Đơn giá (₫/m³)" });
            ConfigureGrid(dgvThuePhi, new[] { "TenLoaiKH", "TyLeVAT", "TyLePhiBVMT", "GhiChu" },
                new[] { "Đối tượng giá", "VAT (%)", "Phí BVMT (%)", "Ghi chú" });
            lblGhiChuBac.Text = "Chỉ sửa đợt nháp. Định mức 0 = không áp dụng.";
            txtTenDotGia.MaxLength = 150; txtTenBac.MaxLength = 100; txtGhiChuThue.MaxLength = 255;
            numTyLeVAT.Maximum = numTyLeBVMT.Maximum = 100;
            numTyLeVAT.DecimalPlaces = numTyLeBVMT.DecimalPlaces = 2;
            loading = false;
        }
        private static void ConfigureGrid(DataGridView grid, string[] fields, string[] titles)
        {
            HydroTheme.FormatDataGridView(grid); grid.AutoGenerateColumns = false; grid.Columns.Clear();
            for (int i = 0; i < fields.Length; i++)
            {
                var col = new DataGridViewTextBoxColumn { Name = fields[i], DataPropertyName = fields[i], HeaderText = titles[i], AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 65, FillWeight = fields[i] == "TenBac" ? 150 : fields[i] == "TenLoaiKH" ? 130 : fields[i] == "DonGia" ? 115 : 65 };
                if (fields[i] != "TenLoaiKH" && fields[i] != "TenBac" && fields[i] != "GhiChu")
                { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; col.DefaultCellStyle.Format = fields[i].StartsWith("TyLe") ? "N2" : "N0"; col.DefaultCellStyle.FormatProvider = HydroTheme.ViCulture; }
                col.DefaultCellStyle.NullValue = "—"; grid.Columns.Add(col);
            }
        }
        private static void Bind(ComboBox box, DataTable table, string value, string display)
        { box.DataSource = table.Copy(); box.ValueMember = value; box.DisplayMember = display; }
        private void Run(Action work)
        {
            try { work(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Cấu hình giá", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void Reload(int selected = 0)
        {
            loading = true;
            try
            {
                var db = new KetNoi();
                var types = db.ExecuteQuery("SELECT MaLoaiKH,TenLoaiKH,LaLuyTien FROM LoaiKhachHang ORDER BY MaLoaiKH");
                Bind(cboLoaiKH, types, "MaLoaiKH", "TenLoaiKH"); Bind(cboLoaiKHThue, types, "MaLoaiKH", "TenLoaiKH");
                var filter = types.Copy(); var all = filter.NewRow(); all["MaLoaiKH"] = ""; all["TenLoaiKH"] = "Tất cả đối tượng"; filter.Rows.InsertAt(all, 0);
                Bind(cboLocLoaiKH, filter, "MaLoaiKH", "TenLoaiKH");
                var dots = db.ExecuteQuery("SELECT * FROM DotBangGia ORDER BY NgayHieuLuc DESC, MaDotGia DESC");
                Bind(cboDotBangGia, dots, "MaDotGia", "TenDotGia");
                if (selected > 0) cboDotBangGia.SelectedValue = selected;
                connected = true;
                var active = dots.AsEnumerable().FirstOrDefault(r => r.Field<string>("TrangThai") == "Đang áp dụng" && r.Field<DateTime>("NgayHieuLuc").Date <= DateTime.Today && (r.IsNull("NgayHetHieuLuc") || r.Field<DateTime>("NgayHetHieuLuc").Date >= DateTime.Today));
                lblDotDangApDung.Text = active == null ? "Chưa có giá hiệu lực hôm nay" : "Đang áp dụng: " + active["TenDotGia"];
            }
            catch
            {
                connected = false; dotId = 0; draft = false;
                cboDotBangGia.DataSource = null; dgvBacThang.DataSource = null; dgvThuePhi.DataSource = null;
                lblDotDangApDung.Text = "Chưa kết nối CSDL"; lblThongTinDot.Text = "Không tải được dữ liệu. Kiểm tra SQL Server và nhấn Làm mới.";
                throw;
            }
            finally { loading = false; UpdatePermissions(); }
            SelectDot();
        }
        private void SelectDot()
        {
            if (loading) return;
            var row = cboDotBangGia.SelectedItem as DataRowView;
            dotId = row == null ? 0 : Convert.ToInt32(row["MaDotGia"]); draft = row != null && Convert.ToString(row["TrangThai"]) == "Nháp";
            loading = true;
            try
            {
                txtTenDotGia.Text = row == null ? "" : Convert.ToString(row["TenDotGia"]);
                dtpNgayHieuLuc.Value = row == null ? DateTime.Today : Convert.ToDateTime(row["NgayHieuLuc"]);
                chkCoNgayKetThuc.Checked = row != null && row["NgayHetHieuLuc"] != DBNull.Value;
                dtpNgayHetHieuLuc.Value = chkCoNgayKetThuc.Checked ? Convert.ToDateTime(row["NgayHetHieuLuc"]) : dtpNgayHieuLuc.Value;
                lblTrangThai.Text = row == null ? "Chưa có đợt giá" : Convert.ToString(row["TrangThai"]);
                lblThongTinDot.Text = draft ? "Bảng giá nháp: hoàn thiện giá và thuế cho mọi đối tượng trước khi duyệt." : "Giá đã duyệt được khóa sửa. Nhập tên và ngày để tạo đợt nháp mới.";
                tiers = new KetNoi().ExecuteQuery("SELECT b.*,l.TenLoaiKH FROM DonGiaBacThang b JOIN LoaiKhachHang l ON b.MaLoaiKH=l.MaLoaiKH WHERE MaDotGia=@id ORDER BY b.MaLoaiKH,BacThu", new System.Data.SqlClient.SqlParameter("@id", dotId));
                taxes = new KetNoi().ExecuteQuery("SELECT t.*,l.TenLoaiKH FROM CauHinhThuePhi t JOIN LoaiKhachHang l ON t.MaLoaiKH=l.MaLoaiKH WHERE MaDotGia=@id ORDER BY t.MaLoaiKH", new System.Data.SqlClient.SqlParameter("@id", dotId));
                dgvThuePhi.DataSource = taxes; FilterTiers(); ResetTier(); LoadTax();
            }
            catch
            {
                connected = false; draft = false; tiers = null; taxes = null;
                dgvBacThang.DataSource = null; dgvThuePhi.DataSource = null;
                lblThongTinDot.Text = "Không tải được chi tiết đợt giá. Nhấn Làm mới để thử lại.";
                throw;
            }
            finally { loading = false; UpdatePermissions(); }
        }
        private void UpdatePermissions()
        {
            bool edit = connected && CanEdit && draft;
            btnTaoDotNhap.Enabled = connected && CanEdit;
            btnCapNhatDot.Enabled = btnThemBac.Enabled = btnLuuThuePhi.Enabled = edit;
            btnCapNhatBac.Enabled = btnXoaBac.Enabled = edit && bacId > 0;
            btnPheDuyetDot.Enabled = connected && CanApprove && draft;
            dtpNgayHetHieuLuc.Enabled = chkCoNgayKetThuc.Checked;
            numDenM3.Enabled = chkGioiHanDenM3.Checked;
        }
        private void EnsureDraft(GiaoDichNghiepVu tx)
        {
            if (!CanEdit) throw new InvalidOperationException("Tài khoản không có quyền chỉnh sửa bảng giá.");
            if (dotId == 0 || Convert.ToString(tx.Scalar("SELECT TrangThai FROM DotBangGia WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0", dotId)) != "Nháp")
                throw new InvalidOperationException("Chỉ được sửa đợt giá nháp. Hãy tải lại dữ liệu.");
        }
        private void SaveDot(bool create)
        {
            if (!CanEdit) throw new InvalidOperationException("Không có quyền cấu hình giá.");
            string name = txtTenDotGia.Text.Trim();
            if (name.Length == 0) throw new InvalidOperationException("Nhập tên đợt bảng giá.");
            if (chkCoNgayKetThuc.Checked && dtpNgayHetHieuLuc.Value.Date < dtpNgayHieuLuc.Value.Date) throw new InvalidOperationException("Ngày kết thúc phải từ ngày hiệu lực trở đi.");
            int id = dotId;
            using (var tx = new GiaoDichNghiepVu())
            {
                object end = chkCoNgayKetThuc.Checked ? (object)dtpNgayHetHieuLuc.Value.Date : null;
                if (create) id = Convert.ToInt32(tx.Scalar("INSERT INTO DotBangGia(TenDotGia,NgayHieuLuc,NgayHetHieuLuc) VALUES(@p0,@p1,@p2); SELECT SCOPE_IDENTITY();", name, dtpNgayHieuLuc.Value.Date, end));
                else { EnsureDraft(tx); tx.Execute("UPDATE DotBangGia SET TenDotGia=@p1,NgayHieuLuc=@p2,NgayHetHieuLuc=@p3 WHERE MaDotGia=@p0", id, name, dtpNgayHieuLuc.Value.Date, end); }
                tx.Audit(create ? "Tạo đợt giá nháp" : "Cập nhật đợt giá nháp", "DotBangGia", id, null, name + "; Hiệu lực=" + dtpNgayHieuLuc.Value.ToString("yyyy-MM-dd")); tx.Commit();
            }
            Reload(id);
        }
        private void FilterTiers()
        {
            if (tiers == null) return;
            var view = new DataView(tiers); string type = Convert.ToString(cboLocLoaiKH.SelectedValue);
            if (!string.IsNullOrEmpty(type)) view.RowFilter = "MaLoaiKH='" + type.Replace("'", "''") + "'";
            dgvBacThang.DataSource = view;
        }
        private void ResetTier()
        {
            bacId = 0; numBacThu.Value = 1; numTuM3.Value = 0; numDenM3.Value = 10; numDinhMucM3.Value = 0; numDonGia.Value = 0;
            txtTenBac.Clear(); chkGioiHanDenM3.Checked = false; lblCheDoBac.Text = "Chế độ: Thêm bậc giá"; UpdatePermissions();
        }
        private void SaveTier(bool create)
        {
            if (cboLoaiKH.SelectedValue == null || txtTenBac.Text.Trim().Length == 0) throw new InvalidOperationException("Chọn đối tượng giá và nhập tên bậc.");
            if (!create && bacId == 0) throw new InvalidOperationException("Chọn bậc cần cập nhật.");
            int from = (int)numTuM3.Value; int? to = chkGioiHanDenM3.Checked ? (int?)numDenM3.Value : null;
            if (to.HasValue && to <= from) throw new InvalidOperationException("Đến m³ phải lớn hơn Từ m³.");
            using (var tx = new GiaoDichNghiepVu())
            {
                EnsureDraft(tx);
                var overlap = tx.Scalar(@"SELECT COUNT(*) FROM DonGiaBacThang WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 AND MaLoaiKH=@p1 AND MaDonGia<>@p2
                    AND (DenM3 IS NULL OR DenM3>@p3) AND (@p4 IS NULL OR TuM3<@p4)", dotId, cboLoaiKH.SelectedValue, create ? 0 : bacId, from, to);
                if (Convert.ToInt32(overlap) > 0) throw new InvalidOperationException("Khoảng m³ bị trùng với bậc giá hiện có của đối tượng này.");
                object[] values = { dotId, cboLoaiKH.SelectedValue, (int)numBacThu.Value, txtTenBac.Text.Trim(), from, to, numDinhMucM3.Value == 0 ? null : (object)(int)numDinhMucM3.Value, numDonGia.Value, bacId };
                if (create) tx.Execute("INSERT INTO DonGiaBacThang(MaDotGia,MaLoaiKH,BacThu,TenBac,TuM3,DenM3,DinhMucM3,DonGia) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)", values);
                else tx.Execute("UPDATE DonGiaBacThang SET MaLoaiKH=@p1,BacThu=@p2,TenBac=@p3,TuM3=@p4,DenM3=@p5,DinhMucM3=@p6,DonGia=@p7 WHERE MaDotGia=@p0 AND MaDonGia=@p8", values);
                tx.Audit(create ? "Thêm bậc giá" : "Sửa bậc giá", "DotBangGia", dotId, null, cboLoaiKH.SelectedValue + "; Bậc=" + numBacThu.Value + "; Giá=" + numDonGia.Value); tx.Commit();
            }
            SelectDot();
        }
        private void LoadTax()
        {
            var row = taxes == null ? null : taxes.AsEnumerable().FirstOrDefault(r => Convert.ToString(r["MaLoaiKH"]) == Convert.ToString(cboLoaiKHThue.SelectedValue));
            numTyLeVAT.Value = row == null ? 5 : Convert.ToDecimal(row["TyLeVAT"]); numTyLeBVMT.Value = row == null ? 10 : Convert.ToDecimal(row["TyLePhiBVMT"]);
            txtGhiChuThue.Text = row == null ? "" : Convert.ToString(row["GhiChu"]); TaxSummary();
        }
        private void TaxSummary() { if (lblTomTatThue != null) lblTomTatThue.Text = string.Format("VAT: {0:0.##}%  |  Phí BVMT: {1:0.##}%", numTyLeVAT.Value, numTyLeBVMT.Value); }
        private void Approve()
        {
            if (!CanApprove) throw new InvalidOperationException("Chỉ quản trị viên hoặc lãnh đạo được phê duyệt bảng giá.");
            var displayed = cboDotBangGia.SelectedItem as DataRowView;
            if (displayed == null) throw new InvalidOperationException("Chọn đợt giá cần duyệt.");
            if (txtTenDotGia.Text.Trim() != Convert.ToString(displayed["TenDotGia"]) || dtpNgayHieuLuc.Value.Date != Convert.ToDateTime(displayed["NgayHieuLuc"]).Date || chkCoNgayKetThuc.Checked != (displayed["NgayHetHieuLuc"] != DBNull.Value) || (chkCoNgayKetThuc.Checked && dtpNgayHetHieuLuc.Value.Date != Convert.ToDateTime(displayed["NgayHetHieuLuc"]).Date))
                throw new InvalidOperationException("Hãy cập nhật đợt giá hoặc tải lại trước khi phê duyệt.");
            if (MessageBox.Show(this, "Phê duyệt đợt giá đang chọn? Sau khi duyệt sẽ không sửa được giá và thuế. Đợt cũ chưa có ngày kết thúc (nếu có) sẽ kết thúc vào ngày trước ngày hiệu lực mới.", "Phê duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (var tx = new GiaoDichNghiepVu())
            {
                var dots = tx.Query("SELECT * FROM DotBangGia WITH(UPDLOCK,HOLDLOCK) ORDER BY NgayHieuLuc");
                var row = dots.AsEnumerable().FirstOrDefault(r => (int)r["MaDotGia"] == dotId);
                if (row == null || Convert.ToString(row["TrangThai"]) != "Nháp") throw new InvalidOperationException("Đợt giá không còn ở trạng thái nháp.");
                if (string.IsNullOrEmpty(PhienDangNhap.MaNV) || Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM NhanVien WHERE MaNV=@p0 AND TrangThai=1", PhienDangNhap.MaNV)) != 1) throw new InvalidOperationException("Tài khoản duyệt cần liên kết với nhân viên đang hoạt động.");
                var types = tx.Query("SELECT * FROM LoaiKhachHang");
                if (types.Rows.Count == 0) throw new InvalidOperationException("Chưa có danh mục đối tượng giá.");
                var bands = tx.Query("SELECT * FROM DonGiaBacThang WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 ORDER BY BacThu", dotId);
                var fees = tx.Query("SELECT * FROM CauHinhThuePhi WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0", dotId);
                foreach (DataRow type in types.Rows)
                {
                    string key = Convert.ToString(type["MaLoaiKH"]);
                    var list = bands.AsEnumerable().Where(r => Convert.ToString(r["MaLoaiKH"]) == key).ToArray();
                    bool progressive = type["LaLuyTien"] != DBNull.Value && (bool)type["LaLuyTien"];
                    if (list.Length != (progressive ? 4 : 1)) throw new InvalidOperationException(type["TenLoaiKH"] + ": cần " + (progressive ? "4 bậc lũy tiến." : "1 đơn giá."));
                    int next = 0;
                    for (int i = 0; i < list.Length; i++)
                    {
                        var b = list[i];
                        if ((int)b["BacThu"] != i + 1 || (int)b["TuM3"] != next || (i == list.Length - 1 ? !b.IsNull("DenM3") : b.IsNull("DenM3"))) throw new InvalidOperationException(type["TenLoaiKH"] + ": các bậc phải liên tục từ 0, bậc cuối không giới hạn.");
                        if (!b.IsNull("DenM3"))
                        {
                            next = (int)b["DenM3"];
                            if (b.IsNull("DinhMucM3") || (int)b["DinhMucM3"] != next - (int)b["TuM3"]) throw new InvalidOperationException(type["TenLoaiKH"] + ": định mức phải bằng độ rộng của từng bậc hữu hạn.");
                        }
                        else if (!b.IsNull("DinhMucM3")) throw new InvalidOperationException("Bậc không giới hạn phải để định mức bằng 0 (không áp dụng).");
                    }
                    if (!fees.AsEnumerable().Any(r => Convert.ToString(r["MaLoaiKH"]) == key)) throw new InvalidOperationException("Chưa cấu hình thuế/phí cho " + type["TenLoaiKH"]);
                }
                DateTime start = (DateTime)row["NgayHieuLuc"], end = row.IsNull("NgayHetHieuLuc") ? DateTime.MaxValue : (DateTime)row["NgayHetHieuLuc"];
                if (end < DateTime.Today) throw new InvalidOperationException("Không thể duyệt đợt giá đã hết thời hạn.");
                foreach (DataRow prior in dots.Rows)
                {
                    if ((int)prior["MaDotGia"] == dotId || Convert.ToString(prior["TrangThai"]) == "Nháp" || (DateTime)prior["NgayHieuLuc"] > end || (!prior.IsNull("NgayHetHieuLuc") && (DateTime)prior["NgayHetHieuLuc"] < start)) continue;
                    if (!prior.IsNull("NgayHetHieuLuc") || (DateTime)prior["NgayHieuLuc"] >= start)
                        throw new InvalidOperationException("Thời gian hiệu lực trùng lịch một đợt giá đã duyệt. Hãy chọn khoảng thời gian khác.");
                    if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 AND (KyNam*12+KyThang>=@p1 OR NgayLap>=@p2) AND TrangThai<>N'Đã hủy'", prior["MaDotGia"], start.Year*12+start.Month, start)) > 0)
                        throw new InvalidOperationException("Đợt cũ đã có hóa đơn từ kỳ hiệu lực mới trở đi. Không thể rút ngắn thời hạn đợt cũ.");
                    tx.Execute("UPDATE DotBangGia SET NgayHetHieuLuc=@p1,TrangThai=CASE WHEN @p1<CAST(GETDATE() AS date) THEN N'Hết hiệu lực' ELSE TrangThai END WHERE MaDotGia=@p0", prior["MaDotGia"], start.AddDays(-1));
                    tx.Audit("Kết thúc đợt giá trước", "DotBangGia", prior["MaDotGia"], "Chưa có ngày kết thúc", start.AddDays(-1).ToString("yyyy-MM-dd"));
                }
                tx.Execute("UPDATE DotBangGia SET TrangThai=N'Đang áp dụng',MaNVDuyet=@p1,NgayDuyet=GETDATE() WHERE MaDotGia=@p0", dotId, PhienDangNhap.MaNV);
                tx.Audit("Phê duyệt bảng giá", "DotBangGia", dotId, "Nháp", "Đang áp dụng"); tx.Commit();
            }
            Reload(dotId);
        }
        private void frmCauHinhGia_Load(object s, EventArgs e) { Run(() => Reload()); }
        private void btnLamMoi_Click(object s, EventArgs e) { Run(() => Reload(dotId)); }
        private void cboDotBangGia_SelectedIndexChanged(object s, EventArgs e) { if (!loading) Run(SelectDot); }
        private void chkCoNgayKetThuc_CheckedChanged(object s, EventArgs e) { if (dtpNgayHetHieuLuc != null) dtpNgayHetHieuLuc.Enabled = chkCoNgayKetThuc.Checked; }
        private void chkGioiHanDenM3_CheckedChanged(object s, EventArgs e) { if (numDenM3 != null) numDenM3.Enabled = chkGioiHanDenM3.Checked; }
        private void btnTaoDotNhap_Click(object s, EventArgs e) { Run(() => SaveDot(true)); }
        private void btnCapNhatDot_Click(object s, EventArgs e) { Run(() => SaveDot(false)); }
        private void btnPheDuyetDot_Click(object s, EventArgs e) { Run(Approve); }
        private void btnThemBac_Click(object s, EventArgs e) { Run(() => SaveTier(true)); }
        private void btnCapNhatBac_Click(object s, EventArgs e) { Run(() => SaveTier(false)); }
        private void btnLamMoiBac_Click(object s, EventArgs e) { ResetTier(); }
        private void cboLocLoaiKH_SelectedIndexChanged(object s, EventArgs e) { if (!loading) { FilterTiers(); ResetTier(); } }
        private void dgvBacThang_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var r = dgvBacThang.Rows[e.RowIndex].DataBoundItem as DataRowView; if (r == null) return;
            bacId = (int)r["MaDonGia"]; cboLoaiKH.SelectedValue = r["MaLoaiKH"]; numBacThu.Value = (int)r["BacThu"]; txtTenBac.Text = Convert.ToString(r["TenBac"]);
            numTuM3.Value = (int)r["TuM3"]; chkGioiHanDenM3.Checked = r["DenM3"] != DBNull.Value; if (chkGioiHanDenM3.Checked) numDenM3.Value = (int)r["DenM3"];
            numDinhMucM3.Value = r["DinhMucM3"] == DBNull.Value ? 0 : (int)r["DinhMucM3"]; numDonGia.Value = (decimal)r["DonGia"]; lblCheDoBac.Text = "Đang chọn bậc " + numBacThu.Value; UpdatePermissions();
        }
        private void btnXoaBac_Click(object s, EventArgs e)
        {
            Run(() => { if (bacId == 0) throw new InvalidOperationException("Chọn bậc giá cần xóa.");
                if (MessageBox.Show(this, "Xóa bậc giá nháp đang chọn?", "Xóa bậc giá", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                using (var tx = new GiaoDichNghiepVu()) { EnsureDraft(tx); tx.Execute("DELETE FROM DonGiaBacThang WHERE MaDotGia=@p0 AND MaDonGia=@p1", dotId, bacId); tx.Audit("Xóa bậc giá nháp", "DonGiaBacThang", bacId, "MaDotGia=" + dotId, null); tx.Commit(); } SelectDot(); });
        }
        private void cboLoaiKHThue_SelectedIndexChanged(object s, EventArgs e) { if (!loading) Run(LoadTax); }
        private void numTyLeThue_ValueChanged(object s, EventArgs e) { if (!loading) TaxSummary(); }
        private void btnMacDinhThue_Click(object s, EventArgs e) { numTyLeVAT.Value = 5; numTyLeBVMT.Value = 10; }
        private void dgvThuePhi_CellClick(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && dgvThuePhi.Rows[e.RowIndex].DataBoundItem is DataRowView r) cboLoaiKHThue.SelectedValue = r["MaLoaiKH"]; }
        private void dgvThuePhi_CellFormatting(object s, DataGridViewCellFormattingEventArgs e) { }
        private void btnLuuThuePhi_Click(object s, EventArgs e)
        {
            Run(() => { if (cboLoaiKHThue.SelectedValue == null) throw new InvalidOperationException("Chọn đối tượng thuế/phí.");
                using (var tx = new GiaoDichNghiepVu()) { EnsureDraft(tx);
                    tx.Execute(@"IF EXISTS(SELECT 1 FROM CauHinhThuePhi WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 AND MaLoaiKH=@p1)
                        UPDATE CauHinhThuePhi SET TyLeVAT=@p2,TyLePhiBVMT=@p3,GhiChu=@p4 WHERE MaDotGia=@p0 AND MaLoaiKH=@p1
                        ELSE INSERT INTO CauHinhThuePhi(MaDotGia,MaLoaiKH,TyLeVAT,TyLePhiBVMT,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4)", dotId, cboLoaiKHThue.SelectedValue, numTyLeVAT.Value, numTyLeBVMT.Value, txtGhiChuThue.Text.Trim());
                    tx.Audit("Cập nhật thuế/phí", "DotBangGia", dotId, null, cboLoaiKHThue.SelectedValue + "; VAT=" + numTyLeVAT.Value + "; BVMT=" + numTyLeBVMT.Value); tx.Commit(); } SelectDot(); });
        }
    }
}
