using System;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.Forms.NghiepVu;

internal static class FormChecks
{
    static int count;
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); count++; Console.WriteLine("PASS: " + message); }
    static object Invoke(object target, string method, params object[] args) { return target.GetType().GetMethod(method, BindingFlags.Instance|BindingFlags.NonPublic).Invoke(target, args); }
    static T Field<T>(object target, string name) { return (T)target.GetType().GetField(name, BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target); }
    static void Invalid(Action action, string label) { try { action(); } catch (InvalidOperationException) { Check(true, label); return; } throw new Exception(label); }
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            Application.EnableVisualStyles();
            Check(frmChiSoNuoc.Calculate(100,125,false,10000)==25,"Normal consumption");
            Check(frmChiSoNuoc.Calculate(9990,15,true,10000)==25,"Meter rollover");
            Check(frmChiSoNuoc.Calculate(0,0,false,10000)==0,"Zero consumption");
            Invalid(()=>frmChiSoNuoc.Calculate(100,99,false,10000),"Reject decreasing ordinary reading");
            Invalid(()=>frmChiSoNuoc.Calculate(100,101,true,10000),"Reject invalid rollover");
            Invalid(()=>frmChiSoNuoc.Calculate(10000,5,true,10000),"Reject reading at rollover limit");
            Invalid(()=>frmChiSoNuoc.Calculate(-1,5,false,10000),"Reject negative reading");
            Invalid(()=>frmChiSoNuoc.Calculate(0,int.MaxValue,false,10000),"Reject new reading above limit");
            using(var prices = new frmCauHinhGia()) using(var water = new frmChiSoNuoc())
            {
                Check(prices.Controls.Count>0 && water.Controls.Count>0,"Both form constructors and Designer handlers load");
                Check(Field<DataGridView>(prices,"dgvBacThang").Columns.Count==7,"Price columns configured");
                Check(Field<DataGridView>(water,"dgvChiSoNuoc").Columns.Count==9,"Reading columns include ticket reference");
                if(args.Length>0 && args[0]=="--database")
                {
                    PhienDangNhap.VaiTro="Admin";
                    var user = new KetNoi().ExecuteQuery("SELECT TOP 1 MaTK,MaNV,TenDangNhap FROM TaiKhoan WHERE VaiTro='Admin' AND MaNV IS NOT NULL");
                    Check(user.Rows.Count>0,"Admin test context available");
                    PhienDangNhap.MaTK=(int)user.Rows[0]["MaTK"]; PhienDangNhap.MaNV=Convert.ToString(user.Rows[0]["MaNV"]); PhienDangNhap.TenDangNhap=Convert.ToString(user.Rows[0]["TenDangNhap"]);
                    Invoke(prices,"Reload",0); Invoke(water,"Reload");
                    Check(Field<bool>(prices,"connected") && Field<bool>(water,"connected"),"Both forms read SQL Server successfully");
                    Check(Field<DataTable>(prices,"tiers").Rows.Count>0,"Price tiers loaded");
                    Check(Field<DataTable>(water,"readings")!=null,"Reading query and filters loaded");
                    PhienDangNhap.VaiTro="LanhDao"; Invoke(water,"Permissions");
                    Check(!Field<Button>(water,"btnLuuChiSo").Enabled && !Field<Button>(water,"btnChotToanBoKy").Enabled,"Leadership cannot write readings");
                    PhienDangNhap.VaiTro="GhiChiSo"; Invoke(prices,"UpdatePermissions");
                    Check(!Field<Button>(prices,"btnTaoDotNhap").Enabled && !Field<Button>(prices,"btnPheDuyetDot").Enabled,"Recorder cannot configure/approve prices");
                    PhienDangNhap.VaiTro="Admin";
                    int testId;
                    using(var tx = new GiaoDichNghiepVu())
                    {
                        testId=Convert.ToInt32(tx.Scalar("INSERT INTO DotBangGia(TenDotGia,NgayHieuLuc) VALUES(N'FORM_CHECK_ROLLBACK',@p0); SELECT SCOPE_IDENTITY();",new DateTime(2099,1,1)));
                        tx.Audit("Kiểm tra rollback", "DotBangGia",testId,null,"Test");
                        Check(Convert.ToString(tx.Scalar("SELECT TrangThai FROM DotBangGia WHERE MaDotGia=@p0",testId))=="Nháp","Transactional insert and audit match schema");
                        // Dispose without Commit: the test must leave no business/audit rows.
                    }
                    Check(Convert.ToInt32(new KetNoi().ExecuteScalar("SELECT COUNT(*) FROM DotBangGia WHERE MaDotGia=@id",new System.Data.SqlClient.SqlParameter("@id",testId)))==0,"Test transaction rolled back");
                    foreach(var form in new Form[]{prices,water})
                    {
                        form.ShowInTaskbar=false; form.StartPosition=FormStartPosition.Manual; form.Location=new Point(-20000,-20000); form.Size=new Size(1240,630); form.Show(); form.PerformLayout(); Application.DoEvents();
                        using(var bitmap=new Bitmap(form.Width,form.Height)) { form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,form.Size)); bitmap.Save("Tests/"+form.Name+".png"); }
                    }
                    Check(true,"Rendered both forms with loaded data");
                }
            }
            Console.WriteLine("Passed " + count + " checks."); return 0;
        }
        catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}

