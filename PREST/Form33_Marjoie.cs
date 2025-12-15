using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class Form33_Marjoie : Form
    {
        public Form33_Marjoie()
        {
            InitializeComponent();
        }
        string user;
        public Form33_Marjoie(string _User)
        {
            user = _User;
            InitializeComponent();
        }
        bool _BackSpace = false;
        Class.Class_Documents ClsDoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        private void Form33_Marjoie_Load(object sender, EventArgs e)
        {
            try
            {
                gridEX3.DropDowns["DropDown1"].DataSource = gridEX3.DropDowns["DropDown2"].DataSource = ClsDoc.ReturnTable(ConRest, "select * from Table140_MenuItem");

                mltOrder.DataSource = ClsDoc.ReturnTable(ConRest, "select Idtitle from Table160_OrderTitle where  (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1)");
                gridEX1.DataSource = ClsDoc.ReturnTable(ConRest, @"select * from Table_955_HeaderMarjoi");

               
            }
            catch { }
        }

        private void bt_New_Click(object sender, EventArgs e)
        {
            try
            {
                uiPanel0Container.Enabled = true;
                table_955_HeaderMarjoiBindingSource.AddNew();
                faDatePicker1.SelectedDateTime = DateTime.Now;
                dateTextBox.Text = faDatePicker1.Text;
                userInsertTextBox.Text = user;
                DateInsert.Text = Class_BasicOperation.ServerGetDate();
                txt_Number.Text = ClsDoc.MaxNumber(ConRest.ConnectionString, "Table_955_HeaderMarjoi", "CodeReturn").ToString();
                txt_Number.Focus();
            }
            catch { }
        }

        private void gridEX3_Enter(object sender, EventArgs e)
        {
            try
            {
                table_955_HeaderMarjoiBindingSource.EndEdit();
            }
            catch { }
        }

        private void gridEX3_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            e.DisplayErrorMessage = false;
            Class_BasicOperation.CheckExceptionType(e.Exception, this.Name);
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            try {

                table_955_HeaderMarjoiBindingSource.EndEdit();
                table_1000_MarjoieDetailsBindingSource.EndEdit();
                table_955_HeaderMarjoiTableAdapter.Update(this.dataSet11_RestaurantSystem.Table_955_HeaderMarjoi);
                table_1000_MarjoieDetailsTableAdapter.Update(this.dataSet11_RestaurantSystem.Table_1000_MarjoieDetails);
                Class_BasicOperation.ShowMsg("", "ثبت اطلاعات انجام شد", "Information");
                gridEX1.DataSource = ClsDoc.ReturnTable(ConRest, @"select * from Table_955_HeaderMarjoi");


            }
            catch(Exception ex) { Class_BasicOperation.ShowMsg("", "ثبت اطلاعات با مشکل مواجه شد", "Information"); Class_BasicOperation.CheckExceptionType(ex, this.Name); }
        }

        private void faDatePicker1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void faDatePicker1_SelectedDateTimeChanged(object sender, EventArgs e)
        {
            if (faDatePicker1.SelectedDateTime.ToString() == "")
            {
                dateTextBox.Text = DBNull.Value.ToString(); ;
                return;
            }

            try
            {
                dateTextBox.Text = faDatePicker1.Text;
            }
            catch
            {

            }
        }

        private void faDatePicker1_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePicker textBox = (FarsiLibrary.Win.Controls.FADatePicker)sender;


                if (textBox.Text.Length == 4)
                {
                    textBox.Text += "/";
                    textBox.SelectionStart = textBox.Text.Length;
                }
                else if (textBox.Text.Length == 7)
                {
                    textBox.Text += "/";
                    textBox.SelectionStart = textBox.Text.Length;
                }
            }
        }

        private void gridEX3_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (e.Column.Key == "ItemCode")
            {

                gridEX3.SetValue("MenuGroupCode", ((DataRowView)gridEX3.RootTable.Columns["ItemCode"].DropDown.FindItem(gridEX3.GetValue("ItemCode")))["MenuGroupCode"].ToString());
          gridEX3.SetValue("ItemUnit", ((DataRowView)gridEX3.RootTable.Columns["ItemCode"].DropDown.FindItem(gridEX3.GetValue("ItemCode")))["ItemCount"].ToString());
               gridEX3.SetValue("ItemPrice", ((DataRowView)gridEX3.RootTable.Columns["ItemCode"].DropDown.FindItem(gridEX3.GetValue("ItemCode")))["ItemPrice"].ToString());
          
            
            
            
            }

            if (e.Column.Key == "ItemQty")
            {
                gridEX3.SetValue("TotalItemPrice", Convert.ToInt64(gridEX3.GetValue("ItemQty").ToString()) * Convert.ToInt64(gridEX3.GetValue("ItemPrice").ToString()));
            }
        }

        private void Form33_Marjoie_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S && e.Control)
                bt_Save_Click(sender, e);
            else if (e.KeyCode == Keys.N && e.Control && bt_New.Enabled)
            {
                bt_New_Click(sender, e);

            }
            else if (e.Control && e.KeyCode == Keys.D)
                bt_Del_Click(sender, e);
            else if (e.Control && e.KeyCode == Keys.F)
            {
                txt_Search.Select();
                txt_Search.SelectAll();
            }
            else if (e.Control && e.KeyCode == Keys.P)
                bt_Print_Click(sender, e);
        }

        private void bt_Del_Click(object sender, EventArgs e)
        {
            try
            {

                table_955_HeaderMarjoiBindingSource.RemoveCurrent();
                table_955_HeaderMarjoiBindingSource.EndEdit();
                table_955_HeaderMarjoiTableAdapter.Update(this.dataSet11_RestaurantSystem);
                //////

            }
            catch (Exception ex)
            {
                Class_BasicOperation.ShowMsg("", "ثبت اطلاعات با مشکل مواجه شد", "Information");
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }
        

        private void bt_Print_Click(object sender, EventArgs e)
        {
          
               

        }

        private void txt_Number_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is Janus.Windows.GridEX.EditControls.MultiColumnCombo)
            {
                if (e.KeyChar == 13)
                    Class_BasicOperation.isEnter(e.KeyChar);
                else if (!char.IsControl(e.KeyChar))
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
            }
            else
            {
                if (e.KeyChar == 13)
                    Class_BasicOperation.isEnter(e.KeyChar);
            }
        }

        private void bt_Search_Click(object sender, EventArgs e)
        {
            try {
  table_1000_MarjoieDetailsTableAdapter.FillCodeReturn(this.dataSet11_RestaurantSystem.Table_1000_MarjoieDetails, int.Parse(txt_Search.Text));
              
                table_955_HeaderMarjoiTableAdapter.FillByCodeReturn(this.dataSet11_RestaurantSystem.Table_955_HeaderMarjoi,   int.Parse(txt_Search.Text)   );
                faDatePicker1.Text = dateTextBox.Text;
                uiPanel0Container.Enabled = true;
            }
            catch { }
        }

      

        private void txt_Search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else if (e.KeyChar == 13)
                bt_Search_Click(sender, e);
        }
    }
}
