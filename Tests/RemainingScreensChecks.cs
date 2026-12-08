using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.Forms.HeThong;
using QuanLyTienNuoc.Forms.DanhMuc;
using QuanLyTienNuoc.Forms.NghiepVu;
using QuanLyTienNuoc.UI;

internal static class RemainingScreensChecks
{
    private static int count;
    private static void Assert(bool ok,string name) { if(!ok) throw new Exception(name); count++; Console.WriteLine("PASS: "+name); }
    private static T Field<T>(object obj,string name) { return (T)obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(obj); }
    private static void Pump(Func<bool> done)
    {
        var end=DateTime.UtcNow.AddSeconds(25);
        while(!done() && DateTime.UtcNow<end) { Application.DoEvents(); Thread.Sleep(10); }
        Assert(done(),"Async loading completed"); Application.DoEvents();
    }
    [STAThread]
    static int Main()
    {
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException); Application.EnableVisualStyles(); PhienDangNhap.VaiTro="Admin";
            using(var host=new Form { ShowInTaskbar=false, StartPosition=FormStartPosition.Manual, Location=new Point(-24000,-24000) })
            { host.Show();
            foreach(Form form in new Form[]{new frmDongHo(),new frmTuyenNuoc(),new frmNhanVien(),new frmHoaDon(),new frmTraCuu(),new frmBaoCao()})
            using(form)
            {
                foreach (var g in HydroScreen.Descendants(form).OfType<DataGridView>()) g.DataError += (sender, e) => { Console.Error.WriteLine(g.Name + ": " + e.Exception); e.ThrowException = true; };
                form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.Size=new Size(1240,640);form.Show();
                var refresh=Field<Button>(form,"btnRefresh"); Pump(()=>refresh.Enabled);
                if(form is frmHoaDon || form is frmBaoCao)
                {
                    Field<DateTimePicker>(form,"dtpKy").Value = new DateTime(2026,11,1); Pump(()=>refresh.Enabled);
                }
                var grid=Field<DataGridView>(form,"dgvList");Assert(grid.DataSource is DataTable || grid.DataSource is DataView,form.Name+" loaded SQL data");
                Assert(grid.Columns.Count>=6,form.Name+" has named data columns");
                if(!(form is frmBaoCao))
                {
                    var search=Field<TextBox>(form,"txtSearch");var timer=System.Diagnostics.Stopwatch.StartNew(); search.Text="__no_matching_record__"; Console.WriteLine(form.Name+" filter handler ms: "+timer.ElapsedMilliseconds); Application.DoEvents(); Console.WriteLine(form.Name+" filter milliseconds: "+timer.ElapsedMilliseconds);
                    Assert(grid.Rows.Count==0,form.Name+" filters to empty state");search.Clear();Application.DoEvents();
                }
                if(form is frmHoaDon) { form.GetType().GetMethod("ShowInvoiceAsync",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null); }
                if(form is frmHoaDon) Pump(()=>Field<DataGridView>(form,"dgvDetail").DataSource!=null || grid.Rows.Count==0);
                if(form is frmTraCuu) { form.GetType().GetMethod("LoadHistoryAsync",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(form,null); }
                if(form is frmTraCuu) Pump(()=>Field<DataGridView>(form,"dgvPhieuThu").DataSource!=null || grid.Rows.Count==0);
                foreach(var size in new[]{new Size(1120,580),new Size(1440,800)})
                {
                    form.Size=size;form.PerformLayout();Application.DoEvents();
                    using(var bmp=new Bitmap(size.Width,size.Height)) { form.DrawToBitmap(bmp,new Rectangle(Point.Empty,size));bmp.Save("Tests/"+form.Name+"-"+size.Width+".png"); }
                }
                Assert(HydroScreen.Descendants(form).OfType<DataGridView>().All(g=>g.ReadOnly && !g.AllowUserToAddRows),form.Name+" read-only data grids");
                if(form is frmNhanVien) Assert(!Field<Button>(form,"btnSave").Enabled,form.Name+" does not pretend to save");
                if(form is frmDongHo || form is frmTuyenNuoc) Assert(Field<Button>(form,"btnSave").Enabled,form.Name+" save workflow available for Admin");
                if(form is frmHoaDon) Assert(Field<Button>(form,"btnIssue").Enabled,"Issue workflow available for Admin");
            }
            } Console.WriteLine("Passed "+count+" checks.");return 0;
        }
        catch(Exception ex) { Console.Error.WriteLine(ex);return 1; }
    }
}

