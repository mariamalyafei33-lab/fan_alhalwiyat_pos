using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace مشروع_فن_الحلويات
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Home());


            Form1 form = new Form1();
            form.Show();
            log login = log.GetInstance();
            login.Show(form);


            Application.Run(form);




        }
    }
}
