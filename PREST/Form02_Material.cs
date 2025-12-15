using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Data.SqlClient;
using System.Net.Sockets;
using Stimulsoft.Controls;
using Stimulsoft.Controls.Win;
using Stimulsoft.Report;
using Stimulsoft.Report.Win;
using Stimulsoft.Report.Design;
using System.Drawing.Printing;
using System.IO;

namespace RestaurantSystem
{
    public partial class Form02_Material : Form
    {
        SqlConnection ConRSNT = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConWHR = new SqlConnection(Properties.Settings.Default.WHRS);
        Class.Class_Documents clDoc=new Class.Class_Documents();
        String user;
        public Form02_Material()
        {
            InitializeComponent();
        }
        public Form02_Material(String _user)
        {
            user = _user;
            InitializeComponent();
        }
        private void Form02_Material_Load(object sender, EventArgs e)
        {

            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                  FarsiLibrary.Utils.PersianDate.Now;
            faDatePickerStrip1.FADatePicker.SelectedDateTime =
                           FarsiLibrary.Utils.PersianDate.Now;
        }

        private void bt_Display_Click(object sender, EventArgs e)
        {
            try
            {

                DataTable dtAnalize = clDoc.ReturnTable(ConRSNT, @"SELECT     TOP (100) PERCENT dbo.Table140_MenuItem.ItemName, SUM(dbo.Table170_OrderDetail.ItemQty) AS ItemQty,
dbo.Table140_MenuItem.ItemCode," + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02, SUM(dbo.Table072_MaterialsAnalyze.Column03) AS amount
FROM         dbo.Table072_MaterialsAnalyze INNER JOIN
                      dbo.Table140_MenuItem ON dbo.Table072_MaterialsAnalyze.Column09 = dbo.Table140_MenuItem.MenuGroupCode AND 
                      dbo.Table072_MaterialsAnalyze.Column00 = dbo.Table140_MenuItem.ItemCode INNER JOIN
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients ON 
                      dbo.Table072_MaterialsAnalyze.Column01 = " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid LEFT OUTER JOIN
                      dbo.Table170_OrderDetail ON dbo.Table140_MenuItem.MenuGroupCode = dbo.Table170_OrderDetail.MenuGroupCode AND 
                      dbo.Table140_MenuItem.ItemCode = dbo.Table170_OrderDetail.ItemCode
WHERE     (dbo.Table170_OrderDetail.OrderDate BETWEEN N'" + faDatePickerStrip2.FADatePicker.Text + @"' 
                                                                                               AND 
                                                                                               '" + faDatePickerStrip1.FADatePicker.Text + @"')
GROUP BY dbo.Table170_OrderDetail.ItemCode, dbo.Table140_MenuItem.ItemName, dbo.Table140_MenuItem.ItemCode, 
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02");

                gridEX1.DataSource = dtAnalize;
            }
            catch (Exception ex)
            {
            }
        }

        private void bt_SendToExcel_Click(object sender, EventArgs e)
        {
            if (Form11_RestaurantMainForm.CheckScope(user, 20))
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    gridEXExporter1.GridEX = gridEX1;
                    FileStream File = (FileStream)saveFileDialog1.OpenFile();
                    gridEXExporter1.Export(File);
                    Class_BasicOperation.ShowMsg("", "ارسال به اکسل با موفقیت انجام گرفت", "Information");
                }
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void exel2_Click(object sender, EventArgs e)
        {
            if (Form11_RestaurantMainForm.CheckScope(user, 26))
            {
                DataTable dtDetail = clDoc.ReturnTable(ConRSNT, @"SELECT     TOP (100) PERCENT dbo.Table140_MenuItem.ItemName, SUM(dbo.Table170_OrderDetail.ItemQty) AS ItemQty, dbo.Table140_MenuItem.ItemCode, 
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02, SUM(dbo.Table072_MaterialsAnalyze.Column03) AS amount, 
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid
FROM         dbo.Table072_MaterialsAnalyze INNER JOIN
                      dbo.Table140_MenuItem ON dbo.Table072_MaterialsAnalyze.Column09 = dbo.Table140_MenuItem.MenuGroupCode AND 
                      dbo.Table072_MaterialsAnalyze.Column00 = dbo.Table140_MenuItem.ItemCode INNER JOIN
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients ON 
                      dbo.Table072_MaterialsAnalyze.Column01 = " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid LEFT OUTER JOIN
                      dbo.Table170_OrderDetail ON dbo.Table140_MenuItem.MenuGroupCode = dbo.Table170_OrderDetail.MenuGroupCode AND 
                      dbo.Table140_MenuItem.ItemCode = dbo.Table170_OrderDetail.ItemCode
WHERE     (dbo.Table170_OrderDetail.OrderDate BETWEEN N'" + faDatePickerStrip2.FADatePicker.Text + @"' 
                                                                                               AND 
                                                                                               '" + faDatePickerStrip1.FADatePicker.Text + @"')
GROUP BY dbo.Table170_OrderDetail.ItemCode, dbo.Table140_MenuItem.ItemName, dbo.Table140_MenuItem.ItemCode, 
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02, " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid");
                DataTable dtHeader = clDoc.ReturnTable(ConRSNT, @"select * from (
Select Table170_OrderDetail.ItemCode,Table140_MenuItem.itemname AS ItemName,sum(Table170_OrderDetail.itemqty) as ItemQty from Table170_OrderDetail
left join Table140_MenuItem on Table140_MenuItem.itemcode=Table170_OrderDetail.itemcode
where  Table170_OrderDetail.Orderdate >='1395/01/10' and Table170_OrderDetail.Orderdate<='1395/12/30'
group by Table170_OrderDetail.Itemcode,Table140_MenuItem.itemname
union 
select Itemcode,itemname,0 from Table140_MenuItem where itemcode not in 
(select itemcode from table170_orderdetail)

) as t order by t.itemcode");
                Form32_ExportAnalize form32 = new Form32_ExportAnalize(dtHeader, dtDetail);
                form32.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
            
        }
    }
}
