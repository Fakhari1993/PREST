using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using DevComponents.DotNetBar;

namespace RestaurantSystem
{
    public partial class Form01_Login : Form
    {
        bool UserOk = false;
        SqlDataAdapter sda;
        DataTable dt;

        public Form01_Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form01_Login_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            sda = new SqlDataAdapter(@"SELECT     CorpName FROM Table000_CorpInfo", Properties.Settings.Default.FunComplexDBConnectionString);
            dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)

            {
                lblTitle.Text = dt.Rows[0]["CorpName"].ToString();
                               
            }
            sda = new SqlDataAdapter(@"Select Column00,Column01,Column02  from Table_030_ExpenseCenterInfo", Properties.Settings.Default.BASE);

               
            DataTable Project = new DataTable();
            sda.Fill(Project);
            mlt_Center.DataSource = Project;
        }

        private void btnSave_Click(object sender, EventArgs e)
        
        {

            if (txtUser.Text != "")
            {
                try
                {
                    sda = new SqlDataAdapter(@"SELECT     UserName, UserGroup, Password, UserDes,limited
                    FROM         Table020_UsersInfo
                    WHERE     (UserName = '" + txtUser.Text + @"') AND (Password = '" + txtPass.Text + "')",
                        Properties.Settings.Default.FunComplexDBConnectionString);
                    dt = new DataTable();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                        UserOk = true;

                    if (UserOk)
                    {
                       // int expence = Convert.ToInt16(mlt_Center.Value.ToString());
                        this.Visible = false;
                    RestaurantSystem.Form11_RestaurantMainForm frm11 =
                            new RestaurantSystem.Form11_RestaurantMainForm(
                                txtUser.Text, dt.Rows[0]["UserGroup"].ToString(), 3, 0,Convert.ToBoolean( dt.Rows[0]["limited"].ToString()));
                        frm11.Show();
                        this.Hide();
                    }
                    else
                    {
                        ToastNotification.Show(this, "!!نام کاربری یا رمز عبور صحيح نمی باشد!!", 3000, eToastPosition.BottomCenter);
                        //MessageBox.Show("!!نام کاربری یا رمز عبور صحيح نمی باشد!!");
                        txtUser.Focus();
                        txtUser.SelectAll();
                    }
                }


                catch (NullReferenceException e1)
                {
                    ToastNotification.Show(this, "!!لطفا مرکز هزینه را تعیین کنید!!", 3000, eToastPosition.BottomCenter);
                }
            }
            else
            {
                ToastNotification.Show(this, "!!لطفا نام کاربری را به طور صحيح وارد نماييد!!", 3000, eToastPosition.BottomCenter);
                //MessageBox.Show("لطفا نام کاربری را به طور صحيح وارد نماييد");
                txtUser.Focus();
                txtUser.SelectAll();
            }
        }

        private void cmbProject_ValueChanged(object sender, EventArgs e)
        {
            mlt_Center.DroppedDown = true;
        }

        private void mlt_Center_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                Class_BasicOperation.isEnter(e.KeyChar);
            }
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
