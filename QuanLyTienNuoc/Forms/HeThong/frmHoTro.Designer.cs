namespace QuanLyTienNuoc.Forms.HeThong
{
    partial class frmHoTro
    {
        private System.ComponentModel.IContainer components;
        protected override void Dispose(bool disposing) { if(disposing && components!=null)components.Dispose();base.Dispose(disposing); }
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage ticketTab, noticeTab, logTab;
        private System.Windows.Forms.DataGridView grid, notices, logs;
        private System.Windows.Forms.TextBox txtTitle,txtBody,txtObject,txtFeedback,txtSearch;
        private System.Windows.Forms.ComboBox cboType,cboStatus;
        private System.Windows.Forms.Button btnNew,btnSend,btnProcess,btnRefresh,btnRead;
        private System.Windows.Forms.DateTimePicker from,to;
        private void InitializeComponent()
        {
            this.components=new System.ComponentModel.Container();
            this.tabs=new System.Windows.Forms.TabControl();
            this.ticketTab=new System.Windows.Forms.TabPage("Yêu cầu hỗ trợ");
            this.noticeTab=new System.Windows.Forms.TabPage("Thông báo phản hồi");
            this.logTab=new System.Windows.Forms.TabPage("Nhật ký hệ thống");
            this.grid=new System.Windows.Forms.DataGridView();
            this.notices=new System.Windows.Forms.DataGridView();
            this.logs=new System.Windows.Forms.DataGridView();
            this.txtTitle=new System.Windows.Forms.TextBox();this.txtBody=new System.Windows.Forms.TextBox();this.txtObject=new System.Windows.Forms.TextBox();this.txtFeedback=new System.Windows.Forms.TextBox();this.txtSearch=new System.Windows.Forms.TextBox();
            this.cboType=new System.Windows.Forms.ComboBox();this.cboStatus=new System.Windows.Forms.ComboBox();
            this.btnNew=new System.Windows.Forms.Button();this.btnSend=new System.Windows.Forms.Button();this.btnProcess=new System.Windows.Forms.Button();this.btnRefresh=new System.Windows.Forms.Button();this.btnRead=new System.Windows.Forms.Button();
            this.from=new System.Windows.Forms.DateTimePicker();this.to=new System.Windows.Forms.DateTimePicker();
            var layout=new System.Windows.Forms.TableLayoutPanel();
            var editor=new System.Windows.Forms.TableLayoutPanel();
            var actions=new System.Windows.Forms.FlowLayoutPanel();
            var filters=new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            this.tabs.Dock=System.Windows.Forms.DockStyle.Fill;
            this.tabs.TabPages.AddRange(new[]{this.ticketTab,this.noticeTab,this.logTab});
            layout.Dock=System.Windows.Forms.DockStyle.Fill;layout.ColumnCount=1;layout.RowCount=2;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent,55));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent,45));
            editor.Dock=System.Windows.Forms.DockStyle.Fill;editor.ColumnCount=4;editor.RowCount=4;editor.AutoScroll=true;
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,20));
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,30));
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,20));
            editor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,30));
            editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute,34));editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute,34));editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent,100));editor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute,40));
            this.cboType.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.cboType.Items.AddRange(new object[]{"Hỗ trợ","Mở khóa chỉ số","Hủy hóa đơn","Hủy phiếu thu"});this.cboType.Dock=System.Windows.Forms.DockStyle.Fill;
            this.cboStatus.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.cboStatus.Items.AddRange(new object[]{"Đang xử lý","Xong","Từ chối"});this.cboStatus.Dock=System.Windows.Forms.DockStyle.Fill;
            this.txtObject.Dock=this.txtTitle.Dock=this.txtBody.Dock=this.txtFeedback.Dock=System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.MaxLength=150;this.txtObject.MaxLength=50;this.txtBody.MaxLength=this.txtFeedback.MaxLength=10000;
            this.txtBody.Multiline=this.txtFeedback.Multiline=true;this.txtBody.ScrollBars=this.txtFeedback.ScrollBars=System.Windows.Forms.ScrollBars.Vertical;
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Loại yêu cầu",Dock=System.Windows.Forms.DockStyle.Fill},0,0);editor.Controls.Add(this.cboType,1,0);
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Mã chứng từ / mã chỉ số",Dock=System.Windows.Forms.DockStyle.Fill},2,0);editor.Controls.Add(this.txtObject,3,0);
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Tiêu đề",Dock=System.Windows.Forms.DockStyle.Fill},0,1);editor.Controls.Add(this.txtTitle,1,1);
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Trạng thái xử lý (Admin)",Dock=System.Windows.Forms.DockStyle.Fill},2,1);editor.Controls.Add(this.cboStatus,3,1);
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Sai lệch và đề xuất điều chỉnh",Dock=System.Windows.Forms.DockStyle.Fill},0,2);editor.Controls.Add(this.txtBody,1,2);
            editor.Controls.Add(new System.Windows.Forms.Label{Text="Phản hồi xử lý",Dock=System.Windows.Forms.DockStyle.Fill},2,2);editor.Controls.Add(this.txtFeedback,3,2);
            actions.Dock=System.Windows.Forms.DockStyle.Fill;editor.Controls.Add(actions,0,3);editor.SetColumnSpan(actions,4);
            this.btnNew.Text="Soạn mới";this.btnSend.Text="Gửi yêu cầu";this.btnProcess.Text="Xử lý yêu cầu";
            this.btnNew.Width=120;this.btnSend.Width=120;this.btnProcess.Width=140;
            actions.Controls.AddRange(new System.Windows.Forms.Control[]{this.btnNew,this.btnSend,this.btnProcess});
            this.grid.Dock=this.notices.Dock=this.logs.Dock=System.Windows.Forms.DockStyle.Fill;
            this.grid.ReadOnly=this.notices.ReadOnly=this.logs.ReadOnly=true;
            this.grid.AllowUserToAddRows=this.notices.AllowUserToAddRows=this.logs.AllowUserToAddRows=false;
            this.grid.AllowUserToDeleteRows=this.notices.AllowUserToDeleteRows=this.logs.AllowUserToDeleteRows=false;
            this.grid.MultiSelect=this.notices.MultiSelect=this.logs.MultiSelect=false;
            this.grid.SelectionMode=this.notices.SelectionMode=this.logs.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode=this.notices.AutoSizeColumnsMode=this.logs.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            layout.Controls.Add(this.grid,0,0);layout.Controls.Add(editor,0,1);this.ticketTab.Controls.Add(layout);
            this.noticeTab.Controls.Add(this.notices);this.btnRead.Text="Đánh dấu đã đọc";this.btnRead.Dock=System.Windows.Forms.DockStyle.Bottom;this.btnRead.Height=36;this.noticeTab.Controls.Add(this.btnRead);
            filters.Dock=System.Windows.Forms.DockStyle.Top;filters.Height=42;
            this.from.Format=this.to.Format=System.Windows.Forms.DateTimePickerFormat.Short;this.from.Value=System.DateTime.Today.AddDays(-30);this.to.Value=System.DateTime.Today;
            this.txtSearch.Width=260;
            filters.Controls.AddRange(new System.Windows.Forms.Control[]{new System.Windows.Forms.Label{Text="Từ ngày",AutoSize=true},this.from,new System.Windows.Forms.Label{Text="Đến ngày",AutoSize=true},this.to,new System.Windows.Forms.Label{Text="Người / mã / thao tác",AutoSize=true},this.txtSearch});
            this.logTab.Controls.Add(this.logs);this.logTab.Controls.Add(filters);
            this.btnRefresh.Text="Làm mới (nhật ký: tối đa 1.000 dòng theo bộ lọc)";this.btnRefresh.Height=36;this.btnRefresh.Dock=System.Windows.Forms.DockStyle.Bottom;
            this.Controls.Add(this.tabs);this.Controls.Add(this.btnRefresh);this.Text="Hỗ trợ và nhật ký hệ thống";this.Name="frmHoTro";this.ClientSize=new System.Drawing.Size(1180,650);
            this.ResumeLayout(false);
        }
    }
}
