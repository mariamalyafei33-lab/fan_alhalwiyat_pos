using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace مشروع_فن_الحلويات
{
  
    public partial class FrmPurchases : Form
    {
        public static class CurrentSession
        {
            public static string LoggedInUser { get; set; } = "Admin";
        }
        public FrmPurchases()
        {
            InitializeComponent();
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }


        private readonly string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";

        private void FrmPurchases_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgvSuppliers.RightToLeft = RightToLeft.Yes;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuppliers.RowTemplate.Height = 28;
            // اسم المستخدم من شاشة الدخول أو قيمة افتراضية مؤقتة
            string currentUser = string.IsNullOrEmpty(CurrentSession.LoggedInUser) ? "Admin" : CurrentSession.LoggedInUser;
            labelUser.Text = "اسم المستخدم: " + currentUser;
            labelUser.Text = "اسم المستخدم: " + currentUser;

            // تاريخ النظام
            labelDate.Text = "تاريخ النظام: " + DateTime.Now.ToString("yyyy/MM/dd hh:mm tt");

            // حالة الاتصال بقاعدة البيانات
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    labelStaus.Text = "حالة الاتصال: متصل";
                }
            }
            catch
            {
                labelStaus.Text = "حالة الاتصال: غير متصل";
            }
            LoadSuppliers();
        }


    
    private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_GetAllSuppliers", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // غيّر dgvSuppliers إلى اسم جدول الموردين في التصميم
                    dgvSuppliers.DataSource = dt;

                    // غيّر cmbSupplier إلى اسم قائمة "اختر المورد" في التصميم
                    combSupplier.DataSource = dt.Copy();
                    combSupplier.DisplayMember = "SupplierName";
                    combSupplier.ValueMember = "SupplierID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل الموردين:\n" + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddNewSupplier(string supplierName, string phone = null, string address = null)
        {
            if (string.IsNullOrEmpty(supplierName) || string.IsNullOrEmpty(supplierName.Trim()))
            {
                MessageBox.Show("يرجى إدخال اسم المورد أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                using (SqlCommand cmd = new SqlCommand("sp_AddSupplier", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SupplierName", supplierName.Trim());
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone.Trim());
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address.Trim());
                    cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrEmpty(CurrentSession.LoggedInUser) ? "Admin" : CurrentSession.LoggedInUser);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("تمت إضافة المورد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إضافة المورد:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } } }

    

