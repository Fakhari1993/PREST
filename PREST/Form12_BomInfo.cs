using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace RestaurantSystem
{
    public partial class Form12_BomInfo : Form
    {
        string user = null;
        int Dptcd = -1;
        SqlConnection ConRSNT = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConWRS = new SqlConnection(Properties.Settings.Default.WHRS);
        SqlConnection ConBASE = new SqlConnection(Properties.Settings.Default.BASE);

        Class.Class_Documents clDoc = new Class.Class_Documents();

        public Form12_BomInfo()
        {
            InitializeComponent();
        }

        public Form12_BomInfo(string _user, int _Dptcd)
        {
            InitializeComponent();
            Dptcd = _Dptcd;
            user = _user;
        }

        private void table130_MenuGroupBindingNavigatorSaveItem_Click(
            object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.table072_MaterialsAnalyzeBindingSource.EndEdit();
                table072_MaterialsAnalyzeTableAdapter.Update(dataSet11_RestaurantSystem.Table072_MaterialsAnalyze);
                ToastNotification.Show(this, "تغییرات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);
            }
            catch { ToastNotification.Show(this, "ذخیره اطلاعات با مشکل مواجه شده است.", 3000, eToastPosition.MiddleCenter); }
        }

        private void Form12_BomInfo_Load(object sender, EventArgs e)
        {
           this.table072_MaterialsAnalyzeTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table072_MaterialsAnalyze);
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));

            
            //this.view505_AllGoodInfoTableAdapter.Fill(
            //    this.dataSet11_RestaurantSystem.View505_AllGoodInfo);
            
            this.table130_MenuGroupTableAdapter.FillByDprtmnt(
                this.dataSet11_RestaurantSystem.Table130_MenuGroup,
                Convert.ToInt16(Dptcd));

            try
            {
                this.table140_MenuItemTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table140_MenuItem);
            }
            catch (Exception er)
            {
            }

            this.table072_MaterialsAnalyzeTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table072_MaterialsAnalyze);

            DataTable WareTbl = clDoc.ReturnTable(ConWRS, "Select ColumnId,Column02 from Table_001_PWHRS");
            gridEXAnalize.DropDowns[0].DataSource = WareTbl;
            gridEXAnalize.DropDowns[1].DataSource = clDoc.ReturnTable(ConWRS, "Select ColumnId,Column01,Column02,Column07 from table_004_CommodityAndIngredients where Column18=1");
            gridEXAnalize.DropDowns[2].DataSource = clDoc.ReturnTable(ConBASE, "SELECT [Column00],[Column01] FROM   [Table_070_CountUnitInfo]");
            
        }

        private void gridEX3_CellUpdated(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            gridEXAnalize.SetValue(1, Dptcd);
            gridEXAnalize.SetValue(6,
                gridEXAnalize.DropDowns[0].GetValue(3));
        }

        private void Form12_BomInfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                table130_MenuGroupBindingNavigatorSaveItem_Click(sender, e);
            }
        }

        private void gridEXAnalize_CellValueChanged(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                gridEXAnalize.CurrentCellDroppedDown = true;
                try
                {
                    if (e.Column.Key == "Column01")
                        Class_BasicOperation.FilterGridExDropDown(sender, "Column01", "columnid", "column02", gridEX1.EditTextBox.Text, Class_BasicOperation.FilterColumnType.Others);


                }
                catch { }
                if (((gridEXAnalize.DropDowns[1].DropDowns.GridEX).CurrentRow.DataRow) != null && (gridEX1.DropDowns[1].DropDowns.GridEX).CurrentRow != null)
                {
                    if (e.Column.Key == "Column01")
                    {
                        gridEXAnalize.DropDowns[2].DataSource = clDoc.ReturnTable(ConRSNT, @"SELECT j.[Column01] AS Column00,
                                                                                       tcui.Column01
                                                                                FROM   [Table_04_UnitConvert] j
                                                                                       JOIN " + ConBASE.Database + @".dbo.Table_070_CountUnitInfo tcui
                                                                                            ON  tcui.Column00 = j.Column01
                                                                                WHERE  j.Column00 = " + ((System.Data.DataRowView)((gridEX1.DropDowns[1].DropDowns.GridEX).CurrentRow.DataRow)).Row.ItemArray[3] + @"
                                                                                UNION
                                                                                SELECT tcui.Column00,
                                                                                       tcui.Column01
                                                                                FROM   " + ConBASE.Database + @".dbo.Table_070_CountUnitInfo tcui
                                                                                WHERE  tcui.Column00 = " + ((System.Data.DataRowView)((gridEX1.DropDowns[1].DropDowns.GridEX).CurrentRow.DataRow)).Row.ItemArray[3] + "");


                        gridEXAnalize.SetValue("Column02", ((System.Data.DataRowView)((gridEX1.DropDowns[1].DropDowns.GridEX).CurrentRow.DataRow)).Row.ItemArray[3]);
                        gridEXAnalize.SetValue("Column04", Convert.ToInt16(1));
                    }
                }
            }
            catch
            {
            }
        }

        private void uiPanel3_Click(object sender, EventArgs e)
        {

        }

        private void uiPanel0_SelectedPanelChanged(object sender, Janus.Windows.UI.Dock.PanelActionEventArgs e)
        {

        }

        private void gridEXAnalize_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            e.DisplayErrorMessage = false;
            Class_BasicOperation.CheckExceptionType(e.Exception, this.Name.ToString());
        }

       
        
    }
}
