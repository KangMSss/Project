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
    public partial class MainPage : Form
    {
        string nUserID = "0";
        int nStartNo = 0, nEndNo = 0;
        Boolean ChartView = false;

        public MainPage()
        {
            InitializeComponent();
            MysqlControl.DBopen();
            
            Login();
            DoubleBuffer();
            UserData.SerchCheck = false;
            MysqlControl.exeImageDataSet();
        }

        private void DoubleBuffer()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();

            chart.Series[0].LegendText = "스피드";
            chart.Series[1].LegendText = "파워";

            chart.Series[0].Color = Color.Firebrick;
            chart.Series[1].Color = Color.RoyalBlue;
        }

        public void Login()
        {
            LoginPage Logins = new LoginPage();
            Logins.ShowDialog();

            if (UserData.LoginCheck)
            {
                btnLogin.Text = "로그아웃";
                UserData.ID_Count = 0;
                UserIDListSet();
            }
        }

        public void UserIDListSet()
        {
            MysqlControl.selectUserName();
            ListViewItem Litem;
            string[] viewData = new string[2];

            for (int i = 0; i < UserData.ID_Count; i++)
            {
                viewData[0] = UserData.gUserData[i].gUserName;
                viewData[1] = UserData.gUserData[i].gUserID;
                Litem = new ListViewItem(viewData);
                listID.Items.Add(Litem);
            }
        }

        //로그인 화면 호출, 로그인 아닐시
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!UserData.LoginCheck)
            {
                LoginPage Logins = new LoginPage();
                Logins.ShowDialog();
            }
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            Join joins = new Join();
            joins.ShowDialog();

            ListClear(0);
            UserIDListSet();
        }

        private void listID_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListViewItem Litem;
            string[] viewData = new string[2];

            if (listID.SelectedItems.Count == 1)
            {
                ListClear(1);
                MysqlControl.selectUserDate(listID.SelectedItems[0].SubItems[1].Text);
                lvName.Text = listID.SelectedItems[0].SubItems[0].Text;
                nUserID = listID.SelectedItems[0].SubItems[1].Text;
                
                if (MysqlControl.CountExeData(listID.SelectedItems[0].SubItems[1].Text))
                {
                    for (int i = 0; i < UserData.DATE_Count; i++)
                    {
                        viewData[0] = UserData.gUSerExeDate[i].gUserDate;
                        Litem = new ListViewItem(viewData);
                        listDate.Items.Add(Litem);
                    }
                }
            }
        }

        private void listDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListViewItem Litem;
            string[] viewData = new string[10];
            int no = 0,set = 0, allPower = 0, mode = 0;
            double adllSpeed = 0.0;
            Boolean showData = false;

            if (listDate.SelectedItems.Count == 1)
            {
                ListClear(2);
                MysqlControl.selectUserEXE(nUserID, listDate.SelectedItems[0].SubItems[0].Text);
                ChartView = true;

                for (int i = 0; i < UserData.EXE_Count; i++)
                {
                    if (set != UserData.gExeData[i].gSetNo || mode != UserData.gExeData[i].gMode || UserData.gExeData[i].gRepNo == 1)
                    {
                        if (showData)
                        {
                            viewData[3] = UserData.gExeData[i-1].gRepNo.ToString();   //세트별 반복횟수
                            viewData[5] = (adllSpeed / UserData.gExeData[i - 1].gRepNo).ToString("N1");   //평균 스피드
                            viewData[6] = (allPower / UserData.gExeData[i - 1].gRepNo).ToString();   //평균 파워
                            UserData.gTrnPosNo[no].gEndNo = (i - 1).ToString();

                            Litem = new ListViewItem(viewData);
                            listExe.Items.Add(Litem);
                            showData = false;
                            allPower = 0;
                            adllSpeed = 0.0;
                        }

                        set = UserData.gExeData[i].gSetNo;
                        mode = UserData.gExeData[i].gMode;
                        no++;

                        UserData.gTrnPosNo[no].gStratNo = i.ToString();
                        viewData[0] = no.ToString();    //리스트의 표시 순서
                        viewData[1] = UserExeModeString(UserData.gExeData[i].gMode);    //운동 모드
                        viewData[2] = UserData.gExeData[i].gSetNo.ToString();   //세트수
                        viewData[4] = UserData.gExeData[i].gWeight.ToString();  //반복 횟수
                        viewData[7] = UserData.gExeData[i].gDateTime;   //운동 시작 일자
                        showData = true;
                    }

                    allPower += UserData.gExeData[i].gPower;
                    adllSpeed += UserData.gExeData[i].gSpeed;
                }
            }
        }

        private void listExe_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectNum = 0;
            if (listExe.SelectedItems.Count == 1)
            {
                selectNum = Convert.ToInt32(listExe.SelectedItems[0].SubItems[0].Text);
                nStartNo = Convert.ToInt32(UserData.gTrnPosNo[selectNum].gStratNo);
                nEndNo = Convert.ToInt32(UserData.gTrnPosNo[selectNum].gEndNo);

                ChartSet("스피드", "파워", 0);
                ChartDataView(0, nStartNo, nEndNo);
            }
        }

        public string UserExeModeString(int mode)
        {
            string rtn = "";

            if (mode == 1)
                rtn = "파워";
            else if (mode == 2)
                rtn = "스피드";
            else if (mode == 3)
                rtn = "시간";
            else if (mode == 4)
                rtn = "스포츠";
            else if (mode == 5)
                rtn = "퍼스널";
            else if (mode == 6)
                rtn = "전문가";
            else if (mode == 8)
                rtn = "프리";

            return rtn;
        }

        public void ListClear(int clears)
        {
            if (clears == 1)
            {
                UserData.EXE_Count = 0;
                UserData.DATE_Count = 0;
                listExe.Items.Clear();
                listDate.Items.Clear();
                ChartView = false;
            }
            else if (clears == 2)
            {
                UserData.EXE_Count = 0;
                listExe.Items.Clear();
                ChartView = false;
            }
            else
            {
                UserData.ID_Count = 0;
                UserData.EXE_Count = 0;
                UserData.DATE_Count = 0;
                listExe.Items.Clear();
                listDate.Items.Clear();
                listID.Items.Clear();
                ChartView = false;
            }
        }

        public void ChartSet(string Ltxt1, string Ltxt2, int no)
        {
            chart.Series[0].Points.Clear();
            chart.Series[1].Points.Clear();

            if (no == 1)
            {   //스피드 모드
                chart.ChartAreas[0].AxisY.Minimum = 0;
                chart.ChartAreas[0].AxisY.Maximum = 100;
                chart.ChartAreas[0].AxisY.Interval = 10;

                chart.Series[0].LegendText = Ltxt1;
                chart.Series[0].Color = Color.Firebrick;

                chart.Series[0].IsVisibleInLegend = true;
                chart.Series[1].IsVisibleInLegend = false;
            }
            else if (no == 2)
            {   //파워 모드
                chart.ChartAreas[0].AxisY.Minimum = 0;
                chart.ChartAreas[0].AxisY.Maximum = 1000;
                chart.ChartAreas[0].AxisY.Interval = 100;

                chart.Series[0].LegendText = Ltxt2;
                chart.Series[0].Color = Color.RoyalBlue;

                chart.Series[0].IsVisibleInLegend = true;
                chart.Series[1].IsVisibleInLegend = false;
            }
            else
            {   //스피드,파워 모드
                chart.ChartAreas[0].AxisY.Minimum = 0;
                chart.ChartAreas[0].AxisY.Maximum = 1000;
                chart.ChartAreas[0].AxisY.Interval = 100;

                chart.Series[0].LegendText = Ltxt1;
                chart.Series[1].LegendText = Ltxt2;

                chart.Series[0].Color = Color.Firebrick;
                chart.Series[1].Color = Color.RoyalBlue;

                chart.Series[0].IsVisibleInLegend = true;
                chart.Series[1].IsVisibleInLegend = true;
            }
        }

        public void ChartDataView(int chSet, int nStart, int nEnd)
        {
            for (int i = nStart; i <= nEnd; i++)
            {
                if (chSet == 1)     //스피드 모드
                    chart.Series[0].Points.AddXY("", UserData.gExeData[i].gSpeed.ToString("N1") );
                else if (chSet == 2)    //파워 모드
                    chart.Series[0].Points.AddXY("", UserData.gExeData[i].gPower.ToString("N1"));
                else
                {   // 스피드, 파워 모드
                    chart.Series[0].Points.AddXY("", UserData.gExeData[i].gSpeed.ToString("N1"));
                    chart.Series[1].Points.AddXY("", UserData.gExeData[i].gPower.ToString("N1"));
                }
            }
        }

        private void btnSpeed_Click(object sender, EventArgs e)
        {
            if (ChartView)
            {
                ChartSet("스피드", "파워", 1);
                ChartDataView(1, nStartNo, nEndNo);
            }
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            if (ChartView)
            {
                ChartSet("스피드", "파워", 2);
                ChartDataView(2, nStartNo, nEndNo);
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            if (ChartView)
            {
                ChartSet("스피드", "파워", 0);
                ChartDataView(0, nStartNo, nEndNo);
            }
        }

        private void btnSerch_Click(object sender, EventArgs e)
        {
            
            if (nUserID != "0")
            {
                //string str = "select * from USER_INFO where USER_ID='" + nUserID + "'";
                MysqlControl.serchUserData(nUserID);
                UserData.SerchCheck = true;

                Join joins = new Join();
                joins.ShowDialog();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listDate.SelectedItems.Count == 1)
            {
                string str = "select * from USER_INFO where USER_ID='" + listID.SelectedItems[0].SubItems[1].Text + "'";
                MysqlControl.serchUserData(str);
            }
        }

        private void btnEXEinfo_Click(object sender, EventArgs e)
        {
            EXEInfoPage EXE = new EXEInfoPage();
            EXE.ShowDialog();
        }

        private void btnExeInfos_Click(object sender, EventArgs e)
        {

        }

    }
}
