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
    public partial class Form05_Unit : Form
    {
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConWRS = new SqlConnection(Properties.Settings.Default.WHRS);
        SqlConnection ConBASE = new SqlConnection(Properties.Settings.Default.BASE);

        Class.Class_Documents cldoc = new Class.Class_Documents();

        public Form05_Unit()
        {
            InitializeComponent();
        }

        private void Form05_Unit_Load(object sender, EventArgs e)
        {
            try
            {
                gridEX2.DropDowns[1].DataSource = cldoc.ReturnTable(ConBASE, "SELECT [Column00],[Column01] FROM   [Table_070_CountUnitInfo]");
                gridEX2.DropDowns[0].DataSource = cldoc.ReturnTable(ConBASE, "SELECT [Column00],[Column01] FROM   [Table_070_CountUnitInfo] ");

                this.table_070_CountUnitInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table_070_CountUnitInfo);
                this.table071_UnitConvertTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table071_UnitConvert);
            }
            catch { }
        }

        private void gridEX2_Enter(object sender, EventArgs e)
        {
            try
            {
                this.table071_UnitConvertBindingSource.EndEdit();
                this.table_070_CountUnitInfoTableAdapter.Update(this.dataSet11_RestaurantSystem.Table_070_CountUnitInfo);
                gridEX2.DropDowns[1].DataSource = cldoc.ReturnTable(ConBASE, "SELECT [Column00],[Column01] FROM   [Table_070_CountUnitInfo]");
                gridEX2.DropDowns[0].DataSource = cldoc.ReturnTable(ConBASE, "SELECT [Column00],[Column01] FROM   [Table_070_CountUnitInfo]");
            }
            catch (System.Data.SqlClient.SqlException es)
            {
                Class_BasicOperation.CheckSqlExp(es, this.Name);



            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);



            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                gridEX1.UpdateData();
                gridEX2.UpdateData();
                this.table071_UnitConvertBindingSource.EndEdit();
                this.table_070_CountUnitInfoTableAdapter.Update(this.dataSet11_RestaurantSystem.Table_070_CountUnitInfo);
                table071_UnitConvertBindingSource.EndEdit();
                this.table071_UnitConvertTableAdapter.Update(this.dataSet11_RestaurantSystem.Table071_UnitConvert);
                this.table_070_CountUnitInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table_070_CountUnitInfo);
                this.table071_UnitConvertTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table071_UnitConvert);
                Class_BasicOperation.ShowMsg("", "اطلاعات ذخیره شد", "Information");


            }
            catch (System.Data.SqlClient.SqlException es)
            {
                Class_BasicOperation.CheckSqlExp(es, this.Name);



            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);



            }

        }

        private void Form05_Unit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S && e.Control)
                btnSave_Click(sender, e);
        }

        private void bt_Del_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("آیا مایل به حذف واحد شمارش اصلی جاری هستید؟ ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
            {
                this.table_070_CountUnitInfoBindingSource.RemoveCurrent();
                this.table_070_CountUnitInfoTableAdapter.Update(this.dataSet11_RestaurantSystem.Table_070_CountUnitInfo);
                MessageBox.Show("اطلاعات با موفقیت حذف شد");
            }
        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void gridEX2_DeletingRecord(object sender, Janus.Windows.GridEX.RowActionCancelEventArgs e)
        {
            this.table071_UnitConvertBindingSource.RemoveCurrent();
            this.table071_UnitConvertTableAdapter.Update(this.dataSet11_RestaurantSystem.Table071_UnitConvert);
        }
    }
}
