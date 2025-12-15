using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace RestaurantSystem
{
    public partial class Form10_PreviewOrder : Form
    {
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        DataTable dtOrder = new DataTable();
        int idTitle;
        string _Printer1Name;

        public Form10_PreviewOrder()
        {
            InitializeComponent();
        }
        public Form10_PreviewOrder(int _idTitle)
        {    
            InitializeComponent();
            idTitle = _idTitle;
            
        }
        private void Form10_PreviewOrder_Load(object sender, EventArgs e)
        {
            dtOrder = clDoc.ReturnTable(conRest, @"SELECT CorpAdd, CorpCode, CorpFax, CorpName, CorpTel, DepartmentCode, Discount1, Discount2, DiscountDes, EditPrint, IdTitle, ItemCode, ItemName, ItemPrice, ItemQty, ItemUnit, LastTimeDoing, LastUser, MainPrint, MenuGroupCode,NetSumPrice, NetSumText, OrderDate, OrderDateTime, OrderDes, OrderNo, OrderTax, SaleTypeCode, SanadAutoNo, SeatId, SeatName, SeatTypeCode, ServiceCount, ServiceSum, ServicingCode, ShakhsCode, SumPriceOrder, TotalItemPrice,SeatType,MenuGroupName,Count FROM View120_AllOrderInfo WHERE (IdTitle = " + idTitle + ") AND ItemQty>0 ORDER BY MenuGroupCode");

            CrystalReport16_OrderSpecial cryrpt16 =
                new CrystalReport16_OrderSpecial();
            DataTable dtCorp = clDoc.ReturnTable(conRest, "Select CorpLogo,CorpName From Table000_CorpInfo");
            cryrpt16.Subreports["Logo"].SetDataSource(dtCorp);
             cryrpt16.SetDataSource(dtOrder);
            //cryrpt15.SetParameterValue("Time", time);
            crystalReportViewer1.ReportSource = cryrpt16;
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            CrystalReport16_OrderSpecial cryrpt16 =
                new CrystalReport16_OrderSpecial();
            cryrpt16.SetDataSource(dtOrder);
            crystalReportViewer1.ReportSource = cryrpt16;
        }

      
        private void SelectPrinterName()
        {

            DataTable dtPrint = clDoc.ReturnTable(conRest, "SELECT PrinterName FROM Table005_PrinterInfo");
            //_Printer1Name = dtPrint.Rows[0]["PrinterName"].ToString();
            @_Printer1Name = dtPrint.Rows[0]["PrinterName"].ToString();
        
        }

        private void rdbOfficial_CheckedChanged(object sender, EventArgs e)
        {
            if (dtOrder.Rows.Count > 0)
            {
                if (rdbPrice.Checked)
                {
                    CrystalReport11_OrderFishByPrice cryrpt11 =
                    new CrystalReport11_OrderFishByPrice();
                    cryrpt11.SetDataSource(dtOrder);
                    crystalReportViewer1.ReportSource = cryrpt11;
                }
                else if (rdbNoPrice.Checked)
                {

                    int idTitle = Convert.ToInt32(dtOrder.Rows[0]["IdTitle"]);
                    DataTable dtOrder2 = clDoc.ReturnTable(conRest, @"SELECT        View120_AllOrderInfo.CorpAdd, View120_AllOrderInfo.CorpCode, View120_AllOrderInfo.CorpFax, View120_AllOrderInfo.CorpName, View120_AllOrderInfo.CorpTel, View120_AllOrderInfo.DepartmentCode, 
                         View120_AllOrderInfo.Discount1, View120_AllOrderInfo.Discount2, View120_AllOrderInfo.DiscountDes, View120_AllOrderInfo.EditPrint, View120_AllOrderInfo.IdTitle, View120_AllOrderInfo.ItemCode, 
                         View120_AllOrderInfo.ItemName, View120_AllOrderInfo.ItemPrice, View120_AllOrderInfo.ItemQty, View120_AllOrderInfo.ItemUnit, View120_AllOrderInfo.LastTimeDoing, View120_AllOrderInfo.LastUser, 
                         cast(0 as bit) as mainPrint, View120_AllOrderInfo.MenuGroupCode, View120_AllOrderInfo.NetSumPrice, View120_AllOrderInfo.NetSumText, View120_AllOrderInfo.OrderDate, 
                         View120_AllOrderInfo.OrderDateTime, View120_AllOrderInfo.OrderDes, View120_AllOrderInfo.OrderNo, View120_AllOrderInfo.OrderTax, View120_AllOrderInfo.SaleTypeCode, View120_AllOrderInfo.SanadAutoNo, 
                         View120_AllOrderInfo.SeatId, View120_AllOrderInfo.SeatName, View120_AllOrderInfo.SeatTypeCode, View120_AllOrderInfo.ServiceSum, View120_AllOrderInfo.ServicingCode, View120_AllOrderInfo.ShakhsCode, 
                         View120_AllOrderInfo.SumPriceOrder, View120_AllOrderInfo.TotalItemPrice, Table130_MenuGroup.PrinterName, View120_AllOrderInfo.ServiceCount, View120_AllOrderInfo.TypeEdit, 
                         View120_AllOrderInfo.CountEdit, View120_AllOrderInfo.Id,View120_AllOrderInfo.ItemQty AS LastCount, View120_AllOrderInfo.CorpLogo, View120_AllOrderInfo.SeatType,dbo.Table130_MenuGroup.MenuGroupName
,View120_AllOrderInfo.Count
                            FROM            View120_AllOrderInfo INNER JOIN
                                                     Table130_MenuGroup ON View120_AllOrderInfo.MenuGroupCode = Table130_MenuGroup.MenuGroupCode
                            WHERE        (View120_AllOrderInfo.IdTitle = " + dtOrder.Rows[0]["IdTitle"] + @")
                            ORDER BY View120_AllOrderInfo.MenuGroupCode");
                    if (dtOrder2.Rows.Count > 0)
                    {
                        CrystalReport11_OrderFishNoPrice cryrpt11ByPrice =
                            new CrystalReport11_OrderFishNoPrice();
                        cryrpt11ByPrice.SetDataSource(dtOrder2);
                        crystalReportViewer1.ReportSource = cryrpt11ByPrice;
                    }
                    else
                        MessageBox.Show("کاربر گرامی قادر به چاپ این سفارش نمی باشید");
                }
                else if (rdbOfficial.Checked)
                {
                    CrystalReport16_OrderSpecial cryrpt16 =
                    new CrystalReport16_OrderSpecial();
                    cryrpt16.SetDataSource(dtOrder);
                    DataTable dtCorp = clDoc.ReturnTable(conRest, "Select CorpLogo,CorpName From Table000_CorpInfo");
                    cryrpt16.Subreports["Logo"].SetDataSource(dtCorp);
                    crystalReportViewer1.ReportSource = cryrpt16;
                }
            }
        }

       
           
    }
}
