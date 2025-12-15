using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class Form17_SelectChangeSeat : Form
    {
      public static  string _NewSeatTypeId = null, _NewSeatId = null, _NewSeatName = null;
        string _OldSeatTypeId = null, _OldSeatId = null, _OldSeatName = null;
        int _Dptcd = -1;
        bool _SeatFill = false;
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        public Form17_SelectChangeSeat(int Dptcd)
        {
            InitializeComponent();
            _Dptcd = Dptcd;
        }

        public Form17_SelectChangeSeat(
            int Dptcd, string OldSeatTypeId, string OldSeatId, string OldSeatName)
        {
            InitializeComponent();
            _Dptcd = Dptcd;

            _OldSeatTypeId = OldSeatTypeId;
            _OldSeatId = OldSeatId;
            _OldSeatName = OldSeatName;

            _NewSeatTypeId = OldSeatTypeId;
            _NewSeatId = OldSeatId;
            _NewSeatName = OldSeatName;
        }

        private void SaveData()
        {
            this.Validate();
            this.table110_SeatTypeBindingSource.EndEdit();
            this.table120_SeatInfoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet11_RestaurantSystem);
        }

        private void Form17_SelectChangeSeat_Load(object sender, EventArgs e)
        {
            try
            {
                this.table110_SeatTypeTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table110_SeatType);
                this.table120_SeatInfoTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table120_SeatInfo);
            }
            catch (Exception er)
            {
            }

        }

        public string NewSeatTypeId
        {
            get
            {
                return (_NewSeatTypeId);
            }
        }

        public string NewSeatId
        {
            get
            {
                return (_NewSeatId);
            }
        }

        public string NewSeatName
        {
            get
            {
                return (_NewSeatName);
            }
        }

        public bool SeatFill
        {
            get
            {
                return (_SeatFill);
            }
        }
        public static int idseat;
        
        private void SelectSeat()
        {
            
            _NewSeatTypeId = gridEX2.GetValue(0).ToString();
            _NewSeatId = gridEX2.GetValue(1).ToString();
            _NewSeatName = gridEX2.GetValue(2).ToString();

            if (gridEX2.GetValue(3).ToString() == "True")
            {
                DataTable dtOrder = new DataTable();
                dtOrder = ClDoc.ReturnTable(conRest,
                        @"SELECT count(*) AS count FROM table160_OrderTitle 
                                            WHERE (SanadAutoNo <= 0) AND (SeatId = " + Convert.ToInt16(gridEX2.GetValue("SeatNo").ToString()) + ") AND (IsClosed = 0) AND (IsCancel = 0) AND (StausPay = 0)");
                if (Convert.ToInt16(dtOrder.Rows[0]["count"].ToString()) > 0)
                {

                    _SeatFill = true;
                    idseat = Convert.ToInt32(gridEX2.GetValue("SeatNo").ToString());
                    this.Close();
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show("سفارش این میز تسویه شده است .آیا مایل به ثبت سفارش جدید هستید؟", "اخطار", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table120_SeatInfo SET SeatPay=0,SeatActive=0 WHERE SeatNo=" +
                            Convert.ToInt16(gridEX2.GetValue("SeatNo").ToString()));
                        this.Close();
                    }
                    else if (dialogResult == DialogResult.No)
                    {

                    }
                }
            }
            else
                this.Close();

        }

        private void gridEX2_MouseClick(object sender, MouseEventArgs e)
        {
            if (gridEX2.HitTest(e.X, e.Y) == Janus.Windows.GridEX.GridArea.Cell ||
                gridEX2.HitTest(e.X, e.Y) == Janus.Windows.GridEX.GridArea.CardCaption ||
                gridEX2.HitTest(e.X, e.Y) == Janus.Windows.GridEX.GridArea.CardColumnHeader)
            { 
                SelectSeat();
            }
        }

    }
}
