using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace مشروع_فن_الحلويات
{
    public partial class log : Form
    {
        private static log instance;
        private  log ()
        {
            InitializeComponent();
        }
        public static log GetInstance()
        {
            if(instance == null || instance.IsDisposed)
            {
                instance = new log ();
            }
            return instance;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
          
        }

        private void textBox_pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
        }

        private void textBox_user_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void log_Load(object sender, EventArgs e)
        {
            /*
            if (!string.IsNullOrEmpty(Properties.Settings.Default.SavedUser))
            {
                textBox_user.Text = Properties.Settings.Default.SavedUser;
                textBox_pass.Text = Properties.Settings.Default.SavedPass;
                checkBox_save.Checked = true;
            }
            */
        }

        private void textBox_user_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox_user_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                textBox_user.BackColor = System.Drawing.Color.Red;
                errorProvider1.SetError(textBox_user, "خطاء ممنوع كتابه الارقام ");
              
            }
            else
            

            {
               
                textBox_user.BackColor=System.Drawing.Color.Green;
                errorProvider1.SetError(textBox_user, "");
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (textBox_pass.PasswordChar == '*')
            {
                textBox_pass.PasswordChar = '\0';
            }
            else
            {
                textBox_pass.PasswordChar = '*';
            }
        }

        private void textBox_user_Leave(object sender, EventArgs e)
        {
            textBox_user.BackColor=System.Drawing.Color.White;
        }

        private void textBox_pass_Leave(object sender, EventArgs e)
        {
           textBox_pass.BackColor=System.Drawing.Color.White;   
    }

        private void textBox_pass_TextChanged_1(object sender, EventArgs e)
        {
            if (textBox_pass.Text.Length < 6)
            {
                textBox_pass.BackColor = System.Drawing.Color.Red;
                errorProvider1.SetError(textBox_pass, "كلمه المرور ضعيفه جدآيرجى كتابه اكثر من6 خانات");
            }
            else
            {
                textBox_pass.BackColor = System.Drawing.Color.Green;
                errorProvider1.SetError(textBox_pass, "");
            }
        }

        private void button_login_Click(object sender, EventArgs e)
             
        {
            if (string.IsNullOrEmpty(textBox_user.Text))
            {
                MessageBox.Show("انتبه", "يرجى ملء جميع البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (checkBox_save.Checked)
            {
                Properties.Settings.Default.SavedUser = textBox_user.Text;
                Properties.Settings.Default.SavedPass = textBox_pass.Text;
                Properties.Settings.Default.Save();

            }
            else
            {
                Properties.Settings.Default.SavedUser = "";
                Properties.Settings.Default.SavedPass = "";
                Properties.Settings.Default.Save();

                MessageBox.Show("تم حفظ الاسم وكلمه بنجاح في الذكره:"
                    + Properties.Settings.Default.SavedUser + Properties.Settings.Default.SavedPass);
              

            }

            Home home1 = new Home();
               home1.Show();
            this.Hide();

            foreach (Form form in Application.OpenForms)
            {
                if(form.Name == "Form1")
                {
                    form.Hide();
                    break;
                }
                
            }


        }

        private void button_exit_Click(object sender, EventArgs e)
        {
            
        }
    }
    }
