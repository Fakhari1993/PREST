using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using System.Data.SqlClient;

namespace RestaurantSystem
{
    public partial class Frm_Report_Customer : Form
    {
        bool _BackSpace = false;
        Class.Class_Documents cldoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        DataTable dt;
        public Frm_Report_Customer()
        {
            InitializeComponent();
        }

       
        private void faDatePickerStrip1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else
                if (e.KeyChar == 13)
                {
                    faDatePickerStrip1.FADatePicker.HideDropDown();
                    faDatePickerStrip2.Focus();
                }

            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void faDatePickerStrip2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else
                if (e.KeyChar == 13)
                {
                    faDatePickerStrip1.FADatePicker.HideDropDown();
                    //bt_Refresh_Click(sender, e);
                }

            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dt = new DataTable();
            dt = cldoc.ReturnTable(ConRest, @"SELECT        dbo.Table160_OrderTitle.IdSharePerson, dbo.Table160_OrderTitle.OrderDate, dbo.Table170_OrderDetail.MenuGroupCode, dbo.Table170_OrderDetail.ItemCode, 
                         dbo.Table170_OrderDetail.ItemQty, dbo.Table170_OrderDetail.ItemUnit, dbo.Table170_OrderDetail.ItemPrice, dbo.Table170_OrderDetail.TotalItemPrice, 
                         dbo.Table160_OrderTitle.OrderNo
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle
WHERE        (dbo.Table160_OrderTitle.IdSharePerson = " + gridEX2.GetValue("Columnid") + @") AND (dbo.Table160_OrderTitle.OrderDate >= N'" + faDatePickerStrip1.FADatePicker.Text + @"') AND 
                         (dbo.Table160_OrderTitle.OrderDate <= N'" + faDatePickerStrip2.FADatePicker.Text + @"')");


            gridEX1.DataSource = dt;

        }

        private void Frm_Report_Customer_Load(object sender, EventArgs e)
        {

            //string[] Dates = Properties.Settings.Default.date.Split('-');
            faDatePickerStrip1.FADatePicker.SelectedDateTime = DateTime.Now;
            faDatePickerStrip2.FADatePicker.SelectedDateTime = DateTime.Now;

            gridEX2.DataSource = cldoc.ReturnTable(ConBase, @"select ColumnId,Column01,Column02 from Table_045_PersonInfo");

            gridEX1.DropDowns["MenuKoll"].DataSource = cldoc.ReturnTable(ConRest, @"select MenuGroupCode,MenuGroupName from Table130_MenuGroup ");
            gridEX1.DropDowns["ItemMenu"].DataSource = cldoc.ReturnTable(ConRest, @"select MenuGroupCode,ItemCode,ItemName from Table140_MenuItem ");
            gridEX1.DropDowns["ItemCode"].DataSource = cldoc.ReturnTable(ConRest, @"select MenuGroupCode,ItemCode,ItemName from Table140_MenuItem ");



        }

        private void gridEX2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnSearch_Click(sender, e);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            gridEXExporter1.GridEX = gridEX1;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                System.IO.FileStream File = (System.IO.FileStream)saveFileDialog1.OpenFile();
                gridEXExporter1.Export(File);
                Class_BasicOperation.ShowMsg("", "عملیات ارسال با موفقیت انجام گرفت", "Information");
            }
        }
    }
}
