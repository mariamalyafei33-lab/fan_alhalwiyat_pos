using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace مشروع_فن_الحلويات
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
           Report report = new Report();    
            report.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmPurchases frm = new FrmPurchases();
            frm.Show();
        }

        private void buttonStor_Click(object sender, EventArgs e)
        {
        stor stor = new stor();
            stor.Show();
        }

        private void Sales_Click(object sender, EventArgs e)
        {
            Formbg bg = new Formbg();
            bg.Show();

            Sales sales = new Sales();
            sales.ShowDialog(bg);
            bg.Close();
           



        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void buttonStteing_Click(object sender, EventArgs e)
        {
            MessageBox.Show("jjjjjj");
            Settaing settaing = new Settaing();
            settaing.Show();
        }

       

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("تم صنف جديد");
        }

        private void buttonsa_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();   

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("yyy/MM/dd  hh:mm:ss tt");//هاذه داله تخذ الوقت الحالي
        }
    }
}
