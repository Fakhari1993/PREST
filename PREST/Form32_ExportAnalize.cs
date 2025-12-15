using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Data.SqlClient;
using System.IO;
namespace RestaurantSystem
{
    public partial class Form32_ExportAnalize : Form
    {
        bool _BackSpace = false;
        DataTable dtHeader = new DataTable();
        DataTable dtDetail = new DataTable();
        SqlConnection ConRSNT = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConWHR = new SqlConnection(Properties.Settings.Default.WHRS);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        public Form32_ExportAnalize()
        {
            InitializeComponent();
        }

        public Form32_ExportAnalize(DataTable _dtHeader, DataTable _dtDetail)
        {
            InitializeComponent();
            dtHeader = _dtHeader;
            dtDetail = _dtDetail;
        }

        private void Form10_SumOfSaleByDate_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dtMaterial = clDoc.ReturnTable(ConRSNT, @"SELECT DISTINCT " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid, " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02
FROM         dbo.Table072_MaterialsAnalyze INNER JOIN
                      dbo.Table140_MenuItem ON dbo.Table072_MaterialsAnalyze.Column09 = dbo.Table140_MenuItem.MenuGroupCode AND 
                      dbo.Table072_MaterialsAnalyze.Column00 = dbo.Table140_MenuItem.ItemCode INNER JOIN
                      " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients ON 
                      dbo.Table072_MaterialsAnalyze.Column01 = " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid
GROUP BY " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.columnid, " + ConWHR.Database + @".dbo.table_004_CommodityAndIngredients.column02");
               
                InputLanguage.CurrentInputLanguage =
                    InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));
                
                foreach (DataRow item in dtMaterial.Rows)
                {
                    dtHeader.Columns.Add("Column"+item["columnid"],Type.GetType("System.Double"));
                }
              
                for (int i = 0; i < dtHeader.Rows.Count; i++)
                {
                    for (int j = 0; j < dtDetail.Rows.Count; j++)
                    {
                        Int32 code1 = Convert.ToInt32(dtHeader.Rows[i]["ItemCode"].ToString());
                        Int32 code2 = Convert.ToInt32(dtDetail.Rows[j]["ItemCode"].ToString());
                        
                        if (code1 == code2)
                        {
                            dtHeader.Rows[i]["Column" + dtDetail.Rows[j]["columnid"]] = dtDetail.Rows[j]["amount"];
                        }
                        //else
                        //    dtHeader.Rows[i]["Column" + dtDetail.Rows[j]["columnid"]] = Convert.ToDouble(0);
                    }
                }
                gridEX1.DataSource = dtHeader;
                gridEX1.RetrieveStructure();
                for(int i=2;i<gridEX1.RootTable.Columns.Count;i++)
                    gridEX1.RootTable.Columns[i].AggregateFunction = Janus.Windows.GridEX.AggregateFunction.Sum;
                
                gridEX1.RootTable.Columns[0].Caption= "کد منو";
                gridEX1.RootTable.Columns[1].Caption = "نام منو";
                gridEX1.RootTable.Columns[2].Caption = "تعداد فروش";
                for (int i = 3; i < gridEX1.RootTable.Columns.Count; i++)
                    gridEX1.RootTable.Columns[i].Caption = dtDetail.Rows[i-3]["column02"].ToString();
            }
            catch { }
        }

        private void bt_SendToExcel_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                gridEXExporter1.GridEX = gridEX1;
                FileStream File = (FileStream)saveFileDialog1.OpenFile();
                gridEXExporter1.Export(File);
                Class_BasicOperation.ShowMsg("", "ارسال به اکسل با موفقیت انجام گرفت", "Information");
            }
        }
    }
}
