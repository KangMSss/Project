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
    public partial class NodeDelete : Form
    {
        public static int nSelectNode = 0;

        public NodeDelete()
        {
            InitializeComponent();
        }

        private void NodeDelete_Load(object sender, EventArgs e)
        {
            if (GCLASS.gNodeDelete == CONST.MSG.SNSR_NODE_REG)
            {
                label.Text = "선택하신 센서노드와 연결된 장비가\n삭제됩니다.\n삭제 하시겠습니까?";
            }
            else
            {
                label.Text = "선택하신 제어노드와 연결된 장비가\n삭제됩니다.\n삭제 하시겠습니까?";
            }
        }

        private void LV1_Click(object sender, EventArgs e)
        {
            GCLASS.gDeleteSelect = true;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            GCLASS.gDeleteSelect = false;
            this.Close();
        }
    }
}
