using System;
using System.Data;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
class CustomerFlowChecks
{
 static int count;
 static void Reject(Action a) { try { a(); } catch(InvalidOperationException) { count++; return; } throw new Exception("Expected rejection"); }
 static void Main(string[] args) {
  Reject(()=>DanhMucNghiepVu.ValidateContractState("Đang hiệu lực",DateTime.Today,DateTime.Today,4,1,true));
  Reject(()=>DanhMucNghiepVu.ValidateContractState("Đã thanh lý",DateTime.Today,null,4,1,true));
  Reject(()=>DanhMucNghiepVu.ValidateContractState("Đang hiệu lực",DateTime.Today,null,4,1.25m,true));
  Reject(()=>DanhMucNghiepVu.ValidateContractState("Đang hiệu lực",DateTime.Today,null,4,1,false));
  DanhMucNghiepVu.ValidateContractState("Đang hiệu lực",DateTime.Today,null,1,1,false);
  string qrUrl = NghiepVuChinh.TaoUrlVietQr(33134950m, "HD202612-001");
  if (NghiepVuChinh.SoTaiKhoanMacDinh != "4310122005" || NghiepVuChinh.NganHangMacDinh != "TECHCOMBANK" || NghiepVuChinh.ChuTaiKhoanMacDinh != "NGUYEN TRUONG AN" || !qrUrl.Contains("970407-4310122005") || !qrUrl.Contains("amount=33134950"))
   throw new Exception("Default bank or VietQR URL mismatch: " + qrUrl);
  count++;
  if (args.Length == 0) { Console.WriteLine("PASS: state and quota checks (6 cases). Use --database for rollback integration checks."); return; }
  var db=new KetNoi(); var u=db.ExecuteQuery("SELECT TOP 1 t.* FROM TaiKhoan t JOIN NhanVien n ON n.MaNV=t.MaNV WHERE t.VaiTro='Admin' AND t.TrangThai=1 AND n.TrangThai=1").Rows[0];
  PhienDangNhap.MaTK=(int)u["MaTK"]; PhienDangNhap.MaNV=(string)u["MaNV"]; PhienDangNhap.VaiTro="Admin";
  using(var tx=new GiaoDichNghiepVu()) {
   string id="CHECK"+Guid.NewGuid().ToString("N").Substring(0,8);
   DanhMucNghiepVu.SaveRoute(tx,null,id,"Test","","",true);
   Reject(()=>DanhMucNghiepVu.SaveRoute(tx,null,id+"X","Test","",PhienDangNhap.MaNV,true));
   Reject(()=>DanhMucNghiepVu.SaveCustomer(tx,true,id,"Test","","Test","","","Đang hoạt động"));
   DanhMucNghiepVu.SaveCustomer(tx,true,id,"Test",id,"Test","","","Đang hoạt động");
   DanhMucNghiepVu.SaveContract(tx,true,id,id,id,"SH","Test",4,1,DateTime.Today,null,"Đang hiệu lực"); count++;
   Reject(()=>DanhMucNghiepVu.SaveCustomer(tx,false,id,"Test",id,"Test","","","Ngừng giao dịch"));
   tx.Execute("UPDATE HopDong SET TrangThai=N'Tạm ngừng' WHERE MaHopDong=@p0",id);
   var route=tx.Query("SELECT *,N'Hoạt động' AS TenTrangThai FROM TuyenNuoc WHERE MaTuyen=@p0",id).Rows[0];
   var original=route.Table.Clone(); original.Columns.Remove("TrangThai"); original.Columns["TenTrangThai"].ColumnName="TrangThai";
   var r=original.NewRow();foreach(DataColumn c in original.Columns)r[c.ColumnName]=route[c.ColumnName=="TrangThai"?"TenTrangThai":c.ColumnName];original.Rows.Add(r);
   Reject(()=>DanhMucNghiepVu.SaveRoute(tx,r,id,"Test","","",false));
   tx.Execute("UPDATE TuyenNuoc SET TrangThai=0 WHERE MaTuyen=@p0",id);
   Reject(()=>DanhMucNghiepVu.SaveContract(tx,true,id+"X",id,id,"SH","Test",4,1,DateTime.Today,null,"Đang hiệu lực"));
   tx.Execute("UPDATE TuyenNuoc SET TrangThai=1 WHERE MaTuyen=@p0",id);
   tx.Execute("UPDATE KhachHang SET TrangThai=N'Ngừng giao dịch' WHERE MaKH=@p0",id);
   Reject(()=>DanhMucNghiepVu.SaveContract(tx,true,id+"X",id,id,"SH","Test",4,1,DateTime.Today,null,"Đang hiệu lực"));
   tx.Execute("UPDATE KhachHang SET TrangThai=N'Đang hoạt động' WHERE MaKH=@p0",id);
   tx.Execute("INSERT INTO DongHo(MaDongHo,MaHopDong,SoSeri,NgayLapDat) VALUES(@p0,@p0,@p0,@p1)",id,DateTime.Today);
   using(var rpt=QuanLyTienNuoc.Reports.BaoCaoDichVu.TaoReportHopDong(id,tx)) {
    using(var pdf=rpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)) {
     if (pdf == null || pdf.Length < 1000) throw new Exception("Contract PDF export failed");
     count++;
    }
   }
   string prevRole=PhienDangNhap.VaiTro, prevNv=PhienDangNhap.MaNV;
   PhienDangNhap.VaiTro="GhiChiSo"; PhienDangNhap.MaNV="OTHER_NV";
   Reject(()=>QuanLyTienNuoc.Reports.BaoCaoDichVu.TaoReportHopDong(id,tx));
   PhienDangNhap.VaiTro=prevRole; PhienDangNhap.MaNV=prevNv;
   Reject(()=>DanhMucNghiepVu.SaveContract(tx,false,id,id,id,"SH","Test",4,1,DateTime.Today,DateTime.Today,"Đã thanh lý"));
   PhienDangNhap.VaiTro="KeToan";
   Reject(()=>DanhMucNghiepVu.SaveCustomer(tx,true,id+"X","Test",id+"X","Test","","","Đang hoạt động"));
   PhienDangNhap.VaiTro="Admin";
  }
  Console.WriteLine("PASS: "+count+" checks; database fixtures rolled back.");
 }
}
