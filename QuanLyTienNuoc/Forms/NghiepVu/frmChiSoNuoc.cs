using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.UI;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmChiSoNuoc : Form
    {
        private bool loading = true, ready, connected;
        private int recordId;
        private DataTable readings, meters;
        private DataRow selected;
        private int Month { get { return (int)numKyThang.Value; } }
        private int Year { get { return (int)numKyNam.Value; } }
        private bool Recorder { get { return PhienDangNhap.VaiTro == "GhiChiSo"; } }
        private bool CanWrite { get { return Recorder || PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "KeToan"; } }
        public frmChiSoNuoc()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this); HydroTheme.FormatDataGridView(dgvChiSoNuoc);
            dgvChiSoNuoc.AutoGenerateColumns = false; dgvChiSoNuoc.Columns.Clear();
            string[] fields = { "MaDongHo", "HoTen", "TenTuyen", "ChiSoCu", "ChiSoMoi", "SanLuongM3", "LoaiGhiSo", "TrangThai", "MaChiSo" };
            string[] labels = { "Đồng hồ", "Khách hàng", "Tuyến", "Chỉ số cũ", "Chỉ số mới", "Sản lượng (m³)", "Loại ghi số", "Trạng thái", "Mã chỉ số (ticket)" };
            for (int i = 0; i < fields.Length; i++)
            {
                var c = new DataGridViewTextBoxColumn { Name = fields[i], DataPropertyName = fields[i], HeaderText = labels[i], AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 85 };
                if (i >= 3 && i <= 5) { c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; c.DefaultCellStyle.Format = "N0"; c.DefaultCellStyle.FormatProvider = HydroTheme.ViCulture; }
                dgvChiSoNuoc.Columns.Add(c);
            }
            numChiSoCu.Maximum = numChiSoMoi.Maximum = int.MaxValue;
            numChiSoCu.ReadOnly = true; numChiSoCu.Enabled = false;
            numKyNam.Minimum = 2000; numKyNam.Maximum = 9998;
            numKyThang.Value = DateTime.Today.Month; numKyNam.Value = DateTime.Today.Year;
            txtGhiChu.MaxLength = 255; cboLocTrangThai.SelectedIndex = 0; cboLoaiGhiSo.SelectedIndex = 0;
            loading = false; ready = true;
        }
        private void Run(Action work)
        {
            try { work(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Chỉ số nước", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private SqlParameter[] PeriodParameters()
        { return new[] { new SqlParameter("@month", Month), new SqlParameter("@year", Year), new SqlParameter("@scope", Recorder), new SqlParameter("@nv", (object)PhienDangNhap.MaNV ?? DBNull.Value) }; }
        private void Reload()
        {
            if (!ready) return;
            loading = true;
            try
            {
                var db = new KetNoi();
                var routes = db.ExecuteQuery("SELECT MaTuyen,TenTuyen FROM TuyenNuoc WHERE @scope=0 OR MaNVPhuTrach=@nv ORDER BY TenTuyen", new SqlParameter("@scope", Recorder), new SqlParameter("@nv", (object)PhienDangNhap.MaNV ?? DBNull.Value));
                var all = routes.NewRow(); all["MaTuyen"] = ""; all["TenTuyen"] = "Tất cả tuyến"; routes.Rows.InsertAt(all, 0);
                string oldRoute = Convert.ToString(cboLocTuyen.SelectedValue);
                cboLocTuyen.DataSource = routes; cboLocTuyen.ValueMember = "MaTuyen"; cboLocTuyen.DisplayMember = "TenTuyen";
                if (routes.AsEnumerable().Any(r => Convert.ToString(r["MaTuyen"]) == oldRoute)) cboLocTuyen.SelectedValue = oldRoute;
                meters = db.ExecuteQuery(@"SELECT d.*,h.MaTuyen,t.TenTuyen,k.HoTen,
                    d.MaDongHo + N' - ' + k.HoTen AS HienThi,
                    ISNULL(p.ChiSoMoi,d.ChiSoBanDau) AS ChiSoTruoc, p.TrangThai AS TrangThaiTruoc
                    FROM DongHo d JOIN HopDong h ON h.MaHopDong=d.MaHopDong JOIN KhachHang k ON k.MaKH=h.MaKH JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen
                    OUTER APPLY(SELECT TOP 1 c.ChiSoMoi,c.TrangThai FROM ChiSoNuoc c WHERE c.MaDongHo=d.MaDongHo AND (c.KyNam*12+c.KyThang)<(@year*12+@month) ORDER BY c.KyNam DESC,c.KyThang DESC) p
                    WHERE (@scope=0 OR t.MaNVPhuTrach=@nv)
                    AND d.NgayLapDat < DATEADD(month,1,DATEFROMPARTS(@year,@month,1))
                    AND (d.NgayThaoGo IS NULL OR d.NgayThaoGo>=DATEFROMPARTS(@year,@month,1))
                    AND h.NgayKy < DATEADD(month,1,DATEFROMPARTS(@year,@month,1))
                    AND (h.NgayThanhLy IS NULL OR h.NgayThanhLy>=DATEFROMPARTS(@year,@month,1))
                    AND (d.TrangThai=N'Hoạt động' OR d.NgayThaoGo IS NOT NULL)
                    ORDER BY d.MaDongHo", PeriodParameters());
                cboDongHo.DataSource = meters; cboDongHo.ValueMember = "MaDongHo"; cboDongHo.DisplayMember = "HienThi";
                readings = db.ExecuteQuery(@"SELECT c.*,h.MaTuyen,t.TenTuyen,k.HoTen,d.HeSoQuayVong
                    FROM ChiSoNuoc c JOIN DongHo d ON d.MaDongHo=c.MaDongHo JOIN HopDong h ON h.MaHopDong=c.MaHopDong
                    JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen JOIN KhachHang k ON k.MaKH=h.MaKH
                    WHERE c.KyThang=@month AND c.KyNam=@year AND (@scope=0 OR t.MaNVPhuTrach=@nv) ORDER BY c.MaDongHo", PeriodParameters());
                connected = true; Filter();
            }
            catch
            {
                connected = false; readings = null; meters = null; selected = null; recordId = 0;
                dgvChiSoNuoc.DataSource = null; cboDongHo.DataSource = null;
                lblTongHopKy.Text = "Chưa kết nối CSDL. Kiểm tra SQL Server và nhấn Làm mới."; throw;
            }
            finally { loading = false; Permissions(); }
            NewReading();
        }
        private void Filter()
        {
            if (readings == null) return;
            string route = Convert.ToString(cboLocTuyen.SelectedValue), status = Convert.ToString(cboLocTrangThai.SelectedItem), search = txtTimKiem.Text.Trim();
            var table = readings.Clone();
            foreach (DataRow r in readings.Rows)
            {
                if (!string.IsNullOrEmpty(route) && Convert.ToString(r["MaTuyen"]) != route) continue;
                if (!string.IsNullOrEmpty(status) && status != "Tất cả" && Convert.ToString(r["TrangThai"]) != status) continue;
                if (search.Length > 0 && !(Convert.ToString(r["MaDongHo"]) + " " + r["MaHopDong"] + " " + r["HoTen"]).ContainsIgnoreCase(search)) continue;
                table.ImportRow(r);
            }
            bool wasLoading = loading; loading = true;
            dgvChiSoNuoc.DataSource = table; dgvChiSoNuoc.ClearSelection(); loading = wasLoading;
            lblTongHopKy.Text = string.Format(HydroTheme.ViCulture, "Hiển thị: {0} / {1} bản ghi  |  Sản lượng: {2:N0} m³", table.Rows.Count, readings.Rows.Count, table.AsEnumerable().Sum(r => (long)(int)r["SanLuongM3"]));
        }
        private void Permissions()
        {
            bool editable = connected && CanWrite && (selected == null || Convert.ToString(selected["TrangThai"]) == "Mới nhập" && selected.IsNull("MaHoaDon"));
            btnLuuChiSo.Enabled = editable && cboDongHo.SelectedItem != null;
            btnChotChiSo.Enabled = btnXoaBanGhiNhap.Enabled = editable && recordId > 0;
            btnChotToanBoKy.Enabled = connected && CanWrite && readings != null && readings.AsEnumerable().Any(r => Convert.ToString(r["TrangThai"]) == "Mới nhập");
            numChiSoMoi.Enabled = chkLaQuayVong.Enabled = cboLoaiGhiSo.Enabled = txtGhiChu.Enabled = editable;
            cboDongHo.Enabled = connected && recordId == 0;
        }
        private void NewReading()
        {
            if (!ready) return;
            loading = true; recordId = 0; selected = null; txtGhiChu.Clear(); chkLaQuayVong.Checked = false; cboLoaiGhiSo.SelectedIndex = 0;
            dgvChiSoNuoc.ClearSelection(); loading = false; MeterChanged();
        }
        private void MeterChanged()
        {
            if (loading || !ready) return;
            var meter = cboDongHo.SelectedItem as DataRowView;
            if (meter == null) { lblTrangThaiBanGhi.Text = "Không có đồng hồ phù hợp kỳ đã chọn."; Permissions(); return; }
            var existing = readings == null ? null : readings.AsEnumerable().FirstOrDefault(r => Convert.ToString(r["MaDongHo"]) == Convert.ToString(meter["MaDongHo"]));
            if (existing != null) { ShowReading(existing); return; }
            loading = true; recordId = 0; selected = null;
            numChiSoCu.Value = Convert.ToInt32(meter["ChiSoTruoc"]); numChiSoMoi.Value = numChiSoCu.Value; chkLaQuayVong.Checked = false; txtGhiChu.Clear();
            lblThongTinTuyen.Text = "Tuyến: " + meter["TenTuyen"]; lblHeSoQuayVong.Text = "Mốc quay vòng: " + meter["HeSoQuayVong"];
            lblTrangThaiBanGhi.Text = "Nhập chỉ số mới — kỳ trước phải được chốt";
            loading = false; Preview(); Permissions();
        }
        private void ShowReading(DataRow row)
        {
            loading = true;
            try
            {
                selected = row; recordId = (int)row["MaChiSo"]; cboDongHo.SelectedValue = row["MaDongHo"];
                numChiSoCu.Value = (int)row["ChiSoCu"]; numChiSoMoi.Value = (int)row["ChiSoMoi"]; chkLaQuayVong.Checked = (bool)row["LaQuayVong"];
                cboLoaiGhiSo.SelectedItem = row["LoaiGhiSo"]; txtGhiChu.Text = Convert.ToString(row["GhiChu"]);
                lblThongTinTuyen.Text = "Tuyến: " + row["TenTuyen"]; lblHeSoQuayVong.Text = "Mốc quay vòng: " + row["HeSoQuayVong"];
                lblTrangThaiBanGhi.Text = "Bản ghi #" + recordId + " — " + row["TrangThai"];
            }
            finally { loading = false; }
            Preview(); Permissions();
        }
        internal static int Calculate(int oldValue, int newValue, bool rollover, int limit)
        {
            if (limit <= 0 || oldValue < 0 || newValue < 0 || oldValue >= limit || newValue >= limit) throw new InvalidOperationException("Chỉ số phải không âm và nhỏ hơn mốc quay vòng đồng hồ.");
            if (rollover ? newValue >= oldValue : newValue < oldValue) throw new InvalidOperationException(rollover ? "Khi quay vòng, chỉ số mới phải nhỏ hơn chỉ số cũ." : "Chỉ số mới không được nhỏ hơn chỉ số cũ. Kiểm tra quay vòng đồng hồ.");
            return rollover ? checked(limit - oldValue + newValue) : newValue - oldValue;
        }
        private int MeterLimit()
        { var r = cboDongHo.SelectedItem as DataRowView; return selected != null ? (int)selected["HeSoQuayVong"] : r == null ? 0 : (int)r["HeSoQuayVong"]; }
        private void Preview()
        {
            if (loading || !ready) return;
            try { int n = Calculate((int)numChiSoCu.Value, (int)numChiSoMoi.Value, chkLaQuayVong.Checked, MeterLimit()); lblSanLuongTamTinh.Text = HydroTheme.FormatM3(n); lblCanhBaoSanLuong.Text = chkLaQuayVong.Checked ? "Mốc quay vòng − Chỉ số cũ + Chỉ số mới" : "Chỉ số mới − Chỉ số cũ"; lblCanhBaoSanLuong.ForeColor = HydroTheme.InkMuted; }
            catch (InvalidOperationException ex) { lblSanLuongTamTinh.Text = "— m³"; lblCanhBaoSanLuong.Text = ex.Message; lblCanhBaoSanLuong.ForeColor = HydroTheme.DangerCrimson; }
        }
        private void RequireUser(GiaoDichNghiepVu tx)
        {
            NghiepVuChinh.Require(tx, "Admin", "GhiChiSo", "KeToan");
            if (!CanWrite) throw new InvalidOperationException("Tài khoản không có quyền ghi/chốt chỉ số.");
            if (string.IsNullOrEmpty(PhienDangNhap.MaNV) || Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM NhanVien WHERE MaNV=@p0 AND TrangThai=1", PhienDangNhap.MaNV)) != 1) throw new InvalidOperationException("Tài khoản phải liên kết với nhân viên đang hoạt động.");
        }
        private DataRow ValidateMeter(GiaoDichNghiepVu tx, string meter, int oldValue)
        {
            var rows = tx.Query(@"SELECT d.*,h.MaTuyen,h.NgayKy,h.NgayThanhLy,t.MaNVPhuTrach FROM DongHo d WITH(UPDLOCK,HOLDLOCK)
                JOIN HopDong h ON d.MaHopDong=h.MaHopDong JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE d.MaDongHo=@p0", meter);
            if (rows.Rows.Count == 0) throw new InvalidOperationException("Đồng hồ không tồn tại.");
            var r = rows.Rows[0]; DateTime period = new DateTime(Year, Month, 1), next = period.AddMonths(1);
            if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2 AND TrangThai<>N'Đã hủy'", r["MaHopDong"], Month, Year)) > 0) throw new InvalidOperationException("Hợp đồng đã lập hóa đơn trong kỳ. Gửi ticket nếu cần điều chỉnh.");
            if (Recorder && Convert.ToString(r["MaNVPhuTrach"]) != PhienDangNhap.MaNV) throw new InvalidOperationException("Đồng hồ không thuộc tuyến phụ trách của bạn.");
            if ((DateTime)r["NgayLapDat"] >= next || (!r.IsNull("NgayThaoGo") && (DateTime)r["NgayThaoGo"] < period) || (DateTime)r["NgayKy"] >= next || (!r.IsNull("NgayThanhLy") && (DateTime)r["NgayThanhLy"] < period)) throw new InvalidOperationException("Đồng hồ/hợp đồng không có hiệu lực trong kỳ ghi số.");
            if (Convert.ToString(r["TrangThai"]) != "Hoạt động" && r.IsNull("NgayThaoGo")) throw new InvalidOperationException("Đồng hồ đã ngừng sử dụng.");
            var previous = tx.Query("SELECT TOP 1 * FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0 AND KyNam*12+KyThang<@p1 ORDER BY KyNam DESC,KyThang DESC", meter, Year * 12 + Month);
            int baseline = previous.Rows.Count == 0 ? (int)r["ChiSoBanDau"] : (int)previous.Rows[0]["ChiSoMoi"];
            if (previous.Rows.Count > 0 && Convert.ToString(previous.Rows[0]["TrangThai"]) == "Mới nhập") throw new InvalidOperationException("Phải chốt chỉ số kỳ trước trước khi ghi/chốt kỳ này.");
            if (baseline != oldValue) throw new InvalidOperationException("Chỉ số kỳ trước đã thay đổi. Hãy làm mới để lấy chỉ số cũ chính xác.");
            if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0 AND KyNam*12+KyThang>@p1", meter, Year * 12 + Month)) > 0) throw new InvalidOperationException("Đồng hồ đã có chỉ số ở kỳ sau; không được thay đổi kỳ này.");
            return r;
        }
        private DataRow RequireDraft(GiaoDichNghiepVu tx, int id)
        {
            var t = tx.Query("SELECT * FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaChiSo=@p0 AND KyThang=@p1 AND KyNam=@p2", id, Month, Year);
            if (t.Rows.Count == 0 || Convert.ToString(t.Rows[0]["TrangThai"]) != "Mới nhập" || !t.Rows[0].IsNull("MaHoaDon")) throw new InvalidOperationException("Bản ghi không còn là nháp hoặc đã có hóa đơn. Hãy làm mới.");
            if (id == recordId && selected != null)
            {
                foreach (string field in new[] { "ChiSoCu", "ChiSoMoi", "LaQuayVong", "LoaiGhiSo", "GhiChu", "NgayGhi" })
                    if (!Equals(selected[field], t.Rows[0][field])) throw new InvalidOperationException("Bản ghi đã được người khác thay đổi. Hãy làm mới trước khi tiếp tục.");
            }
            return t.Rows[0];
        }
        private void Save()
        {
            ValidateChildren();
            var meter = cboDongHo.SelectedItem as DataRowView;
            if (meter == null) throw new InvalidOperationException("Chọn đồng hồ cần ghi chỉ số.");
            if (cboLoaiGhiSo.SelectedIndex < 0) throw new InvalidOperationException("Chọn loại ghi số.");
            if (cboLoaiGhiSo.SelectedIndex != 0 && string.IsNullOrWhiteSpace(txtGhiChu.Text)) throw new InvalidOperationException("Cần ghi rõ lý do ước tính hoặc chốt thay đồng hồ.");
            using (var tx = new GiaoDichNghiepVu())
            {
                RequireUser(tx); var r = ValidateMeter(tx, Convert.ToString(meter["MaDongHo"]), (int)numChiSoCu.Value);
                int volume = Calculate((int)numChiSoCu.Value, (int)numChiSoMoi.Value, chkLaQuayVong.Checked, (int)r["HeSoQuayVong"]);
                var history = tx.Query("SELECT TOP 1 SanLuongM3 FROM ChiSoNuoc WHERE MaDongHo=@p0 AND KyNam*12+KyThang<@p1 ORDER BY KyNam DESC,KyThang DESC",r["MaDongHo"],Year*12+Month);
                if(history.Rows.Count>0 && IsAbnormal(volume,(int)history.Rows[0]["SanLuongM3"]))
                {
                    if(string.IsNullOrWhiteSpace(txtGhiChu.Text))throw new InvalidOperationException("Sản lượng biến động bất thường (tăng trên 2 lần hoặc giảm dưới một nửa kỳ trước). Kiểm tra đồng hồ và nhập ghi chú xác nhận trước khi lưu.");
                    if(MessageBox.Show(this,"Sản lượng kỳ trước: "+history.Rows[0]["SanLuongM3"]+" m³; kỳ này: "+volume+" m³. Đã kiểm tra và vẫn lưu?","Cảnh báo sản lượng",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;
                }
                string before = null;
                if (recordId > 0) { var old = RequireDraft(tx, recordId); if (Convert.ToString(old["MaDongHo"]) != Convert.ToString(meter["MaDongHo"])) throw new InvalidOperationException("Không được đổi đồng hồ của bản ghi."); before = "Chỉ số mới=" + old["ChiSoMoi"] + "; Sản lượng=" + old["SanLuongM3"]; }
                else if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0 AND KyThang=@p1 AND KyNam=@p2", r["MaDongHo"], Month, Year)) > 0) throw new InvalidOperationException("Đồng hồ đã được ghi trong kỳ. Hãy làm mới và chọn bản ghi để sửa.");
                object[] v = { r["MaHopDong"], r["MaDongHo"], Month, Year, (int)numChiSoCu.Value, (int)numChiSoMoi.Value, chkLaQuayVong.Checked, volume, cboLoaiGhiSo.SelectedItem, PhienDangNhap.MaNV, txtGhiChu.Text.Trim(), recordId };
                int id = recordId;
                if (id == 0) id = Convert.ToInt32(tx.Scalar(@"INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,LaQuayVong,SanLuongM3,LoaiGhiSo,MaNVGhi,GhiChu)
                    VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10); SELECT SCOPE_IDENTITY();", v));
                else tx.Execute("UPDATE ChiSoNuoc SET ChiSoCu=@p4,ChiSoMoi=@p5,LaQuayVong=@p6,SanLuongM3=@p7,LoaiGhiSo=@p8,MaNVGhi=@p9,GhiChu=@p10,NgayGhi=GETDATE() WHERE MaChiSo=@p11", v);
                tx.Audit("Lưu chỉ số nước", "ChiSoNuoc", id, before, "Chỉ số mới=" + numChiSoMoi.Value + "; Sản lượng=" + volume); tx.Commit();
            }
            Reload();
        }
        private void Seal(bool all)
        {
            if (!all && recordId == 0) throw new InvalidOperationException("Chọn bản ghi đã lưu để chốt.");
            if (!all && selected != null && ((int)numChiSoMoi.Value != (int)selected["ChiSoMoi"] || chkLaQuayVong.Checked != (bool)selected["LaQuayVong"] || txtGhiChu.Text != Convert.ToString(selected["GhiChu"]) || Convert.ToString(cboLoaiGhiSo.SelectedItem) != Convert.ToString(selected["LoaiGhiSo"]))) throw new InvalidOperationException("Hãy lưu thay đổi trước khi chốt chỉ số.");
            string prompt = all ? "Chốt toàn bộ bản ghi mới nhập trong kỳ " + Month + "/" + Year + (Recorder ? " thuộc các tuyến bạn phụ trách" : " trên tất cả tuyến") + "? Bộ lọc đang xem không giới hạn thao tác này." : "Chốt bản ghi đang chọn?";
            if (MessageBox.Show(this, prompt + " Sau khi chốt không thể sửa/xóa.", "Chốt chỉ số", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int count = 0;
            using (var tx = new GiaoDichNghiepVu())
            {
                RequireUser(tx);
                var ids = all ? tx.Query(@"SELECT c.MaChiSo FROM ChiSoNuoc c WITH(UPDLOCK,HOLDLOCK) JOIN HopDong h ON c.MaHopDong=h.MaHopDong JOIN TuyenNuoc t ON h.MaTuyen=t.MaTuyen
                    WHERE c.KyThang=@p0 AND c.KyNam=@p1 AND c.TrangThai=N'Mới nhập' AND (@p2=0 OR t.MaNVPhuTrach=@p3)", Month, Year, Recorder, PhienDangNhap.MaNV)
                    : tx.Query("SELECT MaChiSo FROM ChiSoNuoc WHERE MaChiSo=@p0", recordId);
                foreach (DataRow id in ids.Rows)
                {
                    var r = RequireDraft(tx, (int)id["MaChiSo"]); var d = ValidateMeter(tx, Convert.ToString(r["MaDongHo"]), (int)r["ChiSoCu"]);
                    int volume = Calculate((int)r["ChiSoCu"], (int)r["ChiSoMoi"], (bool)r["LaQuayVong"], (int)d["HeSoQuayVong"]);
                    if (volume != (int)r["SanLuongM3"]) throw new InvalidOperationException("Sản lượng không khớp đồng hồ " + r["MaDongHo"]);
                    tx.Execute("UPDATE ChiSoNuoc SET TrangThai=N'Đã chốt' WHERE MaChiSo=@p0", id["MaChiSo"]);
                    tx.Audit("Chốt chỉ số nước", "ChiSoNuoc", id["MaChiSo"], "Mới nhập", "Đã chốt; Sản lượng=" + volume); count++;
                }
                if (count == 0) throw new InvalidOperationException("Không có bản ghi nháp để chốt trong phạm vi của bạn.");
                tx.Commit();
            }
            Reload(); MessageBox.Show(this, "Đã chốt " + count + " bản ghi.", "Chỉ số nước");
        }
        internal static bool IsAbnormal(int current, int previous)
        { return previous == 0 ? current > 0 : (long)current > (long)previous * 2 || (long)current * 2 < previous; }
        private void Delete()
        {
            if (recordId == 0) throw new InvalidOperationException("Chọn bản ghi nháp cần xóa.");
            if (MessageBox.Show(this, "Xóa bản ghi chỉ số nháp đang chọn?", "Xóa bản ghi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (var tx = new GiaoDichNghiepVu())
            {
                RequireUser(tx); var r = RequireDraft(tx, recordId); ValidateMeter(tx, Convert.ToString(r["MaDongHo"]), (int)r["ChiSoCu"]);
                tx.Execute("DELETE FROM ChiSoNuoc WHERE MaChiSo=@p0", recordId); tx.Audit("Xóa chỉ số nháp", "ChiSoNuoc", recordId, "Đồng hồ=" + r["MaDongHo"] + "; Chỉ số mới=" + r["ChiSoMoi"], null); tx.Commit();
            }
            Reload();
        }
        private void frmChiSoNuoc_Load(object s, EventArgs e) { Run(Reload); }
        private void btnLamMoi_Click(object s, EventArgs e) { Run(Reload); }
        private void numKy_ValueChanged(object s, EventArgs e) { if (ready && !loading) Run(Reload); }
        private void cboDongHo_SelectedIndexChanged(object s, EventArgs e) { if (ready && !loading) Run(MeterChanged); }
        private void ThongSoChiSo_Changed(object s, EventArgs e) { Preview(); }
        private void NumChiSo_KeyUp(object s, KeyEventArgs e) { Preview(); }
        private void btnCheDoNhapMoi_Click(object s, EventArgs e)
        {
            Run(() => { NewReading(); if (meters == null) return;
                var next = meters.AsEnumerable().FirstOrDefault(m => !readings.AsEnumerable().Any(r => Convert.ToString(r["MaDongHo"]) == Convert.ToString(m["MaDongHo"])));
                if (next == null) { MessageBox.Show(this, "Tất cả đồng hồ phù hợp đã có chỉ số trong kỳ.", "Chỉ số nước"); return; }
                loading = true; recordId = 0; selected = null; cboDongHo.Enabled = true; cboDongHo.SelectedValue = next["MaDongHo"]; loading = false; MeterChanged(); });
        }
        private void btnLuuChiSo_Click(object s, EventArgs e) { Run(Save); }
        private void btnChotChiSo_Click(object s, EventArgs e) { Run(() => Seal(false)); }
        private void btnChotToanBoKy_Click(object s, EventArgs e) { Run(() => Seal(true)); }
        private void btnXoaBanGhiNhap_Click(object s, EventArgs e) { Run(Delete); }
        private void BoLoc_Changed(object s, EventArgs e) { if (!loading && ready) { Filter(); NewReading(); } }
        private void dgvChiSoNuoc_SelectionChanged(object s, EventArgs e) { if (!loading && ready && dgvChiSoNuoc.CurrentRow != null && dgvChiSoNuoc.CurrentRow.DataBoundItem is DataRowView r) ShowReading(r.Row); }
        private void dgvChiSoNuoc_CellClick(object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) dgvChiSoNuoc_SelectionChanged(s, EventArgs.Empty); }
        private void dgvChiSoNuoc_CellFormatting(object s, DataGridViewCellFormattingEventArgs e) { if (e.ColumnIndex >= 0 && dgvChiSoNuoc.Columns[e.ColumnIndex].Name == "TrangThai") HydroTheme.ApplyStatusFormatting(e, Convert.ToString(e.Value)); }
        private void Card_Paint(object s, PaintEventArgs e) { HydroTheme.PaintCard(s, e); }
        private void GridFrame_Paint(object s, PaintEventArgs e) { HydroTheme.PaintGridFrame(s, e); }
    }
    internal static class TimKiemChiSo
    {
        internal static bool ContainsIgnoreCase(this string text, string value) { return text.IndexOf(value, StringComparison.CurrentCultureIgnoreCase) >= 0; }
    }
}
