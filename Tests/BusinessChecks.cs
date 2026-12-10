using System;
using System.Data;
using System.Linq;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.Forms.NghiepVu;
using QuanLyTienNuoc.Reports;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

internal static class BusinessChecks
{
    static int count;
    static void Check(bool condition,string label) { if(!condition)throw new Exception(label);count++;Console.WriteLine("PASS: "+label); }
    static void Reject(Action action,string label) { try{action();}catch(InvalidOperationException){Check(true,label);return;}throw new Exception("Expected rejection: "+label); }
    static DataTable Bands()
    {
        var t=new DataTable();foreach(string key in new[]{"MaDonGia","BacThu","TuM3","DenM3"})t.Columns.Add(key,typeof(int));t.Columns.Add("TenBac");t.Columns.Add("DonGia",typeof(decimal));
        t.Rows.Add(1,1,0,10,"Bậc 1",6800m);t.Rows.Add(2,2,10,20,"Bậc 2",8100m);t.Rows.Add(3,3,20,30,"Bậc 3",9900m);t.Rows.Add(4,4,30,DBNull.Value,"Bậc 4",14500m);return t;
    }
    static decimal Total(DataTable bands,int volume,decimal factor=1) {return NghiepVuChinh.Calculate(bands,volume,factor,true).Sum(c=>c.Amount);}
    [STAThread] static int Main(string[] args)
    {
        try
        {
            var bands=Bands();
            Check(Total(bands,0)==0,"Zero usage has no detail lines");
            Check(Total(bands,10)==68000,"Exact first tier boundary");Check(Total(bands,11)==76100,"First m3 of second tier");
            Check(Total(bands,20)==149000,"Exact second tier boundary");Check(Total(bands,30)==248000,"Exact third tier boundary");
            Check(Total(bands,35)==320500,"35 m3 across four tiers");Check(Total(bands,30,1.5m)==223500,"Contract quota factor scales boundaries");
            Check(NghiepVuChinh.RoundMoney(10.5m)==11,"Money rounds half away from zero");
            Check(NghiepVuChinh.RoundMoney(320500m*.05m)+NghiepVuChinh.RoundMoney(320500m*.1m)+320500m==368575,"VAT and fee calculation");
            var flat=bands.Clone();flat.Rows.Add(1,1,0,DBNull.Value,"Kinh doanh",22000m);
            Check(NghiepVuChinh.Calculate(flat,35,3,false).Sum(x=>x.Amount)==770000,"Flat rate ignores household quota");
            Reject(()=>Total(bands,-1),"Reject negative volume");Reject(()=>Total(bands,5,0),"Reject zero quota");Reject(()=>Total(bands,5,1.03m),"Reject fractional thresholds unsupported by integer detail schema");
            var gap=bands.Copy();gap.Rows[1]["TuM3"]=11;Reject(()=>Total(gap,35),"Reject gaps in price tiers");
            Check(frmChiSoNuoc.IsAbnormal(41,20)&&frmChiSoNuoc.IsAbnormal(9,20)&&!frmChiSoNuoc.IsAbnormal(40,20),"Abnormal volume boundaries");
            Check(BaoCaoDichVu.DocSoTienBangChu(0)=="Không đồng.","Zero VND in words");
            Check(BaoCaoDichVu.DocSoTienBangChu(68000)=="Sáu mươi tám nghìn đồng chẵn.","Even thousand VND in words");
            Check(BaoCaoDichVu.DocSoTienBangChu(105000)=="Một trăm linh năm nghìn đồng chẵn.","Linh nam rule in words");
            Check(BaoCaoDichVu.DocSoTienBangChu(124775)=="Một trăm hai mươi bốn nghìn bảy trăm bảy mươi lăm đồng.","124,775 VND in words");
            Check(BaoCaoDichVu.DocSoTienBangChu(1012000)=="Một triệu không trăm mười hai nghìn đồng chẵn.","Zero hundred middle group in words");
            Check(BaoCaoDichVu.DocSoTienBangChu(21000)=="Hai mươi mốt nghìn đồng chẵn.","Mot rule after twenty in words");
            Reject(()=>BaoCaoDichVu.DocSoTienBangChu(-1),"Reject negative money in words");
            if(args.Contains("--database")) { Database(); CheckSupportScreen(); }
            Console.WriteLine("Passed "+count+" checks.");return 0;
        }
        catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Database()
    {
        var db=new KetNoi();var user=db.ExecuteQuery("SELECT TOP 1 t.* FROM TaiKhoan t JOIN NhanVien n ON n.MaNV=t.MaNV WHERE t.VaiTro='Admin' AND t.TrangThai=1 AND n.TrangThai=1").Rows[0];
        PhienDangNhap.MaTK=(int)user["MaTK"];PhienDangNhap.MaNV=Convert.ToString(user["MaNV"]);PhienDangNhap.VaiTro="Admin";PhienDangNhap.TenDangNhap=Convert.ToString(user["TenDangNhap"]);
        string prefix="TEST"+Guid.NewGuid().ToString("N").Substring(0,8), invoice=null;
        using(var tx=new GiaoDichNghiepVu())
        {
            PhienDangNhap.VaiTro="KeToan";Reject(()=>NghiepVuChinh.Require(tx,"KeToan"),"Reject stale/spoofed session role");PhienDangNhap.VaiTro="Admin";
            string recorder=Convert.ToString(tx.Scalar("SELECT TOP 1 n.MaNV FROM NhanVien n JOIN TaiKhoan tk ON tk.MaNV=n.MaNV WHERE n.TrangThai=1 AND n.ChucVu=N'Ghi chỉ số' AND tk.VaiTro='GhiChiSo' AND tk.TrangThai=1"));
            DanhMucNghiepVu.SaveRoute(tx,null,prefix,"Tuyến thử nghiệm","Khu thử nghiệm",recorder,true);
            Check(Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM TuyenNuoc WHERE MaTuyen=@p0",prefix))==1,"Create route");
            tx.Execute("INSERT INTO KhachHang(MaKH,HoTen,DiaChiLienHe) VALUES(@p0,N'Khách thử nghiệm',N'Địa chỉ thử')",prefix);
            tx.Execute("INSERT INTO LoaiKhachHang(MaLoaiKH,TenLoaiKH,LaLuyTien) VALUES(@p0,N'Loại thử nghiệm',1)",prefix);
            tx.Execute("INSERT INTO HopDong(MaHopDong,MaKH,MaTuyen,MaLoaiKH,DiaChiSuDung,NgayKy) VALUES(@p0,@p0,@p0,@p0,N'Địa chỉ thử','20010101')",prefix);
            DanhMucNghiepVu.SaveMeter(tx,null,prefix,"SN"+prefix,prefix,0,10000,new DateTime(2001,1,1),null,null,0,"Hoạt động");
            Check(Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM DongHo WHERE MaDongHo=@p0",prefix))==1,"Create meter");
            var original=tx.Query("SELECT * FROM DongHo WHERE MaDongHo=@p0",prefix).Rows[0];
            Reject(()=>DanhMucNghiepVu.SaveMeter(tx,original,prefix,"SN"+prefix,prefix,0,10000,new DateTime(2001,1,1),null,new DateTime(2001,2,1),0,"Đã thay thế"),"Reject removal without final reading");
            int price=Convert.ToInt32(tx.Scalar("INSERT INTO DotBangGia(TenDotGia,NgayHieuLuc,NgayHetHieuLuc,TrangThai) VALUES(@p0,'20010101','20011231',N'Hết hiệu lực'); SELECT SCOPE_IDENTITY();",prefix));
            foreach(DataRow b in Bands().Rows)tx.Execute("INSERT INTO DonGiaBacThang(MaDotGia,MaLoaiKH,BacThu,TenBac,TuM3,DenM3,DonGia) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",price,prefix,b["BacThu"],b["TenBac"],b["TuM3"],b["DenM3"],b["DonGia"]);
            tx.Execute("INSERT INTO CauHinhThuePhi(MaDotGia,MaLoaiKH,TyLeVAT,TyLePhiBVMT) VALUES(@p0,@p1,5,10)",price,prefix);
            int reading=Convert.ToInt32(tx.Scalar("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,MaNVGhi) VALUES(@p0,@p0,2,2001,0,35,35,@p1);SELECT SCOPE_IDENTITY();",prefix,PhienDangNhap.MaNV));
            Reject(()=>NghiepVuChinh.CreateInvoice(tx,prefix,2,2001,DateTime.Today.AddDays(15)),"Reject unsealed reading");
            tx.Execute("UPDATE ChiSoNuoc SET TrangThai=N'Đã chốt' WHERE MaChiSo=@p0",reading);
            var preview=NghiepVuChinh.PreviewContract(prefix,2,2001,tx);
            Check(preview.Volume==35 && preview.Water==320500m && preview.Total==368575m && preview.Lines.Rows.Count==4,"Preview progressive calculation matches before billing");
            invoice=NghiepVuChinh.CreateInvoice(tx,prefix,2,2001,DateTime.Today.AddDays(15));
            Check(invoice=="HD200102-001","Sequential period invoice code HDYYYYMM-NNN");
            Check(Convert.ToDecimal(tx.Scalar("SELECT TongTienThanhToan FROM HoaDon WHERE MaHoaDon=@p0",invoice))==368575m,"Persist exact bill amount with taxes");
            Check(Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHoaDon=@p0",invoice))==4,"Persist four price detail rows");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM ChiSoNuoc WHERE MaChiSo=@p0",reading))=="Đã lập HĐ","Link sealed readings to bill");
            Reject(()=>NghiepVuChinh.CreateInvoice(tx,prefix,2,2001,DateTime.Today.AddDays(15)),"Reject duplicate contract-period bill");
            Reject(()=>NghiepVuChinh.Collect(tx,invoice,100,"Tiền mặt","",""),"Reject collection on draft");
            Reject(()=>BaoCaoDichVu.TaoReportHoaDon(invoice,tx),"Reject VAT invoice export on draft");
            NghiepVuChinh.Issue(tx,invoice);
            using(var vatDoc=BaoCaoDichVu.TaoReportHoaDon(invoice,tx))
            {
                Check(((TextObject)vatDoc.ReportDefinition.ReportObjects["Text4"]).Text=="HÓA ĐƠN GIÁ TRỊ GIA TĂNG (TIỀN NƯỚC)","Official VAT invoice title");
                Check(((TextObject)vatDoc.ReportDefinition.ReportObjects["Text12"]).Text.Contains(BaoCaoDichVu.DocSoTienBangChu(368575m)),"Official VAT invoice includes amount in words");
            }
            Reject(()=>NghiepVuChinh.Issue(tx,invoice),"Reject double issuance");
            Reject(()=>NghiepVuChinh.Collect(tx,invoice,368576,"Tiền mặt","",""),"Reject overpayment");
            Reject(()=>NghiepVuChinh.Collect(tx,invoice,100,"Chuyển khoản","",""),"Require bank reference");
            string receipt=NghiepVuChinh.Collect(tx,invoice,100,"Chuyển khoản",prefix,"");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM HoaDon WHERE MaHoaDon=@p0",invoice))=="Thanh toán một phần","Receipt trigger updates partial status");
            Reject(()=>NghiepVuChinh.Collect(tx,invoice,100,"Chuyển khoản",prefix,""),"Reject reused bank reference");
            string remainder=NghiepVuChinh.Collect(tx,invoice,368475,"Tiền mặt","","");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM HoaDon WHERE MaHoaDon=@p0",invoice))=="Đã thanh toán","Receipt trigger settles invoice");
            Reject(()=>NghiepVuChinh.CancelInvoice(tx,invoice,"Test"),"Issued invoice cancellation requires ticket");
            foreach(string id in new[]{receipt,remainder})
            {
                int ticket=HoTroNghiepVu.Send(tx,"Hủy phiếu thu","PhieuThu",id,"Yêu cầu thử nghiệm","Sai số liệu cần kiểm thử");
                var r=tx.Query("SELECT * FROM YeuCauHoTro WHERE MaTicket=@p0",ticket).Rows[0];HoTroNghiepVu.Process(tx,r,"Xong","Đã đối chiếu, hủy phiếu thử nghiệm");
                Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM PhieuThu WHERE MaPhieuThu=@p0",id))=="Đã hủy","Ticket cancels receipt");
                Reject(()=>HoTroNghiepVu.Process(tx,r,"Xong","Lặp lại"),"Reject repeated ticket processing");
            }
            Check(Convert.ToDecimal(tx.Scalar("SELECT SoTienDaThu FROM HoaDon WHERE MaHoaDon=@p0",invoice))==0,"Receipt cancellation restores debt");
            int cancel=HoTroNghiepVu.Send(tx,"Hủy hóa đơn","HoaDon",invoice,"Hủy thử nghiệm","Kiểm tra quy trình");
            HoTroNghiepVu.Process(tx,tx.Query("SELECT * FROM YeuCauHoTro WHERE MaTicket=@p0",cancel).Rows[0],"Xong","Đã kiểm tra");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM HoaDon WHERE MaHoaDon=@p0",invoice))=="Đã hủy","Ticket cancels invoice");
            Reject(()=>BaoCaoDichVu.TaoReportHoaDon(invoice,tx),"Reject VAT invoice export on cancelled invoice");
            Check(tx.Scalar("SELECT MaHoaDon FROM ChiSoNuoc WHERE MaChiSo=@p0",reading)==DBNull.Value,"Cancellation releases readings for rebilling");
            int unlock=HoTroNghiepVu.Send(tx,"Mở khóa chỉ số","ChiSoNuoc",reading.ToString(),"Mở khóa thử nghiệm","Ghi nhầm chỉ số");
            HoTroNghiepVu.Process(tx,tx.Query("SELECT * FROM YeuCauHoTro WHERE MaTicket=@p0",unlock).Rows[0],"Xong","Đã kiểm tra");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM ChiSoNuoc WHERE MaChiSo=@p0",reading))=="Mới nhập","Ticket unlocks reading");
            Check(Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM ThongBao WHERE MaTicket=@p0",unlock))==1,"Ticket sends feedback notification");
            tx.Execute("UPDATE ChiSoNuoc SET TrangThai=N'Đã chốt',LoaiGhiSo=N'Chốt thay đồng hồ' WHERE MaChiSo=@p0",reading);
            DanhMucNghiepVu.SaveMeter(tx,original,prefix,"SN"+prefix,prefix,0,10000,new DateTime(2001,1,1),null,new DateTime(2001,2,15),35,"Đã thay thế");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM DongHo WHERE MaDongHo=@p0",prefix))=="Đã thay thế","Retire old meter with sealed final reading");
            string newMeter=prefix+"N";
            DanhMucNghiepVu.SaveMeter(tx,null,newMeter,"SN"+newMeter,prefix,100,10000,new DateTime(2001,2,15),null,null,0,"Hoạt động");
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES(@p0,@p1,2,2001,100,105,5,N'Đã chốt',@p2)",prefix,newMeter,PhienDangNhap.MaNV);
            string replacementBill=NghiepVuChinh.CreateInvoice(tx,prefix,2,2001,DateTime.Today.AddDays(15));
            Check(replacementBill=="HD200102-002","Sequential invoice code increments after cancelled bill");
            Check(Convert.ToInt32(tx.Scalar("SELECT TongSanLuongM3 FROM HoaDon WHERE MaHoaDon=@p0",replacementBill))==40,"Bill combines old and replacement meter usage");
            Check(Convert.ToDecimal(tx.Scalar("SELECT TongTienThanhToan FROM HoaDon WHERE MaHoaDon=@p0",replacementBill))==451950,"Apply tiers once to combined consumption");

            string routeB=prefix+"B", cReady=prefix+"R1", cIncomplete=prefix+"R2", cZero=prefix+"R3";
            DanhMucNghiepVu.SaveRoute(tx,null,routeB,"Tuyến B","Khu B",recorder,true);
            foreach(string c in new[]{cReady,cIncomplete,cZero})
                tx.Execute("INSERT INTO HopDong(MaHopDong,MaKH,MaTuyen,MaLoaiKH,DiaChiSuDung,NgayKy) VALUES(@p0,@p1,@p2,@p1,N'Địa chỉ B','20010101')",c,prefix,routeB);
            DanhMucNghiepVu.SaveMeter(tx,null,cReady,"SN"+cReady,cReady,0,10000,new DateTime(2001,1,1),null,null,0,"Hoạt động");
            DanhMucNghiepVu.SaveMeter(tx,null,cZero,"SN"+cZero,cZero,50,10000,new DateTime(2001,1,1),null,null,0,"Hoạt động");
            DanhMucNghiepVu.SaveMeter(tx,null,cIncomplete,"SN"+cIncomplete,cIncomplete,0,10000,new DateTime(2001,1,1),null,null,0,"Hoạt động");
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,LoaiGhiSo,TrangThai,MaNVGhi) VALUES(@p0,@p0,3,2001,0,10,10,N'Chốt thay đồng hồ',N'Đã chốt',@p1)",cIncomplete,PhienDangNhap.MaNV);
            DanhMucNghiepVu.SaveMeter(tx,tx.Query("SELECT * FROM DongHo WHERE MaDongHo=@p0",cIncomplete).Rows[0],cIncomplete,"SN"+cIncomplete,cIncomplete,0,10000,new DateTime(2001,1,1),null,new DateTime(2001,3,10),10,"Đã thay thế");
            DanhMucNghiepVu.SaveMeter(tx,null,cIncomplete+"N","SN"+cIncomplete+"N",cIncomplete,0,10000,new DateTime(2001,3,10),null,null,0,"Hoạt động");
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES(@p0,@p1,3,2001,0,5,5,N'Mới nhập',@p2)",cIncomplete,cIncomplete+"N",PhienDangNhap.MaNV);
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES(@p0,@p0,3,2001,0,25,25,N'Đã chốt',@p1)",cReady,PhienDangNhap.MaNV);
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES(@p0,@p0,3,2001,50,50,0,N'Đã chốt',@p1)",cZero,PhienDangNhap.MaNV);
            tx.Execute("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES(@p0,@p1,3,2001,105,120,15,N'Đã chốt',@p2)",prefix,newMeter,PhienDangNhap.MaNV);

            var zeroPreview=NghiepVuChinh.PreviewContract(cZero,3,2001,tx);
            Check(zeroPreview.Volume==0 && zeroPreview.Total==0m && zeroPreview.Lines.Rows.Count==0,"Zero m3 preview has zero total and no tier lines");
            var pendingRouteB=NghiepVuChinh.QueryPendingContracts(3,2001,routeB,tx);
            Check(pendingRouteB.Rows.Count==3 && pendingRouteB.AsEnumerable().Count(r=>Convert.ToBoolean(r["DuDieuKien"]))==2,"Pending contracts query marks 2 ready and 1 incomplete on route B");
            tx.Execute("INSERT INTO HoaDon(MaHoaDon,MaHopDong,MaKH,MaDotGia,KyThang,KyNam,HanThanhToan,TongSanLuongM3,TyLeVATApDung,TyLePhiBVMTApDung,TienNuocTruocThue,TienVAT,TienPhiBVMT,TongTienThanhToan,TrangThai,MaNVLap,LyDoHuy,MaNVHuy,NgayHuy) VALUES(@p0,@p1,@p2,@p3,3,2001,@p4,0,5,10,0,0,0,0,N'Đã hủy',@p5,N'Legacy ID',@p5,GETDATE())","HD200103-LEGACYGUID",cReady,prefix,price,DateTime.Today,PhienDangNhap.MaNV);
            var createdRouteB=NghiepVuChinh.CreateInvoicesByScope(tx,3,2001,DateTime.Today.AddDays(15),routeB,false);
            Check(createdRouteB.Count==2 && createdRouteB[0]=="HD200103-001" && createdRouteB[1]=="HD200103-002","Batch create by route bills only ready contracts with clean sequential IDs ignoring legacy codes");
            Check(Convert.ToInt32(tx.Scalar("SELECT COUNT(*) FROM HoaDon WHERE MaHopDong=@p0 AND KyThang=3 AND KyNam=2001",prefix))==0,"Batch create by route does not touch other routes");
            int issuedRouteB=NghiepVuChinh.IssueInvoicesByScope(tx,3,2001,routeB);
            Check(issuedRouteB==2,"Batch issue by route issues all drafts on selected route");
            Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM HoaDon WHERE MaHopDong=@p0 AND KyThang=3 AND KyNam=2001",cZero))=="Đã thanh toán","Zero m3 issued bill settles automatically");
            // No Commit: all fixture data and audit rows are rolled back, including immutable records.
        }
        Check(Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM TuyenNuoc WHERE MaTuyen=@id",new System.Data.SqlClient.SqlParameter("@id",prefix)))==0,"All test fixtures rolled back");
    }
    static void CheckSupportScreen()
    {
        Application.EnableVisualStyles();
        using(var form=new frmHoTro())
        {
            form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.Size=new Size(1120,650);form.Show();Application.DoEvents();
            var grid=(DataGridView)form.GetType().GetField("grid",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(grid.DataSource is DataTable,"Support screen loads tickets");
            var tabs=(TabControl)form.GetType().GetField("tabs",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(tabs.TabPages.Count==3,"Admin sees ticket, feedback and audit tabs");
            for(int i=0;i<tabs.TabPages.Count;i++){tabs.SelectedIndex=i;Application.DoEvents();using(var bmp=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bmp,new Rectangle(Point.Empty,form.Size));bmp.Save("Tests/frmHoTro-"+i+".png");}}
        }
        PhienDangNhap.VaiTro="KeToan";
        using(var form=new frmHoTro())
        {
            var tabs=(TabControl)form.GetType().GetField("tabs",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            var button=(Button)form.GetType().GetField("btnProcess",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(tabs.TabPages.Count==2 && !button.Enabled,"Accountant cannot process tickets or inspect audit tab");
        }
        PhienDangNhap.VaiTro="Admin";
        foreach(Form form in new Form[]{new frmHoaDon(),new frmBaoCao(),new frmThuTien()})
        using(form)
        {
            form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.Size=new Size(1120,650);form.Show();
            var loadingField=form.GetType().GetField("loading",BindingFlags.Instance|BindingFlags.NonPublic) ?? form.GetType().GetField("_loading",BindingFlags.Instance|BindingFlags.NonPublic);
            DateTime end=DateTime.UtcNow.AddSeconds(30);
            do {Application.DoEvents();System.Threading.Thread.Sleep(10);} while(loadingField!=null && (bool)loadingField.GetValue(form) && DateTime.UtcNow<end);
            Check(loadingField==null || !(bool)loadingField.GetValue(form),form.Name+" finished loading");
            var bar=form.Controls.OfType<ToolStrip>().Single();
            Check(bar.Visible && bar.Bottom<=form.ClientSize.Height && bar.Height>=20,form.Name+" print/export toolbar visible");
            foreach(Control control in form.Controls)if(control!=bar && control.Dock==DockStyle.Fill)Check(control.Bottom<=bar.Top,form.Name+" toolbar does not overlap content");
            using(var bmp=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bmp,new Rectangle(Point.Empty,form.Size));bmp.Save("Tests/"+form.Name+"-business.png");}
            if(form is frmHoaDon)
            {
                var cboTuyenField=form.GetType().GetField("cboTuyen",BindingFlags.Instance|BindingFlags.NonPublic);
                var cboKhField=form.GetType().GetField("cboKhachHangChoLap",BindingFlags.Instance|BindingFlags.NonPublic);
                var cboFilterField=form.GetType().GetField("cboFilter",BindingFlags.Instance|BindingFlags.NonPublic);
                Check(cboTuyenField!=null && cboKhField!=null && cboFilterField!=null,"frmHoaDon exposes route, status and pending customer selectors");
                var cboTuyen=(ComboBox)cboTuyenField.GetValue(form);
                var cboKh=(ComboBox)cboKhField.GetValue(form);
                var cboFilter=(ComboBox)cboFilterField.GetValue(form);
                Check(cboTuyen.Items.Count>=2 && cboFilter.Parent!=null && cboFilter.Items.Count>=5,"frmHoaDon loads routes and invoice status filters");
                var dtpKy=(DateTimePicker)form.GetType().GetField("dtpKy",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
                var dbUi=new KetNoi();
                int tempCs=Convert.ToInt32(dbUi.ExecuteScalar("INSERT INTO ChiSoNuoc(MaHopDong,MaDongHo,KyThang,KyNam,ChiSoCu,ChiSoMoi,SanLuongM3,TrangThai,MaNVGhi) VALUES('HDG-2026-001','DH001',1,2026,100,118,18,N'Đã chốt','NV02'); SELECT SCOPE_IDENTITY();"));
                try
                {
                    dtpKy.Value=new DateTime(2026,1,1);
                    DateTime waitEnd=DateTime.UtcNow.AddSeconds(15);
                    do {Application.DoEvents();System.Threading.Thread.Sleep(10);} while(loadingField!=null && (bool)loadingField.GetValue(form) && DateTime.UtcNow<waitEnd);
                    cboTuyen.SelectedValue="T01";Application.DoEvents();
                    Check(cboKh.Items.Count==1,"Route filter scopes pending customer selector to sealed contracts on T01");
                    cboKh.SelectedIndex=0;Application.DoEvents();
                    var detailGrid=(DataGridView)form.GetType().GetField("dgvDetail",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
                    var lblTotal=(Label)form.GetType().GetField("lblTotal",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
                    Check(detailGrid.DataSource is DataTable && ((DataTable)detailGrid.DataSource).Rows.Count==2 && lblTotal.Text.Contains("152.720"),"Selecting pending customer previews 2 progressive tiers and exact 152.720 VND total");
                    var tabs=(TabControl)form.GetType().GetField("tabDanhSach",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
                    tabs.SelectedIndex=1;Application.DoEvents();
                    tabs.SelectedIndex=0;Application.DoEvents();
                    Check(cboKh.SelectedIndex==-1,"Switching back to invoices tab clears stale pending customer selection");
                    Reject(()=>{try{form.GetType().GetMethod("ResolvePendingContract",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(form,null);}catch(TargetInvocationException tie){throw tie.InnerException;}},"Billing from invoices tab requires choosing customer on pending tab");
                    tabs.SelectedIndex=0;
                    cboTuyen.SelectedValue="";Application.DoEvents();
                    dtpKy.Value=new DateTime(2026,11,1);
                    do {Application.DoEvents();System.Threading.Thread.Sleep(10);} while(loadingField!=null && (bool)loadingField.GetValue(form) && DateTime.UtcNow<waitEnd);
                    var loadTask=(System.Threading.Tasks.Task)form.GetType().GetMethod("LoadDataAsync",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(form,new object[]{"HD202611-001"});
                    while(!loadTask.IsCompleted && DateTime.UtcNow<waitEnd){Application.DoEvents();System.Threading.Thread.Sleep(10);}
                    Check(detailGrid.DataSource is DataTable && ((DataTable)detailGrid.DataSource).Rows.Count==2,"Focusing invoice automatically loads its tier detail rows");
                }
                finally
                {
                    dbUi.ExecuteNonQuery("DELETE FROM ChiSoNuoc WHERE MaChiSo=@id",new System.Data.SqlClient.SqlParameter("@id",tempCs));
                }
                Check(bar.Items.Cast<ToolStripItem>().Any(i=>i.Text=="Lập + Phát hành KH chọn"),"frmHoaDon toolbar avoids unescaped ampersand mnemonic");
                Check(bar.Items.Cast<ToolStripItem>().Any(i=>i.Text.Contains("Hóa đơn GTGT")),"frmHoaDon toolbar includes official VAT invoice export");
            }
            if(form is frmBaoCao)
            {
                var grids=(System.Collections.Generic.Dictionary<string,DataGridView>)form.GetType().GetField("_grids",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
                Check(grids["NO_QUA_HAN"].DataSource is DataTable && grids["BANG_KE_PHIEU_THU"].DataSource is DataTable,"Overdue and collected report queries load");
            }
        }
    }
}
