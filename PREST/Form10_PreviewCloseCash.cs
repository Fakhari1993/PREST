using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RestaurantSystem
{
    public partial class Form10_PreviewCloseCash : Form
    {
        int CloseId;
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        DataTable dtClose = new DataTable();
        string time="";
        public Form10_PreviewCloseCash()
        {
            InitializeComponent();
        }
        public Form10_PreviewCloseCash(int _CloseId,string Date)
        {
            InitializeComponent();
            CloseId = _CloseId;
        }
        private void Form10_PreviewCloseCash_Load(object sender, EventArgs e)
        {
            dtClose=clDoc.ReturnTable(conRest,
                    @"SELECT     dbo.Table160_OrderTitle.OrderDate, SUM(dbo.Table160_OrderTitle.PayCash) AS PayCash, SUM(dbo.Table160_OrderTitle.PayCreditCard) AS PayCreditCard, SUM(dbo.Table160_OrderTitle.PayCredit) 
                      AS PayCredit, SUM(dbo.Table160_OrderTitle.Discount1) AS Discount1, SUM(dbo.Table160_OrderTitle.ServiceSum) AS ServiceSum, SUM(dbo.Table160_OrderTitle.NetSumPrice) AS NetSumPrice, 
                      SUM(dbo.Table160_OrderTitle.SumPriceOrder) AS SumPriceOrder, SUM(dbo.Table160_OrderTitle.PayCard) AS PayCard, SUM(dbo.Table160_OrderTitle.OrderTax) AS OrderTax, 
                      dbo.Table950_CloseCash.Column01 AS CloseDate, dbo.Table950_CloseCash.Column03 AS CloseUser, dbo.Table950_CloseCash.Column04 AS CloseTime, dbo.Table000_CorpInfo.CorpName
FROM         dbo.Table160_OrderTitle INNER JOIN
                      dbo.Table950_CloseCash ON dbo.Table160_OrderTitle.CloseCashID = dbo.Table950_CloseCash.ColumnId CROSS JOIN
                      dbo.Table000_CorpInfo
WHERE     (dbo.Table950_CloseCash.ColumnId = "+CloseId+@")
GROUP BY dbo.Table160_OrderTitle.OrderDate, dbo.Table950_CloseCash.Column01, dbo.Table950_CloseCash.Column03, dbo.Table950_CloseCash.Column04, dbo.Table160_OrderTitle.OrderDateTime, 
                      dbo.Table000_CorpInfo.CorpName");
             time =Convert.ToDateTime(dtClose.Rows[0]["CloseTime"]).ToLongTimeString();
            

            //CrystalReport15_CloseCash cryrpt15 =
            //    new CrystalReport15_CloseCash();
            
            //cryrpt15.SetDataSource(dtClose);
            //cryrpt15.SetParameterValue("Time", time);
            //crystalReportViewer1.ReportSource = cryrpt15;
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            CrystalReport15_CloseCash cryrpt15 =
                new CrystalReport15_CloseCash();
            cryrpt15.SetDataSource(dtClose);
            cryrpt15.SetParameterValue(@"Time", time);
            crystalReportViewer1.ReportSource = cryrpt15;
        }
    }
}
