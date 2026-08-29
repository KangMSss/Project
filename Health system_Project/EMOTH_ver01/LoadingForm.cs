using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace EMOTH_ver01
{
    public partial class LoadingForm : Form
    {
        delegate void TestDelegate(string msg);
        delegate void TestDelegate2();

        public LoadingForm()
        {
            InitializeComponent();

            System.Threading.Thread th1 = new System.Threading.Thread(threading);
            th1.Start();

        }

        private void showTest(string msg)
        {
            lv_Txt1.Text = msg;
        }

        private void formClset()
        {
            this.Close();
        }

        public void threading()
        {
            for (int i = 10; i > 0; i--)
            {
                this.Invoke(new TestDelegate(showTest), i.ToString());
                System.Threading.Thread.Sleep(50);
            }

            this.Invoke(new TestDelegate2(formClset));
        }
    }
}
