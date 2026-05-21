using System;
using System.Windows.Forms;
using System.Globalization; // مكتبة اللغات والتقاويم
using System.Threading;      // مكتبة التحكم في خيوط المعالجة

namespace ProjectDB
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            
            CultureInfo ci = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}