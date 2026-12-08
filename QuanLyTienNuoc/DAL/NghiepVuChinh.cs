using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    internal static class NghiepVuChinh
    {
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
        // Ngưỡng bậc nhân HeSoDinhMuc của hợp đồng; không tự suy diễn hệ số từ số nhân khẩu.
        internal static List<Charge> Calculate(DataTable tiers, int volume, decimal factor, bool progressive)
        {
            if (volume < 0 || factor <= 0) throw new InvalidOperationException("Sản lượng hoặc hệ số định mức không hợp lệ.");
            var rows = tiers.AsEnumerable().OrderBy(r => (int)r["BacThu"]).ToArray();
            if (rows.Length != (progressive ? 4 : 1)) throw new InvalidOperationException("Biểu giá cần đủ 4 bậc sinh hoạt hoặc 1 đơn giá cho loại khách hàng khác.");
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
            string id = "HD" + Guid.NewGuid().ToString("N").Substring(0, 28);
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
    }
}
