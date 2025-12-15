using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Data.SqlClient;
using DevComponents.DotNetBar;


namespace RestaurantSystem
{
    public partial class Form11_Configuration : Form
    {
        string user = null;
        int Dptcd = -1;
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        
        public Form11_Configuration()
        {
            InitializeComponent();
        }

        public Form11_Configuration(string _user, int _Dptcd)
        {
            InitializeComponent();
            Dptcd = _Dptcd;
            user = _user;
        }

        private void Form11_Configuration_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            //load printer
            this.table005_PrinterInfoTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table005_PrinterInfo);

            DataTable Table=new DataTable();
            Table.Columns.Add("Name",Type.GetType("System.String"));
          
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
              Table.Rows.Add(printer);
            }
            gridEX1.DropDowns["Printers"].DataSource = Table;

            //load sms
           
            
            this.table945_SmsTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table945_Sms);
            if (table945_SmsBindingSource.Count == 0)
            {
                table945_SmsBindingSource.AddNew();
            }


            //load public

            this.table000_CorpInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table000_CorpInfo);
            if (table000_CorpInfoBindingSource.Count == 0)
            {
                table000_CorpInfoBindingSource.AddNew();
            }

            //load trans


            this.table200_FinancialRelationTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table200_FinancialRelation);
            SqlDataAdapter sda = new SqlDataAdapter(@"SELECT * FROM AllHeaders()", Properties.Settings.Default.PACNT);
            DataTable dtHeader1 = new DataTable();
            sda.Fill(dtHeader1);
            gridEX2.DropDowns["Header1"].DataSource = dtHeader1;
            gridEX2.DropDowns["Header2"].DataSource = dtHeader1;
            //load tax
            DataTable dt = ClDoc.ReturnTable(ConRest, "SELECT ServiceRate FROM Table150_ServicingType WHERE ServicingCode=-1");
            txtTax.Text = dt.Rows[0]["ServiceRate"].ToString();
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //save sms
            this.Validate();
            this.table945_SmsBindingSource.EndEdit();
            this.table945_SmsTableAdapter.Update(this.dataSet11_RestaurantSystem.Table945_Sms);
            
            //save printer
            this.Validate();
            this.table005_PrinterInfoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);

            //save public
            this.Validate();
            this.table000_CorpInfoBindingSource.EndEdit();
            this.table000_CorpInfoTableAdapter.Update(this.dataSet11_RestaurantSystem.Table000_CorpInfo);
          
            //save tax
            ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table150_ServicingType SET ServiceRate=" + txtTax.Text + " WHERE ServicingCode=-1");
           
            //save trans
            this.Validate();
            this.table200_FinancialRelationBindingSource.EndEdit();
            this.table200_FinancialRelationTableAdapter.Update(dataSet11_RestaurantSystem.Table200_FinancialRelation);
            ToastNotification.Show(this, "تنظیمات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);

            
            
                        
        }

        private void Form11_Configuration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnSave_Click(sender, e);
            }
        }

        private void lblSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            {
                dlg.Title = "Open Image";
                dlg.Filter = "JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    
                    picLogo.Image = new Bitmap(dlg.FileName);

                    
                }
            }
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
            lblSelectImage_Click(sender, e);
        }

    }
}
