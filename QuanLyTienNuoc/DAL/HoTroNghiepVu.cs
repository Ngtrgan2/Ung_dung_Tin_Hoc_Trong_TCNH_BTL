using System;
using System.Data;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.DAL
{
    internal static class HoTroNghiepVu
    {
        internal static int Send(GiaoDichNghiepVu tx, string type, string objectType, string objectId, string title, string content)
        {
            NghiepVuChinh.Require(tx, "Admin", "GhiChiSo", "KeToan", "LanhDao");
            title = NghiepVuChinh.Required(title, 150, "Tiêu đề"); content = NghiepVuChinh.Required(content, 10000, "Nội dung và số liệu đề xuất");
            if (type != "Hỗ trợ" && type != "Mở khóa chỉ số" && type != "Hủy hóa đơn" && type != "Hủy phiếu thu") throw new InvalidOperationException("Loại yêu cầu không hợp lệ.");
            string expected = type == "Mở khóa chỉ số" ? "ChiSoNuoc" : type == "Hủy hóa đơn" ? "HoaDon" : type == "Hủy phiếu thu" ? "PhieuThu" : "";
            if (type != "Hỗ trợ")
            {
                objectId = NghiepVuChinh.Required(objectId, 50, "Mã chứng từ"); objectType = expected;
                string query = type == "Mở khóa chỉ số" ? "SELECT h.MaTuyen FROM ChiSoNuoc c JOIN HopDong h ON h.MaHopDong=c.MaHopDong WHERE CONVERT(varchar(50),c.MaChiSo)=@p0" : type == "Hủy hóa đơn" ? "SELECT h.MaTuyen FROM HoaDon b JOIN HopDong h ON h.MaHopDong=b.MaHopDong WHERE b.MaHoaDon=@p0" : "SELECT h.MaTuyen FROM PhieuThu p JOIN HoaDon b ON b.MaHoaDon=p.MaHoaDon JOIN HopDong h ON h.MaHopDong=b.MaHopDong WHERE p.MaPhieuThu=@p0";
                var found = tx.Query(query, objectId); if (found.Rows.Count != 1) throw new InvalidOperationException("Không tìm thấy chứng từ cần xử lý.");
                if (PhienDangNhap.VaiTro == "GhiChiSo") NghiepVuChinh.RequireRoute(tx, Convert.ToString(found.Rows[0]["MaTuyen"]));
            }
            int id = Convert.ToInt32(tx.Scalar(@"INSERT INTO YeuCauHoTro(MaTKNguoiGui,LoaiYeuCau,LoaiDoiTuong,MaDoiTuong,TieuDe,NoiDung)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5); SELECT SCOPE_IDENTITY();", PhienDangNhap.MaTK, type, objectType, objectId, title, content));
            tx.Audit("Gửi yêu cầu hỗ trợ", "YeuCauHoTro", id, null, title); return id;
        }
        internal static void Process(GiaoDichNghiepVu tx, DataRow original, string status, string feedback)
        {
            NghiepVuChinh.Require(tx, "Admin");
            if (original == null) throw new InvalidOperationException("Chọn yêu cầu cần xử lý.");
            feedback = NghiepVuChinh.Required(feedback, 10000, "Phản hồi xử lý");
            if (status != "Đang xử lý" && status != "Xong" && status != "Từ chối") throw new InvalidOperationException("Chọn trạng thái xử lý.");
            var rows = tx.Query("SELECT * FROM YeuCauHoTro WITH(UPDLOCK,HOLDLOCK) WHERE MaTicket=@p0", original["MaTicket"]);
            if (rows.Rows.Count != 1) throw new InvalidOperationException("Yêu cầu không còn tồn tại.");
            var r = rows.Rows[0]; NghiepVuChinh.Unchanged(original, r, "TrangThai", "PhanHoiXuLy", "MaTKNguoiXuLy");
            if (Convert.ToString(r["TrangThai"]) == "Xong" || Convert.ToString(r["TrangThai"]) == "Từ chối") throw new InvalidOperationException("Yêu cầu đã đóng; tạo yêu cầu mới nếu cần xử lý thêm.");
            string id = Convert.ToString(r["MaDoiTuong"]), type = Convert.ToString(r["LoaiYeuCau"]);
            string reason = "Ticket #" + r["MaTicket"] + ": " + feedback; if (reason.Length > 255) reason = reason.Substring(0, 255);
            if (status == "Xong")
            {
                if(type != "Hỗ trợ" && type != "Hủy hóa đơn" && type != "Hủy phiếu thu" && type != "Mở khóa chỉ số")
                    throw new InvalidOperationException("Yêu cầu cũ chưa chỉ rõ thao tác. Phản hồi hướng dẫn người gửi tạo yêu cầu mới với loại Mở khóa chỉ số/Hủy hóa đơn/Hủy phiếu thu trước khi xử lý dữ liệu.");
                if (type == "Hủy hóa đơn") NghiepVuChinh.CancelInvoice(tx, id, reason, true);
                else if (type == "Hủy phiếu thu")
                {
                    var receipts = tx.Query("SELECT * FROM PhieuThu WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieuThu=@p0", id);
                    if (receipts.Rows.Count != 1 || Convert.ToString(receipts.Rows[0]["TrangThai"]) != "Hợp lệ") throw new InvalidOperationException("Phiếu thu không còn hợp lệ để hủy.");
                    tx.Execute("UPDATE PhieuThu SET TrangThai=N'Đã hủy',LyDoHuy=@p1,MaNVHuy=@p2,NgayHuy=GETDATE() WHERE MaPhieuThu=@p0", id, reason, PhienDangNhap.MaNV);
                    tx.Audit("Hủy phiếu thu qua ticket", "PhieuThu", id, "Hợp lệ", reason);
                }
                else if (type == "Mở khóa chỉ số")
                {
                    var readings = tx.Query("SELECT * FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE CONVERT(varchar(50),MaChiSo)=@p0", id);
                    if (readings.Rows.Count != 1) throw new InvalidOperationException("Không tìm thấy chỉ số.");
                    var c = readings.Rows[0];
                    if (Convert.ToString(c["TrangThai"]) != "Đã chốt" || !c.IsNull("MaHoaDon")) throw new InvalidOperationException("Chỉ mở khóa chỉ số đã chốt chưa gắn hóa đơn; cần hủy hóa đơn trước nếu đã phát hành.");
                    if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM ChiSoNuoc WITH(UPDLOCK,HOLDLOCK) WHERE MaDongHo=@p0 AND KyNam*12+KyThang>@p1", c["MaDongHo"], Convert.ToInt32(c["KyNam"]) * 12 + Convert.ToInt32(c["KyThang"]))) > 0) throw new InvalidOperationException("Đã có chỉ số kỳ sau. Cần xử lý từ kỳ cuối trước để giữ liên tục chỉ số.");
                    if (Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM DongHo WHERE MaDongHo=@p0 AND NgayThaoGo IS NOT NULL", c["MaDongHo"])) > 0) throw new InvalidOperationException("Đồng hồ đã tháo: không mở khóa chỉ số cuối vì sẽ sai lịch sử thay thế.");
                    tx.Execute("UPDATE ChiSoNuoc SET TrangThai=N'Mới nhập' WHERE MaChiSo=@p0", c["MaChiSo"]);
                    tx.Audit("Mở khóa chỉ số qua ticket", "ChiSoNuoc", id, "Đã chốt", reason);
                }
            }
            tx.Execute("UPDATE YeuCauHoTro SET TrangThai=@p1,PhanHoiXuLy=@p2,MaTKNguoiXuLy=@p3,NgayHoanThanh=CASE WHEN @p1 IN(N'Xong',N'Từ chối') THEN GETDATE() ELSE NULL END WHERE MaTicket=@p0", r["MaTicket"], status, feedback, PhienDangNhap.MaTK);
            tx.Execute("INSERT INTO ThongBao(MaTKNguoiNhan,MaTicket,TieuDe,NoiDung) VALUES(@p0,@p1,@p2,@p3)", r["MaTKNguoiGui"], r["MaTicket"], "Phản hồi ticket #" + r["MaTicket"], status + ": " + feedback);
            tx.Audit("Xử lý yêu cầu hỗ trợ", "YeuCauHoTro", r["MaTicket"], Convert.ToString(r["TrangThai"]), status + ": " + feedback);
        }
    }
}
