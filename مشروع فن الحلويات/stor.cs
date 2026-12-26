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
    public partial class stor : Form
    {
        public stor()
        {
            InitializeComponent();
        }


        // نص الاتصال بقاعدة البيانات: يحدد اسم السيرفر واسم القاعدة وطريقة الدخول
        string conStr = @"Data Source=MARIEM\SQLEXPRESS;Initial Catalog=FanAlHalawiyatDB;Integrated Security=True;";

        // متغير للتأكد أن الشاشة خلّصت تحميل القوائم قبل ما تبدأ الفلترة
        bool isLoaded = false;

        // دالة لجلب أسماء المخازن من قاعدة البيانات وعرضها في القائمة المنسدلة comboBoxStore
        private void LoadStores()
        {
            // فتح اتصال مؤقت بقاعدة البيانات (يُغلق تلقائياً عند انتهاء الكتلة using)
            using (SqlConnection con = new SqlConnection(conStr))
            {
                // استعلام SQL لجلب رقم المخزن واسمه من جدول Stores
                SqlDataAdapter da = new SqlDataAdapter("SELECT StoreID, StoreName FROM dbo.Stores", con);

                // إنشاء جدول في الذاكرة لتخزين البيانات القادمة من قاعدة البيانات
                DataTable dt = new DataTable();
                da.Fill(dt); // تعبئة الجدول بالبيانات

                // إضافة صف اختياري في البداية لعرض "كل المخازن" برقم 0
                DataRow row = dt.NewRow();
                row["StoreID"] = 0;
                row["StoreName"] = "-- كل المخازن --";
                dt.Rows.InsertAt(row, 0);

                // ربط الجدول بالقائمة المنسدلة comboBoxStore
                comboBoxStore.DataSource = dt;
                comboBoxStore.DisplayMember = "StoreName"; // ما يظهر للمستخدم
                comboBoxStore.ValueMember = "StoreID";     // القيمة المخفية للبحث البرمجي
            }
        }


        private void treeView2_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // التحقق أن المستخدم اختار عنصراً فعلاً، وأن القيمة المخزنة في Tag موجودة
            if (e.Node != null && e.Node.Tag != null)
            {
                // أخذ رقم المخزن المخفي من Tag
                int storeId = Convert.ToInt32(e.Node.Tag);

                // تغيير اختيار القائمة المنسدلة comboBoxStore ليتطابق مع الشجرة
                // (هذا بدوره سيقوم بتشغيل FilterProducts تلقائياً)
                comboBoxStore.SelectedValue = storeId;
            }
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // التأكد أن المستخدم محدد صفاً في الجدول
            if (dgDate.CurrentRow == null)
            {
                MessageBox.Show("الرجاء تحديد صنف للحذف أولاً.");
                return;
            }

            // أخذ رقم الصنف من الصف المحدد
            int productId = Convert.ToInt32(dgDate.CurrentRow.Cells["ProductID"].Value);
            string productName = dgDate.CurrentRow.Cells["ProductName"].Value.ToString();

            // رسالة تأكيد قبل الحذف النهائي
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف الصنف: " + productName + "؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Products WHERE ProductID = @id", con);
                    cmd.Parameters.AddWithValue("@id", productId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("تم حذف الصنف بنجاح.");
                FilterProducts(); // تحديث الجدول بعد الحذف
            }
        }
        // دالة لجلب أسماء التصنيفات من قاعدة البيانات وعرضها في القائمة المنسدلة comboBoxCat
        private void LoadCategories()
        {
            // فتح اتصال مؤقت بقاعدة البيانات
            using (SqlConnection con = new SqlConnection(conStr))
            {
                // استعلام SQL لجلب رقم التصنيف واسمه من جدول Categories
                SqlDataAdapter da = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Categories", con);

                // إنشاء جدول في الذاكرة وتعبئته بالبيانات
                DataTable dt = new DataTable();
                da.Fill(dt);

                // إضافة صف اختياري في البداية لعرض "كل التصنيفات" برقم 0
                DataRow row = dt.NewRow();
                row["CategoryID"] = 0;
                row["CategoryName"] = "-- كل التصنيفات --";
                dt.Rows.InsertAt(row, 0);

                // ربط الجدول بالقائمة المنسدلة comboBoxCat
                comboBoxCat.DataSource = dt;
                comboBoxCat.DisplayMember = "CategoryName"; // الاسم الذي يظهر للمستخدم
                comboBoxCat.ValueMember = "CategoryID";     // الرقم المخفي للفلترة البرمجية
            }
        }
        // دالة الفلترة الشاملة: تجمع بين المخزن والتصنيف ومربع البحث في وقت واحد
        private void FilterProducts()
        {
            // إذا الشاشة لسه ما خلصت تحميل القوائم، اخرج من الدالة لتجنب الأخطاء
            if (!isLoaded) return;

            int storeId = 0; // رقم المخزن المختار (0 يعني الكل)
            int catId = 0;   // رقم التصنيف المختار (0 يعني الكل)

            // قراءة رقم المخزن من comboBoxStore بأمان
            if (comboBoxStore.SelectedValue != null)
                int.TryParse(comboBoxStore.SelectedValue.ToString(), out storeId);

            // قراءة رقم التصنيف من comboBoxCat بأمان
            if (comboBoxCat.SelectedValue != null)
                int.TryParse(comboBoxCat.SelectedValue.ToString(), out catId);

            // قراءة النص المكتوب في مربع البحث
            string search = textBoxSearch.Text.Trim();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                // WHERE 1=1 تسهل إضافة الشروط ديناميكياً باستخدام AND
                string query = "SELECT * FROM dbo.Products WHERE 1=1";
                if (storeId > 0) query += " AND StoreID = @storeId";
                if (catId > 0) query += " AND CategoryID = @catId";
                if (search != "") query += " AND ProductName LIKE @search";

                SqlCommand cmd = new SqlCommand(query, con);
                // تمرير القيم كـ Parameters لحماية قاعدة البيانات من أخطاء النصوص والحقن (SQL Injection)
                if (storeId > 0) cmd.Parameters.AddWithValue("@storeId", storeId);
                if (catId > 0) cmd.Parameters.AddWithValue("@catId", catId);
                if (search != "") cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // عرض النتيجة في الجدول الكبير dgDate وتوزيع الأعمدة
                dgDate.DataSource = dt;
                dgDate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }


        // دالة لتعبئة شجرة المخازن (treeViewStore) على اليمين بأسماء المخازن
        private void LoadStoresTree()
        {
            // مسح أي عناصر قديمة قبل إعادة التعبئة
            treeViewStore.Nodes.Clear();

            // إضافة عقدة رئيسية في الأعلى لعرض "كل المخازن" برقم 0
            TreeNode allNode = new TreeNode("كل المخازن");
            allNode.Tag = 0; // نستخدم Tag لتخزين رقم المخزن بشكل مخفي
            treeViewStore.Nodes.Add(allNode);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT StoreID, StoreName FROM dbo.Stores", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // المرور على كل مخزن وإضافته كعقدة فرعية داخل "كل المخازن"
                foreach (DataRow row in dt.Rows)
                {
                    TreeNode node = new TreeNode(row["StoreName"].ToString());
                    node.Tag = Convert.ToInt32(row["StoreID"]);
                    allNode.Nodes.Add(node);
                }
            }

            // فتح الشجرة تلقائياً حتى تظهر كل المخازن مباشرة
            treeViewStore.ExpandAll();
        }
        private void stor_Load(object sender, EventArgs e)
        {
            try
            {
                // نوقف الفلترة مؤقتاً أثناء تحميل القوائم
                isLoaded = false;

                LoadStores();

                // تحميل المخازن
                LoadStoresTree(); // تعبئة شجرة المخازن على اليمين
                LoadCategories();  // تحميل التصنيفات

                // الآن بعد اكتمال التحميل نسمح للفلترة بالعمل
                isLoaded = true;

                // عرض جميع الأصناف في الجدول
                FilterProducts();
            }
            // إذا حصل أي خطأ أثناء الاتصال أو تحميل البيانات، تظهر رسالة للمستخدم بدل ما يتعطل البرنامج
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
            }

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            // إعادة الفلترة مع كل حرف يُكتب في مربع البحث
            FilterProducts();
        }

        private void comboBoxCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterProducts();
        }

        private void comboBoxStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterProducts();
        }

        private void buttonRefash_Click(object sender, EventArgs e)
        {
            // إعادة تحميل المخازن والتصنيفات والشجرة وتحديث جدول الأصناف
            isLoaded = false;
            LoadStores();
            LoadCategories();
            LoadStoresTree();
            textBoxSearch.Clear();
            isLoaded = true;
            FilterProducts();
        }

        private void buttonCount_Click(object sender, EventArgs e)
        {
            // التأكد أن الجدول يحتوي على بيانات
            if (dgDate.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد أصناف حالياً لعمل الجرد.");
                return;
            }

            int totalItems = 0;      // عدد الأصناف
            int totalQty = 0;        // إجمالي الكمية الموجودة
            int lowStockCount = 0;   // عدد الأصناف التي وصلت للحد الأدنى

            // المرور على كل صف في الجدول لحساب الإحصائيات
            foreach (DataGridViewRow row in dgDate.Rows)
            {
                if (row.IsNewRow) continue;

                totalItems++;

                int qty = 0;
                int minStock = 0;

                if (row.Cells["StockQty"].Value != null)
                    int.TryParse(row.Cells["StockQty"].Value.ToString(), out qty);

                if (dgDate.Columns.Contains("MinStock") && row.Cells["MinStock"].Value != null)
                    int.TryParse(row.Cells["MinStock"].Value.ToString(), out minStock);

                totalQty += qty;

                // إذا كانت الكمية أقل أو تساوي الحد الأدنى نعدّه صنفاً قارباً على النفاد
                if (qty <= minStock)
                    lowStockCount++;
            }

            // عرض نتيجة الجرد في رسالة واضحة
            string report = "ملخص جرد المخزن الحالي:\n\n"
                          + "• عدد الأصناف: " + totalItems + "\n"
                          + "• إجمالي الكميات: " + totalQty + "\n"
                          + "• أصناف قاربت على النفاد: " + lowStockCount;

            MessageBox.Show(report, "تقرير جرد المخزن", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            // التأكد أن المستخدم محدد صفاً في الجدول
            if (dgDate.CurrentRow == null)
            {
                MessageBox.Show("الرجاء تحديد صنف لطباعة الباركود الخاص به.");
                return;
            }

            string productName = dgDate.CurrentRow.Cells["ProductName"].Value.ToString();
            string barcode = dgDate.CurrentRow.Cells["Barcode"].Value.ToString();
            string sellPrice = dgDate.CurrentRow.Cells["SellPrice"].Value.ToString();

            // التحقق أن للصنف باركود مسجل
            if (string.IsNullOrEmpty(barcode) || barcode.Trim() == "")
            {
                MessageBox.Show("هذا الصنف لا يحتوي على رقم باركود.");
                return;
            }

            // عرض بيانات الباركود الجاهزة للطباعة
            MessageBox.Show(
                "بيانات ملصق الباركود:\n\n"
                + "الصنف: " + productName + "\n"
                + "الباركود: " + barcode + "\n"
                + "السعر: " + sellPrice,
                "طباعة الباركود",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {

            // 1. إنشاء نافذة منبثقة لإدخال بيانات الصنف الجديد
            Form popup = new Form();
            popup.Text = "إضافة صنف جديد";
            popup.Size = new Size(390, 400);
            popup.StartPosition = FormStartPosition.CenterParent;
            popup.FormBorderStyle = FormBorderStyle.FixedDialog;
            popup.RightToLeft = RightToLeft.Yes;
            popup.RightToLeftLayout = true;
            popup.MaximizeBox = false;
            popup.MinimizeBox = false;

            // 2. تجهيز حقول الإدخال (اسم الصنف، الباركود الاختياري، التصنيف، المخزن، الأسعار، الكمية)
            Label lblName = new Label() { Text = "اسم الصنف:", Left = 20, Top = 20, Width = 110 };
            TextBox txtName = new TextBox() { Left = 135, Top = 18, Width = 205 };

            Label lblBarcode = new Label() { Text = "الباركود (اختياري):", Left = 20, Top = 60, Width = 110 };
            TextBox txtBarcode = new TextBox() { Left = 135, Top = 58, Width = 205 };

            Label lblCat = new Label() { Text = "التصنيف:", Left = 20, Top = 100, Width = 110 };
            ComboBox cbCat = new ComboBox() { Left = 135, Top = 98, Width = 205, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblStore = new Label() { Text = "المخزن:", Left = 20, Top = 140, Width = 110 };
            ComboBox cbStore = new ComboBox() { Left = 135, Top = 138, Width = 205, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblBuy = new Label() { Text = "سعر الشراء:", Left = 20, Top = 180, Width = 110 };
            TextBox txtBuy = new TextBox() { Left = 135, Top = 178, Width = 205, Text = "0" };

            Label lblSell = new Label() { Text = "سعر البيع:", Left = 20, Top = 220, Width = 110 };
            TextBox txtSell = new TextBox() { Left = 135, Top = 218, Width = 205, Text = "0" };

            Label lblQty = new Label() { Text = "الكمية:", Left = 20, Top = 260, Width = 110 };
            TextBox txtQty = new TextBox() { Left = 135, Top = 258, Width = 205, Text = "0" };

            Button btnSave = new Button() { Text = "حفظ الصنف", Left = 135, Top = 305, Width = 98, Height = 35, BackColor = Color.SeaGreen, ForeColor = Color.White };
            Button btnCancel = new Button() { Text = "إلغاء", Left = 242, Top = 305, Width = 98, Height = 35 };

            // 3. تعبئة قوائم التصنيفات والمخازن من قاعدة البيانات
            using (SqlConnection con = new SqlConnection(conStr))
            {
                // تحميل التصنيفات
                SqlDataAdapter daCat = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Categories", con);
                DataTable dtCat = new DataTable();
                daCat.Fill(dtCat);
                cbCat.DataSource = dtCat;
                cbCat.DisplayMember = "CategoryName"; // الاسم الظاهر للمستخدم
                cbCat.ValueMember = "CategoryID";     // الرقم المخفي الذي يُحفظ في قاعدة البيانات

                // تحميل المخازن
                SqlDataAdapter daStore = new SqlDataAdapter("SELECT StoreID, StoreName FROM dbo.Stores", con);
                DataTable dtStore = new DataTable();
                daStore.Fill(dtStore);
                cbStore.DataSource = dtStore;
                cbStore.DisplayMember = "StoreName";
                cbStore.ValueMember = "StoreID";
            }

            // 4. برمجة زر الإلغاء لإغلاق النافذة بدون حفظ
            btnCancel.Click += (s, ev) => popup.Close();

            // 5. برمجة زر الحفظ لإدخال الصنف في قاعدة البيانات
            btnSave.Click += (s, ev) =>
            {
                // التأكد أن اسم الصنف غير فارغ
                if (txtName.Text.Trim() == "")
                {
                    MessageBox.Show("الرجاء إدخال اسم الصنف أولاً.");
                    return;
                }

                // تحويل الأسعار والكمية من نص إلى أرقام بشكل آمن
                decimal buyPrice = 0, sellPrice = 0;
                int qty = 0;
                decimal.TryParse(txtBuy.Text, out buyPrice);
                decimal.TryParse(txtSell.Text, out sellPrice);
                int.TryParse(txtQty.Text, out qty);

                // أخذ رقم التصنيف والمخزن المختار
                int catId = Convert.ToInt32(cbCat.SelectedValue);
                int storeId = Convert.ToInt32(cbStore.SelectedValue);

                // معالجة الباركود: إذا كان فارغاً نرسل DBNull.Value حتى يُحفظ الصنف بدون باركود بشكل طبيعي
                string barcodeVal = txtBarcode.Text.Trim();
                object barcodeParam = string.IsNullOrEmpty(barcodeVal) ? (object)DBNull.Value : barcodeVal;
                // تنفيذ أمر الإضافة في جدول Products
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string sql = @"INSERT INTO dbo.Products (ProductName, Barcode, BuyPrice, SellPrice, StockQty, StoreID, CategoryID)
                           VALUES (@name, @barcode, @buy, @sell, @qty, @store, @cat)";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@barcode", barcodeParam);
                    cmd.Parameters.AddWithValue("@buy", buyPrice);
                    cmd.Parameters.AddWithValue("@sell", sellPrice);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@store", storeId);
                    cmd.Parameters.AddWithValue("@cat", catId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // إشعار المستخدم وإغلاق النافذة ثم تحديث الجدول تلقائياً
                MessageBox.Show("تم إضافة الصنف الجديد بنجاح.");
                popup.Close();
                FilterProducts();
            };

            // 6. إضافة جميع العناصر إلى النافذة وعرضها
            popup.Controls.AddRange(new Control[] {
        lblName, txtName, lblBarcode, txtBarcode,
        lblCat, cbCat, lblStore, cbStore,
        lblBuy, txtBuy, lblSell, txtSell,
        lblQty, txtQty, btnSave, btnCancel
    });

            popup.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // التأكد أن المستخدم محدد صفاً فعلياً في الجدول وليس الصف الجديد الفارغ
            if (dgDate.CurrentRow == null || dgDate.CurrentRow.IsNewRow)
            {
                MessageBox.Show("الرجاء تحديد صنف لتعديله أولاً.");
                return;
            }

            // 1. قراءة البيانات الحالية للصنف المحدد من الجدول
            DataGridViewRow row = dgDate.CurrentRow;
            int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
            string oldName = row.Cells["ProductName"].Value?.ToString() ?? "";
            string oldBarcode = row.Cells["Barcode"].Value?.ToString() ?? "";
            string oldBuy = row.Cells["BuyPrice"].Value?.ToString() ?? "0";
            string oldSell = row.Cells["SellPrice"].Value?.ToString() ?? "0";
            string oldQty = row.Cells["StockQty"].Value?.ToString() ?? "0";

            int oldCatId = 0, oldStoreId = 0;
            if (dgDate.Columns.Contains("CategoryID") && row.Cells["CategoryID"].Value != null)
                int.TryParse(row.Cells["CategoryID"].Value.ToString(), out oldCatId);
            if (dgDate.Columns.Contains("StoreID") && row.Cells["StoreID"].Value != null)
                int.TryParse(row.Cells["StoreID"].Value.ToString(), out oldStoreId);

            // 2. إنشاء نافذة منبثقة لتعديل بيانات الصنف
            Form popup = new Form();
            popup.Text = "تعديل بيانات الصنف";
            popup.Size = new Size(390, 400);
            popup.StartPosition = FormStartPosition.CenterParent;
            popup.FormBorderStyle = FormBorderStyle.FixedDialog;
            popup.RightToLeft = RightToLeft.Yes;
            popup.RightToLeftLayout = true;
            popup.MaximizeBox = false;
            popup.MinimizeBox = false;

            // 3. تجهيز حقول الإدخال معبأة بالبيانات القديمة
            Label lblName = new Label() { Text = "اسم الصنف:", Left = 20, Top = 20, Width = 110 };
            TextBox txtName = new TextBox() { Left = 135, Top = 18, Width = 205, Text = oldName };

            Label lblBarcode = new Label() { Text = "الباركود (اختياري):", Left = 20, Top = 60, Width = 110 };
            TextBox txtBarcode = new TextBox() { Left = 135, Top = 58, Width = 205, Text = oldBarcode };

            Label lblCat = new Label() { Text = "التصنيف:", Left = 20, Top = 100, Width = 110 };
            ComboBox cbCat = new ComboBox() { Left = 135, Top = 98, Width = 205, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblStore = new Label() { Text = "المخزن:", Left = 20, Top = 140, Width = 110 };
            ComboBox cbStore = new ComboBox() { Left = 135, Top = 138, Width = 205, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblBuy = new Label() { Text = "سعر الشراء:", Left = 20, Top = 180, Width = 110 };
            TextBox txtBuy = new TextBox() { Left = 135, Top = 178, Width = 205, Text = oldBuy };

            Label lblSell = new Label() { Text = "سعر البيع:", Left = 20, Top = 220, Width = 110 };
            TextBox txtSell = new TextBox() { Left = 135, Top = 218, Width = 205, Text = oldSell };

            Label lblQty = new Label() { Text = "الكمية:", Left = 20, Top = 260, Width = 110 };
            TextBox txtQty = new TextBox() { Left = 135, Top = 258, Width = 205, Text = oldQty };

            Button btnSave = new Button() { Text = "حفظ التعديل", Left = 135, Top = 305, Width = 98, Height = 35, BackColor = Color.DarkOrange, ForeColor = Color.White };
            Button btnCancel = new Button() { Text = "إلغاء", Left = 242, Top = 305, Width = 98, Height = 35 };

            // 4. تعبئة قوائم التصنيفات والمخازن وتحديد القيمة القديمة تلقائياً
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter daCat = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Categories", con);
                DataTable dtCat = new DataTable();
                daCat.Fill(dtCat);
                cbCat.DataSource = dtCat;
                cbCat.DisplayMember = "CategoryName";
                cbCat.ValueMember = "CategoryID";
                if (oldCatId > 0) cbCat.SelectedValue = oldCatId;

                SqlDataAdapter daStore = new SqlDataAdapter("SELECT StoreID, StoreName FROM dbo.Stores", con);
                DataTable dtStore = new DataTable();
                daStore.Fill(dtStore);
                cbStore.DataSource = dtStore;
                cbStore.DisplayMember = "StoreName";
                cbStore.ValueMember = "StoreID";
                if (oldStoreId > 0) cbStore.SelectedValue = oldStoreId;
            }

            // 5. زر الإلغاء يغلق النافذة بدون تعديل
            btnCancel.Click += (s, ev) => popup.Close();
            // 6. زر حفظ التعديل يحدث الصنف في قاعدة البيانات
            btnSave.Click += (s, ev) =>
            {
                if (txtName.Text.Trim() == "")
                {
                    MessageBox.Show("الرجاء إدخال اسم الصنف أولاً.");
                    return;
                }

                decimal buyPrice = 0, sellPrice = 0;
                int qty = 0;
                decimal.TryParse(txtBuy.Text, out buyPrice);
                decimal.TryParse(txtSell.Text, out sellPrice);
                int.TryParse(txtQty.Text, out qty);

                int catId = Convert.ToInt32(cbCat.SelectedValue);
                int storeId = Convert.ToInt32(cbStore.SelectedValue);

                // إذا كان الباركود فارغاً نرسل DBNull.Value ليبقى مقبولاً في قاعدة البيانات
                string barcodeVal = txtBarcode.Text.Trim();
                object barcodeParam = string.IsNullOrEmpty(barcodeVal) ? (object)DBNull.Value : barcodeVal;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    string sql = @"UPDATE dbo.Products
                       SET ProductName = @name,
                           Barcode = @barcode,
                           BuyPrice = @buy,
                           SellPrice = @sell,
                           StockQty = @qty,
                           StoreID = @store,
                           CategoryID = @cat
                       WHERE ProductID = @id";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@barcode", barcodeParam);
                    cmd.Parameters.AddWithValue("@buy", buyPrice);
                    cmd.Parameters.AddWithValue("@sell", sellPrice);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@store", storeId);
                    cmd.Parameters.AddWithValue("@cat", catId);
                    cmd.Parameters.AddWithValue("@id", productId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("تم حفظ التعديل بنجاح.");
                popup.Close();
                FilterProducts(); // تحديث الجدول لعرض البيانات المعدلة
            };

            // 7. إضافة جميع العناصر للنافذة وعرضها
            popup.Controls.AddRange(new Control[] {
    lblName, txtName, lblBarcode, txtBarcode,
    lblCat, cbCat, lblStore, cbStore,
    lblBuy, txtBuy, lblSell, txtSell,
    lblQty, txtQty, btnSave, btnCancel
});

            popup.ShowDialog();
        }
    }
}
