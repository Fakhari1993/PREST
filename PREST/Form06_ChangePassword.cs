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
    public partial class Form06_ChangePassword : Form
    {
        string _position = "-1", _newpass = null, _user = null;

        public Form06_ChangePassword()
        {
            InitializeComponent();
        }

        public Form06_ChangePassword(int position)
        {
            InitializeComponent();
            _position = position.ToString();
        }

        public Form06_ChangePassword(string user)
        {
            InitializeComponent();
            _user = user;
        }

        private void Form06_ChangePassword_Load(object sender, EventArgs e)
        {

        }

        public string newpass
        {
            get
            {
                return (_newpass);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '@')
            {
                MessageBox.Show("شما مجاز به استفاده از کارکتر @ در رمز عبور نمی باشید");
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _newpass = null;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == textBox2.Text)
            {
                if (_user == null)
                    _newpass = _position + "@" + textBox1.Text;
                else
                    _newpass = textBox1.Text;

                this.Close();
            }
            else
            {
                MessageBox.Show("رمز جديد با تکرار آن مغايرت دارد");
                textBox1.SelectAll();
            }
        }
    }
}
