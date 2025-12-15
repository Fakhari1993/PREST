using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace RestaurantSystem 
{
    public partial class Form01_Backup : Form
    {
        public Form01_Backup()
        {
            InitializeComponent();
        }

        Class.Class_Documents Cls = new Class.Class_Documents();
        private void Form01_Backup_Load(object sender, EventArgs e)
        {
            textBox1.Text =RestaurantSystem.Properties.Settings.Default.BackupPath;
            folderBrowserDialog1.SelectedPath = RestaurantSystem.Properties.Settings.Default.BackupPath;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if(folderBrowserDialog1.ShowDialog()== DialogResult.OK)
            {
                textBox1.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    SqlConnection ConAcnt = new SqlConnection(RestaurantSystem.Properties.Settings.Default.FunComplexDBConnectionString);


                    using (SqlConnection Con = new SqlConnection(RestaurantSystem.Properties.Settings.Default.MAIN.Replace("PERP_MAIN", "master")))
                    {
                        Con.Open();

                        if (!textBox1.Text.EndsWith("\\"))
                            textBox1.Text = textBox1.Text + "\\";

                        //ACNT
                        DataTable dt = Cls.ReturnTable(Con, @"select name from sys.databases where  name like '%Rest%'  ");
                        foreach (DataRow item in dt.Rows)
                        {
                            SqlCommand Backup = new SqlCommand("BACKUP DATABASE [" +
                                ConAcnt.Database + "] TO  DISK = N'" + textBox1.Text + item["name"].ToString() + "_" +
                                FarsiLibrary.Utils.PersianDate.Now.ToString("00000000").Replace("/", "") +
                                "' WITH NOFORMAT, INIT,  NAME = N'" + ConAcnt.Database +
                                " Database Backup', SKIP, NOREWIND, NOUNLOAD,  STATS = 10", Con);
                            Backup.ExecuteNonQuery();

                        }
                        MessageBox.Show("عملیات پشتیبان گیری با موفقیت انجام شد",
                            "", MessageBoxButtons.OK, MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در پشتیبان گیری: " + ex.Message, "", 
                        MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RightAlign);
                }

                this.Close();
            }
        }

        private void Form01_Backup_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.BackupPath = textBox1.Text;
            Properties.Settings.Default.Save();
        }

     
    }
}
