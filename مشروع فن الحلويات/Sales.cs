using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Drawing.Printing;

namespace مشروع_فن_الحلويات
{
    public partial class Sales : Form
    {

        int currentInvoiceID = 0;
        string connectionString = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
        public Sales()
        {
            
           
            InitializeComponent();
            LoadCust();

            ScreenFit sf = new ScreenFit(); // إنشاء أداة ضبط الشاشة
            sf.Fit(this);                   // تكبير الشاشة والجداول تلقائياً
        }

        private void Sales_Load(object sender, EventArgs e)

        {
            LoadCust();
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "نقد", "كريمي", "ون كاش", "جيب", "آجل" });
            comboBox1.SelectedIndex = 0; // اختيار "نقد" افتراضياً
            dgvCart.AllowUserToAddRows = false;

            dgvCart.RowHeadersVisible = false;
            dgvSales.RowHeadersVisible = false;

            // التحديد العادي يكون أزرق
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            dgvCart.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvCart.Columns.Clear();

            // 1. زر الحذف أول شيء ليظهر في الطرف مباشرة
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.Name = "DeleteBtn";
            btnDelete.HeaderText = "حذف";
            btnDelete.Text = "❌";
            btnDelete.UseColumnTextForButtonValue = true;
            btnDelete.Width = 45;
            dgvCart.Columns.Add(btnDelete);

            // 2. باقي أعمدة السلة
            dgvCart.Columns.Add("ProductID", "الرقم");
            dgvCart.Columns.Add("ProductName", "اسم الصنف");
            dgvCart.Columns.Add("Price", "السعر");
            dgvCart.Columns.Add("Qty", "الكمية");
            dgvCart.Columns.Add("Total", "الإجمالي");

            // تنسيق الإجمالي بخانتين عشريتين فقط
            dgvCart.Columns["Total"].DefaultCellStyle.Format = "N2";
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSales.Rows[e.RowIndex];

                string id = row.Cells["الرقم"].Value.ToString();
                string name = row.Cells["اسم الصنف"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["السعر"].Value);
                decimal qty = numericUpDown1.Value;
                decimal total = price * qty;

                // إضافة الصف وتعبئة كل عمود باسمه الصحيح
                int rowIndex = dgvCart.Rows.Add();
                dgvCart.Rows[rowIndex].Cells["ProductID"].Value = id;
                dgvCart.Rows[rowIndex].Cells["ProductName"].Value = name;
                dgvCart.Rows[rowIndex].Cells["Price"].Value = price;
                dgvCart.Rows[rowIndex].Cells["Qty"].Value = qty;
                dgvCart.Rows[rowIndex].Cells["Total"].Value = total;

                // تلوين الصف بالأخضر بمجرد إضافته للسلة
                dgvCart.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                dgvCart.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                dgvCart.ClearSelection();

                // إعادة الكمية إلى 1 تلقائياً بعد الإضافة
                numericUpDown1.Value = 1;

                CalculateTotals();
            }
        }
            

                ///////داله الي تحسب الحقول حق المتبقي والخصم
