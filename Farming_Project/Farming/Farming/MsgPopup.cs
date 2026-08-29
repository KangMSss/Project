using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Farming
{
    public partial class MsgPopup : Form
    {
        public MsgPopup()
        {
            InitializeComponent();
        }

        private void MsgPopup_Load(object sender, EventArgs e)
        {
            label.Text = GCLASS.gMsgText;
        }

        private void LV1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
