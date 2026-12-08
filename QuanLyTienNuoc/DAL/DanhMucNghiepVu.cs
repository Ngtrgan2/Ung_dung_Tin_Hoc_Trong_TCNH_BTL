using System;
using System.Data;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    internal static class DanhMucNghiepVu
    {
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
            if (!string.IsNullOrEmpty(employee) && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM NhanVien WHERE MaNV=@p0 AND TrangThai=1", employee)) != 1) throw new InvalidOperationException("Nhân viên phụ trách phải đang hoạt động.");
            if (!active && Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HopDong WITH(UPDLOCK,HOLDLOCK) WHERE MaTuyen=@p0 AND TrangThai=N'Đang hiệu lực'", id)) > 0) throw new InvalidOperationException("Cần chuyển hoặc thanh lý hợp đồng hiệu lực trước khi ngừng tuyến.");
            object staff = string.IsNullOrEmpty(employee) ? null : (object)employee;
            if (original == null) tx.Execute("INSERT INTO TuyenNuoc(MaTuyen,TenTuyen,KhuVuc,MaNVPhuTrach,TrangThai) VALUES(@p0,@p1,@p2,@p3,@p4)", id, name, area, staff, active);
            else tx.Execute("UPDATE TuyenNuoc SET TenTuyen=@p1,KhuVuc=@p2,MaNVPhuTrach=@p3,TrangThai=@p4 WHERE MaTuyen=@p0", id, name, area, staff, active);
            tx.Audit("Lưu tuyến cấp nước", "TuyenNuoc", id, original == null ? null : string.Join(";", original.ItemArray), name + "; Phụ trách=" + employee + "; Hoạt động=" + active);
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
