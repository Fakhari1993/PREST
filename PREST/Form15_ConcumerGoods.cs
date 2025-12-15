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
    public partial class Form15_ConcumerGoods : Form
    {
        string user = null;
        int Dptcd = -1;
        Int64 IdHeader = -1;
        double OutputQty = 0;

        public Form15_ConcumerGoods(string _user, int _Dptcd)
        {
            InitializeComponent();
            Dptcd = _Dptcd;
            user = _user;
        }
        public Form15_ConcumerGoods()
        {
            InitializeComponent();
        }

        private void Form15_ConcumerGoods_Load(object sender, EventArgs e)
        {
            ToastNotification.ToastBackColor = Color.Aquamarine;
            ToastNotification.ToastForeColor = Color.Black;
            
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));

            //this.WindowState = FormWindowState.Maximized;

            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;

            faDatePickerStrip1.FADatePicker.Text = "1388/01/01";
            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            this.view610_ConcumerMaterialTableAdapter.FillByDpDate(
                    this.dataSet12_RestaurantReports.View610_ConcumerMaterial,
                    faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text,
                    (short)Dptcd);

            this.view610_ConcumerMaterialGroupedGoodTableAdapter.FillByGroupedGood(
                this.dataSet12_RestaurantReports.View610_ConcumerMaterialGroupedGood,
                faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text,
                    (short)Dptcd);
        }

        private void printToolStripButton_Click(object sender, EventArgs e)
        {
            pageSetupDialog1.ShowDialog();
            printPreviewDialog1.ShowDialog();
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            if (view610_ConcumerMaterialBindingSource.Count > 0)
            {
                UpdateTransactionHeader();

                IdHeader =
                    (long)table550_TransactionOfGoodsDataGridView.Rows[0].Cells[0].Value;

                UpdateTransactionANDOrderDetails();

                MessageBox.Show("کالای مصرفی مشروح در گردش کالای انبار به شماره " +
                    IdHeader.ToString() + " ثبت شد");

                this.view610_ConcumerMaterialTableAdapter.FillByDpDate(
                        this.dataSet12_RestaurantReports.View610_ConcumerMaterial,
                        faDatePickerStrip1.FADatePicker.Text,
                        faDatePickerStrip2.FADatePicker.Text,
                        (short)Dptcd);

                this.view610_ConcumerMaterialGroupedGoodTableAdapter.FillByGroupedGood(
                    this.dataSet12_RestaurantReports.View610_ConcumerMaterialGroupedGood,
                    faDatePickerStrip1.FADatePicker.Text,
                        faDatePickerStrip2.FADatePicker.Text,
                        (short)Dptcd);

                ToastNotification.Show(this, "تنظیمات با موفقیت ذخیره شد", 3000, eToastPosition.MiddleCenter);
            }
        }

        private void UpdateTransactionANDOrderDetails()
        {
            SqlCommand cmdc = new SqlCommand();

            cmdc.Connection = new SqlConnection(
                Properties.Settings.Default.FunComplexDBConnectionString);

            SqlCommandBuilder cb = new SqlCommandBuilder();

            cmdc.Connection.Open();
            for (int i = 0; i < view610_ConcumerMaterialGroupedGoodBindingSource.Count; i++)
            {
                gridEX1.Row = i;
                OutputQty = Math.Round(Convert.ToDouble(gridEX1.GetValue(5)), 2);
                cmdc.CommandText = "INSERT INTO Table555_TransactionDetails (" +
                    "TransactionIdHeader,GoodsCode,GoodsUnit,InputQty,OutputQty," +
                    "UnitPrice,TotalPrice,LastDateTime," +
                    "LastUser,AccountinConfirm) " +
                    "VALUES (" + IdHeader + ",'" + gridEX1.GetValue(0).ToString() + "','" +
                    gridEX1.GetValue(4).ToString() + "',0," + 
                    OutputQty.ToString() +
                    "," + gridEX1.GetValue(3).ToString() + ",0,'" +
                    DateTime.Now.ToString() + "','" + user + "',1)";

                cmdc.CommandType = CommandType.Text;
                cmdc.ExecuteNonQuery();
            }

            cmdc.CommandText =
                   "Update Table170_OrderDetail Set RegMaterial = 1" +
                   " Where(OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text +
                   "' AND '" + faDatePickerStrip2.FADatePicker.Text +
                   "') AND (DepartmentCode = " + Dptcd.ToString() + ")";

            cmdc.CommandType = CommandType.Text;
            cmdc.ExecuteNonQuery();

            cmdc.Connection.Close();
        }

        private void UpdateTransactionHeader()
        {
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[1].Value =
                0;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[2].Value =
                0;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[3].Value =
                FarsiLibrary.Utils.PersianDate.Now.ToString("0000/00/00");
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[7].Value =
                -1;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[8].Value =
                -1;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[10].Value =
               "کالای مصرفی از تاریخ " + faDatePickerStrip1.FADatePicker.Text +
               " تا تاریخ " + faDatePickerStrip2.FADatePicker.Text + " واحد " +
               Dptcd.ToString();
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[11].Value =
                DateTime.Now.ToString();
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[12].Value =
                user;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[13].Value =
                0;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[14].Value =
                1;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[15].Value =
                -1;
            this.table550_TransactionOfGoodsDataGridView.Rows[0].Cells[16].Value =
                Dptcd;

            try
            {
                this.Validate();
                this.table550_TransactionOfGoodsBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dataSet12_RestaurantReports);
            }
            catch (Exception er)
            {
            }
        }
    }
}
