using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MOM_manage
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void DoubleBuffer()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            if (txtID.Text.ToString() == "admin" && txtPWD.Text.ToString() == "1234")
            {
                UserData.LoginCheck = true;
                this.Close();
            }
            else
                MessageBox.Show("아이디, 비밀번호를 확인하세요");
        }

        private void LoginPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }
    }
}
