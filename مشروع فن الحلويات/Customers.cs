using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
//using System.Net.Http;

namespace مشروع_فن_الحلويات
{
    public partial class Customers : Form
    {
        int selectedId = 0; // متغير لحفظ رقم العميل المختار من الجدول
        int targetWidth = 0; // العرض النهائي المطلوب للشريط الأحمر حسب نسبة الديون
        SqlConnection con = new SqlConnection(@"Data Source=MARIEM\SQLEXPRESS;Initial Catalog=FanAlHalawiyatDB;Integrated Security=True");
        public Customers()
        {
            InitializeComponent();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
           
            LoadCust();
           
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
            // دالة تنفيذ الضغط على زر إضافة عميل جديد
      
        

        private void btnAddCust_Click(object sender, EventArgs e)
        {

            try // محاولة تنفيذ الكود التالي، وإذا حدث أي خطأ ينتقل إلى catch
            {
                if (textBox1.Text.Trim() == "") // فحص هل خانة اسم العميل فارغة (Trim تحذف المسافات الزائدة)
                {
                    MessageBox.Show("اكتبي اسم العميل أولاً"); // إظهار رسالة تنبيه للمستخدم
                    return; // إيقاف تنفيذ باقي الكود وعدم الحفظ
                }

                SqlCommand cmd = new SqlCommand("sp_InsertCustomer", con); // إنشاء أمر SQL لاستدعاء الإجراء المخزن عبر الاتصال con
                cmd.CommandType = CommandType.StoredProcedure; // تحديد أن نوع الأمر إجراء مخزن وليس جملة SQL عادية

                cmd.Parameters.AddWithValue("@CustName", textBox1.Text.Trim()); // تمرير اسم العميل من مربع النص الأول
                cmd.Parameters.AddWithValue("@Phone", textBox2.Text.Trim()); // تمرير رقم الهاتف من مربع النص الثاني
                cmd.Parameters.AddWithValue("@Address", textBox3.Text.Trim()); // تمرير العنوان من مربع النص الثالث
                cmd.Parameters.AddWithValue("@CreditLimit", numericUpDown1.Value); // تمرير الحد الائتماني من أداة الأرقام

                con.Open(); // فتح الاتصال بقاعدة البيانات
                cmd.ExecuteNonQuery(); // تنفيذ الإجراء المخزن وحفظ البيانات فعلياً في جدول dbo.Customers
                con.Close(); // إغلاق الاتصال بقاعدة البيانات بعد الانتهاء

                MessageBox.Show("تم إضافة العميل بنجاح");
                LoadCust() ;
                // إظهار رسالة تأكيد نجاح العملية

                textBox1.Clear(); // تفريغ خانة اسم العميل
                textBox2.Clear(); // تفريغ خانة رقم الهاتف
                textBox3.Clear(); // تفريغ خانة العنوان
              
                numericUpDown1.Value = 0; // إرجاع قيمة الحد الائتماني إلى صفر
            }
            catch (Exception ex) // التقاط أي خطأ قد يحدث أثناء الاتصال أو الحفظ وتخزين تفاصيله في ex
            {
                if (con.State == ConnectionState.Open) con.Close(); // إغلاق الاتصال إذا بقي مفتوحاً بسبب الخطأ
                MessageBox.Show("حدث خطأ: " + ex.Message); // إظهار رسالة توضح سبب الخطأ الحقيقي
            }

        }
        void LoadCust() // دالة لجلب كل العملاء من قاعدة البيانات وعرضهم في الجدول
        {
            try // محاولة تنفيذ الكود بدون انهيار البرنامج عند وجود خطأ
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT CustID AS 'رقم العميل', CustName AS 'اسم العميل', Phone AS 'رقم الهاتف', Address AS 'العنوان', CreditLimit AS 'الحد الائتماني', Debt AS 'الدين' FROM Customers ORDER BY CustID DESC", con); // جلب بيانات العملاء بأسماء أعمدة عربية مرتبة من الأحدث للأقدم
                DataTable dt = new DataTable(); // إنشاء جدول مؤقت في الذاكرة لتخزين البيانات
                da.Fill(dt); // تعبئة الجدول المؤقت ببيانات العملاء من SQL Server

                dataGridView1.DataSource = dt;
                // عرض البيانات داخل جدول الشاشة (تأكدي من اسم الجدول عندك)
                dataGridView1.DataSource = dt;
                decimal totalDebt = 0; // متغير لجمع ديون كل العملاء
                foreach (DataRow dr in dt.Rows) // المرور على كل عميل في الجدول
                {
                    if (dr["الدين"] != DBNull.Value && dr["الدين"] != null) // التأكد أن الخانة ليست فارغة
                    {
                        totalDebt += Convert.ToDecimal(dr["الدين"]); // إضافة دين العميل للمجموع
                    }
                }

                panlBar.Text = totalDebt.ToString("N2"); // عرض الإجمالي في المربع
                decimal maxDebt = 100000; // أعلى سقف ديون تقارني به
                double percent = (double)(totalDebt / maxDebt); // حساب نسبة الديون
                if (percent > 1) percent = 1; // لا يتجاوز 100%
                if (percent < 0) percent = 0; // لا يقل عن 0%

                targetWidth = (int)(panlBar.Width * percent); // العرض المطلوب للشريط الأحمر
                timer1.Start(); // تشغيل التايمر ليمتلئ الشريط بالتدريج
            }
            catch (Exception ex) // التقاط أي خطأ في الاتصال أو الاستعلام
            {
                MessageBox.Show("خطأ في تحميل جدول العملاء: " + ex.Message); // إظهار سبب الخطأ
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        
            if (e.RowIndex >= 0) // التأكد أن المستخدم ضغط على صف بيانات وليس عنوان العمود
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex]; // أخذ الصف الذي تم الضغط عليه
                selectedId = Convert.ToInt32(row.Cells["رقم العميل"].Value); // حفظ رقم العميل
                textBox1.Text = row.Cells["اسم العميل"].Value.ToString(); // عرض الاسم للتعديل
                textBox2.Text = row.Cells["رقم الهاتف"].Value.ToString(); // عرض الهاتف للتعديل
                textBox3.Text = row.Cells["العنوان"].Value.ToString(); // عرض العنوان للتعديل
                if (row.Cells["الحد الائتماني"].Value != DBNull.Value && row.Cells["الحد الائتماني"].Value != null) // التأكد أن الخانة ليست فارغة
                {
                    numericUpDown1.Value = Convert.ToDecimal(row.Cells["الحد الائتماني"].Value); // عرض الحد الائتماني
                }
                else // إذا كانت الخانة فارغة في قاعدة البيانات
                {
                    numericUpDown1.Value = 0; // ضعي القيمة صفر
                }
            }
        }

