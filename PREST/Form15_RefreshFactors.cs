using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class Form15_RefreshFactors : Form
    {
        public Form15_RefreshFactors()
        {
            InitializeComponent();
        }

        private void SaveData()
        {
            this.Validate();
            this.table160_OrderTitleBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
        }

        private void Form15_RefreshFactors_Load(object sender, EventArgs e)
        {
            double indexpv = 0;
            double pv = 0;
            try
            {
                this.table160_OrderTitleTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table160_OrderTitle);

                this.table120_SeatInfoTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table120_SeatInfo);
            }
            catch (Exception er)
            {
            }

            for (int i = 0; i < table120_SeatInfoBindingSource.Count; i++)
            {
                table120_SeatInfoBindingSource.Position = i;

                if (seatActiveCheckBox.Checked)
                    seatActiveCheckBox.Checked = false;
            }

            table120_SeatInfoBindingSource.EndEdit();

            pv = Convert.ToDouble(table160_OrderTitleBindingSource.Count) / 100;

            for (int i = 0; i < table160_OrderTitleBindingSource.Count; i++)
            {
                table160_OrderTitleBindingSource.Position = i;

                indexpv = Math.Round(
                    table160_OrderTitleBindingSource.Count/
                    (table160_OrderTitleBindingSource.Count*pv),0
                    );
                try
                {
                    progressBar1.Value += Convert.ToInt16(indexpv);
                }
                catch (Exception er)
                {
                    if (er.TargetSite.MetadataToken == 100682935)
                        progressBar1.Value = 100;
                }

                if (sumPriceOrderTextBox.Text == "0")
                {
                    table160_OrderTitleBindingSource.RemoveCurrent();
                    i--;
                }
            }
            progressBar1.Value = 100;

            SaveData();

            label1.Text = "مرتب سازی فاکتورها با موفقيت انجام شد.";
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
