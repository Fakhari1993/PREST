using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Janus.Windows.GridEX;

namespace RestaurantSystem
{
    public partial class Form07_Inventory : Form
    {
        string user;
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConWRS = new SqlConnection(Properties.Settings.Default.WHRS);
        SqlConnection ConBASE = new SqlConnection(Properties.Settings.Default.BASE);

        Class.Class_Documents cldoc = new Class.Class_Documents();

        public Form07_Inventory()
        {
            InitializeComponent();
        }
        public Form07_Inventory(string _user)
        {
            InitializeComponent();
            user = _user;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                gridEX1.UpdateData();
                table_141_HeaderInventoryBindingSource.EndEdit();
                table141_InventoryBindingSource.EndEdit();
                dataSet11_RestaurantSystem.EnforceConstraints = false;
                this.table_141_HeaderInventoryTableAdapter.Update(dataSet11_RestaurantSystem.Table_141_HeaderInventory);
               //this.table_141_HeaderInventoryTableAdapter.Fill(dataSet11_RestaurantSystem.Table_141_HeaderInventory);
                this.table141_InventoryTableAdapter.Update(this.dataSet11_RestaurantSystem.Table141_Inventory);
                //this.table141_InventoryTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table141_Inventory);
                dataSet11_RestaurantSystem.EnforceConstraints = true;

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


        private void bt_Del_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("آیا مایل به حذف واحد شمارش اصلی جاری هستید؟ ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
            {
                //if (gridEX1.RowCount>0)
                //{
                cldoc.Execute(ConRest.ConnectionString, @"delete from Table141_Inventory where FK =" + txt_ID.Text + "");
                cldoc.Execute(ConRest.ConnectionString, @"delete from Table_141_HeaderInventory where ColumnID=" + txt_ID.Text + "");
                dataSet11_RestaurantSystem.EnforceConstraints = false;
                table_141_HeaderInventoryTableAdapter.Fill(dataSet11_RestaurantSystem.Table_141_HeaderInventory);
                table141_InventoryTableAdapter.Fill(dataSet11_RestaurantSystem.Table141_Inventory);
                //table_141_HeaderInventoryBindingSource.EndEdit();
                //table141_InventoryTableAdapter.Update(dataSet11_RestaurantSystem.Table141_Inventory);
                dataSet11_RestaurantSystem.EnforceConstraints = true;
                MessageBox.Show("اطلاعات با موفقیت حذف شد");
                //}
                    //table_141_HeaderInventoryBindingSource.RemoveCurrent();
                    ////dataSet11_RestaurantSystem.EnforceConstraints = false;
                    //table_141_HeaderInventoryBindingSource.EndEdit();
                    //table141_InventoryTableAdapter.Update(dataSet11_RestaurantSystem.Table141_Inventory);
                    ////dataSet11_RestaurantSystem.EnforceConstraints = true;
                    //MessageBox.Show("اطلاعات با موفقیت حذف شد");
            }
        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void gridEX2_DeletingRecord(object sender, Janus.Windows.GridEX.RowActionCancelEventArgs e)
        {
            this.table141_InventoryBindingSource.RemoveCurrent();
            this.table141_InventoryTableAdapter.Update(this.dataSet11_RestaurantSystem.Table141_Inventory);
        }

        private void Form07_Inventory_Load(object sender, EventArgs e)
        {
           
           
           
           
            gridEX1.DropDowns[1].DataSource = cldoc.ReturnTable(ConRest, "SELECT MenuGroupCode,ItemCode,ItemName FROM  Table140_MenuItem");

            //this.table141_InventoryTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table141_Inventory);
            //this.table_955_RemainMenuTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table_955_RemainMenu);
            this.table_141_HeaderInventoryTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table_141_HeaderInventory);

            this.table141_InventoryTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table141_Inventory);
         
        }

        private void Form07_Inventory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S && e.Control)
                btnSave_Click(sender, e);
            if (e.KeyCode == Keys.Delete)
                bt_Del_Click(sender, e);
            if (e.KeyCode == Keys.D && e.Control)
                bt_Del_Click(sender, e);
        }

        private void gridEX1_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {

                //if (txt_ID.Text.StartsWith("-"))
                //{
                //    table_141_HeaderInventoryBindingSource.EndEdit();
                //}
                gridEX1.SetValue("UserEdit", user);
                gridEX1.SetValue("DateEdit", Class_BasicOperation.ServerDate());
                if (e.Column.Key == "MenuItem")
                    gridEX1.SetValue("MenuGroupCode", ((DataRowView)gridEX1.RootTable.Columns["MenuItem"].DropDown.FindItem(gridEX1.GetValue("MenuItem")))["MenuGroupCode"].ToString());
                
            }
            catch { }
        }

        private void gridEX1_AddingRecord(object sender, CancelEventArgs e)
        {
            table_141_HeaderInventoryBindingSource.EndEdit();
           
            gridEX1.SetValue("UserAdd", user);
            gridEX1.SetValue("DateAdd", Class_BasicOperation.ServerDate());
            gridEX1.SetValue("UserEdit", user);
            gridEX1.SetValue("DateEdit", Class_BasicOperation.ServerDate());
        }

        private void gridEX1_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            try
            {
                e.DisplayErrorMessage = false;

            }
            catch (Exception)
            {
                Class_BasicOperation.CheckExceptionType(e.Exception, this.Name);

            }
        }

        private void gridEX1_FormattingRow_1(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void bt_New_Click(object sender, EventArgs e)
        {
            try
            {
                dataSet11_RestaurantSystem.EnforceConstraints = false;
                table_141_HeaderInventoryBindingSource.AddNew();
                dataSet11_RestaurantSystem.EnforceConstraints = true;
                txt_Date.Text = FarsiLibrary.Utils.PersianDate.Now.ToString("YYYY/MM/DD");
                gridEX1.Focus();
             //   gridEX1.AllowAddNew = InheritableBoolean.True;
      
            }
            catch { }
        }

        private void gridEX1_Enter(object sender, EventArgs e)
        {
            try
            {
                table_141_HeaderInventoryBindingSource.EndEdit();

            }
            catch (Exception ex)
            {

                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void gridEX1_AddingRecord_1(object sender, CancelEventArgs e)
        {

        }

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {

        }

        private void gridEX1_FormattingRow_2(object sender, RowLoadEventArgs e)
        {

        }

        private void gridEX1_EditingCell(object sender, EditingCellEventArgs e)
        {
            gridEX1_Enter(sender, null);
        }

        private void gridEX1_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            gridEX1.CurrentCellDroppedDown = true;

            if (e.Column.Key == "MenuItem")
            {
                FilterGridExDropDown(sender, "ItemCode", "ItemName", gridEX1.EditTextBox.Text);
            }
            
        }

        void FilterGridExDropDown(object sender, string ColumnName, string TextualText, string SearchText)
        {
            try
            {
                Janus.Windows.GridEX.GridEXFilterCondition filter = new GridEXFilterCondition(
                ((Janus.Windows.GridEX.GridEX)sender).RootTable.Columns[ColumnName].DropDown.RootTable.Columns[TextualText],
                ConditionOperator.Contains, SearchText);
                ((Janus.Windows.GridEX.GridEX)sender).RootTable.Columns[ColumnName].DropDown.ApplyFilter(filter);
            }

            catch { }
        }
    
    }
}
