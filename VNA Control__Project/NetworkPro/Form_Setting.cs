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
    public partial class Form_Setting : Form
    {
        public Form_Setting()
        {
            InitializeComponent();
            SetData();
        }

        public void SetData()
        {
            textBox_FileName.Text = GlobalClass.g_sIPAddress;
            CheckRdo(GlobalClass.g_nDataMode);
            label_Path.Text = GlobalClass.g_sFilepath;

            textBox_Serial.Text = GlobalClass.g_sSerialPort;

            if (GlobalClass.g_nOKMarking == 1)
                radioButton5.Checked = true;
            else if (GlobalClass.g_nOKMarking == 2)
                radioButton6.Checked = true;
            else
                radioButton4.Checked = true;

            textBox_DelayTime.Text = GlobalClass.g_nDelayTime.ToString();
            textBox_AgingTime.Text = GlobalClass.g_nAgingTime.ToString();
        }

        public void CheckRdo(int num)
        {
            if (GlobalClass.g_nDataMode == 1)
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
            }   
            else if (GlobalClass.g_nDataMode == 2)
            {
                radioButton1.Checked = false;
                radioButton2.Checked = true;
                radioButton3.Checked = false;
            }
            else if (GlobalClass.g_nDataMode == 3)
            {
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = true;
            }
        }

        private void button_Path_Click(object sender, EventArgs e)
        {
            string path = "";
            System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                path = dlg.SelectedPath;
            }

            label_Path.Text = path;
        }

        private void button_Complete_Click(object sender, EventArgs e)
        {
            GlobalClass.g_sIPAddress = textBox_FileName.Text;

            if (radioButton1.Checked)
                GlobalClass.g_nDataMode = 1;    // TDR
            else if (radioButton2.Checked)
                GlobalClass.g_nDataMode = 2;    // TDR/S-Parameter 
            else if (radioButton3.Checked)
                GlobalClass.g_nDataMode = 3;    // S-Parameter

            GlobalClass.g_sFilepath = label_Path.Text;
            GlobalClass.g_sSerialPort = textBox_Serial.Text;
            GlobalClass.g_bSettingComplete = true;

            if (radioButton5.Checked)
                GlobalClass.g_nOKMarking = 1;
            else if (radioButton4.Checked)
                GlobalClass.g_nOKMarking = 0;
            else if(radioButton6.Checked)
                GlobalClass.g_nOKMarking = 2;

            GlobalClass.g_nDelayTime = Convert.ToInt32(textBox_DelayTime.Text);
            GlobalClass.g_nAgingTime = Convert.ToInt32(textBox_AgingTime.Text);

            SaveTxtData();
            this.Close();
        }

        public void SaveTxtData()
        {
            File.WriteAllText(GlobalClass.g_sFileNames, string.Empty);
            File.AppendAllText(GlobalClass.g_sFileNames, "1/Password/" + GlobalClass.g_sPassword + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "2/IP Address/" + GlobalClass.g_sIPAddress + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "3/Serial Port/" + GlobalClass.g_sSerialPort + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "4/Mode/" + GlobalClass.g_nDataMode.ToString() + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "5/Save File path/" + GlobalClass.g_sFilepath + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "6/OK Marking/" + GlobalClass.g_nOKMarking + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "7/Delay time/" + GlobalClass.g_nDelayTime + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "8/Channel/" + GlobalClass.g_nChnnel + "/\r\n");
            File.AppendAllText(GlobalClass.g_sFileNames, "9/Aging time/" + GlobalClass.g_nAgingTime + "/\r\n");
            MessageBox.Show("Save Complete");
            SaveChangeLog();
            this.Close();
        }

        private void button_TraceSet_Click(object sender, EventArgs e)
        {
            TraceSet dlg = new TraceSet();
            dlg.ShowDialog();
        }

        private void txtXinsert_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }
        }

        public void SaveChangeLog()
        {
            FileStream fs;
            StreamWriter sw = null;
            string str = System.Windows.Forms.Application.StartupPath + "\\Setting\\ChangeUserSet_Log.csv";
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
                sTmp = "Password,IP Address,Serial Port,Mode,Save File path,OK Marking,Delay time,Channel,Change Time";
                ch = false;
            }

            fs = new FileStream(str, FileMode.Append, FileAccess.Write);
            sw = new StreamWriter(fs, Encoding.UTF8);

            if(!ch)
                sw.WriteLine(sTmp);
            
            sTmp = GlobalClass.g_sPassword + ",";
            sTmp += GlobalClass.g_sIPAddress + ",";
            sTmp += GlobalClass.g_sSerialPort + ",";
            sTmp += GlobalClass.g_nDataMode + ",";
            sTmp += GlobalClass.g_sFilepath + ",";
            sTmp += GlobalClass.g_nOKMarking + ",";
            sTmp += GlobalClass.g_nDelayTime + ",";
            sTmp += GlobalClass.g_nChnnel + ",";
            sTmp += DateTime.Now.Year + "-" + Months + "-" + Days + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
            sw.WriteLine(sTmp);

            sw.Close();
            fs.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Now_AutoCount = 0;
            Properties.Settings.Default.Now_Auto_PassCount = 0;
            Properties.Settings.Default.Now_Auto_FailCount = 0;
            Properties.Settings.Default.Save();
            MessageBox.Show("Auto Count Reset Complete");
        }

        int CheckClikc = 0; 
        private void label5_Click(object sender, EventArgs e)
        {
            CheckClikc++;

            if(CheckClikc > 5)
            {
                Set_Standard SetStan = new Set_Standard();
                SetStan.ShowDialog();
                CheckClikc = 0;
            }
        }
    }
}
