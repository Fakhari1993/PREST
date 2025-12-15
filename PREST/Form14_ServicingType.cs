using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace RestaurantSystem
{
    public partial class Form14_ServicingType : Form
    {
        int DptCode = -1;
        String user;
       
        Class.Class_Documents ClsDoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);

        public Form14_ServicingType()
        {
            InitializeComponent();
        }
        public Form14_ServicingType(int _DptCode,String _user)
        {
            InitializeComponent();
            DptCode = _DptCode;
            user = _user;
        }
        private void Form14_ServicingType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                table150_ServicingTypeBindingNavigatorSaveItem_Click(sender, e);
            }
            if ( e.KeyCode == Keys.Delete)
            {
                bindingNavigatorDeleteItem_Click(sender, e);
            }
        }
        private void table150_ServicingTypeBindingNavigatorSaveItem_Click(
            object sender, EventArgs e)
        {
            this.Validate();
            this.table150_ServicingTypeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
            ToastNotification.Show(this, "تغییرات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);
        }

        private void Form14_ServicingType_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            this.table150_ServicingTypeTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table150_ServicingType,
                Convert.ToInt16(DptCode));
        }

        private void gridEX1_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (gridEX1.Col == 3)
                if (gridEX1.GetValue(3).ToString() == "False")
                    gridEX1.SetValue(4, DptCode);
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            int index = gridEX1.CurrentRow.RowIndex;
            try
            {
                if (Form11_RestaurantMainForm.CheckScope(user, 19))
                {
                    this.Validate();

                    DataTable dt = ClsDoc.ReturnTable(ConRest, @"select IdTitle from Table160_OrderTitle where ServicingCode="+gridEX1.GetValue("ServicingCode").ToString());

                    if (dt.Rows.Count > 0)
                    {
                        if (gridEX1.GetValue("ServicingCode").ToString() == "-1")
                        {
                            MessageBox.Show("امکان حذف این مورد را ندارید.!!!", "اخطار",
                                           MessageBoxButtons.OK,
                                           MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("به دلیل استفاده در قرارداد امکان حذف این سرویس دهی را ندارید!!!", "اخطار",
                                         MessageBoxButtons.OK,
                                         MessageBoxIcon.Error);
                        }
                    }
                    else
                    {

                        dataSet11_RestaurantSystem.EnforceConstraints = false;
                        this.table150_ServicingTypeBindingSource.EndEdit();
                        table150_ServicingTypeBindingSource.RemoveCurrent();
                        this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);

                        dataSet11_RestaurantSystem.EnforceConstraints = true;
                        ToastNotification.Show(this, " با موفقیت حذف شد", 3000, eToastPosition.MiddleCenter);
                        
                    }
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                this.table150_ServicingTypeTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table150_ServicingType,
                Convert.ToInt16(DptCode));

                Class_BasicOperation.CheckExceptionType(ex, this.Name);
                try
                {
                    gridEX1.MoveTo(index);
                }
                catch { }
            }
            
}
    }
}