        private void buttontadyl_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) // التأكد أن المستخدم اختار عميلاً من الجدول
            {
                MessageBox.Show("يرجى اختيار عميل من الجدول أولاً."); // رسالة تنبيه
                return; // إيقاف التنفيذ
            }

            try // محاولة تنفيذ التعديل بأمان
            {
                SqlCommand cmd = new SqlCommand("UPDATE Customers SET CustName=@name, Phone=@phone, Address=@addr, CreditLimit=@limit WHERE CustID=@id", con); // أمر التعديل
                cmd.Parameters.AddWithValue("@name", textBox1.Text); // الاسم الجديد
                cmd.Parameters.AddWithValue("@phone", textBox2.Text); // الهاتف الجديد
                cmd.Parameters.AddWithValue("@addr", textBox3.Text); // العنوان الجديد
                cmd.Parameters.AddWithValue("@limit", numericUpDown1.Value); // الحد الائتماني الجديد
                cmd.Parameters.AddWithValue("@id", selectedId); // رقم العميل المختار

                if (con.State == ConnectionState.Closed) con.Open(); // فتح الاتصال إذا كان مغلقاً
                cmd.ExecuteNonQuery(); // تنفيذ التعديل في قاعدة البيانات
                con.Close(); // إغلاق الاتصال

                MessageBox.Show("تم تعديل بيانات العميل بنجاح."); // رسالة نجاح
                LoadCust(); // تحديث الجدول فوراً
            }
            catch (Exception ex) // في حال حدوث خطأ
            {
                if (con.State == ConnectionState.Open) con.Close(); // إغلاق الاتصال إن بقي مفتوحاً
                MessageBox.Show("خطأ في التعديل: " + ex.Message); // عرض سبب الخطأ
            }
        }

        private void buttondaalet_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) // التأكد أن المستخدم اختار عميلاً من الجدول
            {
                MessageBox.Show("يرجى اختيار عميل من الجدول للحذف."); // رسالة تنبيه
                return; // إيقاف التنفيذ
            }

            DialogResult res = MessageBox.Show("هل أنت متأكد من حذف هذا العميل؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); // رسالة تأكيد قبل الحذف
            if (res == DialogResult.Yes) // إذا ضغط المستخدم نعم
            {
                try // محاولة تنفيذ الحذف بأمان
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustID=@id", con); // أمر الحذف من قاعدة البيانات
                    cmd.Parameters.AddWithValue("@id", selectedId); // تحديد رقم العميل المطلوب حذفه

                    if (con.State == ConnectionState.Closed) con.Open(); // فتح الاتصال إذا كان مغلقاً
                    cmd.ExecuteNonQuery(); // تنفيذ الحذف
                    con.Close(); // إغلاق الاتصال

                    MessageBox.Show("تم حذف العميل بنجاح."); // رسالة نجاح
                    selectedId = 0; // تصفير رقم العميل المختار
                    textBox1.Clear(); // مسح حقل الاسم
                    textBox2.Clear(); // مسح حقل الهاتف
                    textBox3.Clear(); // مسح حقل العنوان
                    numericUpDown1.Value = 0; // تصفير الحد الائتماني
                    LoadCust(); // تحديث الجدول فوراً
                }
                catch (Exception ex) // في حال حدوث خطأ (مثل ارتباط العميل بفاتورة)
                {
                    if (con.State == ConnectionState.Open) con.Close(); // إغلاق الاتصال إن بقي مفتوحاً
                    MessageBox.Show("لا يمكن الحذف: " + ex.Message); // إظهار سبب الخطأ
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (panlBar.Width < targetWidth) // إذا كان العرض الحالي أقل من المطلوب (زيادة)
            {
                panlBar.Width += 2; // زد العرض تدريجياً
            }
            else if (panlBar.Width > targetWidth) // إذا كان العرض الحالي أكبر من المطلوب (نقصان بعد السداد)
            {
                panlBar.Width -= 2; // أنقص العرض تدريجياً
            }
            else // إذا وصل الشريط إلى النسبة المطلوبة بالضبط
            {
                timer1.Stop(); // أوقف التايمر
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }
    

       
        
    
    

