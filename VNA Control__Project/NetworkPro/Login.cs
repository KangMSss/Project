using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkPro
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
            if(textBox_FileName.Text == GlobalClass.g_sPassword)
            {
                GlobalClass.g_bLoginCheck = true;
                MessageBox.Show("Login Success");
                this.Close();
            }
            else
            {
                GlobalClass.g_bLoginCheck = false;
                MessageBox.Show("Check your password");
            }
        }
    }
}
