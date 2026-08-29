using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO.Ports;
using System.IO;
using System.Net.NetworkInformation;
using System.Management;

namespace NetworkPro
{
    public partial class Set_Standard : Form
    {
        public Set_Standard()
        {
            InitializeComponent();
            DateTime Ends;

            if(Properties.Settings.Default.Now_LicenceDay.Day > 0)
            {
                label_StartDay.Text = Properties.Settings.Default.Now_LicenceDay.Year + "-" + Properties.Settings.Default.Now_LicenceDay.Month + "-" + Properties.Settings.Default.Now_LicenceDay.Day;
                Ends = Properties.Settings.Default.Now_LicenceDay.AddDays(Properties.Settings.Default.Now_LicenceCount);
                label_EndDay.Text = Ends.Year + "-" + Ends.Month + "-" + Ends.Day;
                textBox_Days.Text = Properties.Settings.Default.Now_LicenceCount.ToString();
            }
        }

        private void txtXinsert_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }
        }

        private void button_Set_Standard_Click(object sender, EventArgs e)
        {
            string Y_val;
            double start;
            double stop;
            int sweepPoints;

            if(!GlobalClass.g_ZNB_driver)
            {
                MessageBox.Show("VNA Connect Error...");
                return;
            }

            for (int i = 1; i < GlobalClass.g_nTrace + 1; i++)
            {
                Thread.Sleep(50);
                GlobalClass.g_sGetRS_Data[i].TraceName = GlobalClass.g_sSpecRS_Data[i].TraceName;

                GlobalClass.instrument.WriteString("CALC1:PAR:SEL '" + GlobalClass.g_sSpecRS_Data[i].TraceName + "'");
                GlobalClass.instrument.Write("SENS1:SWE:POIN 201");
                Y_val = GlobalClass.instrument.QueryString("SENS1:SWE:POIN?");

                start = double.Parse(GlobalClass.instrument.QueryString("CALC1:TRAN:TIME:STAR?"));  // ex: 0.160
                stop = double.Parse(GlobalClass.instrument.QueryString("CALC1:TRAN:TIME:STOP?"));  // ex: 0.360
                sweepPoints = Convert.ToInt32(Y_val);
                //driver.Channel.Channels[GlobalClass.g_nChnnel].Trace.Select = GlobalClass.g_sSpecRS_Data[Measur_Count].TraceName;
                //SetMonitor(GlobalClass.g_sGetRS_Data[Measur_Count].TraceName + "Test....");

                GlobalClass.instrument.WriteString("FORM REAL,32");

                byte[] rawData = GlobalClass.instrument.Binary.QueryData("CALC1:DATA? FDAT");
                float[] values = new float[rawData.Length / 4];
                Buffer.BlockCopy(rawData, 0, values, 0, rawData.Length);

                GlobalClass.g_Standard_Val[i].TraceName = GlobalClass.g_sSpecRS_Data[i].TraceName;
                GlobalClass.g_Standard_Val[i].Point_Count = sweepPoints;
                GlobalClass.g_Standard_Val[i].Value = new double[sweepPoints + 1];

                for(int n = 0 ; n < sweepPoints; n++)
                {
                    GlobalClass.g_Standard_Val[i].Value[n + 1] = Math.Round(Convert.ToDouble(values[n]));
                }
            }

            SaveStadardData();
        }

        public void SaveStadardData()
        {
            string sTmp = "";
            string Months = "";
            string Days = "";

            GlobalClass.g_nMargin = Convert.ToDouble(textBox_Margin.Text);

            if (DateTime.Now.Month < 10)
                Months = "0" + DateTime.Now.Month;
            else
                Months = DateTime.Now.Month.ToString();

            if (DateTime.Now.Day < 10)
                Days = "0" + DateTime.Now.Day;
            else
                Days = DateTime.Now.Day.ToString();

            File.WriteAllText(GlobalClass.g_sStandardData, string.Empty);

            sTmp = "Standard Data Setting Time," + DateTime.Now.Year + "-" + Months + "-" + Days + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + "," + GlobalClass.g_nMargin.ToString("N") + ",";
            File.AppendAllText(GlobalClass.g_sStandardData, sTmp + "\r\n");
            
            for (int i = 1; i < GlobalClass.g_nTrace + 1; i++)
            {
                sTmp = GlobalClass.g_Standard_Val[i].TraceName + ",";

                for (int n = 1; n < GlobalClass.g_Standard_Val[i].Point_Count + 1; n++)
                {
                    sTmp += GlobalClass.g_Standard_Val[i].Value[n].ToString("N0") + ",";
                }
                File.AppendAllText(GlobalClass.g_sStandardData, sTmp + "\r\n");
            }

            GlobalClass.g_Standard_Data_Check = true;
            MessageBox.Show("Standard Data Setting OK");
        }

        private void button_SetLicens_Click(object sender, EventArgs e)
        {
            DateTime Endday;

            NetworkInterface[] networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface networkInterface in networkInterfaces)
            {
                if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                {
                    Properties.Settings.Default.Now_MacAddr = networkInterface.GetPhysicalAddress().ToString();
                    break;
                }
            }

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE MediaType = 'Fixed hard disk media'");

            foreach (ManagementObject managementObject in searcher.Get())
            {
                Properties.Settings.Default.Now_HDDAddr = managementObject["SerialNumber"].ToString();
                break;
            }

            //Properties.Settings.Default.Now_MacAddr = MacAddr;
            //Properties.Settings.Default.Now_HDDAddr = HDDAddr;
            Properties.Settings.Default.Now_LicenceDay = DateTime.Now;
            Properties.Settings.Default.Now_LicenceCount = Convert.ToInt32(textBox_Days.Text);

            label_StartDay.Text = Properties.Settings.Default.Now_LicenceDay.Year + "-" + Properties.Settings.Default.Now_LicenceDay.Month + "-" + Properties.Settings.Default.Now_LicenceDay.Day;
            Endday = Properties.Settings.Default.Now_LicenceDay.AddDays(Properties.Settings.Default.Now_LicenceCount);
            label_EndDay.Text = Endday.Year + "-" + Endday.Month + "-" + Endday.Day;

            MessageBox.Show("Set Complete");
        }
    }
}
