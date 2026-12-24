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
            if (dgvCart.Rows.Count == 0 || (dgvCart.Rows.Count == 1 && dgvCart.Rows[0].IsNewRow))
            {
                MessageBox.Show("سلة المشتريات فارغة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // قراءة الأرقام بأمان حتى لو كانت إشارة السالب في اليمين بسبب اللغة العربية
            decimal.TryParse(textTotal.Text.Replace("-", "").Trim(), out decimal total);
            decimal.TryParse(textDiscount.Text.Replace("-", "").Trim(), out decimal discount);
            decimal.TryParse(textNet.Text.Replace("-", "").Trim(), out decimal net);
            decimal.TryParse(textPaid.Text.Replace("-", "").Trim(), out decimal paid);
            decimal remaining = paid - net;

            string conStr = @"Server=MARIEM\SQLEXPRESS;Database=FanAlHalawiyatDB;Integrated Security=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    // 1. حفظ رأس الفاتورة وجلب رقم الفاتورة الجديد
                    string invQuery = @"INSERT INTO SalesInvoices (TotalAmount, Discount, NetAmount, PaidAmount, RemainingAmount, CustID, PayType) 
                    VALUES (@t, @d, @n, @p, @r, @cid, @pt);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    SqlCommand cmdInv = new SqlCommand(invQuery, con);
                    cmdInv.Parameters.AddWithValue("@t", total);
                    cmdInv.Parameters.AddWithValue("@d", discount);
                    cmdInv.Parameters.AddWithValue("@n", net);
                    cmdInv.Parameters.AddWithValue("@p", paid);
                    cmdInv.Parameters.AddWithValue("@cid", (cbCust.SelectedValue != null && Convert.ToInt32(cbCust.SelectedValue) > 0) ? cbCust.SelectedValue : (object)DBNull.Value);
                    cmdInv.Parameters.AddWithValue("@pt", comboBox1.Text);
                    cmdInv.Parameters.AddWithValue("@r", remaining);


                    currentInvoiceID = Convert.ToInt32(cmdInv.ExecuteScalar());

                    // 2. حفظ تفاصيل كل صنف وتنقيص الكمية من المخزون بأمان
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int.TryParse(row.Cells[0].Value?.ToString(), out int prodId);
                        string prodName = row.Cells[1].Value?.ToString() ?? "";
                        decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal qty);
                        decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal price);
                        decimal.TryParse(row.Cells[4].Value?.ToString(), out decimal subTotal);
                        
                        string detQuery = @"INSERT INTO SalesDetails (InvoiceID, ProductID, ProductName, Quantity, UnitPrice, SubTotal)
                                VALUES (@invId, @pId, @pName, @qty, @price, @sub)";
                        SqlCommand cmdDet = new SqlCommand(detQuery, con);
                        cmdDet.Parameters.AddWithValue("@invId", currentInvoiceID);
                        cmdDet.Parameters.AddWithValue("@pId", prodId);
                        cmdDet.Parameters.AddWithValue("@pName", prodName);
                        cmdDet.Parameters.AddWithValue("@qty", qty);
                        cmdDet.Parameters.AddWithValue("@price", price);
                        cmdDet.Parameters.AddWithValue("@sub", subTotal);
                        cmdDet.ExecuteNonQuery();

                        // تنقيص المخزون
                        SqlCommand cmdStock = new SqlCommand("UPDATE Products SET StockQty = StockQty - @qty WHERE ProductID = @pId", con);
                        cmdStock.Parameters.AddWithValue("@qty", qty);
                        cmdStock.Parameters.AddWithValue("@pId", prodId);
                        cmdStock.ExecuteNonQuery();
                    }
                }

                // 3. إرسال الفاتورة مباشرة للطابعة
                printDocument1.Print();

                MessageBox.Show("تم حفظ الفاتورة رقم #" + currentInvoiceID + " وإرسالها للطباعة بنجاح!", "تم البيع", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. تفريغ السلة والحقول
                dgvCart.Rows.Clear();
                textTotal.Clear();
                textDiscount.Clear();
                textNet.Clear();
                textPaid.Clear();
                textRemaining.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ أو طباعة الفاتورة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            Graphics g = e.Graphics;
            Font titleFont = new Font("Tahoma", 13, FontStyle.Bold);
            Font headerFont = new Font("Tahoma", 8.5f, FontStyle.Bold);
            Font bodyFont = new Font("Tahoma", 8.5f, FontStyle.Regular);
            Brush brush = Brushes.Black;

            int y = 15;
            int width = 280; // عرض ورق الكاشير الحراري 80mm
            StringFormat center = new StringFormat() { Alignment = StringAlignment.Center };
            StringFormat right = new StringFormat() { Alignment = StringAlignment.Far };
            StringFormat left = new StringFormat() { Alignment = StringAlignment.Near };

            // ترويسة الفاتورة
            g.DrawString("متجر فن الحلويات", titleFont, brush, width / 2, y, center);
            y += 28;
            g.DrawString("فاتورة مبيعات رقم: #" + currentInvoiceID, headerFont, brush, width / 2, y, center);
            y += 20;
            g.DrawString("التاريخ: " + DateTime.Now.ToString("yyyy/MM/dd  hh:mm:ss tt"), bodyFont, brush, width / 2, y, center);
            y += 20;
            g.DrawString("طريقة الدفع: " + comboBox1.Text, headerFont, brush, width / 2, y, center);
            y += 22;
            g.DrawLine(Pens.Black, 5, y, width - 5, y);
            y += 8;

            // عناوين الأعمدة بمسافات متباعدة تمنع التداخل نهائياً
            g.DrawString("الصنف", headerFont, brush, width - 8, y, right);
            g.DrawString("الكمية", headerFont, brush, 95, y, right);
            g.DrawString("الإجمالي", headerFont, brush, 8, y, left);
            y += 20;
            g.DrawLine(Pens.Black, 5, y, width - 5, y);
            y += 8;

            // طباعة الأصناف والكميات وإجمالي كل صنف بوضوح
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.IsNewRow) continue;

                // تخطي عمود زر الحذف X إن وجد في أول خلية وقراءة الصنف والكمية والإجمالي بدقة
                int offset = (row.Cells[0].Value?.ToString() == "X" || row.Cells[0].Value?.ToString() == "x") ? 1 : 0;

                string pName = row.Cells.Count > offset + 1 ? (row.Cells[offset + 1].Value?.ToString() ?? "") : "";
                string pQty = row.Cells.Count > offset + 2 ? (row.Cells[offset + 2].Value?.ToString() ?? "1") : "1";
                string pSub = row.Cells.Count > offset + 4 ? (row.Cells[offset + 4].Value?.ToString() ?? "0") : "0";

                // تقصير الاسم الطويل حتى لا يلامس عمود الكمية
                if (pName.Length > 15) pName = pName.Substring(0, 15) + "..";

                g.DrawString(pName, bodyFont, brush, width - 8, y, right);
                g.DrawString(pQty, bodyFont, brush, 95, y, right);
                g.DrawString(pSub, bodyFont, brush, 8, y, left);
                y += 22;
            }

            y += 5;
            g.DrawLine(Pens.Black, 5, y, width - 5, y);
            y += 10;

            // الإجماليات
            string discText = (textDiscount.Text == "") ? "0" : textDiscount.Text;
            string paidText = (textPaid.Text == "") ? "0" : textPaid.Text;

            g.DrawString("الإجمالي: " + textTotal.Text, headerFont, brush, width - 8, y, right); y += 20;
            g.DrawString("الخصم: " + discText + "%", bodyFont, brush, width - 8, y, right); y += 20;
            g.DrawString("الصافي النهائي: " + textNet.Text, headerFont, brush, width - 8, y, right); y += 20;
            g.DrawString("المدفوع: " + paidText, bodyFont, brush, width - 8, y, right); y += 20;

            string remLabel = (comboBox1.Text == "آجل") ? "المتبقي (آجل): " : "المتبقي: ";
            g.DrawString(remLabel + textRemaining.Text, headerFont, brush, width - 8, y, right); y += 28;

            g.DrawString("شكراً لتسوقكم من فن الحلويات!", headerFont, brush, width / 2, y, center);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // نافذة سريعة لتسجيل الأصناف أو الحشوات غير المتوفرة التي يطلبها الزبائن
            Form prompt = new Form()
            {
                Width = 400,
                Height = 190,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "تسجيل صنف غير متوفر (نواقص)",
                StartPosition = FormStartPosition.CenterScreen,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            Label lbl = new Label() { Left = 20, Top = 15, Width = 340, Text = "اكتب اسم الصنف أو الحشوة التي طلبها الزبون:" };
            TextBox txtItem = new TextBox() { Left = 20, Top = 45, Width = 340, Font = new Font("Tahoma", 11) };
            Button btnSave = new Button() { Text = "حفظ الطلب", Left = 140, Width = 110, Top = 90, Height = 35, BackColor = Color.SeaGreen, ForeColor = Color.White };

            btnSave.Click += (s, ev) => { prompt.DialogResult = DialogResult.OK; prompt.Close(); };
            prompt.AcceptButton = btnSave;

            prompt.Controls.Add(lbl);
            prompt.Controls.Add(txtItem);
            prompt.Controls.Add(btnSave);

            if (prompt.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(txtItem.Text.Trim()))
            {
                try
                {
                    //حق الزر القائم الناقصه
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_AddMissingItem", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ItemName", txtItem.Text.Trim());
                        cmd.Parameters.AddWithValue("@Notes", DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("تم تسجيل الصنف في قائمة النواقص بنجاح.", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
    }

    }
    
    


