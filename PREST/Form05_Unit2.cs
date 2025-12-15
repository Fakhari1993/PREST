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
    public partial class Form05_Unit2 : Form
    {
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConWRS = new SqlConnection(Properties.Settings.Default.WHRS);
        SqlConnection ConBASE = new SqlConnection(Properties.Settings.Default.BASE);

        Class.Class_Documents cldoc = new Class.Class_Documents();

        public Form05_Unit2()
        {
            InitializeComponent();
        }

        private void Form05_Unit_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet11_RestaurantSystem.Table510_CountUnit' table. You can move, or remove it, as needed.
            this.table510_CountUnitTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table510_CountUnit);
               }

        private void gridEX2_Enter(object sender, EventArgs e)
        {
            try
            {
                this.table510_CountUnitBindingSource.EndEdit();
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
               
                this.table510_CountUnitBindingSource.EndEdit();
                this.table510_CountUnitTableAdapter.Update(this.dataSet11_RestaurantSystem.Table510_CountUnit);
                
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
                this.table510_CountUnitBindingSource.RemoveCurrent();
                this.table510_CountUnitTableAdapter.Update(this.dataSet11_RestaurantSystem.Table510_CountUnit);
                MessageBox.Show("اطلاعات با موفقیت حذف شد");
            }
        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void gridEX2_DeletingRecord(object sender, Janus.Windows.GridEX.RowActionCancelEventArgs e)
        {
            this.table510_CountUnitBindingSource.RemoveCurrent();
            this.table510_CountUnitTableAdapter.Update(this.dataSet11_RestaurantSystem.Table510_CountUnit);
        }
    }
}
