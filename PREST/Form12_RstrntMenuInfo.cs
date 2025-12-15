using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.Data.SqlClient;
namespace RestaurantSystem
{
    public partial class Form12_RstrntMenuInfo : Form
    {
        int DptCode = -1;
        String user;
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        SqlConnection ConRest= new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        public Form12_RstrntMenuInfo()
        {
            InitializeComponent();
        }

        public Form12_RstrntMenuInfo(int _DptCode,String _user)
        {
            InitializeComponent();
            DptCode = _DptCode;
            user = _user;
        }

        private void table130_MenuGroupBindingNavigatorSaveItem_Click(
            object sender, EventArgs e)
        {
            this.Validate();
            this.table130_MenuGroupBindingSource.EndEdit();
            this.table140_MenuItemBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
            ToastNotification.Show(this, "تغییرات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);
        }
        private void Form13_RstrntSeatInfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                table130_MenuGroupBindingNavigatorSaveItem_Click(sender, e);
            }
            if ( e.KeyCode == Keys.Delete)
            {
                bindingNavigatorDeleteItem_Click(sender, e);
            }
        }
        private void Form12_RstrntMenuInfo_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            try
            {
                this.table510_CountUnitTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table510_CountUnit);
                gridEX1.DropDowns["Printer"].DataSource = ClDoc.ReturnTable(ConRest, "SELECT Id,PrinterName FROM Table005_PrinterInfo");
                DataTable dt2 = ClDoc.ReturnTable(ConRest, "SELECT MenuGroupName,PrinterName FROM Table130_MenuGroup");
                
                gridEX2.DropDowns[0].SetDataBinding(dataSet11_RestaurantSystem,
                    "Table510_CountUnit");

                this.table130_MenuGroupTableAdapter.FillByDprtmnt(
                    this.dataSet11_RestaurantSystem.Table130_MenuGroup, Convert.ToInt16(DptCode));
                
                BindingNavigator1.BindingSource = table130_MenuGroupBindingSource;

                this.table140_MenuItemTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table140_MenuItem);
            }
            catch (Exception er)
            {

            }
        }

        private void gridEX1_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (gridEX1.Col == 3)
                if (gridEX1.GetValue(2).ToString() == "False")
                    gridEX1.SetValue(3, DptCode);
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        { 
            int index = gridEX1.CurrentRow.RowIndex;
            try
            {
                if (Form11_RestaurantMainForm.CheckScope(user, 18))
                {
                    this.Validate();

                    dataSet11_RestaurantSystem.EnforceConstraints = false;
                    if (BindingNavigator1.BindingSource == table130_MenuGroupBindingSource)
                    {
                       
                        this.table140_MenuItemBindingSource.EndEdit();
                        this.table130_MenuGroupBindingSource.EndEdit();
                        table130_MenuGroupBindingSource.RemoveCurrent();
                       

                    }
                    else
                    {
                        

                        this.table140_MenuItemBindingSource.EndEdit();
                        this.table130_MenuGroupBindingSource.EndEdit();
                        table140_MenuItemBindingSource.RemoveCurrent();

                    }
                    this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
                    dataSet11_RestaurantSystem.EnforceConstraints = true;

                   // dataSet11_RestaurantSystem.EnforceConstraints = true;
                    ToastNotification.Show(this, " با موفقیت حذف شد", 3000, eToastPosition.MiddleCenter);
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
                
                this.table130_MenuGroupTableAdapter.FillByDprtmnt(
         this.dataSet11_RestaurantSystem.Table130_MenuGroup, Convert.ToInt16(DptCode));



                this.table140_MenuItemTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table140_MenuItem);
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
                try
                {
                    gridEX1.MoveTo(index);
                }
                catch { }
            }
        }

        private void gridEX2_MouseClick(object sender, MouseEventArgs e)
        {
            BindingNavigator1.BindingSource = table140_MenuItemBindingSource;
        }

        private void gridEX1_MouseClick(object sender, MouseEventArgs e)
        {
            BindingNavigator1.BindingSource = table130_MenuGroupBindingSource;
        }

        private void gridEX1_SelectionChanged(object sender, EventArgs e)
        {
            BindingNavigator1.BindingSource = table130_MenuGroupBindingSource;
        }

        private void gridEX2_SelectionChanged(object sender, EventArgs e)
        {
            BindingNavigator1.BindingSource = table140_MenuItemBindingSource;
        }

        private void gridEX2_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            gridEX2.CurrentCellDroppedDown = true;
        }

        private void gridEX2_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

    }
}
