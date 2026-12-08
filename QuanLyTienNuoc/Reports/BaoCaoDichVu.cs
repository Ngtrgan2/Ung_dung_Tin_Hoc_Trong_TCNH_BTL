using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Reports
{
    internal sealed class LoaiBaoCaoTacNhan
    {
        public string MaBaoCao { get; set; }
        public string TenBaoCao { get; set; }
        public string NhomTacNhan { get; set; }
        public string TepRpt { get; set; }
        public string TenBangTrongRpt { get; set; }
        public string MoTa { get; set; }
        public string[] VaiTroChoPhep { get; set; }

        public override string ToString()
        {
            return TenBaoCao + " (" + NhomTacNhan + ")";
        }
    }

    internal sealed class KetQuaBaoCao
    {
        public string MaBaoCao { get; set; }
        public string TieuDe { get; set; }
        public string TepRpt { get; set; }
        public string TenBangTrongRpt { get; set; }
        public DataTable BangHienThi { get; set; }
        public DataTable BangCrystal { get; set; }
        public string KyBaoCao { get; set; }
        public string PhamVi { get; set; }
        public string NguoiLap { get; set; }
        public string TongKet { get; set; }
        public string ChuKyTrai { get; set; }
        public string ChuKyPhai { get; set; }
        public string TenTepGoiY { get; set; }
    }

    internal static class BaoCaoDichVu
    {
        private const string TenDonVi = "CÔNG TY CẤP NƯỚC SẠCH — HỆ THỐNG QUẢN LÝ THU TIỀN NƯỚC";

        private static readonly LoaiBaoCaoTacNhan[] DanhMucBaoCao = new[]
        {
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "DOANH_THU_TUYEN",
                TenBaoCao = "Tổng hợp doanh thu & sản lượng theo tuyến",
                NhomTacNhan = "Ban lãnh đạo / Kế toán",
                TepRpt = "BaoCaoDoanhThu.rpt",
                TenBangTrongRpt = "BaoCaoDoanhThu",
                MoTa = "Tổng hợp hóa đơn phát hành, sản lượng m³, số đã thu và công nợ còn lại theo từng tuyến cấp nước.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "DOANH_THU_LOAI_KH",
                TenBaoCao = "Tổng hợp doanh thu theo đối tượng sử dụng",
                NhomTacNhan = "Ban lãnh đạo / Kế toán",
                TepRpt = "BaoCaoDoanhThu.rpt",
                TenBangTrongRpt = "BaoCaoDoanhThu",
                MoTa = "Phân tích sản lượng tiêu thụ và doanh thu theo nhóm Sinh hoạt, Hành chính, Sản xuất, Kinh doanh.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "NO_QUA_HAN",
                TenBaoCao = "Báo cáo công nợ quá hạn thanh toán",
                NhomTacNhan = "Ban lãnh đạo / Kế toán",
                TepRpt = "BaoCaoNoQuaHan.rpt",
                TenBangTrongRpt = "BaoCaoNoQuaHan",
                MoTa = "Danh sách hóa đơn đã quá hạn thanh toán tính đến ngày hiện tại kèm số ngày quá hạn và dư nợ.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "BANG_KE_HOA_DON",
                TenBaoCao = "Bảng kê hóa đơn & công nợ kỳ",
                NhomTacNhan = "Kế toán / Thu ngân",
                TepRpt = "BaoCaoHoaDonKy.rpt",
                TenBangTrongRpt = "BaoCaoHoaDonKy",
                MoTa = "Chi tiết từng hóa đơn phát hành trong kỳ, số tiền đã thu, còn nợ và trạng thái thanh toán.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "BANG_KE_PHIEU_THU",
                TenBaoCao = "Bảng kê phiếu thu tiền nước thực thu trong tháng",
                NhomTacNhan = "Kế toán / Thu ngân",
                TepRpt = "BaoCaoThuTien.rpt",
                TenBangTrongRpt = "BaoCaoThuTien",
                MoTa = "Đối soát toàn bộ phiếu thu hợp lệ trong tháng theo hình thức Tiền mặt, Chuyển khoản và VietQR.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "CHI_SO_SAN_LUONG",
                TenBaoCao = "Bảng kê ghi chỉ số & sản lượng theo tuyến",
                NhomTacNhan = "Kinh doanh / Ghi chỉ số",
                TepRpt = "BaoCaoChiSoSanLuong.rpt",
                TenBangTrongRpt = "BaoCaoChiSoSanLuong",
                MoTa = "Theo dõi chỉ số cũ, chỉ số mới, sản lượng m³ và tiến độ chốt chỉ số thuộc phạm vi tuyến quản lý.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "KeToan", "GhiChiSo" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "DONG_HO_KIEM_DINH",
                TenBaoCao = "Danh sách đồng hồ & lịch kiểm định",
                NhomTacNhan = "Kinh doanh / Ghi chỉ số",
                TepRpt = "BaoCaoDongHoKiemDinh.rpt",
                TenBangTrongRpt = "BaoCaoDongHoKiemDinh",
                MoTa = "Theo dõi hạn kiểm định, tình trạng đồng hồ đang vận hành hoặc đã thay thế theo tuyến.",
                VaiTroChoPhep = new[] { "Admin", "LanhDao", "GhiChiSo" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "NHAT_KY_HE_THONG",
                TenBaoCao = "Báo cáo nhật ký kiểm toán hệ thống",
                NhomTacNhan = "Quản trị viên",
                TepRpt = "BaoCaoNhatKyHeThong.rpt",
                TenBangTrongRpt = "BaoCaoNhatKyHeThong",
                MoTa = "Trích xuất nhật ký kiểm toán bất biến (NhatKyHeThong) theo kỳ tháng phục vụ kiểm tra an toàn.",
                VaiTroChoPhep = new[] { "Admin" }
            },
            new LoaiBaoCaoTacNhan
            {
                MaBaoCao = "YEU_CAU_HO_TRO",
                TenBaoCao = "Báo cáo tình hình xử lý yêu cầu hỗ trợ",
                NhomTacNhan = "Quản trị viên",
                TepRpt = "BaoCaoNhatKyHeThong.rpt",
                TenBangTrongRpt = "BaoCaoNhatKyHeThong",
                MoTa = "Tổng hợp danh sách ticket đề nghị mở khóa chỉ số, hủy hóa đơn/phiếu thu và trạng thái xử lý.",
                VaiTroChoPhep = new[] { "Admin" }
            }
        };

        public static List<LoaiBaoCaoTacNhan> LayDanhSachTheoVaiTro(string vaiTro)
        {
            string role = string.IsNullOrWhiteSpace(vaiTro) ? "Admin" : vaiTro.Trim();
            return DanhMucBaoCao
                .Where(item => item.VaiTroChoPhep.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public static string LayTenVaiTroHienThi(string vaiTro)
        {
            switch (vaiTro)
            {
                case "Admin":
                    return "Quản trị viên";
                case "LanhDao":
                    return "Ban lãnh đạo";
                case "KeToan":
                    return "Kế toán - Thu ngân";
                case "GhiChiSo":
                    return "Nhân viên kinh doanh / Ghi chỉ số";
                default:
                    return string.IsNullOrWhiteSpace(vaiTro) ? "Toàn quyền" : vaiTro;
            }
        }

        public static KetQuaBaoCao TaoBaoCao(string maBaoCao, int thang, int nam, string maTuyenLoc, string tenTuyenLoc)
        {
            LoaiBaoCaoTacNhan loai = DanhMucBaoCao.FirstOrDefault(x => x.MaBaoCao == maBaoCao);
            if (loai == null)
            {
                throw new InvalidOperationException("Loại báo cáo không hợp lệ.");
            }

            string vaiTro = string.IsNullOrWhiteSpace(PhienDangNhap.VaiTro) ? "Admin" : PhienDangNhap.VaiTro;
            if (!loai.VaiTroChoPhep.Any(r => string.Equals(r, vaiTro, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Tài khoản hiện tại không được phân quyền xuất báo cáo này.");
            }

            bool chiTuyenPhuTrach = string.Equals(vaiTro, "GhiChiSo", StringComparison.OrdinalIgnoreCase);
            string maNV = PhienDangNhap.MaNV ?? string.Empty;
            string hoTenLap = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                ? PhienDangNhap.HoTen
                : (!string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap) ? PhienDangNhap.TenDangNhap : "Quản trị viên");

            string nguoiLapLine = string.Format("Người lập: {0} ({1})", hoTenLap, LayTenVaiTroHienThi(vaiTro));
            string phamViLine = chiTuyenPhuTrach
                ? string.Format("Phạm vi: Tuyến phụ trách ({0})  |  Tuyến lọc: {1}", maNV, string.IsNullOrEmpty(tenTuyenLoc) ? "Tất cả" : tenTuyenLoc)
                : string.Format("Phạm vi: {0}", string.IsNullOrEmpty(tenTuyenLoc) ? "Toàn công ty" : tenTuyenLoc);
            string chuKyTrai = "NGƯỜI LẬP BIỂU\n(Ký, ghi rõ họ tên)\n\n\n" + hoTenLap;

            KetNoi db = new KetNoi();
            string maTuyen = string.IsNullOrWhiteSpace(maTuyenLoc) ? string.Empty : maTuyenLoc.Trim();

            switch (maBaoCao)
            {
                case "DOANH_THU_TUYEN":
                case "DOANH_THU_LOAI_KH":
                    return TaoBaoCaoDoanhThu(db, loai, maBaoCao == "DOANH_THU_TUYEN", thang, nam, maTuyen, nguoiLapLine, phamViLine, chuKyTrai);

                case "NO_QUA_HAN":
                    return TaoBaoCaoNoQuaHan(db, loai, maTuyen, nguoiLapLine, phamViLine, chuKyTrai);

                case "BANG_KE_HOA_DON":
                    return TaoBaoCaoHoaDonKy(db, loai, thang, nam, maTuyen, nguoiLapLine, phamViLine, chuKyTrai);

                case "BANG_KE_PHIEU_THU":
                    return TaoBaoCaoThuTien(db, loai, thang, nam, maTuyen, nguoiLapLine, phamViLine, chuKyTrai);

                case "CHI_SO_SAN_LUONG":
                    return TaoBaoCaoChiSo(db, loai, thang, nam, maTuyen, chiTuyenPhuTrach, maNV, nguoiLapLine, phamViLine, chuKyTrai);

                case "DONG_HO_KIEM_DINH":
                    return TaoBaoCaoDongHo(db, loai, maTuyen, chiTuyenPhuTrach, maNV, nguoiLapLine, phamViLine, chuKyTrai);

                case "NHAT_KY_HE_THONG":
                    return TaoBaoCaoNhatKy(db, loai, thang, nam, nguoiLapLine, "Phạm vi: Toàn hệ thống", chuKyTrai);

                case "YEU_CAU_HO_TRO":
                    return TaoBaoCaoTicket(db, loai, thang, nam, nguoiLapLine, "Phạm vi: Toàn hệ thống", chuKyTrai);

                default:
                    throw new InvalidOperationException("Chưa hỗ trợ loại báo cáo: " + maBaoCao);
            }
        }

        private static KetQuaBaoCao TaoBaoCaoDoanhThu(
            KetNoi db, LoaiBaoCaoTacNhan loai, bool theoTuyen, int thang, int nam, string maTuyen,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            string groupCol = theoTuyen ? "t.TenTuyen" : "l.TenLoaiKH";
            string sql = string.Format(@"
                SELECT {0} AS [Nhom],
                       COUNT(*) AS [SoHoaDon],
                       ISNULL(SUM(CAST(hd.TongSanLuongM3 AS BIGINT)), 0) AS [SanLuong],
                       ISNULL(SUM(hd.TongTienThanhToan), 0) AS [TongTien],
                       ISNULL(SUM(hd.SoTienDaThu), 0) AS [DaThu],
                       ISNULL(SUM(hd.TongTienThanhToan - hd.SoTienDaThu), 0) AS [ConNo]
                FROM HoaDon hd
                INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                INNER JOIN LoaiKhachHang l ON l.MaLoaiKH = h.MaLoaiKH
                WHERE hd.KyThang = @Thang AND hd.KyNam = @Nam
                  AND hd.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần', N'Đã thanh toán')
                  AND (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                GROUP BY {0}
                ORDER BY {0}", groupCol);

            DataTable dtRaw = db.ExecuteQuery(
                sql,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam),
                new SqlParameter("@MaTuyen", maTuyen));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("Nhom", typeof(string));
            dtRpt.Columns.Add("SoHoaDon", typeof(string));
            dtRpt.Columns.Add("SanLuongText", typeof(string));
            dtRpt.Columns.Add("TongTienText", typeof(string));
            dtRpt.Columns.Add("DaThuText", typeof(string));
            dtRpt.Columns.Add("ConNoText", typeof(string));

            long tongHD = 0;
            long tongM3 = 0;
            decimal tongTien = 0m;
            decimal tongThu = 0m;
            decimal tongNo = 0m;

            foreach (DataRow r in dtRaw.Rows)
            {
                int soHD = Convert.ToInt32(r["SoHoaDon"]);
                long m3 = Convert.ToInt64(r["SanLuong"]);
                decimal tien = Convert.ToDecimal(r["TongTien"]);
                decimal thu = Convert.ToDecimal(r["DaThu"]);
                decimal no = Convert.ToDecimal(r["ConNo"]);

                tongHD += soHD;
                tongM3 += m3;
                tongTien += tien;
                tongThu += thu;
                tongNo += no;

                dtRpt.Rows.Add(
                    Convert.ToString(r["Nhom"]),
                    HydroTheme.FormatNumber(soHD),
                    HydroTheme.FormatM3(m3),
                    HydroTheme.FormatVnd(tien),
                    HydroTheme.FormatVnd(thu),
                    HydroTheme.FormatVnd(no));
            }

            decimal tyLe = tongTien > 0 ? Math.Round(tongThu / tongTien * 100m, 1) : 0m;

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["Nhom"].ColumnName = theoTuyen ? "Tuyến cấp nước" : "Đối tượng sử dụng";
            dtGrid.Columns["SoHoaDon"].ColumnName = "Số hóa đơn";
            dtGrid.Columns["SanLuong"].ColumnName = "Sản lượng (m³)";
            dtGrid.Columns["TongTien"].ColumnName = "Phát hành (₫)";
            dtGrid.Columns["DaThu"].ColumnName = "Đã thu (₫)";
            dtGrid.Columns["ConNo"].ColumnName = "Còn phải thu (₫)";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = theoTuyen ? "BÁO CÁO DOANH THU & SẢN LƯỢNG THEO TUYẾN" : "BÁO CÁO DOANH THU & SẢN LƯỢNG THEO ĐỐI TƯỢNG",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Kỳ hóa đơn: Tháng {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG CỘNG: {0} hóa đơn  |  Sản lượng: {1}  |  Phát hành: {2}  |  Đã thu: {3} ({4:0.#}%)  |  Còn nợ: {5}",
                    HydroTheme.FormatNumber(tongHD), HydroTheme.FormatM3(tongM3), HydroTheme.FormatVnd(tongTien), HydroTheme.FormatVnd(tongThu), tyLe, HydroTheme.FormatVnd(tongNo)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "BAN LÃNH ĐẠO / KẾ TOÁN TRƯỞNG\n(Ký, duyệt và đóng dấu)",
                TenTepGoiY = string.Format("BaoCao_{0}_{1}{2:00}", loai.MaBaoCao, nam, thang)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoNoQuaHan(
            KetNoi db, LoaiBaoCaoTacNhan loai, string maTuyen,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            const string sql = @"
                SELECT hd.MaHoaDon,
                       t.TenTuyen,
                       k.HoTen,
                       RIGHT('0' + CAST(hd.KyThang AS VARCHAR(2)), 2) + '/' + CAST(hd.KyNam AS VARCHAR(4)) AS KyThu,
                       hd.HanThanhToan,
                       DATEDIFF(day, hd.HanThanhToan, CAST(GETDATE() AS date)) AS SoNgayQuaHan,
                       (hd.TongTienThanhToan - hd.SoTienDaThu) AS ConNo,
                       ISNULL(k.SoDienThoai, N'—') AS SoDienThoai
                FROM HoaDon hd
                INNER JOIN KhachHang k ON k.MaKH = hd.MaKH
                INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                WHERE hd.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')
                  AND hd.HanThanhToan < CAST(GETDATE() AS date)
                  AND (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                ORDER BY hd.HanThanhToan ASC, (hd.TongTienThanhToan - hd.SoTienDaThu) DESC";

            DataTable dtRaw = db.ExecuteQuery(sql, new SqlParameter("@MaTuyen", maTuyen));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("MaHoaDon", typeof(string));
            dtRpt.Columns.Add("TenTuyen", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("KyThu", typeof(string));
            dtRpt.Columns.Add("HanThanhToan", typeof(string));
            dtRpt.Columns.Add("SoNgayQuaHan", typeof(string));
            dtRpt.Columns.Add("ConNoText", typeof(string));
            dtRpt.Columns.Add("SoDienThoai", typeof(string));

            decimal tongNo = 0m;
            foreach (DataRow r in dtRaw.Rows)
            {
                decimal no = Convert.ToDecimal(r["ConNo"]);
                int soNgay = Convert.ToInt32(r["SoNgayQuaHan"]);
                DateTime hanTT = Convert.ToDateTime(r["HanThanhToan"]);
                tongNo += no;

                dtRpt.Rows.Add(
                    Convert.ToString(r["MaHoaDon"]),
                    Convert.ToString(r["TenTuyen"]),
                    Convert.ToString(r["HoTen"]),
                    Convert.ToString(r["KyThu"]),
                    hanTT.ToString("dd/MM/yyyy"),
                    soNgay + " ngày",
                    HydroTheme.FormatVnd(no),
                    Convert.ToString(r["SoDienThoai"]));
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["MaHoaDon"].ColumnName = "Mã hóa đơn";
            dtGrid.Columns["TenTuyen"].ColumnName = "Tuyến cấp nước";
            dtGrid.Columns["HoTen"].ColumnName = "Khách hàng";
            dtGrid.Columns["KyThu"].ColumnName = "Kỳ thu";
            dtGrid.Columns["HanThanhToan"].ColumnName = "Hạn thanh toán";
            dtGrid.Columns["SoNgayQuaHan"].ColumnName = "Ngày quá hạn";
            dtGrid.Columns["ConNo"].ColumnName = "Còn nợ (₫)";
            dtGrid.Columns["SoDienThoai"].ColumnName = "Điện thoại";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BÁO CÁO CÔNG NỢ QUÁ HẠN THANH TOÁN",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Tính đến ngày: {0:dd/MM/yyyy HH:mm}", DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG CỘNG: {0} hóa đơn quá hạn  |  Tổng dư nợ cần thu hồi: {1}",
                    HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatVnd(tongNo)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "KẾ TOÁN TRƯỞNG / BAN LÃNH ĐẠO\n(Ký, ghi rõ họ tên)",
                TenTepGoiY = string.Format("BaoCao_NoQuaHan_{0:yyyyMMdd}", DateTime.Now)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoHoaDonKy(
            KetNoi db, LoaiBaoCaoTacNhan loai, int thang, int nam, string maTuyen,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            const string sql = @"
                SELECT hd.MaHoaDon,
                       k.HoTen,
                       t.TenTuyen,
                       hd.TongSanLuongM3,
                       hd.TongTienThanhToan,
                       hd.SoTienDaThu,
                       CASE WHEN hd.TrangThai IN (N'Nháp', N'Đã hủy') THEN 0 ELSE (hd.TongTienThanhToan - hd.SoTienDaThu) END AS ConNo,
                       hd.TrangThai
                FROM HoaDon hd
                INNER JOIN KhachHang k ON k.MaKH = hd.MaKH
                INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                WHERE hd.KyThang = @Thang AND hd.KyNam = @Nam
                  AND (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                ORDER BY t.MaTuyen, hd.MaHoaDon";

            DataTable dtRaw = db.ExecuteQuery(
                sql,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam),
                new SqlParameter("@MaTuyen", maTuyen));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("MaHoaDon", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("TenTuyen", typeof(string));
            dtRpt.Columns.Add("SanLuongText", typeof(string));
            dtRpt.Columns.Add("TongTienText", typeof(string));
            dtRpt.Columns.Add("DaThuText", typeof(string));
            dtRpt.Columns.Add("ConNoText", typeof(string));
            dtRpt.Columns.Add("TrangThai", typeof(string));

            long tongM3 = 0;
            decimal tongTien = 0m, tongThu = 0m, tongNo = 0m;
            int soHieuLuc = 0;

            foreach (DataRow r in dtRaw.Rows)
            {
                long m3 = Convert.ToInt64(r["TongSanLuongM3"]);
                decimal tien = Convert.ToDecimal(r["TongTienThanhToan"]);
                decimal thu = Convert.ToDecimal(r["SoTienDaThu"]);
                decimal no = Convert.ToDecimal(r["ConNo"]);
                string tt = Convert.ToString(r["TrangThai"]);

                if (tt != "Nháp" && tt != "Đã hủy")
                {
                    soHieuLuc++;
                    tongM3 += m3;
                    tongTien += tien;
                    tongThu += thu;
                    tongNo += no;
                }

                dtRpt.Rows.Add(
                    Convert.ToString(r["MaHoaDon"]),
                    Convert.ToString(r["HoTen"]),
                    Convert.ToString(r["TenTuyen"]),
                    HydroTheme.FormatM3(m3),
                    HydroTheme.FormatVnd(tien),
                    HydroTheme.FormatVnd(thu),
                    HydroTheme.FormatVnd(no),
                    tt);
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["MaHoaDon"].ColumnName = "Mã hóa đơn";
            dtGrid.Columns["HoTen"].ColumnName = "Khách hàng";
            dtGrid.Columns["TenTuyen"].ColumnName = "Tuyến cấp nước";
            dtGrid.Columns["TongSanLuongM3"].ColumnName = "Sản lượng (m³)";
            dtGrid.Columns["TongTienThanhToan"].ColumnName = "Tổng tiền (₫)";
            dtGrid.Columns["SoTienDaThu"].ColumnName = "Đã thu (₫)";
            dtGrid.Columns["ConNo"].ColumnName = "Còn nợ (₫)";
            dtGrid.Columns["TrangThai"].ColumnName = "Trạng thái";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BẢNG KÊ HÓA ĐƠN & CÔNG NỢ THEO KỲ",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Kỳ hóa đơn: Tháng {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG HỢP (HĐ phát hành): {0}/{1} hóa đơn  |  Sản lượng: {2}  |  Phát hành: {3}  |  Đã thu: {4}  |  Còn nợ: {5}",
                    HydroTheme.FormatNumber(soHieuLuc), HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatM3(tongM3), HydroTheme.FormatVnd(tongTien), HydroTheme.FormatVnd(tongThu), HydroTheme.FormatVnd(tongNo)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "KẾ TOÁN TRƯỞNG\n(Ký, ghi rõ họ tên)",
                TenTepGoiY = string.Format("BangKe_HoaDon_{0}{1:00}", nam, thang)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoThuTien(
            KetNoi db, LoaiBaoCaoTacNhan loai, int thang, int nam, string maTuyen,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            DateTime start = new DateTime(nam, thang, 1);
            DateTime end = start.AddMonths(1);

            const string sql = @"
                SELECT p.MaPhieuThu,
                       p.MaHoaDon,
                       t.TenTuyen,
                       k.HoTen,
                       p.NgayThu,
                       p.HinhThucTT,
                       ISNULL(nv.HoTen, p.MaNVThu) AS ThuNgan,
                       p.SoTienThu
                FROM PhieuThu p
                INNER JOIN HoaDon hd ON hd.MaHoaDon = p.MaHoaDon
                INNER JOIN KhachHang k ON k.MaKH = hd.MaKH
                INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                LEFT JOIN NhanVien nv ON nv.MaNV = p.MaNVThu
                WHERE p.TrangThai = N'Hợp lệ'
                  AND p.NgayThu >= @Start AND p.NgayThu < @End
                  AND (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                ORDER BY p.NgayThu ASC, p.MaPhieuThu ASC";

            DataTable dtRaw = db.ExecuteQuery(
                sql,
                new SqlParameter("@Start", start),
                new SqlParameter("@End", end),
                new SqlParameter("@MaTuyen", maTuyen));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("MaPhieuThu", typeof(string));
            dtRpt.Columns.Add("MaHoaDon", typeof(string));
            dtRpt.Columns.Add("TenTuyen", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("NgayThu", typeof(string));
            dtRpt.Columns.Add("HinhThucTT", typeof(string));
            dtRpt.Columns.Add("ThuNgan", typeof(string));
            dtRpt.Columns.Add("SoTienText", typeof(string));

            decimal tongThu = 0m, tienMat = 0m, chuyenKhoan = 0m;
            foreach (DataRow r in dtRaw.Rows)
            {
                decimal soTien = Convert.ToDecimal(r["SoTienThu"]);
                string ht = Convert.ToString(r["HinhThucTT"]);
                tongThu += soTien;
                if (ht == "Tiền mặt") tienMat += soTien; else chuyenKhoan += soTien;

                dtRpt.Rows.Add(
                    Convert.ToString(r["MaPhieuThu"]),
                    Convert.ToString(r["MaHoaDon"]),
                    Convert.ToString(r["TenTuyen"]),
                    Convert.ToString(r["HoTen"]),
                    Convert.ToDateTime(r["NgayThu"]).ToString("dd/MM/yyyy HH:mm"),
                    ht,
                    Convert.ToString(r["ThuNgan"]),
                    HydroTheme.FormatVnd(soTien));
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["MaPhieuThu"].ColumnName = "Mã phiếu thu";
            dtGrid.Columns["MaHoaDon"].ColumnName = "Mã hóa đơn";
            dtGrid.Columns["TenTuyen"].ColumnName = "Tuyến";
            dtGrid.Columns["HoTen"].ColumnName = "Khách hàng";
            dtGrid.Columns["NgayThu"].ColumnName = "Ngày thu";
            dtGrid.Columns["HinhThucTT"].ColumnName = "Hình thức";
            dtGrid.Columns["ThuNgan"].ColumnName = "Thu ngân";
            dtGrid.Columns["SoTienThu"].ColumnName = "Thực thu (₫)";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BẢNG KÊ PHIẾU THU TIỀN NƯỚC TRONG THÁNG",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Tháng thu ngân: {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG THỰC THU: {0} phiếu  |  Tiền mặt: {1}  |  Chuyển khoản / VietQR: {2}  |  Tổng cộng: {3}",
                    HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatVnd(tienMat), HydroTheme.FormatVnd(chuyenKhoan), HydroTheme.FormatVnd(tongThu)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "THỦ QUỸ / KẾ TOÁN TRƯỞNG\n(Ký, ghi rõ họ tên)",
                TenTepGoiY = string.Format("BangKe_PhieuThu_{0}{1:00}", nam, thang)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoChiSo(
            KetNoi db, LoaiBaoCaoTacNhan loai, int thang, int nam, string maTuyen,
            bool chiTuyenPhuTrach, string maNV, string nguoiLap, string phamVi, string chuKyTrai)
        {
            const string sql = @"
                SELECT c.MaDongHo,
                       c.MaHopDong,
                       k.HoTen,
                       t.TenTuyen,
                       c.ChiSoCu,
                       c.ChiSoMoi,
                       c.SanLuongM3,
                       c.LoaiGhiSo,
                       c.TrangThai
                FROM ChiSoNuoc c
                INNER JOIN HopDong h ON h.MaHopDong = c.MaHopDong
                INNER JOIN KhachHang k ON k.MaKH = h.MaKH
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                WHERE c.KyThang = @Thang AND c.KyNam = @Nam
                  AND (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                  AND (@Scope = 0 OR t.MaNVPhuTrach = @MaNV)
                ORDER BY t.MaTuyen, c.MaDongHo";

            DataTable dtRaw = db.ExecuteQuery(
                sql,
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam),
                new SqlParameter("@MaTuyen", maTuyen),
                new SqlParameter("@Scope", chiTuyenPhuTrach ? 1 : 0),
                new SqlParameter("@MaNV", string.IsNullOrEmpty(maNV) ? (object)DBNull.Value : maNV));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("MaDongHo", typeof(string));
            dtRpt.Columns.Add("MaHopDong", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("TenTuyen", typeof(string));
            dtRpt.Columns.Add("ChiSoCu", typeof(string));
            dtRpt.Columns.Add("ChiSoMoi", typeof(string));
            dtRpt.Columns.Add("SanLuongText", typeof(string));
            dtRpt.Columns.Add("LoaiGhiSo", typeof(string));
            dtRpt.Columns.Add("TrangThai", typeof(string));

            long tongM3 = 0;
            int soDaChot = 0;
            foreach (DataRow r in dtRaw.Rows)
            {
                long m3 = Convert.ToInt64(r["SanLuongM3"]);
                string tt = Convert.ToString(r["TrangThai"]);
                tongM3 += m3;
                if (tt == "Đã chốt" || tt == "Đã lập HĐ") soDaChot++;

                dtRpt.Rows.Add(
                    Convert.ToString(r["MaDongHo"]),
                    Convert.ToString(r["MaHopDong"]),
                    Convert.ToString(r["HoTen"]),
                    Convert.ToString(r["TenTuyen"]),
                    HydroTheme.FormatNumber(Convert.ToInt64(r["ChiSoCu"])),
                    HydroTheme.FormatNumber(Convert.ToInt64(r["ChiSoMoi"])),
                    HydroTheme.FormatM3(m3),
                    Convert.ToString(r["LoaiGhiSo"]),
                    tt);
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["MaDongHo"].ColumnName = "Đồng hồ";
            dtGrid.Columns["MaHopDong"].ColumnName = "Hợp đồng";
            dtGrid.Columns["HoTen"].ColumnName = "Khách hàng";
            dtGrid.Columns["TenTuyen"].ColumnName = "Tuyến cấp nước";
            dtGrid.Columns["ChiSoCu"].ColumnName = "Chỉ số cũ";
            dtGrid.Columns["ChiSoMoi"].ColumnName = "Chỉ số mới";
            dtGrid.Columns["SanLuongM3"].ColumnName = "Sản lượng (m³)";
            dtGrid.Columns["LoaiGhiSo"].ColumnName = "Loại ghi số";
            dtGrid.Columns["TrangThai"].ColumnName = "Trạng thái";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BẢNG KÊ CHỈ SỐ ĐỒNG HỒ & SẢN LƯỢNG TIÊU THỤ",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Kỳ ghi chỉ số: Tháng {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG HỢP: {0} đồng hồ đã ghi ({1} đã chốt/lập HĐ)  |  Tổng sản lượng ghi nhận: {2}",
                    HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatNumber(soDaChot), HydroTheme.FormatM3(tongM3)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "TRƯỞNG PHÒNG KINH DOANH\n(Ký, ghi rõ họ tên)",
                TenTepGoiY = string.Format("BaoCao_ChiSo_{0}{1:00}", nam, thang)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoDongHo(
            KetNoi db, LoaiBaoCaoTacNhan loai, string maTuyen,
            bool chiTuyenPhuTrach, string maNV, string nguoiLap, string phamVi, string chuKyTrai)
        {
            const string sql = @"
                SELECT d.MaDongHo,
                       d.SoSeri,
                       d.MaHopDong,
                       k.HoTen,
                       t.TenTuyen,
                       d.NgayLapDat,
                       d.HanKiemDinh,
                       d.TrangThai
                FROM DongHo d
                INNER JOIN HopDong h ON h.MaHopDong = d.MaHopDong
                INNER JOIN KhachHang k ON k.MaKH = h.MaKH
                INNER JOIN TuyenNuoc t ON t.MaTuyen = h.MaTuyen
                WHERE (@MaTuyen = '' OR t.MaTuyen = @MaTuyen)
                  AND (@Scope = 0 OR t.MaNVPhuTrach = @MaNV)
                ORDER BY CASE WHEN d.HanKiemDinh IS NULL THEN 1 ELSE 0 END, d.HanKiemDinh ASC, d.MaDongHo ASC";

            DataTable dtRaw = db.ExecuteQuery(
                sql,
                new SqlParameter("@MaTuyen", maTuyen),
                new SqlParameter("@Scope", chiTuyenPhuTrach ? 1 : 0),
                new SqlParameter("@MaNV", string.IsNullOrEmpty(maNV) ? (object)DBNull.Value : maNV));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("MaDongHo", typeof(string));
            dtRpt.Columns.Add("SoSeri", typeof(string));
            dtRpt.Columns.Add("MaHopDong", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("TenTuyen", typeof(string));
            dtRpt.Columns.Add("NgayLapDat", typeof(string));
            dtRpt.Columns.Add("HanKiemDinh", typeof(string));
            dtRpt.Columns.Add("TrangThai", typeof(string));

            int sapHetHan = 0;
            int hoatDong = 0;
            DateTime moc90 = DateTime.Today.AddDays(90);

            foreach (DataRow r in dtRaw.Rows)
            {
                string tt = Convert.ToString(r["TrangThai"]);
                if (tt == "Hoạt động") hoatDong++;
                string hanText = "—";
                if (r["HanKiemDinh"] != DBNull.Value)
                {
                    DateTime han = Convert.ToDateTime(r["HanKiemDinh"]);
                    hanText = han.ToString("dd/MM/yyyy");
                    if (tt == "Hoạt động" && han <= moc90) sapHetHan++;
                }

                dtRpt.Rows.Add(
                    Convert.ToString(r["MaDongHo"]),
                    Convert.ToString(r["SoSeri"]),
                    Convert.ToString(r["MaHopDong"]),
                    Convert.ToString(r["HoTen"]),
                    Convert.ToString(r["TenTuyen"]),
                    Convert.ToDateTime(r["NgayLapDat"]).ToString("dd/MM/yyyy"),
                    hanText,
                    tt);
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["MaDongHo"].ColumnName = "Mã đồng hồ";
            dtGrid.Columns["SoSeri"].ColumnName = "Số seri";
            dtGrid.Columns["MaHopDong"].ColumnName = "Hợp đồng";
            dtGrid.Columns["HoTen"].ColumnName = "Khách hàng";
            dtGrid.Columns["TenTuyen"].ColumnName = "Tuyến cấp nước";
            dtGrid.Columns["NgayLapDat"].ColumnName = "Ngày lắp đặt";
            dtGrid.Columns["HanKiemDinh"].ColumnName = "Hạn kiểm định";
            dtGrid.Columns["TrangThai"].ColumnName = "Trạng thái";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "DANH SÁCH ĐỒNG HỒ NƯỚC & LỊCH KIỂM ĐỊNH",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Trích xuất ngày: {0:dd/MM/yyyy HH:mm}", DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG HỢP: {0} đồng hồ ({1} đang hoạt động)  |  Sắp đến/quá hạn kiểm định (≤ 90 ngày): {2} đồng hồ",
                    HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatNumber(hoatDong), HydroTheme.FormatNumber(sapHetHan)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "TRƯỞNG PHÒNG KINH DOANH\n(Ký, ghi rõ họ tên)",
                TenTepGoiY = string.Format("DanhSach_DongHo_KiemDinh_{0:yyyyMMdd}", DateTime.Now)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoNhatKy(
            KetNoi db, LoaiBaoCaoTacNhan loai, int thang, int nam,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            DateTime start = new DateTime(nam, thang, 1);
            DateTime end = start.AddMonths(1);

            const string sql = @"
                SELECT TOP 500
                       ThoiGian,
                       NguoiThucHien,
                       HanhDong,
                       ISNULL(TenBang, N'—') AS TenBang,
                       ISNULL(MaBanGhi, N'—') AS MaBanGhi,
                       ISNULL(DiaChiIP, N'—') AS DiaChiIP,
                       ISNULL(DuLieuMoi, ISNULL(DuLieuCu, N'—')) AS ChiTiet
                FROM NhatKyHeThong
                WHERE ThoiGian >= @Start AND ThoiGian < @End
                ORDER BY MaLog DESC";

            DataTable dtRaw = db.ExecuteQuery(sql, new SqlParameter("@Start", start), new SqlParameter("@End", end));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("ThoiGian", typeof(string));
            dtRpt.Columns.Add("NguoiThucHien", typeof(string));
            dtRpt.Columns.Add("HanhDong", typeof(string));
            dtRpt.Columns.Add("TenBang", typeof(string));
            dtRpt.Columns.Add("MaBanGhi", typeof(string));
            dtRpt.Columns.Add("DiaChiIP", typeof(string));
            dtRpt.Columns.Add("ChiTiet", typeof(string));

            foreach (DataRow r in dtRaw.Rows)
            {
                string ct = Convert.ToString(r["ChiTiet"]);
                if (ct.Length > 120) ct = ct.Substring(0, 117) + "...";

                dtRpt.Rows.Add(
                    Convert.ToDateTime(r["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"),
                    Convert.ToString(r["NguoiThucHien"]),
                    Convert.ToString(r["HanhDong"]),
                    Convert.ToString(r["TenBang"]),
                    Convert.ToString(r["MaBanGhi"]),
                    Convert.ToString(r["DiaChiIP"]),
                    ct);
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["ThoiGian"].ColumnName = "Thời gian";
            dtGrid.Columns["NguoiThucHien"].ColumnName = "Người thực hiện";
            dtGrid.Columns["HanhDong"].ColumnName = "Hành động";
            dtGrid.Columns["TenBang"].ColumnName = "Bảng dữ liệu";
            dtGrid.Columns["MaBanGhi"].ColumnName = "Mã bản ghi";
            dtGrid.Columns["DiaChiIP"].ColumnName = "Địa chỉ IP";
            dtGrid.Columns["ChiTiet"].ColumnName = "Chi tiết thay đổi";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BÁO CÁO NHẬT KÝ KIỂM TOÁN HỆ THỐNG",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Kỳ kiểm toán: Tháng {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG CỘNG: {0} bản ghi kiểm toán hệ thống (dữ liệu bất biến)", HydroTheme.FormatNumber(dtRaw.Rows.Count)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "QUẢN TRỊ VIÊN HỆ THỐNG\n(Ký, xác nhận)",
                TenTepGoiY = string.Format("NhatKy_HeThong_{0}{1:00}", nam, thang)
            };
        }

        private static KetQuaBaoCao TaoBaoCaoTicket(
            KetNoi db, LoaiBaoCaoTacNhan loai, int thang, int nam,
            string nguoiLap, string phamVi, string chuKyTrai)
        {
            DateTime start = new DateTime(nam, thang, 1);
            DateTime end = start.AddMonths(1);

            const string sql = @"
                SELECT y.NgayTao,
                       ISNULL(nv.HoTen, tg.TenDangNhap) AS NguoiGui,
                       y.TieuDe,
                       y.LoaiYeuCau,
                       ISNULL(y.MaDoiTuong, N'—') AS MaDoiTuong,
                       y.TrangThai,
                       ISNULL(y.PhanHoiXuLy, y.NoiDung) AS ChiTiet
                FROM YeuCauHoTro y
                INNER JOIN TaiKhoan tg ON tg.MaTK = y.MaTKNguoiGui
                LEFT JOIN NhanVien nv ON nv.MaNV = tg.MaNV
                WHERE y.NgayTao >= @Start AND y.NgayTao < @End
                ORDER BY y.NgayTao DESC";

            DataTable dtRaw = db.ExecuteQuery(sql, new SqlParameter("@Start", start), new SqlParameter("@End", end));

            DataTable dtRpt = new DataTable(loai.TenBangTrongRpt);
            dtRpt.Columns.Add("ThoiGian", typeof(string));
            dtRpt.Columns.Add("NguoiThucHien", typeof(string));
            dtRpt.Columns.Add("HanhDong", typeof(string));
            dtRpt.Columns.Add("TenBang", typeof(string));
            dtRpt.Columns.Add("MaBanGhi", typeof(string));
            dtRpt.Columns.Add("DiaChiIP", typeof(string));
            dtRpt.Columns.Add("ChiTiet", typeof(string));

            int choXuLy = 0, daXong = 0;
            foreach (DataRow r in dtRaw.Rows)
            {
                string tt = Convert.ToString(r["TrangThai"]);
                if (tt == "Chờ xử lý" || tt == "Đang xử lý") choXuLy++;
                if (tt == "Xong") daXong++;

                string ct = Convert.ToString(r["ChiTiet"]);
                if (ct.Length > 120) ct = ct.Substring(0, 117) + "...";

                dtRpt.Rows.Add(
                    Convert.ToDateTime(r["NgayTao"]).ToString("dd/MM/yyyy HH:mm"),
                    Convert.ToString(r["NguoiGui"]),
                    Convert.ToString(r["TieuDe"]),
                    Convert.ToString(r["LoaiYeuCau"]),
                    Convert.ToString(r["MaDoiTuong"]),
                    tt,
                    ct);
            }

            DataTable dtGrid = dtRaw.Copy();
            dtGrid.Columns["NgayTao"].ColumnName = "Ngày tạo";
            dtGrid.Columns["NguoiGui"].ColumnName = "Người gửi";
            dtGrid.Columns["TieuDe"].ColumnName = "Tiêu đề";
            dtGrid.Columns["LoaiYeuCau"].ColumnName = "Loại yêu cầu";
            dtGrid.Columns["MaDoiTuong"].ColumnName = "Mã chứng từ";
            dtGrid.Columns["TrangThai"].ColumnName = "Trạng thái";
            dtGrid.Columns["ChiTiet"].ColumnName = "Nội dung / Phản hồi";

            return new KetQuaBaoCao
            {
                MaBaoCao = loai.MaBaoCao,
                TieuDe = "BÁO CÁO TÌNH HÌNH XỬ LÝ YÊU CẦU HỖ TRỢ",
                TepRpt = loai.TepRpt,
                TenBangTrongRpt = loai.TenBangTrongRpt,
                BangHienThi = dtGrid,
                BangCrystal = dtRpt,
                KyBaoCao = string.Format("Tháng {0:00}/{1}  |  Ngày xuất: {2:dd/MM/yyyy HH:mm}", thang, nam, DateTime.Now),
                PhamVi = phamVi,
                NguoiLap = nguoiLap,
                TongKet = string.Format("TỔNG HỢP: {0} yêu cầu  |  Đã hoàn thành: {1}  |  Chờ/Đang xử lý: {2}",
                    HydroTheme.FormatNumber(dtRaw.Rows.Count), HydroTheme.FormatNumber(daXong), HydroTheme.FormatNumber(choXuLy)),
                ChuKyTrai = chuKyTrai,
                ChuKyPhai = "QUẢN TRỊ VIÊN HỆ THỐNG\n(Ký, xác nhận)",
                TenTepGoiY = string.Format("BaoCao_TicketHoTro_{0}{1:00}", nam, thang)
            };
        }

        public static ReportDocument TaoReportDocument(KetQuaBaoCao data)
        {
            if (data == null)
            {
                throw new InvalidOperationException("Chưa có dữ liệu báo cáo.");
            }

            string rptPath = TimDuongDanRpt(data.TepRpt);
            DataSet ds = new DataSet("BaoCaoDS");
            DataTable dtCopy = data.BangCrystal.Copy();
            dtCopy.TableName = data.TenBangTrongRpt;
            ds.Tables.Add(dtCopy);

            ReportDocument doc = new ReportDocument();
            doc.Load(rptPath);
            doc.SetDataSource(ds);
            doc.SetParameterValue("pDonVi", TenDonVi);
            doc.SetParameterValue("pTieuDe", data.TieuDe);
            doc.SetParameterValue("pKyBaoCao", data.KyBaoCao);
            doc.SetParameterValue("pPhamVi", data.PhamVi);
            doc.SetParameterValue("pNguoiLap", data.NguoiLap);
            doc.SetParameterValue("pTongKet", data.TongKet);
            doc.SetParameterValue("pChuKyTrai", data.ChuKyTrai);
            doc.SetParameterValue("pChuKyPhai", data.ChuKyPhai);
            return doc;
        }

        public static ReportDocument TaoReportGiayBao(string maHoaDon)
        {
            KetNoi db = new KetNoi();
            DataTable dtBill = db.ExecuteQuery(@"
                SELECT hd.*, k.HoTen, h.DiaChiSuDung
                FROM HoaDon hd
                INNER JOIN KhachHang k ON k.MaKH = hd.MaKH
                INNER JOIN HopDong h ON h.MaHopDong = hd.MaHopDong
                WHERE hd.MaHoaDon = @Id",
                new SqlParameter("@Id", maHoaDon));

            if (dtBill.Rows.Count == 0)
            {
                throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            }

            DataRow b = dtBill.Rows[0];
            string trangThai = Convert.ToString(b["TrangThai"]);
            if (trangThai == "Đã hủy")
            {
                throw new InvalidOperationException("Không in giấy báo cho hóa đơn đã hủy.");
            }

            DataTable dtLines = db.ExecuteQuery(
                "SELECT BacThu, TenBac, SoM3Tinh, DonGiaApDung, ThanhTien FROM ChiTietHoaDon WHERE MaHoaDon = @Id ORDER BY BacThu ASC",
                new SqlParameter("@Id", maHoaDon));

            DataTable dtRpt = new DataTable("ChiTietBacThang");
            dtRpt.Columns.Add("BacThu", typeof(string));
            dtRpt.Columns.Add("TenBac", typeof(string));
            dtRpt.Columns.Add("SoM3Text", typeof(string));
            dtRpt.Columns.Add("DonGiaText", typeof(string));
            dtRpt.Columns.Add("ThanhTienText", typeof(string));

            foreach (DataRow line in dtLines.Rows)
            {
                dtRpt.Rows.Add(
                    Convert.ToString(line["BacThu"]),
                    Convert.ToString(line["TenBac"]),
                    HydroTheme.FormatM3(Convert.ToInt64(line["SoM3Tinh"])),
                    HydroTheme.FormatVnd(Convert.ToDecimal(line["DonGiaApDung"])),
                    HydroTheme.FormatVnd(Convert.ToDecimal(line["ThanhTien"])));
            }

            if (dtRpt.Rows.Count == 0)
            {
                dtRpt.Rows.Add("1", "Không phát sinh sản lượng tiêu thụ", "0 m³", "0 ₫", "0 ₫");
            }

            DataSet ds = new DataSet("GiayBaoDS");
            ds.Tables.Add(dtRpt);

            decimal tienNuoc = Convert.ToDecimal(b["TienNuocTruocThue"]);
            decimal tienVAT = Convert.ToDecimal(b["TienVAT"]);
            decimal tienBVMT = Convert.ToDecimal(b["TienPhiBVMT"]);
            decimal tongTien = Convert.ToDecimal(b["TongTienThanhToan"]);
            decimal daThu = Convert.ToDecimal(b["SoTienDaThu"]);
            decimal conNo = Math.Max(0m, tongTien - daThu);

            string hoTenLap = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen) ? PhienDangNhap.HoTen : "Kế toán viên";

            ReportDocument doc = new ReportDocument();
            doc.Load(TimDuongDanRpt("GiayBaoTienNuoc.rpt"));
            doc.SetDataSource(ds);
            doc.SetParameterValue("pDonVi", TenDonVi);
            doc.SetParameterValue("pMaHoaDon", "Mã hóa đơn: " + Convert.ToString(b["MaHoaDon"]));
            doc.SetParameterValue("pKyThu", string.Format("Kỳ thu: Tháng {0:00}/{1}", b["KyThang"], b["KyNam"]));
            doc.SetParameterValue("pTrangThai", trangThai == "Nháp" ? "NHÁP (CHƯA PHÁT HÀNH)" : trangThai.ToUpperInvariant());
            doc.SetParameterValue("pKhachHang", "Khách hàng: " + Convert.ToString(b["HoTen"]));
            doc.SetParameterValue("pDiaChi", "Địa chỉ sử dụng: " + Convert.ToString(b["DiaChiSuDung"]));
            doc.SetParameterValue("pMaHopDong", "Hợp đồng: " + Convert.ToString(b["MaHopDong"]));
            doc.SetParameterValue("pSanLuong", "Tổng sản lượng: " + HydroTheme.FormatM3(Convert.ToInt64(b["TongSanLuongM3"])));
            doc.SetParameterValue("pHanThanhToan", "Hạn thanh toán: " + Convert.ToDateTime(b["HanThanhToan"]).ToString("dd/MM/yyyy"));
            doc.SetParameterValue("pTienNuoc", "Tiền nước trước thuế:   " + HydroTheme.FormatVnd(tienNuoc));
            doc.SetParameterValue("pTienVAT", string.Format("Thuế GTGT ({0:0.##}%):   {1}", b["TyLeVATApDung"], HydroTheme.FormatVnd(tienVAT)));
            doc.SetParameterValue("pTienBVMT", string.Format("Phí BVMT ({0:0.##}%):   {1}", b["TyLePhiBVMTApDung"], HydroTheme.FormatVnd(tienBVMT)));
            doc.SetParameterValue("pTongThanhToan", "TỔNG THANH TOÁN:   " + HydroTheme.FormatVnd(tongTien));
            doc.SetParameterValue("pDaThu", "Số tiền đã thu:   " + HydroTheme.FormatVnd(daThu));
            doc.SetParameterValue("pConPhaiThu", "CÒN PHẢI THU:   " + HydroTheme.FormatVnd(conNo));
            doc.SetParameterValue("pNguoiLap", "NGƯỜI LẬP GIẤY BÁO\n(Ký, ghi rõ họ tên)\n\n" + hoTenLap);
            return doc;
        }

        public static ReportDocument TaoReportPhieuThu(string maPhieuThu)
        {
            KetNoi db = new KetNoi();
            DataTable dt = db.ExecuteQuery(@"
                SELECT p.*, k.HoTen, k.DiaChiLienHe, n.HoTen AS NguoiThu
                FROM PhieuThu p
                INNER JOIN HoaDon h ON h.MaHoaDon = p.MaHoaDon
                INNER JOIN KhachHang k ON k.MaKH = h.MaKH
                INNER JOIN NhanVien n ON n.MaNV = p.MaNVThu
                WHERE p.MaPhieuThu = @Id",
                new SqlParameter("@Id", maPhieuThu));

            if (dt.Rows.Count == 0)
            {
                throw new InvalidOperationException("Không tìm thấy phiếu thu.");
            }

            DataRow r = dt.Rows[0];
            if (Convert.ToString(r["TrangThai"]) != "Hợp lệ")
            {
                throw new InvalidOperationException("Phiếu thu đã hủy, không thể in xác nhận thanh toán.");
            }

            bool isCash = Convert.ToString(r["HinhThucTT"]) == "Tiền mặt";
            DataTable dtRpt = new DataTable("PhieuThuChiTiet");
            dtRpt.Columns.Add("Lien", typeof(string));
            dtRpt.Columns.Add("MaPhieuThu", typeof(string));
            dtRpt.Columns.Add("MaHoaDon", typeof(string));
            dtRpt.Columns.Add("NgayThu", typeof(string));
            dtRpt.Columns.Add("KhachHang", typeof(string));
            dtRpt.Columns.Add("DiaChi", typeof(string));
            dtRpt.Columns.Add("HinhThucTT", typeof(string));
            dtRpt.Columns.Add("MaGiaoDich", typeof(string));
            dtRpt.Columns.Add("SoTienThuText", typeof(string));
            dtRpt.Columns.Add("ThuNgan", typeof(string));
            dtRpt.Columns.Add("GhiChu", typeof(string));

            string[] copies = isCash
                ? new[] { "LIÊN 1: GIAO KHÁCH HÀNG", "LIÊN 2: LƯU KẾ TOÁN" }
                : new[] { "XÁC NHẬN THANH TOÁN ĐIỆN TỬ" };

            foreach (string lien in copies)
            {
                dtRpt.Rows.Add(
                    lien,
                    "Số phiếu: " + Convert.ToString(r["MaPhieuThu"]),
                    "Thanh toán cho hóa đơn: " + Convert.ToString(r["MaHoaDon"]),
                    "Ngày thu: " + Convert.ToDateTime(r["NgayThu"]).ToString("dd/MM/yyyy HH:mm"),
                    "Khách hàng: " + Convert.ToString(r["HoTen"]),
                    "Địa chỉ: " + Convert.ToString(r["DiaChiLienHe"]),
                    "Hình thức thanh toán: " + Convert.ToString(r["HinhThucTT"]),
                    "Mã giao dịch: " + (r.IsNull("MaGiaoDich") || string.IsNullOrWhiteSpace(Convert.ToString(r["MaGiaoDich"])) ? "—" : Convert.ToString(r["MaGiaoDich"])),
                    "SỐ TIỀN ĐÃ THU: " + HydroTheme.FormatVnd(Convert.ToDecimal(r["SoTienThu"])),
                    "NGƯỜI THU TIỀN\n(Ký, ghi rõ họ tên)\n\n" + Convert.ToString(r["NguoiThu"]),
                    "Ghi chú: " + (r.IsNull("GhiChu") || string.IsNullOrWhiteSpace(Convert.ToString(r["GhiChu"])) ? "Không có" : Convert.ToString(r["GhiChu"])));
            }

            DataSet ds = new DataSet("PhieuThuDS");
            ds.Tables.Add(dtRpt);

            ReportDocument doc = new ReportDocument();
            doc.Load(TimDuongDanRpt("PhieuThuTienNuoc.rpt"));
            doc.SetDataSource(ds);
            doc.SetParameterValue("pDonVi", TenDonVi);
            doc.SetParameterValue("pTieuDePhieu", isCash ? "PHIẾU THU TIỀN NƯỚC SẠCH" : "GIẤY XÁC NHẬN THANH TOÁN TIỀN NƯỚC");
            return doc;
        }

        public static void XuatCrystalRaTep(IWin32Window owner, KetQuaBaoCao data, ExportFormatType dinhDang)
        {
            string ext;
            string filter;
            string label;
            switch (dinhDang)
            {
                case ExportFormatType.PortableDocFormat:
                    ext = ".pdf";
                    filter = "Tệp PDF (*.pdf)|*.pdf";
                    label = "PDF";
                    break;
                case ExportFormatType.Excel:
                    ext = ".xls";
                    filter = "Tệp Excel (*.xls)|*.xls";
                    label = "Excel";
                    break;
                case ExportFormatType.WordForWindows:
                    ext = ".doc";
                    filter = "Tệp Word (*.doc)|*.doc";
                    label = "Word";
                    break;
                default:
                    throw new InvalidOperationException("Định dạng xuất không hỗ trợ.");
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = filter;
                dlg.FileName = data.TenTepGoiY + ext;
                if (dlg.ShowDialog(owner) != DialogResult.OK)
                {
                    return;
                }

                using (ReportDocument doc = TaoReportDocument(data))
                {
                    doc.ExportToDisk(dinhDang, dlg.FileName);
                }

                HydroTheme.GhiNhatKyHeThong(
                    new KetNoi(),
                    "Xuất báo cáo " + label + " (" + data.MaBaoCao + ")",
                    "BaoCao",
                    data.TenTepGoiY,
                    null,
                    Path.GetFileName(dlg.FileName));

                DialogResult openRes = MessageBox.Show(
                    owner,
                    string.Format("Đã xuất báo cáo {0} thành công:\n{1}\n\nBạn có muốn mở tệp vừa xuất ngay không?", label, dlg.FileName),
                    "Xuất báo cáo thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (openRes == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(dlg.FileName);
                }
            }
        }

        public static void XuatCrystalRaTep(IWin32Window owner, ReportDocument doc, string tenTepGoiY, ExportFormatType dinhDang)
        {
            if (doc == null)
            {
                throw new InvalidOperationException("Không có báo cáo để xuất.");
            }

            string ext = dinhDang == ExportFormatType.PortableDocFormat ? ".pdf"
                : dinhDang == ExportFormatType.Excel ? ".xls" : ".doc";
            string filter = dinhDang == ExportFormatType.PortableDocFormat ? "Tệp PDF (*.pdf)|*.pdf"
                : dinhDang == ExportFormatType.Excel ? "Tệp Excel (*.xls)|*.xls" : "Tệp Word (*.doc)|*.doc";

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = filter;
                dlg.FileName = tenTepGoiY + ext;
                if (dlg.ShowDialog(owner) != DialogResult.OK)
                {
                    return;
                }

                doc.ExportToDisk(dinhDang, dlg.FileName);
                HydroTheme.GhiNhatKyHeThong(new KetNoi(), "Xuất báo cáo Crystal", "BaoCao", tenTepGoiY, null, Path.GetFileName(dlg.FileName));

                if (MessageBox.Show(owner, "Đã xuất tệp thành công:\n" + dlg.FileName + "\n\nMở tệp ngay?", "Xuất báo cáo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(dlg.FileName);
                }
            }
        }

        public static void XuatCsv(IWin32Window owner, KetQuaBaoCao data)
        {
            if (data == null || data.BangHienThi == null || data.BangHienThi.Rows.Count == 0)
            {
                throw new InvalidOperationException("Không có dữ liệu để xuất CSV.");
            }

            NghiepVuUI.Export(owner, data.BangHienThi, data.TenTepGoiY);
            HydroTheme.GhiNhatKyHeThong(
                new KetNoi(),
                "Xuất báo cáo CSV (" + data.MaBaoCao + ")",
                "BaoCao",
                data.TenTepGoiY,
                null,
                data.TenTepGoiY + ".csv");
        }

        private static string TimDuongDanRpt(string tepRpt)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[]
            {
                Path.Combine(baseDir, "Reports", tepRpt),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\Reports", tepRpt)),
                Path.Combine(baseDir, tepRpt)
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            throw new FileNotFoundException("Không tìm thấy tệp mẫu Crystal Report: " + tepRpt);
        }
    }
}
