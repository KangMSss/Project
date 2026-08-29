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
    public partial class EXEInfoPage : Form
    {
        Boolean selectBol = false;
        int selectNum = 0;
        public EXEInfoPage()
        {
            InitializeComponent();
            SetListPro();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ProSetPage reg = new ProSetPage();
            reg.ShowDialog();

            SetListPro();
        }

        private void exePic_Click(object sender, EventArgs e)
        {
            if (selectBol)
                selectBol = false;
            else
                selectBol = true;

            exePic = EXEInfoPage.exeImage(11, selectBol, exePic);
        }

        public void SetListPro()
        {
            exeList.Items.Clear();
            ListViewItem Litem;
            string[] viewData = new string[10];

            int no = MysqlControl.TrnProSetData();

            for (int i = 0; i < no; i++)
            {
                viewData[0] = UserData.gEXEProSet[i].gTRN_ID.ToString();
                viewData[1] = UserData.gEXEProSet[i].gTRN_Name;
                viewData[2] = EXEInfoPage.exeModeName(UserData.gEXEProSet[i].gTRN_Mode);

                Litem = new ListViewItem(viewData);
                exeList.Items.Add(Litem);
            }
        }

        public static string exeModeName(int num)
        {
            string name = "";
            if (num == 4)
                name = "스포츠 트레이닝";
            else
                name = "퍼스널 트레이닝";

            return name;
        }

        public static string exePosName(int num)
        {
            string name = "";
            if (num == 1)
                name = "상체";
            else if (num == 2)
                name = "하체";
            else if (num == 3)
                name = "상하체";

            return name;
        }

        private void exeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            selList.Items.Clear();
            int num = 0, count = 0;
            ListViewItem Litem;
            string[] viewData = new string[10];

            if (exeList.SelectedItems.Count == 1)
            {
                num = Convert.ToInt32(exeList.SelectedItems[0].SubItems[0].Text);
                count = MysqlControl.TrnProSetNumData(num);

                for (int i = 0; i < count; i++)
                {
                    viewData[0] = UserData.gEXEinfo[UserData.gEXEProSetNum[i].gEXE_NUM].gEXE_No.ToString();
                    viewData[1] = UserData.gEXEinfo[UserData.gEXEProSetNum[i].gEXE_NUM].gEXE_Name;
                    viewData[2] = EXEInfoPage.exePosName(UserData.gEXEinfo[UserData.gEXEProSetNum[i].gEXE_NUM].gEXE_POS);
                    viewData[3] = UserData.gEXEinfo[UserData.gEXEProSetNum[i].gEXE_NUM].gEXE_INFO;

                    Litem = new ListViewItem(viewData);
                    selList.Items.Add(Litem);
                }

                //exePic = EXEInfoPage.exeImage(selextNums, selectBol, exePic);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selList.SelectedItems.Count == 1)
            {
                selectNum = Convert.ToInt32(selList.SelectedItems[0].SubItems[0].Text);
                selectBol = true;
                selectExe.Text = selList.SelectedItems[0].SubItems[1].Text;

                exePic = EXEInfoPage.exeImage(selectNum, selectBol, exePic);
            }
        }

        public static PictureBox exeImage(int num, Boolean bol, PictureBox pic)
        {
            if (num == 1)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_01_1;
                else
                    pic.Image = Properties.Resources.exe_motion_01_2;
            }
            else if (num == 2)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_02_1;
                else
                    pic.Image = Properties.Resources.exe_motion_02_2;
            }
            else if (num == 3)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_03_1;
                else
                    pic.Image = Properties.Resources.exe_motion_03_2;
            }
            else if (num == 4)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_04_1;
                else
                    pic.Image = Properties.Resources.exe_motion_04_2;
            }
            else if (num == 5)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_05_1;
                else
                    pic.Image = Properties.Resources.exe_motion_05_2;
            }
            else if (num == 6)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_06_1;
                else
                    pic.Image = Properties.Resources.exe_motion_06_2;
            }
            else if (num == 7)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_07_1;
                else
                    pic.Image = Properties.Resources.exe_motion_07_2;
            }
            else if (num == 8)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_08_1;
                else
                    pic.Image = Properties.Resources.exe_motion_08_2;
            }
            else if (num == 9)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_09_1;
                else
                    pic.Image = Properties.Resources.exe_motion_09_2;
            }
            else if (num == 10)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_10_1;
                else
                    pic.Image = Properties.Resources.exe_motion_10_2;
            }
            else if (num == 11)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_11_1;
                else
                    pic.Image = Properties.Resources.exe_motion_11_2;
            }
            else if (num == 12)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_12_1;
                else
                    pic.Image = Properties.Resources.exe_motion_12_2;
            }
            else if (num == 13)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_13_1;
                else
                    pic.Image = Properties.Resources.exe_motion_13_2;
            }
            else if (num == 14)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_14_1;
                else
                    pic.Image = Properties.Resources.exe_motion_14_2;
            }
            else if (num == 15)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_15_1;
                else
                    pic.Image = Properties.Resources.exe_motion_15_2;
            }
            else if (num == 16)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_16_1;
                else
                    pic.Image = Properties.Resources.exe_motion_16_2;
            }
            else if (num == 17)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_17_1;
                else
                    pic.Image = Properties.Resources.exe_motion_17_2;
            }
            else if (num == 18)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_18_1;
                else
                    pic.Image = Properties.Resources.exe_motion_18_2;
            }
            else if (num == 19)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_19_1;
                else
                    pic.Image = Properties.Resources.exe_motion_19_2;
            }
            else if (num == 20)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_20_1;
                else
                    pic.Image = Properties.Resources.exe_motion_20_2;
            }
            else if (num == 21)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_21_1;
                else
                    pic.Image = Properties.Resources.exe_motion_21_2;
            }
            else if (num == 22)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_22_1;
                else
                    pic.Image = Properties.Resources.exe_motion_22_2;
            }
            else if (num == 23)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_23_1;
                else
                    pic.Image = Properties.Resources.exe_motion_23_2;
            }
            else if (num == 24)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_24_1;
                else
                    pic.Image = Properties.Resources.exe_motion_24_2;
            }
            else if (num == 25)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_25_1;
                else
                    pic.Image = Properties.Resources.exe_motion_25_2;
            }
            else if (num == 26)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_26_1;
                else
                    pic.Image = Properties.Resources.exe_motion_26_2;
            }
            else if (num == 27)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_27_1;
                else
                    pic.Image = Properties.Resources.exe_motion_27_2;
            }
            else if (num == 28)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_28_1;
                else
                    pic.Image = Properties.Resources.exe_motion_28_2;
            }
            else if (num == 29)
            {
                if (bol)
                    pic.Image = Properties.Resources.exe_motion_29_1;
                else
                    pic.Image = Properties.Resources.exe_motion_29_2;
            }
            return pic;
        }

    }
}
