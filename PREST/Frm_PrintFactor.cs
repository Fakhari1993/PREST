using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using System.Xml;
using Stimulsoft.Report;

namespace RestaurantSystem
{
    public partial class Frm_PrintFactor : Form
    {

        Class.Class_Documents ClD = new Class.Class_Documents();
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        string Date;
        public Frm_PrintFactor()
        {
            InitializeComponent();
        }
        int Number ;
       
        public Frm_PrintFactor(int _Number, string _Date)
        {
            InitializeComponent();
            Number = _Number;
            Date = _Date;
        }
        private void Frm_PrintFactor_Load(object sender, EventArgs e)
        {

            if (tab_diagram.SelectedTab == tab_PrintPrice)
                Price();
            else if (tab_diagram.SelectedTab == tab_NonePrice)
            {
                NonePrice();
            }
            else if (tab_diagram.SelectedTab == tab_Normal)
            {
                Normal();
            }

        }

       

        private void Normal()
        {
            DataTable FactorRest = new DataTable();
            FactorRest = ClD.ReturnTable(ConRest, @"SELECT        dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderNo, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column01 AS CodeShare, "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column02 AS Name, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column06 AS Address, "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column07 AS Tell, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column19 AS Mobile, dbo.Table140_MenuItem.ItemName, dbo.Table170_OrderDetail.ItemQty," + ConBase.Database + @".dbo.Table_045_PersonInfo.Column104 AS Family,
                         dbo.Table140_MenuItem.ItemCount, dbo.Table170_OrderDetail.ItemPrice,dbo.Table170_OrderDetail.FiSobsid, dbo.Table170_OrderDetail.TotalItemPrice, dbo.Table170_OrderDetail.Description, 
                         dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.OrderTax, dbo.Table150_ServicingType.ServicingName, 
                         dbo.Table160_OrderTitle.FiPeyk, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderDes,dbo.Table160_OrderTitle.Numberrezerv,dbo.Table160_OrderTitle.TableNumber
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle INNER JOIN
                         dbo.Table140_MenuItem ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table140_MenuItem.MenuGroupCode AND 
                         dbo.Table170_OrderDetail.ItemCode = dbo.Table140_MenuItem.ItemCode LEFT OUTER JOIN
                         dbo.Table150_ServicingType ON dbo.Table160_OrderTitle.ServicingCode = dbo.Table150_ServicingType.ServicingCode LEFT OUTER JOIN
                         " + ConBase.Database+@".dbo.Table_045_PersonInfo ON dbo.Table160_OrderTitle.IdSharePerson = "+ConBase.Database+@".dbo.Table_045_PersonInfo.ColumnId
WHERE        (dbo.Table160_OrderTitle.OrderNo = " + Number + ")");



            try
            {

                StiReport stireport = new StiReport();
                stireport.Load("Rpt_Sale_Order.mrt");
                stireport.Pages["Page1"].Enabled = true;
                stireport.Compile();
                stireport.RegData("dt_Report_Rest", FactorRest);
                stireport["DateEnd"] = Date;


                try
                {
                    //DataTable dt = Class_BasicOperation.LogoTable();
                    //stireport["Company"] = dt.Rows[0]["Column01"].ToString();
                    //byte[] data = (Byte[])dt.Rows[0]["Column17"];
                    //System.IO.MemoryStream stream = new System.IO.MemoryStream(data);
                    //stireport["Logo"] = Image.FromStream(stream);


                }
                catch { }
                this.Cursor = Cursors.Default;
              
                stireport.Render();
                stiViewerControl3.Report = stireport;

              
            }

            catch (Exception ex)
            { Class_BasicOperation.CheckExceptionType(ex, this.Name); }
        }

        private void NonePrice()
        {
            DataTable FactorRest = new DataTable();
            FactorRest = ClD.ReturnTable(ConRest, @"SELECT        dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderNo, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column01 AS CodeShare, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column06 AS Address, "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column07 AS Tell, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column19 AS Mobile, dbo.Table140_MenuItem.ItemName, dbo.Table170_OrderDetail.ItemQty, 
                         dbo.Table140_MenuItem.ItemCount, dbo.Table170_OrderDetail.ItemPrice,dbo.Table170_OrderDetail.FiSobsid, dbo.Table170_OrderDetail.TotalItemPrice, dbo.Table170_OrderDetail.Description, 
                         dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.OrderTax, dbo.Table150_ServicingType.ServicingName, 
                         dbo.Table160_OrderTitle.FiPeyk, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderDes, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS Name,dbo.Table160_OrderTitle.Numberrezerv,dbo.Table160_OrderTitle.TableNumber
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle INNER JOIN
                         dbo.Table140_MenuItem ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table140_MenuItem.MenuGroupCode AND 
                         dbo.Table170_OrderDetail.ItemCode = dbo.Table140_MenuItem.ItemCode LEFT OUTER JOIN
                         dbo.Table150_ServicingType ON dbo.Table160_OrderTitle.ServicingCode = dbo.Table150_ServicingType.ServicingCode LEFT OUTER JOIN
                         " +ConBase.Database+@".dbo.Table_045_PersonInfo ON dbo.Table160_OrderTitle.IdSharePerson = "+ConBase.Database+@".dbo.Table_045_PersonInfo.ColumnId
WHERE        (dbo.Table160_OrderTitle.OrderNo = " + Number + ")");



            try
            {

                StiReport stireport = new StiReport();
                stireport.Load("Sales Invoice 80mm_NonFi.mrt");
                stireport.Pages["Page3"].Enabled = true;

                stireport.Compile();
                //stireport["totalPrice"] = _totalPrice;
                stireport.RegData("dt_Report_Rest", FactorRest);
                stireport["DateEnd"] = Date;


                try
                {
                    //DataTable dt = Class_BasicOperation.LogoTable();
                    //stireport["Company"] = dt.Rows[0]["Column01"].ToString();
                    //byte[] data = (Byte[])dt.Rows[0]["Column17"];
                    //System.IO.MemoryStream stream = new System.IO.MemoryStream(data);
                    //stireport["Logo"] = Image.FromStream(stream);


                }
                catch { }
                this.Cursor = Cursors.Default;
                stireport.Render();
                stiViewerControl2.Report = stireport;

             



            }

            catch (Exception ex)
            { Class_BasicOperation.CheckExceptionType(ex, this.Name); }
        }

        private void Price()
        {
            DataTable FactorRest = new DataTable();
            FactorRest = ClD.ReturnTable(ConRest, @"SELECT        dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderNo, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, 
                         "+ConBase.Database+@".dbo.Table_045_PersonInfo.Column01 AS CodeShare, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column06 AS Address, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column07 AS Tell,  " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column104 AS Family,
                         " +ConBase.Database+ @".dbo.Table_045_PersonInfo.Column19 AS Mobile, dbo.Table140_MenuItem.ItemName, dbo.Table170_OrderDetail.ItemQty, 
                         dbo.Table140_MenuItem.ItemCount, dbo.Table170_OrderDetail.ItemPrice,dbo.Table170_OrderDetail.FiSobsid, dbo.Table170_OrderDetail.TotalItemPrice, dbo.Table170_OrderDetail.Description, 
                         dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.OrderTax, dbo.Table150_ServicingType.ServicingName, 
                         dbo.Table160_OrderTitle.FiPeyk, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderDes, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS Name,dbo.Table160_OrderTitle.Numberrezerv,dbo.Table160_OrderTitle.TableNumber
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle INNER JOIN
                         dbo.Table140_MenuItem ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table140_MenuItem.MenuGroupCode AND 
                         dbo.Table170_OrderDetail.ItemCode = dbo.Table140_MenuItem.ItemCode LEFT OUTER JOIN
                         dbo.Table150_ServicingType ON dbo.Table160_OrderTitle.ServicingCode = dbo.Table150_ServicingType.ServicingCode LEFT OUTER JOIN
                         " +ConBase.Database+@".dbo.Table_045_PersonInfo ON dbo.Table160_OrderTitle.IdSharePerson = "+ConBase.Database+@".dbo.Table_045_PersonInfo.ColumnId
WHERE        (dbo.Table160_OrderTitle.OrderNo = " + Number + ")");



            try
            {


                StiReport stireport = new StiReport();
                stireport.Load("Sales Invoice 80mm.mrt");
                stireport.Pages["Page3"].Enabled = true;
                stireport.Compile();
                //stireport["totalPrice"] = _totalPrice;
                StiOptions.Viewer.AllowUseDragDrop = false;
                stireport.RegData("dt_Report_Rest", FactorRest);
                stireport["DateEnd"] = Date;

                this.Cursor = Cursors.Default;
                //stireport.Show();
                stireport.Render();
                stiViewerControl1.Report = stireport;

            }

            catch (Exception ex)
            { Class_BasicOperation.CheckExceptionType(ex, this.Name); }
        }

        private void tab_diagram_SelectedTabChanged(object sender, TabStripTabChangedEventArgs e)
        {
            if (tab_diagram.SelectedTab == tab_PrintPrice)
                Price();
            else if (tab_diagram.SelectedTab == tab_NonePrice)
            {
                NonePrice();
            }
            else if (tab_diagram.SelectedTab == tab_Normal)
            {
                Normal();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Frm_PrintFactor_Load(sender, e);
        }

        private void btnDesign_Click(object sender, EventArgs e)
        {

            if (tab_diagram.SelectedTab == tab_PrintPrice)
            {
                Stimulsoft.Report.StiReport r = new Stimulsoft.Report.StiReport();
                r.Load("Sales Invoice 80mm.mrt");
                r.Design();
            }
            else if (tab_diagram.SelectedTab == tab_NonePrice)
            {
                Stimulsoft.Report.StiReport r = new Stimulsoft.Report.StiReport();
                r.Load("Sales Invoice 80mm_NonFi.mrt");
                r.Design();
            }
            else if (tab_diagram.SelectedTab == tab_Normal)
            {
                Stimulsoft.Report.StiReport r = new Stimulsoft.Report.StiReport();
                r.Load("Rpt_Sale_Order.mrt");
                r.Design();
            }


          
        }

     

        
    }
}