private void CalculateTotals()
        {
            decimal total = 0;

            // 1. جمع عمود الإجمالي في سلة المشتريات
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (!row.IsNewRow && row.Cells["Total"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Total"].Value);
                }
            }

            textTotal.Text = total.ToString("0.00");

            // 2. قراءة الخصم وحساب الصافي النهائي
            decimal discount = 0;
            decimal.TryParse(textDiscount.Text, out discount);

            if (discount > 100) discount = 100; // حماية من إدخال نسبة أكبر من 100%
            decimal net = total - ((total * discount) / 100m); // حساب الخصم كنسبة مئوية (5 تعني 5%)
            if (net < 0) net = 0;
            textNet.Text = net.ToString("0.00");

            // 3. قراءة المبلغ المدفوع وحساب المتبقي للزبون
            decimal paid = 0;
            decimal.TryParse(textPaid.Text, out paid);

            if (comboBox1.Text == "آجل")
            {
                decimal debt = net - paid;
                if (debt < 0) debt = 0;
                textRemaining.Text = debt.ToString("0.00");
            }
            else
            {
                decimal change = paid - net;
                if (change < 0) change = 0;
                textRemaining.Text = change.ToString("0.00");
            }


        }


        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "DeleteBtn")
            {
                if (!dgvCart.Rows[e.RowIndex].IsNewRow)
                {
                    // تلوين الصف بالأحمر عند الضغط على زر الحذف
                    dgvCart.ClearSelection();
                    dgvCart.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Crimson;
                    dgvCart.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;

                    DialogResult result = MessageBox.Show(
                        "هل تريد حذف هذا الصنف من السلة؟",
                        "تأكيد الحذف",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Warning
                    );
                    if (result == DialogResult.OK)
                    {
                        dgvCart.Rows.RemoveAt(e.RowIndex);
                        CalculateTotals();
                    }
                    else
                    {
                        // إذا ضغطتِ Cancel يرجع لونه أخضر كما كان
                        dgvCart.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dgvCart.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }

                }
            }
        }

        
        private void LoadCategory(int categoryId)
        {
            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("sp_GetProductsByCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSales.DataSource = dt;
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
         if (dgvCart.Rows.Count == 0) // التأكد أن السلة ليست فارغة
            {
                MessageBox.Show("السلة فارغة، أضيفي أصناف أولاً.");
                return;
            }

            string payMethod = comboBox1.Text.Trim(); // طريقة الدفع (نقد / كريمي / آجل)
            if (string.IsNullOrEmpty(payMethod)) payMethod = "نقد"; // افتراضي نقد لو فاضي

            decimal net = 0, paid = 0;
            decimal.TryParse(textNet.Text, out net);
            decimal.TryParse(textPaid.Text, out paid);
            decimal rem = net - paid; // المتبقي (الدين)

            string custText = cbCust.Text.Trim();
            bool isSpecificCust = cbCust.SelectedValue != null && custText != "" && custText != "عميل نقدي";

            // لو اختارت "آجل" أو في مبلغ متبقي، لازم تختار اسم عميل
            if ((payMethod == "آجل" || rem > 0) && !isSpecificCust)
            {
                MessageBox.Show("في حالة البيع الآجل أو وجود متبقي، يرجى اختيار اسم العميل أولاً.");
                return;
            }

            // زيادة الدين في قاعدة البيانات لو في متبقي ومختارين عميل محدد
            if (rem > 0 && isSpecificCust)
            {
                int custId = Convert.ToInt32(cbCust.SelectedValue);
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(
                            "UPDATE Customers SET Debt = ISNULL(Debt, 0) + @rem WHERE CustID = @id", con);
                        cmd.Parameters.AddWithValue("@rem", rem);
                        cmd.Parameters.AddWithValue("@id", custId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحديث دين العميل: " + ex.Message);
                    return;
                }
            }
            // ضبط مقاس الورقة على رول الطابعة الحرارية (80mm)
            int w = 280;
            int h = 380 + (dgvCart.Rows.Count * 30);
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Thermal80", w, h);

            // إنشاء نافذة المعاينة بالمقاس الحقيقي
            Form f = new Form();
            f.Text = "معاينة الفاتورة";
            f.Size = new Size(340, 580);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;

            PrintPreviewControl ppc = new PrintPreviewControl();
            ppc.Document = printDocument1;
            ppc.Dock = DockStyle.Fill;
            ppc.Zoom = 1.0;

            Panel pnl = new Panel();
            pnl.Dock = DockStyle.Bottom;
            pnl.Height = 52;
            pnl.BackColor = Color.WhiteSmoke;

            Button btnOk = new Button();
            btnOk.Text = "موافق وطباعة";
            btnOk.BackColor = Color.SeaGreen;
            btnOk.ForeColor = Color.White;
            btnOk.Size = new Size(135, 36);
            btnOk.Location = new Point(175, 8);
            btnOk.Click += (s, ev) => { f.DialogResult = DialogResult.OK; };
            

            Button btnCancel = new Button();
            btnCancel.Text = "إلغاء وتعديل";
            btnCancel.BackColor = Color.Crimson;
            btnCancel.ForeColor = Color.White;
            btnCancel.Size = new Size(135, 36);
            btnCancel.Location = new Point(15, 8);
            btnCancel.Click += (s, ev) => { f.DialogResult = DialogResult.Cancel;  };
            try
            {
                pnl.Controls.Add(btnOk);
                pnl.Controls.Add(btnCancel);
                f.Controls.Add(ppc);
                f.Controls.Add(pnl);
            }
            catch(Exception err) {
                MessageBox.Show(err.Message);
            }
            // إذا ضغط موافق: يقفل المعاينة ويحفظ PDF على سطح المكتب مباشرة
            if (f.ShowDialog() == DialogResult.OK)
            {
              
                try
                {

                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string filePath = System.IO.Path.Combine(desktop, "فاتورة_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                    printDocument1.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    printDocument1.PrinterSettings.PrintToFile = true;
                    printDocument1.PrinterSettings.PrintFileName = filePath;

                    printDocument1.Print();
                    MessageBox.Show("تم حفظ الفاتورة PDF على سطح المكتب");
                }
                catch (Exception err){ 
                    MessageBox.Show("سبب الخطا:"+err.Message);
                }
            }


        }
            
        



        private void buttonCancel_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count > 0)
            {
                DialogResult res = MessageBox.Show("هل تريد إلغاء الفاتورة الحالية وتفريغ السلة؟", "إلغاء العملية", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    dgvCart.Rows.Clear();
                    textDiscount.Text = "0";
                    textPaid.Text = "0";
                    CalculateTotals();
                }
            }
        }

       

        private void button1_Click(object sender, EventArgs e)
        {


            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("sp_GetProductsByCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryID", 1);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSales.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadCategory(2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadCategory(3);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadCategory(4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadCategory(7);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            LoadCategory(8);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT ProductID AS [الرقم], Barcode AS [الباركود], 
                     ProductName AS [اسم الصنف], SellPrice AS [السعر], StockQty AS [الكمية] 
                     FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSales.DataSource = dt;

            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT ProductID AS [الرقم], Barcode AS [الباركود], 
                     ProductName AS [اسم الصنف], SellPrice AS [السعر], StockQty AS [الكمية] 
                     FROM Products 
                     WHERE ProductName LIKE @name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", "%" + textBox2.Text + "%"); // حق البحث الزر علشان يطلع البحث

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSales.DataSource = dt;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT ProductID AS [الرقم], Barcode AS [الباركود], 
                     ProductName AS [اسم الصنف], SellPrice AS [السعر], StockQty AS [الكمية] 
                     FROM Products 
                     WHERE ProductName LIKE @name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", "%" + textBox1.Text + "%"); // حق البحث الزر علشان يطلع البحث

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSales.DataSource = dt;
            }

        }

       

        

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            // إذا كان هناك صف محدد في سلة المشتريات، حدّث كميته وإجماليه فوراً
            if (dgvCart.CurrentRow != null && !dgvCart.CurrentRow.IsNewRow)
            {
                decimal price = Convert.ToDecimal(dgvCart.CurrentRow.Cells["Price"].Value);
                decimal qty = numericUpDown1.Value;

                dgvCart.CurrentRow.Cells["Qty"].Value = qty;
                dgvCart.CurrentRow.Cells["Total"].Value = price * qty;
            }
        }

        private void textTotal_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void textDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void textNet_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void textPaid_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void textRemaining_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            CalculateTotals();
            if (dgvCart.CurrentRow != null)
            {
                dgvCart.Rows.Remove(dgvCart.CurrentRow);
                CalculateTotals();
            }
            else
            {
                MessageBox.Show("يرجى تحديد الصنف المراد حذفه من السلة أولاً.");
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (dgvSales.CurrentRow != null)
            {
                DataGridViewRow row = dgvSales.CurrentRow;
                string id = row.Cells["الرقم"].Value.ToString();
                string name = row.Cells["اسم الصنف"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["السعر"].Value);
                decimal qty = numericUpDown1.Value;
                decimal total = price * qty;

                int rowIndex = dgvCart.Rows.Add();
                dgvCart.Rows[rowIndex].Cells["ProductID"].Value = id;
                dgvCart.Rows[rowIndex].Cells["ProductName"].Value = name;
                dgvCart.Rows[rowIndex].Cells["Price"].Value = price;
                dgvCart.Rows[rowIndex].Cells["Qty"].Value = qty;
                dgvCart.Rows[rowIndex].Cells["Total"].Value = total;
                dgvCart.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;

                numericUpDown1.Value = 1;
                CalculateTotals();
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            
        {
            if (dgvSales.CurrentRow == null)
            {
                MessageBox.Show("حددي الصنف من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvSales.CurrentRow.Cells["الرقم"].Value);
            string name = dgvSales.CurrentRow.Cells["اسم الصنف"].Value.ToString();
            string oldPrice = dgvSales.CurrentRow.Cells["السعر"].Value.ToString();

            // نافذة إدخال السعر الجديد مباشرة بدون الحاجة لأي مكتبة خارجية
            Form prompt = new Form()
            {
                Width = 350,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "تعديل سعر الصنف",
                StartPosition = FormStartPosition.CenterScreen,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 15, Width = 300, Text = $"السعر الجديد للصنف: {name}" };
            TextBox textBox = new TextBox() { Left = 20, Top = 45, Width = 290, Text = oldPrice };
            Button confirmation = new Button() { Text = "حفظ السعر", Left = 110, Width = 100, Top = 85, DialogResult = DialogResult.OK };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            if (prompt.ShowDialog() != DialogResult.OK) return;

            string input = textBox.Text.Trim();
            if (input == "") return;

            if (decimal.TryParse(input, out decimal newPrice) && newPrice >= 0)
            {
                try
                {
                    string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        SqlCommand cmd = new SqlCommand("UPDATE Products SET SellPrice = @p WHERE ProductID = @id", con);
                        cmd.Parameters.AddWithValue("@p", newPrice);
                        cmd.Parameters.AddWithValue("@id", id);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    dgvSales.CurrentRow.Cells["السعر"].Value = newPrice;
                    MessageBox.Show("تم تعديل السعر بنجاح.", "تم التحديث", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى إدخال رقم صحيح للسعر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

        private void textBarcode_KeyDown(object sender, KeyEventArgs e)
        
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string barcode = textBarcode.Text.Trim();
                if (barcode == "") return;

                string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string query = "SELECT ProductID, ProductName, SellPrice FROM Products WHERE Barcode = @b";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@b", barcode);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        int id = Convert.ToInt32(dr["ProductID"]);
                        string name = dr["ProductName"].ToString();
                        decimal price = Convert.ToDecimal(dr["SellPrice"]);
                        decimal qty = 1;

                        bool found = false;
                        foreach (DataGridViewRow row in dgvCart.Rows)
                        {
                            if (row.IsNewRow) continue;

                            // فحص آمن لا ينهار أبداً سواء كان أول عمود رقماً أو اسماً
                            string col0 = row.Cells[0].Value?.ToString() ?? "";
                            string col1 = row.Cells.Count > 1 ? (row.Cells[1].Value?.ToString() ?? "") : "";

                            if (col0 == id.ToString()||  col0 == name || col1 == name)
                    {
                                decimal oldQty = Convert.ToDecimal(row.Cells[2].Value);
                                decimal newQty = oldQty + qty;
                                row.Cells[2].Value = newQty;
                                row.Cells[4].Value = newQty * price;
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            dgvCart.Rows.Add(id, name, qty, price, qty * price);
                        }

                        textBarcode.Clear();
                    }
                    else
                    {
                        MessageBox.Show("هذا الباركود غير مسجل في النظام!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBarcode.SelectAll();
                    }
                }
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // أداة الرسم التي نستخدمها لكتابة النصوص ورسم الخطوط على ورقة الفاتورة
            Graphics g = e.Graphics;
            // تحسين وضوح الخطوط والأشكال عند الطباعة
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // تعريف الخطوط والألوان المستخدمة في الفاتورة
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);    // خط كبير وعريض لاسم المحل
            Font headerFont = new Font("Arial", 11, FontStyle.Bold);    // خط عريض للعناوين المهمة
            Font textFont = new Font("Arial", 10, FontStyle.Regular); // خط عادي للنصوص والأرقام
            Brush black = Brushes.Black;                            // لون الكتابة (أسود)
            Pen linePen = new Pen(Color.Black, 1);                  // قلم لرسم الخطوط الفاصلة بسُمك 1

            // إعداد محاذاة النص من اليمين لليسار (للغة العربية)
            StringFormat sfRight = new StringFormat();
            sfRight.Alignment = StringAlignment.Far;                    // بداية النص من اليمين
            sfRight.FormatFlags = StringFormatFlags.DirectionRightToLeft;

            // إعداد محاذاة النص في المنتصف
            StringFormat sfCenter = new StringFormat();
            sfCenter.Alignment = StringAlignment.Center;                // توسيط النص
            sfCenter.FormatFlags = StringFormatFlags.DirectionRightToLeft;

            // تحديد هوامش الصفحة ونقطة البداية
            int left = 40;                         // هامش اليسار
            int right = e.PageBounds.Width - 40;    // هامش اليمين
            int width = right - left;               // العرض الكلي المتاح للكتابة داخل الهوامش
            int y = 30;                         // المسافة من أعلى الصفحة (كل ما زدنا y ننزل سطر)

            // 1) طباعة ترويسة المحل والتاريخ
            g.DrawString("المتجر فن الحلويات", titleFont, black, new RectangleF(left, y, width, 35), sfCenter);
            y += 38; // النزول 38 بكسل للسطر التالي
            g.DrawString("التاريخ: " + DateTime.Now.ToString("yyyy/MM/dd  hh:mm tt"), textFont, black, new RectangleF(left, y, width, 24), sfRight);
            y += 24;

            // طباعة طريقة الدفع (إذا كانت فارغة نعتبرها "نقد" افتراضياً)
            string payMethod = string.IsNullOrEmpty(comboBox1.Text.Trim()) ? "نقد" : comboBox1.Text.Trim();
            g.DrawString("طريقة الدفع: " + payMethod, headerFont, black, new RectangleF(left, y, width, 24), sfRight);
            y += 24;

            // طباعة اسم العميل فقط إذا تم اختيار عميل (وما يطبع لو فاضي أو "عميل نقدي")
            string custName = cbCust.Text.Trim();
            if (!string.IsNullOrEmpty(custName) && custName != "عميل نقدي")
            {
                g.DrawString("العميل: " + custName, headerFont, black, new RectangleF(left, y, width, 24), sfRight);
                y += 26;
            }

            y += 6;
            g.DrawLine(linePen, left, y, right, y); // رسم خط فاصل أفقي
            y += 8;

            // 2) تقسيم عرض الفاتورة إلى 4 أعمدة بنسب ثابتة حتى لا تتداخل فوق بعض
            int wItem = (int)(width * 0.44);              // 44% من العرض لاسم الصنف
            int wPrice = (int)(width * 0.18);              // 18% من العرض للسعر
            int wQty = (int)(width * 0.16);              // 16% من العرض للكمية
            int wTotal = width - (wItem + wPrice + wQty);  // الباقي (22%) للإجمالي

            // حساب نقطة البداية (X) لكل عمود من اليمين إلى اليسار
            int xItem = right - wItem;  // بداية عمود الصنف
            int xPrice = xItem - wPrice; // بداية عمود السعر
            int xQty = xPrice - wQty;  // بداية عمود الكمية
            int xTotal = left;           // بداية عمود الإجمالي

            // طباعة عناوين الأعمدة في نفس السطر (y)
            g.DrawString("الصنف", headerFont, black, new RectangleF(xItem, y, wItem, 26), sfRight);
            g.DrawString("السعر", headerFont, black, new RectangleF(xPrice, y, wPrice, 26), sfCenter);
            g.DrawString("الكمية", headerFont, black, new RectangleF(xQty, y, wQty, 26), sfCenter);
            g.DrawString("الإجمالي", headerFont, black, new RectangleF(xTotal, y, wTotal, 26), sfCenter);
            y += 28;
            g.DrawLine(linePen, left, y, right, y); // خط فاصل تحت العناوين
            y += 8;

            // 3) حلقة تكرار لقراءة كل صف (صنف) من جدول السلة dgvCart وطباعته
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.IsNewRow) continue; // تجاهل الصف الفارغ الأخير في الجدول

                // قراءة القيم من الأعمدة (0 الرقم، 1 اسم الصنف، 2 السعر، 3 الكمية، 4 الإجمالي)
                string name = row.Cells[1].Value?.ToString() ?? "";
                string price = row.Cells[2].Value?.ToString() ?? "0";
                string qty = row.Cells[3].Value?.ToString() ?? "0";
                string total = row.Cells[4].Value?.ToString() ?? "0";
                // رسم بيانات الصنف داخل نفس المربعات المخصصة لكل عمود
                g.DrawString(name, textFont, black, new RectangleF(xItem, y, wItem, 26), sfRight);
                g.DrawString(price, textFont, black, new RectangleF(xPrice, y, wPrice, 26), sfCenter);
                g.DrawString(qty, textFont, black, new RectangleF(xQty, y, wQty, 26), sfCenter);
                g.DrawString(total, textFont, black, new RectangleF(xTotal, y, wTotal, 26), sfCenter);

                y += 28; // النزول 28 بكسل لطباعة الصنف التالي بمسافة مريحة
            }

            y += 8;
            g.DrawLine(linePen, left, y, right, y); // خط فاصل قبل قسم الإجماليات
            y += 14;

            // 4) تحويل النصوص في مربعات الإجماليات إلى أرقام عشرية (decimal)
            decimal totalVal = 0, discVal = 0, netVal = 0, paidVal = 0, remVal = 0;
            decimal.TryParse(textTotal.Text, out totalVal);
            decimal.TryParse(textDiscount.Text, out discVal);
            decimal.TryParse(textNet.Text, out netVal);
            decimal.TryParse(textPaid.Text, out paidVal);
            decimal.TryParse(textRemaining.Text, out remVal);

            // طباعة إجمالي المشتريات
            g.DrawString("إجمالي المشتريات: " + totalVal.ToString("N2"), textFont, black, new RectangleF(left, y, width, 24), sfRight);
            y += 24;

            // طباعة الخصم فقط إذا كان أكبر من صفر
            if (discVal > 0)
            {
                g.DrawString("الخصم: " + discVal.ToString("N2") + "%", textFont, black, new RectangleF(left, y, width, 24), sfRight);
                y += 24;
            }

            // طباعة الصافي النهائي والمبلغ المدفوع
            g.DrawString("الصافي النهائي: " + netVal.ToString("N2"), headerFont, black, new RectangleF(left, y, width, 26), sfRight);
            y += 26;

            g.DrawString("المبلغ المدفوع: " + paidVal.ToString("N2"), textFont, black, new RectangleF(left, y, width, 24), sfRight);
            y += 24;

            // إذا كان المتبقي أكبر من صفر نطبعه باللون الأحمر ونكتب عليه "(دين)"
            if (remVal > 0)
            {
                g.DrawString("المتبقي (دين): " + remVal.ToString("N2"), headerFont, Brushes.Red, new RectangleF(left, y, width, 26), sfRight);
            }
            else
            {
                g.DrawString("المتبقي: " + remVal.ToString("N2"), textFont, black, new RectangleF(left, y, width, 24), sfRight);
            }

            // رسالة شكر في أسفل الفاتورة
            y += 38;
            g.DrawString("شكراً لتعاملكم معنا", textFont, black, new RectangleF(left, y, width, 24), sfCenter);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "آجل")
            {
                textPaid.Text = "0";
                textPaid.Focus();
            }
            else
            {
                textPaid.Text = textNet.Text;
            }
            CalculateTotals();
        }
        private void LoadCust()
        {
            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT CustID, CustName FROM Customers ORDER BY CustName", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow row = dt.NewRow();
                row["CustID"] = 0;
                row["CustName"] = "عميل نقدي";
                dt.Rows.InsertAt(row, 0);

                cbCust.DataSource = dt;
                cbCust.DisplayMember = "CustName";
                cbCust.ValueMember = "CustID";
            }
        }

        private void cbCust_KeyDown(object sender, KeyEventArgs e)
        {
          
        
            if (e.KeyCode == Keys.Enter)
            {
                string name = cbCust.Text.Trim();
                if (name == "" || name == "عميل نقدي") return;

                // التأكد هل الاسم موجود مسبقاً في القائمة أم جديد
                if (cbCust.FindStringExact(name) == -1)
                {
                    if (MessageBox.Show($"هل تريد حفظ العميل الجديد ({name}) في قاعدة البيانات؟", "حفظ عميل", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            con.Open();
                            SqlCommand cmd = new SqlCommand("INSERT INTO Customers (CustName, Debt) VALUES (@n, 0)", con);
                            cmd.Parameters.AddWithValue("@n", name);
                            cmd.ExecuteNonQuery();
                        }
                        LoadCust();
                        cbCust.Text = name; // إبقاء الاسم مختاراً للفاتورة الحالية
                    }
                }
                e.SuppressKeyPress = true; // لمنع صوت التنبيه عند الضغط على Enter
            }
        }
        void LoadCustBox() // جلب أسماء العملاء لقائمة المبيعات
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT CustID, CustName FROM Customers", connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbCust.DataSource = dt; // ربط القائمة بالجدول
            cbCust.DisplayMember = "CustName"; // الاسم اللي يظهر للمستخدم
            cbCust.ValueMember = "CustID"; // الرقم المخفي للعميل
            cbCust.SelectedIndex = -1; // بدون اختيار في البداية (عميل نقدي)
        }

        private void cbCust_DropDown(object sender, EventArgs e)
        {
            LoadCust();
        }
    }


    }
    
    


