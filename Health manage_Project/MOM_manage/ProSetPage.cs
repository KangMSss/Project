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
    public partial class ProSetPage : Form
    {
        int selextNums = 0;
        Boolean selectBol = false;
        public ProSetPage()
        {
            InitializeComponent();
            SetExeList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ListViewItem Litem;
            string[] viewData = new string[10];

            viewData[0] = UserData.gEXEinfo[selextNums].gEXE_No.ToString();
            viewData[1] = UserData.gEXEinfo[selextNums].gEXE_Name;
            viewData[2] = EXEInfoPage.exePosName(UserData.gEXEinfo[selextNums].gEXE_POS);
            viewData[3] = UserData.gEXEinfo[selextNums].gEXE_INFO;

            Litem = new ListViewItem(viewData);
            selList.Items.Add(Litem);
        }
        
        public void SetExeList()
        {
            ListViewItem Litem;
            string[] viewData = new string[10];

            for (int i = 1; i < UserData.EXE_INFO_Count; i++)
            {
                viewData[0] = UserData.gEXEinfo[i].gEXE_No.ToString();
                viewData[1] = UserData.gEXEinfo[i].gEXE_Name;
                viewData[2] = EXEInfoPage.exePosName(UserData.gEXEinfo[i].gEXE_POS);
                viewData[3] = UserData.gEXEinfo[i].gEXE_INFO;

                Litem = new ListViewItem(viewData);
                exeList.Items.Add(Litem);
            }
        }

        private void exeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (exeList.SelectedItems.Count == 1)
            {
                selextNums = Convert.ToInt32(exeList.SelectedItems[0].SubItems[0].Text);
                selectExe.Text = exeList.SelectedItems[0].SubItems[1].Text;
                selectBol = true;

                exePic = EXEInfoPage.exeImage(selextNums, selectBol, exePic);
            }
        }

        private void exePic_Click(object sender, EventArgs e)
        {
            if (selectBol)
                selectBol = false;
            else
                selectBol = true;

            exePic = EXEInfoPage.exeImage(selextNums, selectBol, exePic);
        }

        private void selList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selList.SelectedItems.Count == 1)
            {
                selextNums = Convert.ToInt32(selList.SelectedItems[0].SubItems[0].Text);
                selectExe.Text = selList.SelectedItems[0].SubItems[1].Text;
                selectBol = true;

                exePic = EXEInfoPage.exeImage(selextNums, selectBol, exePic);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selList.SelectedItems.Count == 1)
            {
                selList.SelectedItems[0].Remove();
            }
        }

        private void btnREG_Click(object sender, EventArgs e)
        {
            int trn, no;
            string data;
            string exeName = txtName.Text, str = "";

            no = MysqlControl.exeImageDataCount() + 1;
            
            if (radioButton1.Checked)
                trn = 4;
            else 
                trn = 5;

            if (txtName.Text == "")
            {
                MessageBox.Show("운동 이름을 입력하세요");
                return;
            }

            if (selList.Items.Count == 0)
            {
                MessageBox.Show("운동 자세를 선택하세요");
                return;
            }

            str = "insert into TRN_PRO_SET(TRN_ID ,TRN_PRO_ID ,TRN_PRO_NAME ,REG_DT) VALUE(" + trn + ", " + no + ", '" + exeName + "', NOW());";
            MysqlControl.InsertDB_Data(str);

            for (int i = 0; i < selList.Items.Count; i++)
            {
                data = selList.Items[i].SubItems[0].Text;
                str = "insert into TRN_PRO_NUM(TRN_PRO_ID,PRO_NUM,REG_DT) VALUE(" + no + ", " + data + ", NOW());";
                MysqlControl.InsertDB_Data(str);
            }

            MessageBox.Show("등록 완료");

            this.Close();
        }
    }
}
