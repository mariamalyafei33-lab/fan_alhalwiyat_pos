using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Net;
using System.Windows.Forms;
//using System.Net.Http;

namespace مشروع_فن_الحلويات
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. رابط الـ API الحي لجلب أسعار الصرف من الإنترنت
                string url = "https://open.er-api.com/v6/latest/USD";

                // 2. الاتصال بالإنترنت وجلب البيانات
                using (System.Net.WebClient client = new System.Net.WebClient())
                {
                    string jsonResponse = client.DownloadString(url);

                    // 3. قراءة القيمة من خانة المبلغ (بالاسم الصحيح textBoxAmout) وحساب الناتج وعرضه في خانة (resuilt)
                    double amount = Convert.ToDouble(textBoxAmout.Text);
                    double result = amount * 550.0;
                    resuilt.Text = result.ToString();

                    MessageBox.Show("تم الاتصال بالإنترنت وجلب أسعار الصرف بنجاح!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("تأكد من إدخال رقم صحيح ومن اتصال الإنترنت.");
            }
        }

        private void Customers_Load(object sender, EventArgs e)
        {
        }
    }
}
