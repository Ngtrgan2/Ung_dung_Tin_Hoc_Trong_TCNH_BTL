using System;
using System.Data;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    internal static class DanhMucNghiepVu
    {
        internal static void RequireCustomer(GiaoDichNghiepVu tx, string id)
        {
            NghiepVuChinh.Require(tx, "Admin", "GhiChiSo");
            // Hồ sơ dùng chung nhiều tuyến chỉ Admin được sửa nếu có tuyến ngoài phạm vi.
            if (PhienDangNhap.VaiTro == "GhiChiSo" && Convert.ToInt32(tx.Scalar(@"SELECT COUNT(*) FROM HopDong h
                LEFT JOIN TuyenNuoc t ON t.MaTuyen=h.MaTuyen WHERE h.MaKH=@p0
                AND (t.MaNVPhuTrach IS NULL OR t.MaNVPhuTrach<>@p1)", id, PhienDangNhap.MaNV)) > 0)
                throw new InvalidOperationException("Khách hàng có hợp đồng ngoài tuyến phụ trách. Admin cần cập nhật hồ sơ dùng chung.");
        }
        internal static void SaveCustomer(GiaoDichNghiepVu tx, bool create, string id, string name, string identity, string address, string phone, string email, string status)
        {
            RequireCustomer(tx, id);
            id = NghiepVuChinh.Required(id, 20, "Mã khách hàng");
            name = NghiepVuChinh.Required(name, 100, "Tên khách hàng");
            identity = NghiepVuChinh.Required(identity, 20, "Số CCCD / Mã số thuế");
            address = NghiepVuChinh.Required(address, 255, "Địa chỉ");
            var current = tx.Query("SELECT * FROM KhachHang WITH(UPDLOCK,HOLDLOCK) WHERE MaKH=@p0", id);
            if (create ? current.Rows.Count != 0 : current.Rows.Count != 1) throw new InvalidOperationException("Mã khách hàng đã tồn tại hoặc không còn tồn tại. Hãy làm mới.");
            if (status != "Đang hoạt động" && status != "Ngừng giao dịch") throw new InvalidOperationException("Trạng thái khách hàng không hợp lệ.");
            if (status == "Ngừng giao dịch" && (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HopDong WITH(UPDLOCK,HOLDLOCK) WHERE MaKH=@p0 AND TrangThai<>N'Đã thanh lý'", id)) > 0
                || Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaKH=@p0 AND TrangThai<>N'Đã hủy' AND TongTienThanhToan>SoTienDaThu", id)) > 0))
                throw new InvalidOperationException("Cần thanh lý các hợp đồng và thanh toán hết công nợ trước khi ngừng giao dịch.");
            if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM KhachHang WHERE CCCD_MST=@p0 AND MaKH<>@p1", identity, id)) > 0)
                throw new InvalidOperationException("CCCD / MST đã thuộc khách hàng khác.");
            object[] args = { id, name, identity, address, string.IsNullOrEmpty(phone) ? null : phone, string.IsNullOrEmpty(email) ? null : email, status };
            tx.Execute(create ? "INSERT INTO KhachHang(MaKH,HoTen,CCCD_MST,DiaChiLienHe,SoDienThoai,Email,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)"
                : "UPDATE KhachHang SET HoTen=@p1,CCCD_MST=@p2,DiaChiLienHe=@p3,SoDienThoai=@p4,Email=@p5,TrangThai=@p6 WHERE MaKH=@p0", args);
            tx.Audit("Lưu khách hàng", "KhachHang", id, create ? null : string.Join(";", current.Rows[0].ItemArray), string.Join(";", args));
        }
        internal static void ValidateContractState(string status, DateTime signed, DateTime? ended, int people, decimal factor, bool progressive)
        {
            if (status != "Đang hiệu lực" && status != "Tạm ngừng" && status != "Đã thanh lý") throw new InvalidOperationException("Trạng thái hợp đồng không hợp lệ.");
            if ((status == "Đã thanh lý") != ended.HasValue || (ended.HasValue && (ended.Value < signed || ended.Value > DateTime.Today)))
                throw new InvalidOperationException("Chỉ hợp đồng đã thanh lý mới có ngày thanh lý; ngày này phải từ ngày ký đến hôm nay.");
            if (people < 1 || factor <= 0 || (progressive && factor != decimal.Truncate(factor)))
                throw new InvalidOperationException("Số nhân khẩu phải dương; hệ số định mức sinh hoạt phải là số nguyên dương để ngưỡng m³ luôn nguyên.");
            if (!progressive && (people != 1 || factor != 1)) throw new InvalidOperationException("Loại không lũy tiến dùng 1 nhân khẩu và hệ số 1.");
        }
        internal static void SaveContract(GiaoDichNghiepVu tx, bool create, string id, string customer, string route, string type, string address, int people, decimal factor, DateTime signed, DateTime? ended, string status)
        {
            NghiepVuChinh.RequireRoute(tx, route);
            id = NghiepVuChinh.Required(id, 25, "Mã hợp đồng");
            address = NghiepVuChinh.Required(address, 255, "Địa chỉ sử dụng");
            var current = tx.Query("SELECT * FROM HopDong WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0", id);
            if (create ? current.Rows.Count != 0 : current.Rows.Count != 1) throw new InvalidOperationException("Mã hợp đồng đã tồn tại hoặc không còn tồn tại. Hãy làm mới.");
            if (!create)
            {
                NghiepVuChinh.RequireRoute(tx, Convert.ToString(current.Rows[0]["MaTuyen"]));
                if (Convert.ToString(current.Rows[0]["MaKH"]) != customer) throw new InvalidOperationException("Không đổi chủ khách hàng của hợp đồng đã lưu.");
                if (Convert.ToString(current.Rows[0]["TrangThai"]) == "Đã thanh lý") throw new InvalidOperationException("Giữ nguyên lịch sử hợp đồng đã thanh lý. Hãy ký hợp đồng mới.");
            }
            var kind = tx.Query("SELECT LaLuyTien FROM LoaiKhachHang WHERE MaLoaiKH=@p0", type);
            if (kind.Rows.Count != 1) throw new InvalidOperationException("Loại khách hàng không tồn tại.");
            ValidateContractState(status, signed, ended, people, factor, Convert.ToBoolean(kind.Rows[0][0]));
            if (create || status != "Đã thanh lý")
            {
                if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM KhachHang WITH(UPDLOCK,HOLDLOCK) WHERE MaKH=@p0 AND TrangThai=N'Đang hoạt động'", customer)) != 1)
                    throw new InvalidOperationException("Khách hàng đã ngừng giao dịch.");
                if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM TuyenNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaTuyen=@p0 AND TrangThai=1", route)) != 1)
                    throw new InvalidOperationException("Tuyến cấp nước đã ngừng hoạt động.");
            }
            if (status == "Đã thanh lý" && (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM DongHo WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND (TrangThai=N'Hoạt động' OR NgayThaoGo IS NULL)", id)) > 0
                || Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND TrangThai<>N'Đã hủy' AND TongTienThanhToan>SoTienDaThu", id)) > 0))
                throw new InvalidOperationException("Cần tháo đồng hồ và thanh toán hết hóa đơn trước khi thanh lý.");
            object[] args = { id, customer, route, type, address, people, factor, signed.Date, ended, status };
            tx.Execute(create ? "INSERT INTO HopDong(MaHopDong,MaKH,MaTuyen,MaLoaiKH,DiaChiSuDung,SoNhanKhau,HeSoDinhMuc,NgayKy,NgayThanhLy,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9)"
                : "UPDATE HopDong SET MaKH=@p1,MaTuyen=@p2,MaLoaiKH=@p3,DiaChiSuDung=@p4,SoNhanKhau=@p5,HeSoDinhMuc=@p6,NgayKy=@p7,NgayThanhLy=@p8,TrangThai=@p9 WHERE MaHopDong=@p0", args);
            tx.Audit("Lưu hợp đồng", "HopDong", id, create ? null : string.Join(";", current.Rows[0].ItemArray), string.Join(";", args));
        }
        internal static void SaveRoute(GiaoDichNghiepVu tx, DataRow original, string id, string name, string area, string employee, bool active)
        {
            NghiepVuChinh.Require(tx, "Admin", "GhiChiSo");
            id = NghiepVuChinh.Required(id, 20, "Mã tuyến"); name = NghiepVuChinh.Required(name, 100, "Tên tuyến");
            if (area.Length > 100) throw new InvalidOperationException("Khu vực tối đa 100 ký tự.");
            var current = tx.Query("SELECT *,CASE WHEN TrangThai=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TenTrangThai FROM TuyenNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaTuyen=@p0", id);
            if (original == null && current.Rows.Count > 0) throw new InvalidOperationException("Mã tuyến đã tồn tại.");
            if (original != null)
            {
                if (id != Convert.ToString(original["MaTuyen"]) || current.Rows.Count != 1) throw new InvalidOperationException("Không được đổi mã tuyến đã lưu.");
                NghiepVuChinh.RequireRoute(tx, id);
                NghiepVuChinh.Unchanged(original, current.Rows[0], "TenTuyen", "KhuVuc", "MaNVPhuTrach");
                if (Convert.ToString(original["TrangThai"]) != Convert.ToString(current.Rows[0]["TenTrangThai"])) throw new InvalidOperationException("Trạng thái tuyến đã thay đổi. Hãy làm mới.");
            }
            if (PhienDangNhap.VaiTro == "GhiChiSo" && employee != PhienDangNhap.MaNV) throw new InvalidOperationException("Nhân viên kinh doanh chỉ được tạo/quản lý tuyến do mình phụ trách; Admin thực hiện phân công lại.");
            if (!string.IsNullOrEmpty(employee) && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM NhanVien WHERE MaNV=@p0 AND TrangThai=1 AND ChucVu=N'Ghi chỉ số' AND EXISTS(SELECT 1 FROM TaiKhoan tk WHERE tk.MaNV=NhanVien.MaNV AND tk.VaiTro='GhiChiSo' AND tk.TrangThai=1)", employee)) != 1) throw new InvalidOperationException("Nhân viên phụ trách phải có chức vụ Ghi chỉ số và tài khoản GhiChiSo đang hoạt động.");
            if (!active && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HopDong WITH(UPDLOCK,HOLDLOCK) WHERE MaTuyen=@p0 AND TrangThai<>N'Đã thanh lý'", id)) > 0) throw new InvalidOperationException("Cần chuyển hoặc thanh lý hợp đồng hiệu lực hoặc tạm ngừng trước khi ngừng tuyến.");
            object staff = string.IsNullOrEmpty(employee) ? null : (object)employee;
            if (original == null) tx.Execute("INSERT INTO TuyenNuoc(MaTuyen,TenTuyen,KhuVuc,MaNVPhuTrach,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4)", id, name, area, staff, active);
            else tx.Execute("UPDATE TuyenNuoc SET TenTuyen=@p1,KhuVuc=@p2,MaNVPhuTrach=@p3,TrangThai=@p4 WHERE MaTuyen=@p0", id, name, area, staff, active);
            tx.Audit("Lưu tuyến cấp nước", "TuyenNuoc", id, original == null ? null : string.Join(";", original.ItemArray), name + "; Phụ trách=" + employee + "; Hoạt động=" + active);
        }
        internal static void SaveStaff(GiaoDichNghiepVu tx, DataRow original, string id, string name, string role, string phone, string email, bool active)
        {
            NghiepVuChinh.Require(tx, "Admin");
            id = NghiepVuChinh.Required(id, 20, "Mã nhân viên"); name = NghiepVuChinh.Required(name, 100, "Họ và tên");
            role = NghiepVuChinh.Required(role, 50, "Chức vụ");
            if (phone.Length > 20) throw new InvalidOperationException("Số điện thoại tối đa 20 ký tự.");
            if (email.Length > 100) throw new InvalidOperationException("Email tối đa 100 ký tự.");
            var current = tx.Query("SELECT *,CASE WHEN TrangThai=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TenTrangThai FROM NhanVien WITH(UPDLOCK,HOLDLOCK) WHERE MaNV=@p0", id);
            if (original == null && current.Rows.Count > 0) throw new InvalidOperationException("Mã nhân viên đã tồn tại.");
            if (original != null)
            {
                if (id != Convert.ToString(original["MaNV"]) || current.Rows.Count != 1) throw new InvalidOperationException("Không được đổi mã nhân viên đã lưu.");
                NghiepVuChinh.Unchanged(original, current.Rows[0], "HoTen", "ChucVu", "SoDienThoai", "Email");
                if (Convert.ToString(original["TrangThai"]) != Convert.ToString(current.Rows[0]["TenTrangThai"])) throw new InvalidOperationException("Trạng thái nhân viên đã thay đổi. Hãy làm mới.");
            }
            if (!active && id == PhienDangNhap.MaNV) throw new InvalidOperationException("Không thể ngừng dùng nhân viên đang đăng nhập.");
            object p = string.IsNullOrEmpty(phone) ? null : (object)phone;
            object em = string.IsNullOrEmpty(email) ? null : (object)email;
            if (original == null) tx.Execute("INSERT INTO NhanVien(MaNV,HoTen,ChucVu,SoDienThoai,Email,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)", id, name, role, p, em, active);
            else tx.Execute("UPDATE NhanVien SET HoTen=@p1,ChucVu=@p2,SoDienThoai=@p3,Email=@p4,TrangThai=@p5 WHERE MaNV=@p0", id, name, role, p, em, active);
            tx.Audit("Lưu hồ sơ nhân viên", "NhanVien", id, original == null ? null : string.Join(";", original.ItemArray), name + "; Chức vụ=" + role + "; Hoạt động=" + active);
        }
        internal static void SaveMeter(GiaoDichNghiepVu tx, DataRow original, string id, string serial, string contract, int initial, int limit, DateTime installed, DateTime? inspection, DateTime? removed, int final, string status)
        {
            id = NghiepVuChinh.Required(id, 20, "Mã đồng hồ"); serial = NghiepVuChinh.Required(serial, 50, "Số sê-ri"); contract = NghiepVuChinh.Required(contract, 25, "Mã hợp đồng");
            var h = tx.Query("SELECT * FROM HopDong WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0", contract);
            if (h.Rows.Count != 1) throw new InvalidOperationException("Không tìm thấy hợp đồng cấp nước.");
            NghiepVuChinh.RequireRoute(tx, Convert.ToString(h.Rows[0]["MaTuyen"]));
            if (limit <= 0 || initial < 0 || initial >= limit || final < 0 || final >= limit) throw new InvalidOperationException("Chỉ số phải không âm và nhỏ hơn mốc quay vòng.");
            if (installed.Date > DateTime.Today || installed < (DateTime)h.Rows[0]["NgayKy"] || (inspection.HasValue && inspection.Value < installed)) throw new InvalidOperationException("Ngày lắp/kiểm định không hợp lệ.");
            if (status != "Hoạt động" && status != "Đã thay thế" && status != "Hỏng/Ngừng sử dụng") throw new InvalidOperationException("Chọn trạng thái đồng hồ.");
            if ((status == "Hoạt động") == removed.HasValue || (removed.HasValue && (removed.Value < installed || removed.Value > DateTime.Today))) throw new InvalidOperationException("Đồng hồ ngừng/thay thế cần ngày tháo hợp lệ; đồng hồ hoạt động không có ngày tháo.");
            var current = tx.Query("SELECT * FROM DongHo WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0", id);
            if (original == null && current.Rows.Count > 0) throw new InvalidOperationException("Mã đồng hồ đã tồn tại.");
            if (original != null)
            {
                if (id != Convert.ToString(original["MaDongHo"]) || current.Rows.Count != 1) throw new InvalidOperationException("Không được đổi mã đồng hồ đã lưu.");
                NghiepVuChinh.Unchanged(original, current.Rows[0], "MaHopDong", "SoSeri", "ChiSoBanDau", "HeSoQuayVong", "NgayLapDat", "HanKiemDinh", "NgayThaoGo", "ChiSoCuoiCung", "TrangThai");
                if (contract != Convert.ToString(original["MaHopDong"])) throw new InvalidOperationException("Không chuyển đồng hồ đã lưu sang hợp đồng khác.");
                if (Convert.ToString(original["TrangThai"]) != "Hoạt động") throw new InvalidOperationException("Hồ sơ đồng hồ đã tháo được giữ nguyên để bảo toàn lịch sử.");
            }
            else if (Convert.ToString(h.Rows[0]["TrangThai"]) != "Đang hiệu lực") throw new InvalidOperationException("Chỉ lắp đồng hồ mới cho hợp đồng đang hiệu lực.");
            DateTime affected = removed ?? installed;
            if ((original == null || removed.HasValue) && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WITH(UPDLOCK,HOLDLOCK) WHERE MaHopDong=@p0 AND KyThang=@p1 AND KyNam=@p2 AND TrangThai<>N'Đã hủy'", contract, affected.Month, affected.Year)) > 0)
                throw new InvalidOperationException("Kỳ lắp/tháo đã có hóa đơn. Cần xử lý hóa đơn qua ticket trước khi thay đổi đồng hồ.");
            var readings = tx.Query("SELECT * FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0 ORDER BY KyNam DESC,KyThang DESC", id);
            if (readings.Rows.Count > 0)
            {
                if (original != null && (initial != (int)original["ChiSoBanDau"] || limit != (int)original["HeSoQuayVong"] || installed != (DateTime)original["NgayLapDat"] || serial != Convert.ToString(original["SoSeri"]))) throw new InvalidOperationException("Đồng hồ đã ghi số: không được đổi sê-ri, chỉ số gốc, ngày lắp hoặc mốc quay vòng.");
                if (removed.HasValue)
                {
                    var last = readings.Rows[0];
                    if (Convert.ToString(last["TrangThai"]) == "Mới nhập" || Convert.ToString(last["LoaiGhiSo"]) != "Chốt thay đồng hồ" || final != (int)last["ChiSoMoi"] || removed.Value.Month != Convert.ToInt32(last["KyThang"]) || removed.Value.Year != Convert.ToInt32(last["KyNam"]))
                        throw new InvalidOperationException("Trước khi tháo, ghi và chốt chỉ số loại 'Chốt thay đồng hồ' trong đúng kỳ tháo; chỉ số cuối phải trùng bản ghi này.");
                }
            }
            else if (removed.HasValue) throw new InvalidOperationException("Cần ghi/chốt chỉ số cuối trước khi tháo đồng hồ.");
            if (original == null && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM DongHo WHERE MaHopDong=@p0 AND (NgayThaoGo IS NULL OR NgayThaoGo>@p1)", contract, installed)) > 0) throw new InvalidOperationException("Cần tháo đồng hồ cũ trước ngày lắp đồng hồ mới (có thể cùng ngày).");
            object[] args = { id, contract, serial, initial, limit, installed.Date, inspection, removed, removed.HasValue ? (object)final : null, status };
            if (original == null) tx.Execute("INSERT INTO DongHo(MaDongHo,MaHopDong,SoSeri,ChiSoBanDau,HeSoQuayVong,NgayLapDat,HanKiemDinh,NgayThaoGo,ChiSoCuoiCung,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9)", args);
            else tx.Execute("UPDATE DongHo SET SoSeri=@p2,ChiSoBanDau=@p3,HeSoQuayVong=@p4,NgayLapDat=@p5,HanKiemDinh=@p6,NgayThaoGo=@p7,ChiSoCuoiCung=@p8,TrangThai=@p9 WHERE MaDongHo=@p0", args);
            tx.Audit("Lưu hồ sơ đồng hồ", "DongHo", id, original == null ? null : string.Join(";", original.ItemArray), string.Join(";", args));
        }
    }
}
