using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace NetworkPro
{
    public partial class TraceSet : Form
    {
        int SelectListNum = 0;
        public TraceSet()
        {
            InitializeComponent();
            GetSettingVal();

            if (radioButton1.Checked)
            {
                button_Correct.Enabled = true;
                button_Delete.Enabled = true;
                button_Add.Enabled = false;
            }
        }

        private void button_Complete_Click(object sender, EventArgs e)
        {
            SaveMarkerData(false);
            MessageBox.Show("Save Complete");
            this.Close();
        }

        public void GetSettingVal()
        {
            string strLine;
            string[] strData;
            string[] strData2;
            int LineCnt = 0;

            StreamReader srTxt = new StreamReader(GlobalClass.g_sFileTrcae);

            while ((strLine = srTxt.ReadLine()) != null)
            {
                if(LineCnt == 0)
                {
                    strData = strLine.Split('/');
                    strData2 = strData[0].Split('=');
                    GlobalClass.g_nTrace = Convert.ToInt32(strData2[1]);
                    label_TraceCount.Text = GlobalClass.g_nTrace.ToString();
                }
                else
                {
                    strData = strLine.Split('/');
                    strData2 = strData[0].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].TraceName = strData2[1];

                    strData2 = strData[1].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK_Count = Convert.ToInt32(strData2[1]);

                    strData2 = strData[2].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK1_Y_MIN = Convert.ToDouble(strData2[1]);
                    strData2 = strData[3].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK1_Y_MAX = Convert.ToDouble(strData2[1]);

                    strData2 = strData[4].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK2_Y_MIN = Convert.ToDouble(strData2[1]);
                    strData2 = strData[5].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK2_Y_MAX = Convert.ToDouble(strData2[1]);

                    strData2 = strData[6].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK3_Y_MIN = Convert.ToDouble(strData2[1]);
                    strData2 = strData[7].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK3_Y_MAX = Convert.ToDouble(strData2[1]);

                    strData2 = strData[8].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK4_Y_MIN = Convert.ToDouble(strData2[1]);
                    strData2 = strData[9].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK4_Y_MAX = Convert.ToDouble(strData2[1]);

                    strData2 = strData[10].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK5_Y_MIN = Convert.ToDouble(strData2[1]);
                    strData2 = strData[11].Split('=');
                    GlobalClass.g_sSpecRS_Data[LineCnt].MK5_Y_MAX = Convert.ToDouble(strData2[1]);

                    InsertList(GlobalClass.g_sSpecRS_Data[LineCnt].TraceName, GlobalClass.g_sSpecRS_Data[LineCnt].MK_Count);
                }
                LineCnt++;
            }

            srTxt.Close();
        }

        public void SetList()
        {

        }

        public void InsertList(string traceName, int markerCnt)
        {
            ListViewItem Litem;
            string[] strData = new string[10];

            strData[0] = traceName;
            strData[1] = markerCnt.ToString();

            Litem = new ListViewItem(strData);
            listView_Trace.Items.Add(Litem);
            listView_Trace.Items[listView_Trace.Items.Count - 1].EnsureVisible();
        }

        private void txtXinsert_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }
        }

        private void listView_Trace_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_Trace.SelectedItems.Count != 0)
            {
                SelectListNum = listView_Trace.SelectedItems[0].Index + 1;
            }
            else
            {
                return;
            }

            textBox_TrcName.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].TraceName;
            comboBox_MarkerCount.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK_Count.ToString();
            SetTextMarker(GlobalClass.g_sSpecRS_Data[SelectListNum].MK_Count, false);
        }

        public void SetTextMarker(int nums, bool AddMode)
        {
            if(AddMode)
            {
                switch (nums)
                {
                    case 1:
                        textBox_MIN_1.Enabled = true;
                        textBox_MAX_1.Enabled = true;
                        textBox_MIN_2.Enabled = false;
                        textBox_MAX_2.Enabled = false;
                        textBox_MIN_3.Enabled = false;
                        textBox_MAX_3.Enabled = false;
                        textBox_MIN_4.Enabled = false;
                        textBox_MAX_4.Enabled = false;
                        textBox_MIN_5.Enabled = false;
                        textBox_MAX_5.Enabled = false;
                        break;
                    case 2:
                        textBox_MIN_1.Enabled = true;
                        textBox_MAX_1.Enabled = true;
                        textBox_MIN_2.Enabled = true;
                        textBox_MAX_2.Enabled = true;
                        textBox_MIN_3.Enabled = false;
                        textBox_MAX_3.Enabled = false;
                        textBox_MIN_4.Enabled = false;
                        textBox_MAX_4.Enabled = false;
                        textBox_MIN_5.Enabled = false;
                        textBox_MAX_5.Enabled = false;
                        break;
                    case 3:
                        textBox_MIN_1.Enabled = true;
                        textBox_MAX_1.Enabled = true;
                        textBox_MIN_2.Enabled = true;
                        textBox_MAX_2.Enabled = true;
                        textBox_MIN_3.Enabled = true;
                        textBox_MAX_3.Enabled = true;
                        textBox_MIN_4.Enabled = false;
                        textBox_MAX_4.Enabled = false;
                        textBox_MIN_5.Enabled = false;
                        textBox_MAX_5.Enabled = false;
                        break;
                    case 4:
                        textBox_MIN_1.Enabled = true;
                        textBox_MAX_1.Enabled = true;
                        textBox_MIN_2.Enabled = true;
                        textBox_MAX_2.Enabled = true;
                        textBox_MIN_3.Enabled = true;
                        textBox_MAX_3.Enabled = true;
                        textBox_MIN_4.Enabled = true;
                        textBox_MAX_4.Enabled = true;
                        textBox_MIN_5.Enabled = false;
                        textBox_MAX_5.Enabled = false;
                        break;
                    case 5:
                        textBox_MIN_1.Enabled = true;
                        textBox_MAX_1.Enabled = true;
                        textBox_MIN_2.Enabled = true;
                        textBox_MAX_2.Enabled = true;
                        textBox_MIN_3.Enabled = true;
                        textBox_MAX_3.Enabled = true;
                        textBox_MIN_4.Enabled = true;
                        textBox_MAX_4.Enabled = true;
                        textBox_MIN_5.Enabled = true;
                        textBox_MAX_5.Enabled = true;
                        break;
                }
            }
            else
            {
                switch (nums)
                {
                    case 1:
                        textBox_MIN_1.Enabled = true;
                        textBox_MIN_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN.ToString("N1");
                        textBox_MAX_1.Enabled = true;
                        textBox_MAX_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX.ToString("N1");
                        textBox_MIN_2.Enabled = false;
                        textBox_MIN_2.Text = "";
                        textBox_MAX_2.Enabled = false;
                        textBox_MAX_2.Text = "";
                        textBox_MIN_3.Enabled = false;
                        textBox_MIN_3.Text = "";
                        textBox_MAX_3.Enabled = false;
                        textBox_MAX_3.Text = "";
                        textBox_MIN_4.Enabled = false;
                        textBox_MIN_4.Text = "";
                        textBox_MAX_4.Enabled = false;
                        textBox_MAX_4.Text = "";
                        textBox_MIN_5.Enabled = false;
                        textBox_MIN_5.Text = "";
                        textBox_MAX_5.Enabled = false;
                        textBox_MAX_5.Text = "";
                        break;
                    case 2:
                        textBox_MIN_1.Enabled = true;
                        textBox_MIN_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN.ToString("N1");
                        textBox_MAX_1.Enabled = true;
                        textBox_MAX_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX.ToString("N1");
                        textBox_MIN_2.Enabled = true;
                        textBox_MIN_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN.ToString("N1");
                        textBox_MAX_2.Enabled = true;
                        textBox_MAX_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX.ToString("N1");
                        textBox_MIN_3.Enabled = false;
                        textBox_MIN_3.Text = "";
                        textBox_MAX_3.Enabled = false;
                        textBox_MAX_3.Text = "";
                        textBox_MIN_4.Enabled = false;
                        textBox_MIN_4.Text = "";
                        textBox_MAX_4.Enabled = false;
                        textBox_MAX_4.Text = "";
                        textBox_MIN_5.Enabled = false;
                        textBox_MIN_5.Text = "";
                        textBox_MAX_5.Enabled = false;
                        textBox_MAX_5.Text = "";
                        break;
                    case 3:
                        textBox_MIN_1.Enabled = true;
                        textBox_MIN_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN.ToString("N1");
                        textBox_MAX_1.Enabled = true;
                        textBox_MAX_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX.ToString("N1");
                        textBox_MIN_2.Enabled = true;
                        textBox_MIN_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN.ToString("N1");
                        textBox_MAX_2.Enabled = true;
                        textBox_MAX_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX.ToString("N1");
                        textBox_MIN_3.Enabled = true;
                        textBox_MIN_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN.ToString("N1");
                        textBox_MAX_3.Enabled = true;
                        textBox_MAX_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX.ToString("N1");
                        textBox_MIN_4.Enabled = false;
                        textBox_MIN_4.Text = "";
                        textBox_MAX_4.Enabled = false;
                        textBox_MAX_4.Text = "";
                        textBox_MIN_5.Enabled = false;
                        textBox_MIN_5.Text = "";
                        textBox_MAX_5.Enabled = false;
                        textBox_MAX_5.Text = "";
                        break;
                    case 4:
                        textBox_MIN_1.Enabled = true;
                        textBox_MIN_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN.ToString("N1");
                        textBox_MAX_1.Enabled = true;
                        textBox_MAX_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX.ToString("N1");
                        textBox_MIN_2.Enabled = true;
                        textBox_MIN_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN.ToString("N1");
                        textBox_MAX_2.Enabled = true;
                        textBox_MAX_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX.ToString("N1");
                        textBox_MIN_3.Enabled = true;
                        textBox_MIN_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN.ToString("N1");
                        textBox_MAX_3.Enabled = true;
                        textBox_MAX_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX.ToString("N1");
                        textBox_MIN_4.Enabled = true;
                        textBox_MIN_4.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MIN.ToString("N1");
                        textBox_MAX_4.Enabled = true;
                        textBox_MAX_4.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MAX.ToString("N1");
                        textBox_MIN_5.Enabled = false;
                        textBox_MIN_5.Text = "";
                        textBox_MAX_5.Enabled = false;
                        textBox_MAX_5.Text = "";
                        break;
                    case 5:
                        textBox_MIN_1.Enabled = true;
                        textBox_MIN_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN.ToString("N1");
                        textBox_MAX_1.Enabled = true;
                        textBox_MAX_1.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX.ToString("N1");
                        textBox_MIN_2.Enabled = true;
                        textBox_MIN_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN.ToString("N1");
                        textBox_MAX_2.Enabled = true;
                        textBox_MAX_2.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX.ToString("N1");
                        textBox_MIN_3.Enabled = true;
                        textBox_MIN_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN.ToString("N1");
                        textBox_MAX_3.Enabled = true;
                        textBox_MAX_3.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX.ToString("N1");
                        textBox_MIN_4.Enabled = true;
                        textBox_MIN_4.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MIN.ToString("N1");
                        textBox_MAX_4.Enabled = true;
                        textBox_MAX_4.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MAX.ToString("N1");
                        textBox_MIN_5.Enabled = true;
                        textBox_MIN_5.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK5_Y_MIN.ToString("N1");
                        textBox_MAX_5.Enabled = true;
                        textBox_MAX_5.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].MK5_Y_MAX.ToString("N1");
                        break;
                }
            }
        }

        public void SaveMarkerData(bool delete)
        {
            string strs = "";
            File.WriteAllText(GlobalClass.g_sFileTrcae, string.Empty);

            if (delete)
                GlobalClass.g_nTrace--;
            
            File.AppendAllText(GlobalClass.g_sFileTrcae, "Trace Count=" + GlobalClass.g_nTrace + "/\r\n");

            for(int i = 1; i <= GlobalClass.g_nTrace; i++)
            {
                if(delete)
                {
                    if (SelectListNum == i)
                        continue;
                    else
                    {
                        strs = "Trace Name=" + GlobalClass.g_sSpecRS_Data[i].TraceName;
                        strs += "/Marker Count=" + GlobalClass.g_sSpecRS_Data[i].MK_Count;
                        strs += "/M1 min=" + GlobalClass.g_sSpecRS_Data[i].MK1_Y_MIN.ToString("N3") + "/M1 max=" + GlobalClass.g_sSpecRS_Data[i].MK1_Y_MAX.ToString("N3");
                        strs += "/M2 min=" + GlobalClass.g_sSpecRS_Data[i].MK2_Y_MIN.ToString("N3") + "/M2 max=" + GlobalClass.g_sSpecRS_Data[i].MK2_Y_MAX.ToString("N3");
                        strs += "/M3 min=" + GlobalClass.g_sSpecRS_Data[i].MK3_Y_MIN.ToString("N3") + "/M3 max=" + GlobalClass.g_sSpecRS_Data[i].MK3_Y_MAX.ToString("N3");
                        strs += "/M4 min=" + GlobalClass.g_sSpecRS_Data[i].MK4_Y_MIN.ToString("N3") + "/M4 max=" + GlobalClass.g_sSpecRS_Data[i].MK4_Y_MAX.ToString("N3");
                        strs += "/M5 min=" + GlobalClass.g_sSpecRS_Data[i].MK5_Y_MIN.ToString("N3") + "/M5 max=" + GlobalClass.g_sSpecRS_Data[i].MK5_Y_MAX.ToString("N3");
                        strs += "/\r\n";
                        File.AppendAllText(GlobalClass.g_sFileTrcae, strs);
                    }
                }
                else
                {
                    strs = "Trace Name=" + GlobalClass.g_sSpecRS_Data[i].TraceName;
                    strs += "/Marker Count=" + GlobalClass.g_sSpecRS_Data[i].MK_Count;
                    strs += "/M1 min=" + GlobalClass.g_sSpecRS_Data[i].MK1_Y_MIN.ToString("N3") + "/M1 max=" + GlobalClass.g_sSpecRS_Data[i].MK1_Y_MAX.ToString("N3");
                    strs += "/M2 min=" + GlobalClass.g_sSpecRS_Data[i].MK2_Y_MIN.ToString("N3") + "/M2 max=" + GlobalClass.g_sSpecRS_Data[i].MK2_Y_MAX.ToString("N3");
                    strs += "/M3 min=" + GlobalClass.g_sSpecRS_Data[i].MK3_Y_MIN.ToString("N3") + "/M3 max=" + GlobalClass.g_sSpecRS_Data[i].MK3_Y_MAX.ToString("N3");
                    strs += "/M4 min=" + GlobalClass.g_sSpecRS_Data[i].MK4_Y_MIN.ToString("N3") + "/M4 max=" + GlobalClass.g_sSpecRS_Data[i].MK4_Y_MAX.ToString("N3");
                    strs += "/M5 min=" + GlobalClass.g_sSpecRS_Data[i].MK5_Y_MIN.ToString("N3") + "/M5 max=" + GlobalClass.g_sSpecRS_Data[i].MK5_Y_MAX.ToString("N3");
                    strs += "/\r\n";
                    File.AppendAllText(GlobalClass.g_sFileTrcae, strs);
                }
            }
        }

        public void TraceChangeLog()
        {
            FileStream fs;
            StreamWriter sw = null;
            string str = System.Windows.Forms.Application.StartupPath + "\\Setting\\ChangeTraceSet_Log.csv";
            string sTmp = "";
            string Months = "";
            string Days = "";
            bool ch = true;

            if (DateTime.Now.Month < 10)
                Months = "0" + DateTime.Now.Month;
            else
                Months = DateTime.Now.Month.ToString();

            if (DateTime.Now.Day < 10)
                Days = "0" + DateTime.Now.Day;
            else
                Days = DateTime.Now.Day.ToString();

            FileInfo fi = new FileInfo(str);

            if (!fi.Exists)
            {
                sTmp = "Trace Change,Change Time";
                ch = false;
            }

            fs = new FileStream(str, FileMode.Append, FileAccess.Write);
            sw = new StreamWriter(fs, Encoding.UTF8);

            if (!ch)
                sw.WriteLine(sTmp);

            sTmp = GlobalClass.g_sSpecRS_Data[SelectListNum].TraceName + ",";
            sTmp += DateTime.Now.Year + "-" + Months + "-" + Days + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
            sw.WriteLine(sTmp);

            sw.Close();
            fs.Close();

            GlobalClass.g_TracechangeCheck = true;
        }

        private void button_TraceSet_Click(object sender, EventArgs e)
        {
            //textBox_TrcName.Text = GlobalClass.g_sSpecRS_Data[SelectListNum].TraceName;

            if(radioButton1.Checked)
                SetTextMarker(Convert.ToInt32(comboBox_MarkerCount.Text), false);
            else if (radioButton2.Checked)
                SetTextMarker(Convert.ToInt32(comboBox_MarkerCount.Text), true);

            GlobalClass.g_sSpecRS_Data[SelectListNum].MK_Count = Convert.ToInt32(comboBox_MarkerCount.Text);
        }

        private void button_Correct_Click(object sender, EventArgs e)
        {
            if (SelectListNum == 0)
                return;

            switch (GlobalClass.g_sSpecRS_Data[SelectListNum].MK_Count)
            {
                case 1:
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                    break;
                case 2:
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN = Convert.ToDouble(textBox_MIN_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX = Convert.ToDouble(textBox_MAX_2.Text);
                    break;
                case 3:
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN = Convert.ToDouble(textBox_MIN_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX = Convert.ToDouble(textBox_MAX_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN = Convert.ToDouble(textBox_MIN_3.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX = Convert.ToDouble(textBox_MAX_3.Text);
                    break;
                case 4:
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN = Convert.ToDouble(textBox_MIN_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX = Convert.ToDouble(textBox_MAX_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN = Convert.ToDouble(textBox_MIN_3.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX = Convert.ToDouble(textBox_MAX_3.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MIN = Convert.ToDouble(textBox_MIN_4.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MAX = Convert.ToDouble(textBox_MAX_4.Text);
                    break;
                case 5:
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MIN = Convert.ToDouble(textBox_MIN_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK2_Y_MAX = Convert.ToDouble(textBox_MAX_2.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MIN = Convert.ToDouble(textBox_MIN_3.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK3_Y_MAX = Convert.ToDouble(textBox_MAX_3.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MIN = Convert.ToDouble(textBox_MIN_4.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK4_Y_MAX = Convert.ToDouble(textBox_MAX_4.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK5_Y_MIN = Convert.ToDouble(textBox_MIN_5.Text);
                    GlobalClass.g_sSpecRS_Data[SelectListNum].MK5_Y_MAX = Convert.ToDouble(textBox_MAX_5.Text);
                    break;
            }

            SaveMarkerData(false);
            MessageBox.Show("Correct Complete");
            listView_Trace.Items.Clear();
            GetSettingVal();
            TraceChangeLog();
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            if(CheckTraceName(textBox_TrcName.Text))
            {
                GlobalClass.g_nTrace++;

                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].TraceName = textBox_TrcName.Text;
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK_Count = Convert.ToInt32(comboBox_MarkerCount.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK1_Y_MIN = Convert.ToDouble(textBox_MIN_1.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK1_Y_MAX = Convert.ToDouble(textBox_MAX_1.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK2_Y_MIN = Convert.ToDouble(textBox_MIN_2.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK2_Y_MAX = Convert.ToDouble(textBox_MAX_2.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK3_Y_MIN = Convert.ToDouble(textBox_MIN_3.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK3_Y_MAX = Convert.ToDouble(textBox_MAX_3.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK4_Y_MIN = Convert.ToDouble(textBox_MIN_4.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK4_Y_MAX = Convert.ToDouble(textBox_MAX_4.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK5_Y_MIN = Convert.ToDouble(textBox_MIN_5.Text);
                GlobalClass.g_sSpecRS_Data[GlobalClass.g_nTrace].MK5_Y_MAX = Convert.ToDouble(textBox_MAX_5.Text);
            }
            else
            {
                MessageBox.Show("Trace Name is duplicated");
                return;
            }

            SaveMarkerData(false);
            MessageBox.Show("Add Complete");
            listView_Trace.Items.Clear();
            GetSettingVal();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                button_Correct.Enabled = true;
                button_Delete.Enabled = true;
                button_Add.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton2.Checked)
            {
                button_Correct.Enabled = false;
                button_Delete.Enabled = false;
                button_Add.Enabled = true;

                textBox_TrcName.Text = "";
                comboBox_MarkerCount.Text = "1";

                textBox_MIN_1.Text = "0";
                textBox_MAX_1.Text = "0";
                textBox_MIN_2.Text = "0";
                textBox_MAX_2.Text = "0";
                textBox_MIN_3.Text = "0";
                textBox_MAX_3.Text = "0";
                textBox_MIN_4.Text = "0";
                textBox_MAX_4.Text = "0";
                textBox_MIN_5.Text = "0";
                textBox_MAX_5.Text = "0";

                textBox_MIN_1.Enabled = false;
                textBox_MAX_1.Enabled = false;
                textBox_MIN_2.Enabled = false;
                textBox_MAX_2.Enabled = false;
                textBox_MIN_3.Enabled = false;
                textBox_MAX_3.Enabled = false;
                textBox_MIN_4.Enabled = false;
                textBox_MAX_4.Enabled = false;
                textBox_MIN_5.Enabled = false;
                textBox_MAX_5.Enabled = false;
            }
        }

        public bool CheckTraceName(string name)
        {
            bool rtn = true;

            for(int i = 1; i <= GlobalClass.g_nTrace; i++)
            {
                if(GlobalClass.g_sSpecRS_Data[i].TraceName == name)
                {
                    rtn = false;
                }
            }

            return rtn;
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (SelectListNum == 0)
                return;

            SaveMarkerData(true);
            MessageBox.Show("Delete Complete");
            listView_Trace.Items.Clear();
            GetSettingVal();
        }

        private void TraceSet_Load(object sender, EventArgs e)
        {

        }
    }
}
