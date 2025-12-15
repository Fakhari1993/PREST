using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace RestaurantSystem
{
    public partial class Form13_RstrntSeatInfo : Form
    {
        int DptCode = -1;
        String user;
        public Form13_RstrntSeatInfo()
        {
            InitializeComponent();
        }
        
        public Form13_RstrntSeatInfo(int _DptCode,String _user)
        {
            InitializeComponent();
            DptCode = _DptCode;
            user = _user;
        }

       

        private void gridEX1_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (gridEX1.Col == 2)  
                if (gridEX1.GetValue(2).ToString() == "False")
                    gridEX1.SetValue(3, DptCode);
        }

        private void gridEX2_MouseClick(object sender, MouseEventArgs e)
        {
            BindingNavigator1.BindingSource = table120_SeatInfoBindingSource;
        }
          
        private void gridEX1_MouseClick(object sender, MouseEventArgs e)
        {
            BindingNavigator1.BindingSource = table110_SeatTypeBindingSource;
        }

        private void gridEX1_SelectionChanged(object sender, EventArgs e)
        {
            BindingNavigator1.BindingSource = table110_SeatTypeBindingSource;
        }

        private void gridEX2_SelectionChanged(object sender, EventArgs e)
        {
            BindingNavigator1.BindingSource = table120_SeatInfoBindingSource;
        }

        private void Form13_RstrntSeatInfo_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            try
            {
                this.table110_SeatTypeTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table110_SeatType);
                this.table120_SeatInfoTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table120_SeatInfo);

                BindingNavigator1.BindingSource = table110_SeatTypeBindingSource;
            }
            catch (Exception er)
            {
            }
        }

        
        private void Form13_RstrntSeatInfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnSave_Click(sender, e);
            }
            if (e.KeyCode == Keys.Delete)
            {
                btnDelete_Click(sender, e);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.table110_SeatTypeBindingSource.EndEdit();
            this.table120_SeatInfoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
            ToastNotification.Show(this, "تغییرات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (Form11_RestaurantMainForm. CheckScope(user, 16))
            {
                int index = gridEX1.CurrentRow.RowIndex;
                try
                {
                    if (Form11_RestaurantMainForm.CheckScope(user, 18))
                    {
                        this.Validate();

                        dataSet11_RestaurantSystem.EnforceConstraints = false;
                        if (BindingNavigator1.BindingSource == table110_SeatTypeBindingSource)
                        {
                            this.table120_SeatInfoBindingSource.EndEdit();
                            this.table110_SeatTypeBindingSource.EndEdit();
                            table110_SeatTypeBindingSource.RemoveCurrent();
                        }
                        else
                        {
                            this.table120_SeatInfoBindingSource.EndEdit();
                            this.table110_SeatTypeBindingSource.EndEdit();
                            table120_SeatInfoBindingSource.RemoveCurrent();
                        }
                        this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);

                        dataSet11_RestaurantSystem.EnforceConstraints = true;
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

                    this.table110_SeatTypeTableAdapter.Fill(
                        this.dataSet11_RestaurantSystem.Table110_SeatType);



                    this.table120_SeatInfoTableAdapter.Fill(
                        this.dataSet11_RestaurantSystem.Table120_SeatInfo);
                    Class_BasicOperation.CheckExceptionType(ex, this.Name);
                    try
                    {
                        gridEX1.MoveTo(index);
                    }
                    catch { }
                }
            }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        

        private void gridEX2_Enter(object sender, EventArgs e)
        {
            BindingNavigator1.BindingSource = table120_SeatInfoBindingSource;
        }

      

        
    }
}
