using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



using System.Drawing;
using System.Windows.Forms;

namespace مشروع_فن_الحلويات
{
    // كلاس خفيف لضبط الشاشة وتكبير العناصر والجداول تلقائياً
    public class ScreenFit
    {
        private Dictionary<Control, Rectangle> oldBox = new Dictionary<Control, Rectangle>(); // يحفظ مكان وحجم كل عنصر
        private Dictionary<Control, float> oldFont = new Dictionary<Control, float>();        // يحفظ حجم خط كل عنصر
        private Size oldSize; // يحفظ المقاس المرجعي للشاشة
        private Form page;    // يشير للشاشة الحالية

        // دالة التشغيل الخفيفة: نمرر لها الشاشة فقط (والمقاس الافتراضي جاهز)
        // دالة تضبط العرض والارتفاع تلقائياً على حد الأزرار والجداول فتأخذ العرض الكامل للشاشة
        public void Fit(Form f)
        {
            page = f; // ربط المتغير بالشاشة الحالية
            SaveAll(page); // حفظ مقاسات وخطوط جميع العناصر

            int maxW = 0; // يحفظ أبعد نقطة في اليمين (عند لوحة الأزرار)
            int maxH = 0; // يحفظ أبعد نقطة في الأسفل
            foreach (Control c in page.Controls)
            {
                // نستثني الشريط العلوي الطويل حتى يقيس العرض على حد الأزرار اليمينية بالضبط
                if (c.Height > 80 && c.Right > maxW) maxW = c.Right;
                if (c.Bottom > maxH) maxH = c.Bottom;
            }

            oldSize = new Size(maxW, maxH); // اعتماد الحد الفعلي للأزرار والجداول كمقاس مرجعي
            page.Resize += Page_Resize; // ربط حدث التكبير
            page.WindowState = FormWindowState.Maximized; // فتح الشاشة ممتلئة تلقائياً
        }

        // دالة تحفظ المقاسات الأصلية وتوحد ارتكاز العناصر
        private void SaveAll(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left; // منع قصّ الأزرار عند التمدد
                oldBox[c] = c.Bounds;       // حفظ الإحداثيات والأبعاد
                oldFont[c] = c.Font.Size;   // حفظ حجم الخط

                if (c.HasChildren) SaveAll(c); // حفظ العناصر الداخلية إن وُجدت
            }
        }

        // حدث يعمل تلقائياً عند تكبير الشاشة
        private void Page_Resize(object sender, EventArgs e)
        {
            if (oldSize.Width == 0 || oldSize.Height == 0) return;

            float rx = (float)page.ClientSize.Width/ oldSize.Width;   // نسبة تكبير العرض
            float ry = (float)page.ClientSize.Height / oldSize.Height; // نسبة تكبير الارتفاع

            ResizeAll(page, rx, ry); // تطبيق التكبير على الكل
        }

        // دالة تكبّر العناصر والخطوط والجداول بنفس النسبة
        private void ResizeAll(Control parent, float rx, float ry)
        {
            foreach (Control c in parent.Controls)
            {
                if (oldBox.ContainsKey(c))
                {
                    Rectangle r = oldBox[c];
                    c.SetBounds((int)(r.X * rx), (int)(r.Y * ry), (int)(r.Width * rx), (int)(r.Height * ry)); // تمديد العنصر

                    float newFont = oldFont[c] * Math.Min(rx, ry); // حساب حجم الخط الجديد
                    if (newFont > 1)
                        c.Font = new Font(c.Font.FontFamily, newFont, c.Font.Style); // تكبير الخط

                    // توضيح الجداول وتعبئة عرضها وتكبير صفوفها تلقائياً
                    // تعديل عام لكل الجداول (لإبقاء جدول الأصناف مضبوطاً كما هو)
                    if (c is DataGridView dgv)
                    {
                        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // ملء عرض الجدول
                        dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True; // التفاف النص الطويل
                        dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // ضبط ارتفاع الصف تلقائياً

                        // هنا التعديل الخاص بجدول سلة المشتريات فقط (dgvCart) دون المساس بجدول الأصناف
                        if (dgv.Name == "dgvCart")
                        {
                            dgv.RowHeadersVisible = false; // إخفاء الهامش الرمادي الجانبي للسلة لتوسيع الأعمدة
                            float cartFont = newFont * 0.85f; // تصغير خط السلة قليلاً لتظهر كل الأرقام كاملة
                            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font.FontFamily, cartFont, FontStyle.Bold);
                            dgv.DefaultCellStyle.Font = new Font(dgv.Font.FontFamily, cartFont, FontStyle.Regular);

                            // توزيع عرض أعمدة سلة المشتريات فقط
                            foreach (DataGridViewColumn col in dgv.Columns)
                            {
                                if (col.HeaderText.Contains("اسم")) col.FillWeight = 165; // توسيع اسم الصنف
                                else if (col.HeaderText.Contains("حذف") || col.HeaderText.Contains("الرقم")) col.FillWeight = 40; // تصغير حذف والرقم
                                else if (col.HeaderText.Contains("الكمية")) col.FillWeight = 55; // تصغير الكمية
                                else col.FillWeight = 95; // توسيع السعر والإجمالي ليظهر الرقم كاملاً
                            }
                        }
                        else
                        {
                            // إبقاء جدول الأصناف كما هو تماماً
                            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font.FontFamily, newFont, FontStyle.Bold);
                            dgv.DefaultCellStyle.Font = new Font(dgv.Font.FontFamily, newFont, FontStyle.Regular);
                        }
                    }
                }

                if (c.HasChildren) ResizeAll(c, rx, ry);
            }
        }
    }
}