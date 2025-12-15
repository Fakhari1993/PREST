namespace RestaurantSystem
{
    partial class Frm_PrintFactor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_PrintFactor));
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.btnDesign = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tab_diagram = new DevComponents.DotNetBar.TabControl();
            this.tabControlPanel1 = new DevComponents.DotNetBar.TabControlPanel();
            this.stiViewerControl1 = new Stimulsoft.Report.Viewer.StiViewerControl();
            this.tab_PrintPrice = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabControlPanel3 = new DevComponents.DotNetBar.TabControlPanel();
            this.stiViewerControl3 = new Stimulsoft.Report.Viewer.StiViewerControl();
            this.tab_Normal = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabControlPanel2 = new DevComponents.DotNetBar.TabControlPanel();
            this.stiViewerControl2 = new Stimulsoft.Report.Viewer.StiViewerControl();
            this.tab_NonePrice = new DevComponents.DotNetBar.TabItem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_diagram)).BeginInit();
            this.tab_diagram.SuspendLayout();
            this.tabControlPanel1.SuspendLayout();
            this.tabControlPanel3.SuspendLayout();
            this.tabControlPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // bindingNavigator1
            // 
            this.bindingNavigator1.AddNewItem = null;
            this.bindingNavigator1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bindingNavigator1.BackgroundImage")));
            this.bindingNavigator1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bindingNavigator1.CountItem = null;
            this.bindingNavigator1.DeleteItem = null;
            this.bindingNavigator1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnDesign,
            this.toolStripButton1});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.Size = new System.Drawing.Size(800, 25);
            this.bindingNavigator1.TabIndex = 28;
            this.bindingNavigator1.Text = "bindingNavigator1";
            // 
            // btnDesign
            // 
            this.btnDesign.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnDesign.Image = ((System.Drawing.Image)(resources.GetObject("btnDesign.Image")));
            this.btnDesign.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDesign.Name = "btnDesign";
            this.btnDesign.Size = new System.Drawing.Size(89, 22);
            this.btnDesign.Text = "طراحی چاپ";
            this.btnDesign.Click += new System.EventHandler(this.btnDesign_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(75, 22);
            this.toolStripButton1.Text = "مشاهده ";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tab_diagram
            // 
            this.tab_diagram.BackColor = System.Drawing.Color.White;
            this.tab_diagram.CanReorderTabs = true;
            this.tab_diagram.Controls.Add(this.tabControlPanel3);
            this.tab_diagram.Controls.Add(this.tabControlPanel1);
            this.tab_diagram.Controls.Add(this.tabControlPanel2);
            this.tab_diagram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_diagram.ForeColor = System.Drawing.Color.Black;
            this.tab_diagram.Location = new System.Drawing.Point(0, 25);
            this.tab_diagram.Name = "tab_diagram";
            this.tab_diagram.SelectedTabFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.tab_diagram.SelectedTabIndex = 0;
            this.tab_diagram.Size = new System.Drawing.Size(800, 443);
            this.tab_diagram.TabIndex = 29;
            this.tab_diagram.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tab_diagram.Tabs.Add(this.tab_Normal);
            this.tab_diagram.Tabs.Add(this.tab_PrintPrice);
            this.tab_diagram.Tabs.Add(this.tab_NonePrice);
            this.tab_diagram.Text = "tabControl1";
            this.tab_diagram.SelectedTabChanged += new DevComponents.DotNetBar.TabStrip.SelectedTabChangedEventHandler(this.tab_diagram_SelectedTabChanged);
            // 
            // tabControlPanel1
            // 
            this.tabControlPanel1.Controls.Add(this.stiViewerControl1);
            this.tabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel1.Location = new System.Drawing.Point(0, 26);
            this.tabControlPanel1.Name = "tabControlPanel1";
            this.tabControlPanel1.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel1.Size = new System.Drawing.Size(800, 417);
            this.tabControlPanel1.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel1.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel1.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel1.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel1.Style.GradientAngle = 90;
            this.tabControlPanel1.TabIndex = 1;
            this.tabControlPanel1.TabItem = this.tab_PrintPrice;
            // 
            // stiViewerControl1
            // 
            this.stiViewerControl1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.stiViewerControl1.AllowDrop = true;
            this.stiViewerControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.stiViewerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stiViewerControl1.Location = new System.Drawing.Point(1, 1);
            this.stiViewerControl1.Name = "stiViewerControl1";
            this.stiViewerControl1.PageViewMode = Stimulsoft.Report.Viewer.StiPageViewMode.SinglePage;
            this.stiViewerControl1.Report = null;
            this.stiViewerControl1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.stiViewerControl1.ShowZoom = true;
            this.stiViewerControl1.Size = new System.Drawing.Size(798, 415);
            this.stiViewerControl1.TabIndex = 7;
            // 
            // tab_PrintPrice
            // 
            this.tab_PrintPrice.AttachedControl = this.tabControlPanel1;
            this.tab_PrintPrice.Name = "tab_PrintPrice";
            this.tab_PrintPrice.Text = "پرینت با قیمت";
            // 
            // tabControlPanel3
            // 
            this.tabControlPanel3.Controls.Add(this.stiViewerControl3);
            this.tabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel3.Location = new System.Drawing.Point(0, 26);
            this.tabControlPanel3.Name = "tabControlPanel3";
            this.tabControlPanel3.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel3.Size = new System.Drawing.Size(800, 417);
            this.tabControlPanel3.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel3.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel3.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel3.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel3.Style.GradientAngle = 90;
            this.tabControlPanel3.TabIndex = 3;
            this.tabControlPanel3.TabItem = this.tab_Normal;
            // 
            // stiViewerControl3
            // 
            this.stiViewerControl3.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.stiViewerControl3.AllowDrop = true;
            this.stiViewerControl3.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.stiViewerControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stiViewerControl3.Location = new System.Drawing.Point(1, 1);
            this.stiViewerControl3.Name = "stiViewerControl3";
            this.stiViewerControl3.PageViewMode = Stimulsoft.Report.Viewer.StiPageViewMode.SinglePage;
            this.stiViewerControl3.Report = null;
            this.stiViewerControl3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.stiViewerControl3.ShowZoom = true;
            this.stiViewerControl3.Size = new System.Drawing.Size(798, 415);
            this.stiViewerControl3.TabIndex = 9;
            // 
            // tab_Normal
            // 
            this.tab_Normal.AttachedControl = this.tabControlPanel3;
            this.tab_Normal.Name = "tab_Normal";
            this.tab_Normal.Text = "پرینت رسمی";
            // 
            // tabControlPanel2
            // 
            this.tabControlPanel2.Controls.Add(this.stiViewerControl2);
            this.tabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel2.Location = new System.Drawing.Point(0, 26);
            this.tabControlPanel2.Name = "tabControlPanel2";
            this.tabControlPanel2.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel2.Size = new System.Drawing.Size(800, 417);
            this.tabControlPanel2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel2.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel2.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel2.Style.GradientAngle = 90;
            this.tabControlPanel2.TabIndex = 2;
            this.tabControlPanel2.TabItem = this.tab_NonePrice;
            // 
            // stiViewerControl2
            // 
            this.stiViewerControl2.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.stiViewerControl2.AllowDrop = true;
            this.stiViewerControl2.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.stiViewerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stiViewerControl2.Location = new System.Drawing.Point(1, 1);
            this.stiViewerControl2.Name = "stiViewerControl2";
            this.stiViewerControl2.PageViewMode = Stimulsoft.Report.Viewer.StiPageViewMode.SinglePage;
            this.stiViewerControl2.Report = null;
            this.stiViewerControl2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.stiViewerControl2.ShowZoom = true;
            this.stiViewerControl2.Size = new System.Drawing.Size(798, 415);
            this.stiViewerControl2.TabIndex = 8;
            // 
            // tab_NonePrice
            // 
            this.tab_NonePrice.AttachedControl = this.tabControlPanel2;
            this.tab_NonePrice.Name = "tab_NonePrice";
            this.tab_NonePrice.Text = "پرینت بدون قیمت";
            // 
            // Frm_PrintFactor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 468);
            this.Controls.Add(this.tab_diagram);
            this.Controls.Add(this.bindingNavigator1);
            this.Name = "Frm_PrintFactor";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "چاپ فاکتور";
            this.Load += new System.EventHandler(this.Frm_PrintFactor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            this.bindingNavigator1.ResumeLayout(false);
            this.bindingNavigator1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_diagram)).EndInit();
            this.tab_diagram.ResumeLayout(false);
            this.tabControlPanel1.ResumeLayout(false);
            this.tabControlPanel3.ResumeLayout(false);
            this.tabControlPanel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private System.Windows.Forms.ToolStripButton btnDesign;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private DevComponents.DotNetBar.TabControl tab_diagram;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel1;
        private Stimulsoft.Report.Viewer.StiViewerControl stiViewerControl1;
        private DevComponents.DotNetBar.TabItem tab_PrintPrice;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel2;
        private Stimulsoft.Report.Viewer.StiViewerControl stiViewerControl2;
        private DevComponents.DotNetBar.TabItem tab_NonePrice;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel3;
        private Stimulsoft.Report.Viewer.StiViewerControl stiViewerControl3;
        private DevComponents.DotNetBar.TabItem tab_Normal;
    }
}