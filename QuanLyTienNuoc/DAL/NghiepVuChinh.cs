using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    internal static class NghiepVuChinh
    {
        internal static string MaBinNganHangMacDinh
        {
            get { return LayCauHinh("DefaultBankBin", "970407"); }
        }

        internal static string NganHangMacDinh
        {
            get { return LayCauHinh("DefaultBankName", "TECHCOMBANK"); }
        }

        internal static string SoTaiKhoanMacDinh
        {
            get { return LayCauHinh("DefaultBankAccount", "4310122005"); }
        }

        internal static string ChuTaiKhoanMacDinh
        {
            get { return LayCauHinh("DefaultBankOwner", "NGUYEN TRUONG AN"); }
        }

        private static string LayCauHinh(string key, string macDinh)
        {
            string val = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(val) ? macDinh : val.Trim();
        }

        internal static string TaoNoiDungChuyenKhoan(string maHoaDon)
        {
            if (string.IsNullOrWhiteSpace(maHoaDon))
                return "THANH TOAN TIEN NUOC";

            var sb = new System.Text.StringBuilder("TT ");
            foreach (char ch in maHoaDon.Trim())
            {
                if ((ch >= '0' && ch <= '9') || (ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z'))
                    sb.Append(char.ToUpperInvariant(ch));
                else if (ch == '-' || ch == '_' || ch == ' ')
                    sb.Append(' ');
            }
            string res = sb.ToString().Trim();
            return res.Length > 50 ? res.Substring(0, 50).Trim() : res;
        }

        internal static string TaoUrlVietQr(decimal soTien, string maHoaDon)
        {
            long amount = soTien > 0m ? (long)decimal.Round(soTien, 0, MidpointRounding.AwayFromZero) : 0L;
            string addInfo = Uri.EscapeDataString(TaoNoiDungChuyenKhoan(maHoaDon));
            string accName = Uri.EscapeDataString(ChuTaiKhoanMacDinh);
            string baseUrl = string.Format("https://img.vietqr.io/image/{0}-{1}-qr_only.png", MaBinNganHangMacDinh, SoTaiKhoanMacDinh);
            return amount > 0L
                ? string.Format("{0}?amount={1}&addInfo={2}&accountName={3}", baseUrl, amount, addInfo, accName)
                : string.Format("{0}?addInfo={1}&accountName={2}", baseUrl, addInfo, accName);
        }
        internal static void Require(GiaoDichNghiepVu tx, params string[] roles)
        {
            var users = tx.Query(@"SELECT tk.VaiTro,tk.MaNV FROM TaiKhoan tk JOIN NhanVien n ON n.MaNV=tk.MaNV
                WHERE tk.MaTK=@p0 AND tk.TrangThai=1 AND n.TrangThai=1", PhienDangNhap.MaTK);
            if (users.Rows.Count != 1 || !roles.Contains(Convert.ToString(users.Rows[0]["VaiTro"])) || Convert.ToString(users.Rows[0]["VaiTro"]) != PhienDangNhap.VaiTro || Convert.ToString(users.Rows[0]["MaNV"]) != PhienDangNhap.MaNV)
                throw new InvalidOperationException("Tài khoản không có quyền thực hiện hoặc phiên đăng nhập đã thay đổi. Hãy đăng nhập lại.");
        }
        internal static void RequireRoute(GiaoDichNghiepVu tx, string route)
        {
            Require(tx, "Admin", "GhiChiSo");
            if (PhienDangNhap.VaiTro == "GhiChiSo" && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM TuyenNuoc WHERE MaTuyen=@p0 AND MaNVPhuTrach=@p1", route, PhienDangNhap.MaNV)) != 1)
                throw new InvalidOperationException("Bạn chỉ được cập nhật hồ sơ thuộc tuyến mình phụ trách.");
        }
        internal static void Unchanged(DataRow original, DataRow current, params string[] fields)
        {
            foreach (string field in fields)
                if (!Equals(original[field], current[field])) throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy làm mới trước khi lưu.");
        }
        internal static string Required(string value, int length, string label)
        {
            value = (value ?? "").Trim();
            if (value.Length == 0 || value.Length > length) throw new InvalidOperationException(label + ": cần nhập từ 1 đến " + length + " ký tự.");
            return value;
        }
        internal sealed class Charge
        {
            public DataRow Tier;
            public int Volume;
            public decimal Amount;
        }
        internal sealed class InvoicePreview
        {
            public string MaHopDong, MaKH, HoTen, TenLoaiKH;
            public int Volume;
            public decimal Factor, Water, VatRate, Vat, FeeRate, Fee, Total;
            public DataTable Lines;
        }
        internal static string NextInvoiceId(GiaoDichNghiepVu tx, int month, int year)
        {
            string prefix = string.Format("HD{0:0000}{1:00}-", year, month);
            var rows = tx.Query("SELECT MaHoaDon FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHoaDon LIKE @p0", prefix + "%");
            int max = 0, n;
            foreach (DataRow r in rows.Rows)
            {
                string s = Convert.ToString(r[0]);
                if (s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && int.TryParse(s.Substring(prefix.Length), out n) && n > max)
                    max = n;
            }
            return prefix + (max + 1).ToString("D3");
        }
        // Ngưỡng bậc nhân HeSoDinhMuc của hợp đồng; không tự suy diễn hệ số từ số nhân khẩu.
        internal static List<Charge> Calculate(DataTable tiers, int volume, decimal factor, bool progressive)
        {
            if (volume < 0 || factor <= 0) throw new InvalidOperationException("Sản lượng hoặc hệ số định mức không hợp lệ.");
            var rows = tiers.AsEnumerable().OrderBy(r => (int)r["BacThu"]).ToArray();
            if (rows.Length != 4) throw new InvalidOperationException("Biểu giá cần đủ 4 bậc lũy tiến.");
            var result = new List<Charge>(); int expected = 0, allocated = 0;
            for (int i = 0; i < rows.Length; i++)
            {
                var r = rows[i]; int start = (int)r["TuM3"];
                if (start != expected || (int)r["BacThu"] != i + 1 || (i == rows.Length - 1 ? !r.IsNull("DenM3") : r.IsNull("DenM3")) || (decimal)r["DonGia"] < 0)
                    throw new InvalidOperationException("Biểu giá không liên tục hoặc thiếu bậc cuối không giới hạn.");
                decimal low = progressive ? start * factor : 0;
                decimal high = r.IsNull("DenM3") ? volume : (int)r["DenM3"] * (progressive ? factor : 1);
                if (low != decimal.Truncate(low) || high != decimal.Truncate(high)) throw new InvalidOperationException("Ngưỡng bậc sau nhân hệ số phải là số m³ nguyên theo cấu trúc dữ liệu hiện tại.");
                if (!r.IsNull("DenM3")) { expected = (int)r["DenM3"]; if (expected <= start) throw new InvalidOperationException("Khoảng bậc giá không hợp lệ."); }
                int used = checked((int)Math.Max(0, Math.Min(volume, high) - Math.Min(volume, low)));
                if (used > 0) result.Add(new Charge { Tier = r, Volume = used, Amount = used * (decimal)r["DonGia"] });
                allocated += used;
            }
            if (allocated != volume) throw new InvalidOperationException("Biểu giá không phân bổ đủ sản lượng.");
            return result;
        }
        internal static decimal RoundMoney(decimal value) { return decimal.Round(value, 0, MidpointRounding.AwayFromZero); }
        internal static string Collect(GiaoDichNghiepVu tx, string invoice, decimal amount, string method, string reference, string note)
        {
            Require(tx, "Admin", "KeToan");
            if (amount <= 0 || amount != decimal.Truncate(amount)) throw new InvalidOperationException("Số tiền thu phải là số đồng nguyên lớn hơn 0.");
            if (method != "Tiền mặt" && method != "Chuyển khoản" && method != "VietQR") throw new InvalidOperationException("Hình thức thu không hợp lệ.");
            reference = (reference ?? "").Trim(); note = (note ?? "").Trim();
            if (method != "Tiền mặt") reference = Required(reference, 100, "Mã giao dịch ngân hàng đã đối chiếu");
            if (reference.Length > 100 || note.Length > 255) throw new InvalidOperationException("Mã giao dịch tối đa 100 ký tự, ghi chú tối đa 255 ký tự.");
            var rows = tx.Query("SELECT * FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHoaDon=@p0", invoice);
            if (rows.Rows.Count != 1) throw new InvalidOperationException("Hóa đơn không tồn tại.");
            var bill = rows.Rows[0]; string status = Convert.ToString(bill["TrangThai"]);
            if (status != "Chưa thanh toán" && status != "Thanh toán một phần") throw new InvalidOperationException("Chỉ thu hóa đơn đã phát hành còn nợ.");
            if (amount > (decimal)bill["TongTienThanhToan"] - (decimal)bill["SoTienDaThu"]) throw new InvalidOperationException("Số tiền thu vượt số dư thực tế. Hãy làm mới.");
            if (reference.Length > 0 && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM PhieuThu WITH(UPDLOCK,HOLDLOCK) WHERE MaGiaoDich=@p0 AND TrangThai=N'Hợp lệ'", reference)) > 0) throw new InvalidOperationException("Mã giao dịch đã được ghi nhận trên phiếu thu khác.");
            string id = "PT" + Guid.NewGuid().ToString("N").Substring(0, 28);
            tx.Execute("INSERT INTO PhieuThu(MaPhieuThu,MaHoaDon,SoTienThu,HinhThucTT,MaGiaoDich,MaNVThu,GhiChu) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)", id, invoice, amount, method, reference.Length == 0 ? null : reference, PhienDangNhap.MaNV, note);
            tx.Audit("Lập phiếu thu", "PhieuThu", id, null, "Hóa đơn=" + invoice + "; Số tiền=" + amount + "; Hình thức=" + method + "; Giao dịch=" + reference);
            return id;
        }
        internal static string CreateInvoice(GiaoDichNghiepVu tx, string contract, int month, int year, DateTime due)
        {
            Require(tx, "Admin", "KeToan");
            var start = new DateTime(year, month, 1); var end = start.AddMonths(1).AddDays(-1);
            if (due.Date < DateTime.Today) throw new InvalidOperationException("Hạn thanh toán không được trước ngày lập.");
            var h = tx.Query("SELECT h.*,l.LaLuyTien FROM HopDong h WITH(UPDLOCK,HOLDLOCK) JOIN LoaiKhachHang l ON l.MaLoaiKH=h.MaLoaiKH WHERE MaHopDong=@p0", contract);
            if (h.Rows.Count != 1) throw new InvalidOperationException("Hợp đồng không tồn tại.");
            var customer = h.Rows[0];
            if ((DateTime)customer["NgayKy"] > end || (!customer.IsNull("NgayThanhLy") && (DateTime)customer["NgayThanhLy"] < start)) throw new InvalidOperationException("Hợp đồng không có hiệu lực trong kỳ.");
            if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2 AND TrangThai<>N'Đã hủy'", contract, month, year)) > 0)
                throw new InvalidOperationException("Hợp đồng " + contract + " đã có hóa đơn trong kỳ.");
            var readings = tx.Query("SELECT * FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2", contract, month, year);
            if (readings.Rows.Count == 0 || readings.AsEnumerable().Any(r => Convert.ToString(r["TrangThai"]) != "Đã chốt" || !r.IsNull("MaHoaDon")))
                throw new InvalidOperationException("Phải chốt tất cả chỉ số của hợp đồng trong kỳ trước khi lập hóa đơn.");
            var meters = tx.Query(@"SELECT MaDongHo FROM DongHo WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND NgayLapDat<=@p2 AND (NgayThaoGo IS NULL OR NgayThaoGo>=@p1)", contract, start, end);
            if (meters.AsEnumerable().Any(m => !readings.AsEnumerable().Any(r => Equals(r["MaDongHo"], m["MaDongHo"])))) throw new InvalidOperationException("Còn đồng hồ trong kỳ chưa ghi chỉ số (kể cả đồng hồ đã thay).");
            var prices = tx.Query(@"SELECT * FROM DotBangGia WITH(UPDLOCK,HOLDLOCK) WHERE TrangThai<>N'Nháp' AND NgayHieuLuc<=@p0 AND (NgayHetHieuLuc IS NULL OR NgayHetHieuLuc>=@p1)", start, end);
            if (prices.Rows.Count != 1) throw new InvalidOperationException("Cần đúng một biểu giá đã duyệt bao phủ toàn bộ kỳ. Kỳ đổi giá giữa tháng cần quy tắc phân bổ riêng.");
            int price = (int)prices.Rows[0]["MaDotGia"];
            var bands = tx.Query("SELECT * FROM DonGiaBacThang WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 AND MaLoaiKH=@p1 ORDER BY BacThu", price, customer["MaLoaiKH"]);
            var taxes = tx.Query("SELECT * FROM CauHinhThuePhi WITH(UPDLOCK,HOLDLOCK) WHERE MaDotGia=@p0 AND MaLoaiKH=@p1", price, customer["MaLoaiKH"]);
            if (taxes.Rows.Count != 1) throw new InvalidOperationException("Chưa cấu hình thuế/phí cho đối tượng giá.");
            int volume = checked((int)readings.AsEnumerable().Sum(r => (long)(int)r["SanLuongM3"]));
            var lines = Calculate(bands, volume, (decimal)customer["HeSoDinhMuc"], !customer.IsNull("LaLuyTien") && (bool)customer["LaLuyTien"]);
            decimal water = lines.Sum(l => l.Amount), vatRate = (decimal)taxes.Rows[0]["TyLeVAT"], feeRate = (decimal)taxes.Rows[0]["TyLePhiBVMT"];
            decimal vat = RoundMoney(water * vatRate / 100), fee = RoundMoney(water * feeRate / 100);
            string id = NextInvoiceId(tx, month, year);
            tx.Execute(@"INSERT INTO HoaDon(MaHoaDon,MaHopDong,MaKH,MaDotGia,KyThang,KyNam,HanThanhToan,TongSanLuongM3,TyLeVATApDung,TyLePhiBVMTApDung,TienNuocTruocThue,TienVAT,TienPhiBVMT,TongTienThanhToan,MaNVLap)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14)", id, contract, customer["MaKH"], price, month, year, due.Date, volume, vatRate, feeRate, water, vat, fee, water + vat + fee, PhienDangNhap.MaNV);
            foreach (var line in lines) tx.Execute("INSERT INTO ChiTietHoaDon(MaHoaDon,MaDonGia,BacThu,TenBac,SoM3Tinh,DonGiaApDung,ThanhTien) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)", id, line.Tier["MaDonGia"], line.Tier["BacThu"], line.Tier["TenBac"], line.Volume, line.Tier["DonGia"], line.Amount);
            tx.Execute("UPDATE ChiSoNuoc SET MaHoaDon=@p3,TrangThai=N'Đã lập HĐ' WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2", contract, month, year, id);
            tx.Audit("Lập hóa đơn nháp", "HoaDon", id, null, "Sản lượng=" + volume + "; Tổng tiền=" + (water + vat + fee));
            return id;
        }
        internal static void Issue(GiaoDichNghiepVu tx, string id)
        {
            Require(tx, "Admin", "KeToan");
            var bills = tx.Query("SELECT * FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHoaDon=@p0", id);
            if (bills.Rows.Count != 1 || Convert.ToString(bills.Rows[0]["TrangThai"]) != "Nháp") throw new InvalidOperationException("Chỉ phát hành hóa đơn nháp.");
            var b = bills.Rows[0];
            if ((DateTime)b["HanThanhToan"] < DateTime.Today) throw new InvalidOperationException("Hóa đơn nháp đã quá hạn; hủy nháp và lập lại với hạn thanh toán mới.");
            if (Convert.ToDecimal(tx.Scalar("SELECT ISNULL(SUM(ThanhTien),0) FROM ChiTietHoaDon WHERE MaHoaDon=@p0", id)) != (decimal)b["TienNuocTruocThue"] || Convert.ToInt32(tx.Scalar("SELECT ISNULL(SUM(SanLuongM3),0) FROM ChiSoNuoc WHERE MaHoaDon=@p0", id)) != (int)b["TongSanLuongM3"])
                throw new InvalidOperationException("Chi tiết hóa đơn không khớp tổng hợp.");
            tx.Execute("UPDATE HoaDon SET TrangThai=CASE WHEN TongTienThanhToan=0 THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END,NgayPhatHanh=GETDATE() WHERE MaHoaDon=@p0", id);
            tx.Audit("Phát hành hóa đơn", "HoaDon", id, "Nháp", "Phát hành");
        }
        internal static void CancelInvoice(GiaoDichNghiepVu tx, string id, string reason, bool approvedTicket = false)
        {
            Require(tx, "Admin", "KeToan"); reason = Required(reason, 255, "Lý do hủy");
            var rows = tx.Query("SELECT * FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHoaDon=@p0", id);
            if (rows.Rows.Count != 1 || Convert.ToString(rows.Rows[0]["TrangThai"]) == "Đã hủy") throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã hủy.");
            string status = Convert.ToString(rows.Rows[0]["TrangThai"]);
            if (status != "Nháp" && (!approvedTicket || PhienDangNhap.VaiTro != "Admin")) throw new InvalidOperationException("Hóa đơn đã phát hành phải được Admin xử lý qua ticket.");
            if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM PhieuThu WITH(UPDLOCK,HOLDLOCK) WHERE MaHoaDon=@p0 AND TrangThai=N'Hợp lệ'", id)) > 0) throw new InvalidOperationException("Cần xử lý các phiếu thu hợp lệ qua ticket trước khi hủy hóa đơn.");
            tx.Execute("UPDATE HoaDon SET TrangThai=N'Đã hủy',LyDoHuy=@p1,MaNVHuy=@p2,NgayHuy=GETDATE() WHERE MaHoaDon=@p0", id, reason, PhienDangNhap.MaNV);
            tx.Execute("UPDATE ChiSoNuoc SET MaHoaDon=NULL,TrangThai=N'Đã chốt' WHERE MaHoaDon=@p0", id);
            tx.Audit("Hủy hóa đơn", "HoaDon", id, status, reason);
        }
        private static DataTable RunQuery(GiaoDichNghiepVu tx, KetNoi db, string sql, params object[] values)
        {
            if (tx != null) return tx.Query(sql, values);
            var parameters = new SqlParameter[values.Length];
            for (int i = 0; i < values.Length; i++) parameters[i] = new SqlParameter("@p" + i, values[i] ?? DBNull.Value);
            return db.ExecuteQuery(sql, parameters);
        }
        internal static InvoicePreview PreviewContract(string contract, int month, int year, GiaoDichNghiepVu tx = null)
        {
            var start = new DateTime(year, month, 1); var end = start.AddMonths(1).AddDays(-1);
            var db = tx == null ? new KetNoi() : null;
            var h = RunQuery(tx, db, @"SELECT h.*,k.HoTen,l.TenLoaiKH,l.LaLuyTien
                FROM HopDong h JOIN KhachHang k ON k.MaKH=h.MaKH JOIN LoaiKhachHang l ON l.MaLoaiKH=h.MaLoaiKH
                WHERE h.MaHopDong=@p0", contract);
            if (h.Rows.Count != 1) throw new InvalidOperationException("Hợp đồng không tồn tại.");
            var customer = h.Rows[0];
            var readings = RunQuery(tx, db, "SELECT SanLuongM3 FROM ChiSoNuoc WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2 AND TrangThai=N'Đã chốt' AND MaHoaDon IS NULL", contract, month, year);
            var prices = RunQuery(tx, db, "SELECT * FROM DotBangGia WHERE TrangThai<>N'Nháp' AND NgayHieuLuc<=@p0 AND (NgayHetHieuLuc IS NULL OR NgayHetHieuLuc>=@p1)", start, end);
            if (prices.Rows.Count != 1) throw new InvalidOperationException("Cần đúng một biểu giá đã duyệt bao phủ toàn bộ kỳ.");
            int price = (int)prices.Rows[0]["MaDotGia"];
            var bands = RunQuery(tx, db, "SELECT * FROM DonGiaBacThang WHERE MaDotGia=@p0 AND MaLoaiKH=@p1 ORDER BY BacThu", price, customer["MaLoaiKH"]);
            var taxes = RunQuery(tx, db, "SELECT * FROM CauHinhThuePhi WHERE MaDotGia=@p0 AND MaLoaiKH=@p1", price, customer["MaLoaiKH"]);
            if (taxes.Rows.Count != 1) throw new InvalidOperationException("Chưa cấu hình thuế/phí cho đối tượng giá.");
            int volume = checked((int)readings.AsEnumerable().Sum(r => (long)(int)r["SanLuongM3"]));
            decimal factor = (decimal)customer["HeSoDinhMuc"];
            bool progressive = !customer.IsNull("LaLuyTien") && (bool)customer["LaLuyTien"];
            var charges = Calculate(bands, volume, factor, progressive);
            decimal water = charges.Sum(l => l.Amount), vatRate = (decimal)taxes.Rows[0]["TyLeVAT"], feeRate = (decimal)taxes.Rows[0]["TyLePhiBVMT"];
            decimal vat = RoundMoney(water * vatRate / 100), fee = RoundMoney(water * feeRate / 100);
            var table = new DataTable();
            table.Columns.Add("TenBac", typeof(string));
            table.Columns.Add("SoM3Tinh", typeof(int));
            table.Columns.Add("DonGiaApDung", typeof(decimal));
            table.Columns.Add("ThanhTien", typeof(decimal));
            foreach (var c in charges) table.Rows.Add(Convert.ToString(c.Tier["TenBac"]), c.Volume, (decimal)c.Tier["DonGia"], c.Amount);
            return new InvoicePreview
            {
                MaHopDong = Convert.ToString(customer["MaHopDong"]),
                MaKH = Convert.ToString(customer["MaKH"]),
                HoTen = Convert.ToString(customer["HoTen"]),
                TenLoaiKH = Convert.ToString(customer["TenLoaiKH"]),
                Volume = volume,
                Factor = factor,
                Water = water,
                VatRate = vatRate,
                Vat = vat,
                FeeRate = feeRate,
                Fee = fee,
                Total = water + vat + fee,
                Lines = table
            };
        }
        internal static DataTable QueryPendingContracts(int month, int year, string routeCode = null, GiaoDichNghiepVu tx = null)
        {
            var start = new DateTime(year, month, 1); var end = start.AddMonths(1).AddDays(-1);
            string route = (routeCode ?? "").Trim();
            var db = tx == null ? new KetNoi() : null;
            const string sql = @"
                SELECT h.MaHopDong,
                       h.MaKH,
                       k.HoTen,
                       h.MaTuyen,
                       t.TenTuyen,
                       l.TenLoaiKH,
                       ISNULL(cs.SanLuongM3, 0) AS SanLuongM3,
                       ISNULL(dh.SoDongHo, 0) AS SoDongHo,
                       ISNULL(cs.SoDaChot, 0) AS SoDaChot,
                       CAST(CASE
                           WHEN ISNULL(dh.SoDongHo, 0) > 0
                            AND ISNULL(cs.TongBanGhi, 0) > 0
                            AND ISNULL(cs.SoKhongHopLe, 0) = 0
                            AND ISNULL(dh.SoChuaGhi, 0) = 0
                           THEN 1 ELSE 0 END AS BIT) AS DuDieuKien,
                       CASE
                           WHEN ISNULL(dh.SoDongHo, 0) > 0
                            AND ISNULL(cs.TongBanGhi, 0) > 0
                            AND ISNULL(cs.SoKhongHopLe, 0) = 0
                            AND ISNULL(dh.SoChuaGhi, 0) = 0
                           THEN N'Đã chốt'
                           WHEN ISNULL(dh.SoDongHo, 0) = 0 THEN N'Chưa lắp đồng hồ'
                           ELSE N'Chờ chốt (' + CAST(ISNULL(cs.SoDaChot, 0) AS NVARCHAR(10)) + N'/' + CAST(ISNULL(dh.SoDongHo, 0) AS NVARCHAR(10)) + N' ĐH)'
                       END AS TrangThai,
                       h.MaKH + N' - ' + k.HoTen + N' (' + h.MaHopDong + N' | ' + t.TenTuyen + N' | ' + CAST(ISNULL(cs.SanLuongM3, 0) AS NVARCHAR(20)) + N' m³)' AS HienThi
                FROM HopDong h
                INNER JOIN KhachHang k ON k.MaKH = h.MaKH
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                INNER JOIN LoaiKhachHang l ON l.MaLoaiKH = h.MaLoaiKH
                OUTER APPLY (
                    SELECT COUNT(*) AS SoDongHo,
                           SUM(CASE WHEN c2.MaChiSo IS NULL THEN 1 ELSE 0 END) AS SoChuaGhi
                    FROM DongHo d
                    LEFT JOIN ChiSoNuoc c2 ON c2.MaHopDong = h.MaHopDong AND c2.MaDongHo = d.MaDongHo
                        AND c2.KyThang = @p0 AND c2.KyNam = @p1
                        AND c2.TrangThai = N'Đã chốt' AND c2.MaHoaDon IS NULL
                    WHERE d.MaHopDong = h.MaHopDong
                      AND d.NgayLapDat <= @p3
                      AND (d.NgayThaoGo IS NULL OR d.NgayThaoGo >= @p2)
                ) dh
                OUTER APPLY (
                    SELECT COUNT(*) AS TongBanGhi,
                           SUM(CASE WHEN c.TrangThai = N'Đã chốt' AND c.MaHoaDon IS NULL THEN 1 ELSE 0 END) AS SoDaChot,
                           SUM(CASE WHEN c.TrangThai <> N'Đã chốt' OR c.MaHoaDon IS NOT NULL THEN 1 ELSE 0 END) AS SoKhongHopLe,
                           SUM(CASE WHEN c.TrangThai = N'Đã chốt' AND c.MaHoaDon IS NULL THEN c.SanLuongM3 ELSE 0 END) AS SanLuongM3
                    FROM ChiSoNuoc c
                    WHERE c.MaHopDong = h.MaHopDong AND c.KyThang = @p0 AND c.KyNam = @p1
                ) cs
                WHERE h.NgayKy <= @p3
                  AND (h.NgayThanhLy IS NULL OR h.NgayThanhLy >= @p2)
                  AND (@p4 = '' OR h.MaTuyen = @p4)
                  AND NOT EXISTS (
                      SELECT 1 FROM HoaDon hd
                      WHERE hd.MaHopDong = h.MaHopDong AND hd.KyThang = @p0 AND hd.KyNam = @p1 AND hd.TrangThai <> N'Đã hủy'
                  )
                  AND (ISNULL(cs.TongBanGhi, 0) > 0 OR ISNULL(dh.SoDongHo, 0) > 0)
                ORDER BY DuDieuKien DESC, h.MaTuyen ASC, h.MaHopDong ASC";
            return RunQuery(tx, db, sql, month, year, start, end, route);
        }
        internal static List<string> CreateInvoicesByScope(GiaoDichNghiepVu tx, int month, int year, DateTime due, string routeCode = null, bool issueImmediately = false)
        {
            Require(tx, "Admin", "KeToan");
            var pending = QueryPendingContracts(month, year, routeCode, tx);
            var contracts = pending.AsEnumerable()
                .Where(r => Convert.ToBoolean(r["DuDieuKien"]))
                .Select(r => Convert.ToString(r["MaHopDong"]))
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToArray();
            if (contracts.Length == 0)
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(routeCode)
                    ? "Không có hợp đồng nào đã chốt đủ chỉ số chờ lập hóa đơn trong kỳ."
                    : "Tuyến đã chọn chưa có hợp đồng nào chốt đủ chỉ số để lập hóa đơn.");
            var created = new List<string>();
            foreach (string contract in contracts)
            {
                string id = CreateInvoice(tx, contract, month, year, due);
                if (issueImmediately) Issue(tx, id);
                created.Add(id);
            }
            return created;
        }
        internal static int IssueInvoicesByScope(GiaoDichNghiepVu tx, int month, int year, string routeCode = null)
        {
            Require(tx, "Admin", "KeToan");
            string route = (routeCode ?? "").Trim();
            var drafts = tx.Query(@"SELECT hd.MaHoaDon FROM HoaDon hd WITH(UPDLOCK,HOLDLOCK)
                JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                WHERE hd.KyThang = @p0 AND hd.KyNam = @p1 AND hd.TrangThai = N'Nháp'
                  AND hd.HanThanhToan >= @p2 AND (@p3 = '' OR h.MaTuyen = @p3)
                ORDER BY hd.MaHoaDon", month, year, DateTime.Today, route);
            if (drafts.Rows.Count == 0)
                throw new InvalidOperationException("Không có hóa đơn nháp còn hạn thanh toán trong phạm vi đã chọn.");
            foreach (DataRow r in drafts.Rows)
                Issue(tx, Convert.ToString(r["MaHoaDon"]));
            return drafts.Rows.Count;
        }
    }
}
