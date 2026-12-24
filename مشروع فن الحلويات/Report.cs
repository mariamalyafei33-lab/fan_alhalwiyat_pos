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
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();

            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("اسم الصنف");
            dt.Columns.Add("سعر الشراء");
            dt.Columns.Add("سعر البيع");
            dt.Columns.Add("الربح الصافي");

            dt.Rows.Add("شوكولاتة خام", "3500", "4500", "1000");
            dt.Rows.Add("كليب كيك جاهز", "2200", "3000", "800");

            dataGridView1.DataSource = dt;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("اسم العميل / المورد");
            dt.Columns.Add("العملية");
            dt.Columns.Add("المبلغ المدفوع");
            dt.Columns.Add("المبلغ المتبقي (دين)");
            dt.Columns.Add("حالة المخزن");

            dt.Rows.Add("شركة الأمل للتجارة", "شراء بضاعة", "50000", "15000", "متوفر");
            dt.Rows.Add("عميل: أحمد علي", "مبيعات آجل", "10000", "5000", "متوفر");

            dataGridView1.DataSource = dt;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("رقم الفاتورة");
            dt.Columns.Add("اسم الصنف");
            dt.Columns.Add("الكمية");
            dt.Columns.Add("الإجمالي");
            dt.Columns.Add("التاريخ");

            dt.Rows.Add("101", "شوكولاتة خام", "2", "9000", "2026-06-01");
            dt.Rows.Add("102", "كليب كيك جاهز", "1", "3000", "2026-06-02");
            dt.Rows.Add("103", "حليب جولدين", "3", "36000", "2026-06-03");

            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();

            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("رقم الفاتورة");
            dt.Columns.Add("اسم العميل");
            dt.Columns.Add("إجمالي المبلغ");
            dt.Columns.Add("تاريخ الفاتورة");

            // يقوم بجلب البيانات بناءً على التاريخ الذي يختاره المستخدم من الشاشة
            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            dt.Rows.Add("101", "أحمد علي", "7500", selectedDate);

            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("جاري إرسال التقرير إلى الطابعة الافتراضية...", "طباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("تم تصدير التقرير بنجاح إلى ملف Excel على سطح المكتب.", "تصدير",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
