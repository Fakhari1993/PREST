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
    public partial class Form29_PersonalList : Form
    {
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        String user;
        public Form29_PersonalList()
        {
            InitializeComponent();
        }
        public Form29_PersonalList(String _user)
        {
            InitializeComponent();
            user = _user;
        }
        private void Form29_PersonalList_Load(object sender, EventArgs e)
        {
            this.table020_UsersInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table020_UsersInfo);
            this.table015_ProcessInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table015_ProcessInfo);
            mltPersonal.Value = ((DataRowView)table020_UsersInfoBindingSource.CurrencyManager.Current)["UserName"].ToString();
            table020_UsersInfoBindingSource_PositionChanged(sender, e);
       
        
        }

        private void Form29_PersonalList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.N && e.Control)
                bt_New_Click(sender, e);
            else if (e.Control && e.KeyCode == Keys.S)
                btnSave_Click(sender, e);
            else if (e.Control && e.KeyCode == Keys.D)
                btnDelete_Click(sender, e);
        }

        private void bt_New_Click(object sender, EventArgs e)
        {
            try
            {
                this.table020_UsersInfoBindingSource.AddNew();
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text != "" && txtPassword.Text != "")
            {
                try
                {
                    this.table020_UsersInfoBindingSource.EndEdit();
                    this.table020_UsersInfoTableAdapter.Update(dataSet11_RestaurantSystem.Table020_UsersInfo);
                    Class_BasicOperation.ShowMsg("", "اطلاعات ذخیره شد", "Information");
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                    txtDesc.Text = "";
                    this.table020_UsersInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table020_UsersInfo);
                    this.table015_ProcessInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table015_ProcessInfo);
                    mltPersonal.Value = ((DataRowView)table020_UsersInfoBindingSource.CurrencyManager.Current)["UserName"].ToString();
                    table020_UsersInfoBindingSource_PositionChanged(sender, e);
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
            else
                MessageBox.Show("نام کاربری یا رمز عبور را تکمیل کنید");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Form11_RestaurantMainForm.CheckScope(user, 21))
            {
            if (DialogResult.Yes == MessageBox.Show("آیا مایل به حذف  کاربر انتخاب شده هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
            {
                table020_UsersInfoBindingSource.RemoveCurrent();
            }
            }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
        }

        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (System.Text.Encoding.UTF8.GetByteCount(new char[] { e.KeyChar }) > 1)
            {
                e.Handled = true;
            }
            else Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            Class_BasicOperation.ChangeLanguage("En-US");
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            Class_BasicOperation.ChangeLanguage("fa-IR");
        }

        private void gridEX1_RowCheckStateChanged(object sender, Janus.Windows.GridEX.RowCheckStateChangeEventArgs e)
        {
            try
            {
                if (e.ChangeType == Janus.Windows.GridEX.CheckStateChangeType.RowChange)
                {
                    if (e.CheckState == Janus.Windows.GridEX.RowCheckState.Checked)
                    {
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString().Remove(gridEX1.Row, 1);
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString()
                           .Insert(gridEX1.Row, "1");
                    }
                    else
                    {
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                         ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString().Remove(gridEX1.Row, 1);
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                        ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString()
                           .Insert(gridEX1.Row, "0");
                    }
                }
                else
                {
                    foreach (Janus.Windows.GridEX.GridEXRow item in gridEX1.GetRows())
                    {
                        if (item.CheckState == Janus.Windows.GridEX.RowCheckState.Checked)
                        {
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString().Remove(item.Position, 1);
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString()
                               .Insert(item.Position, "1");
                        }
                        else
                        {
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                             ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString().Remove(item.Position, 1);
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"] =
                            ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current)["UserScope"].ToString()
                               .Insert(item.Position, "0");
                        }
                    }
                }
            }
            catch { }
        }

        private void table020_UsersInfoBindingSource_PositionChanged(object sender, EventArgs e)
        {
            try
            {
                int i = 0;
                DataRowView Row = ((DataRowView)this.table020_UsersInfoBindingSource.CurrencyManager.Current);
                foreach (Janus.Windows.GridEX.GridEXRow item in gridEX1.GetRows())
                {
                    if (Row["UserScope"].ToString()[i].ToString() == "1")
                        item.CheckState = Janus.Windows.GridEX.RowCheckState.Checked;
                    else
                        item.CheckState = Janus.Windows.GridEX.RowCheckState.Unchecked;
                    i++;
                }
                gridEX1.Refresh();
            }
            catch
            {
            }
        }

        private void bt_Do_Click(object sender, EventArgs e)
        {
            Form29_PersonalDialog frm29 = new Form29_PersonalDialog(txtUsername.Text);
            
                if (DialogResult.Yes == MessageBox.Show("آیا مایل به اعمال سطح دسترسی انتخاب شده هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                {
                    if (clDoc.ReturnTable(ConRest, "Select UserName from Table020_UsersInfo where UserName=N'" + txtUsername.Text.Trim() + "'").Rows.Count != 0)
                        {
                            frm29.ShowDialog();  
                            this.table020_UsersInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table020_UsersInfo);
                            this.table015_ProcessInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table015_ProcessInfo);
                            table020_UsersInfoBindingSource_PositionChanged(sender, e);
                            
                        gridEX1.Refresh();
                           
                        }
                        else Class_BasicOperation.ShowMsg("", "برای انتقال دسترسی ابتدا اطلاعات را ذخیره کنید", "Warning");

                   }
            
        }

        private void mltPersonal_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (mltPersonal.Text.Trim() != "")
                {
                  this.table020_UsersInfoBindingSource.Position =this. table020_UsersInfoBindingSource.Find("UserName", mltPersonal.Value.ToString());
                }
            }
            catch { }
        }

    
       
    }
}
