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
using RohdeSchwarz.RsZnx;
using System.Threading;
using System.IO.Ports;
using System.Diagnostics;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using RohdeSchwarz.RsInstrument;
using System.Net.NetworkInformation;
using System.Management;

namespace NetworkPro
{
    public partial class Form1 : Form
    {
        int Measur_Count = 0;   //현재 측정중인 채널 번호
        int TimeCount = 0;
        Stopwatch Time_Check = new Stopwatch();
        int Fail_Count = 0;

        double Time_Value = 0.0;
        bool TimeSet = false;

        //RsZnx driver;       //ZNB 연결 드라이버
        
        bool m_boolAudZPort = false;

        //bool AutoMode = true;
        int ControlMode = 1;    //ControlMode 1 = Auto, 2 = Manual, 3 = Aging
        bool AgingMode = false;
        bool AgingRun = false;

        bool ResultVal = false;
        bool FileNameChange = false;

        SerialPort m_srAudPort = new SerialPort();

        string NowDsys = "";

        int Auto_PassCount = 0;
        int Auto_FailCount = 0;
        int Aging_PassCount = 0;
        int Aging_FailCount = 0;

        int AutoCount = 0;
        int ManualCount = 0;
        int AgingCount = 0;

        int Total_Count = 0;

        int AgingStep = 0;

        int SaveLimiteCoiunt = 500;

        string Auto_SaveFilename = "";


        string Aging_Filename = "";
        string Manual_Filename = "";

        bool AgingCycle = false;

        OfficeOpenXml.ExcelPackage Excel_Package = new OfficeOpenXml.ExcelPackage();
        StringBuilder ReciveBuffer = new StringBuilder();

        public Form1()
        {
            InitializeComponent();

            if (IsRunningAppCheck() == false)
            {
                //Application.EnableVisualStyles();
                //Application.SetCompatibleTextRenderingDefault(false);
                //Application.Run(new Form1());
                GetSettingVal();

                if (CheckLicence())
                {    
                    GetSettingMarker();
                    GetStandardData();
                    ConnectRsZNB();
                    SetOpenAudPort(GlobalClass.g_sSerialPort, 9600, 8, "1bit");
                    SetAgingMode(AgingMode);
                    Thread.Sleep(2000);

                    SendAud("Auto");

                    StatusNowCount(true);

                    if (NowDsys != DateTime.Now.Day.ToString())
                    {
                        NowDsys = DateTime.Now.Day.ToString();
                        AutoCount = 0;
                        Auto_PassCount = 0;
                        Auto_FailCount = 0;
                        label_TestCnt.Text = AutoCount.ToString();
                        label_PassCnt.Text = Auto_PassCount.ToString();
                        label_FailCnt.Text = Auto_FailCount.ToString();
                    }
                }
                //ExcelPackage.LicenseContext = new ();
            }
            else
            {
                MessageBox.Show("The program is already running.");
                this.Close();
            }
        }

        public bool CheckLicence()
        {
            bool rtn = false;

            string MacAddr = "";
            string HDDAddr = "";

            NetworkInterface[] networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface networkInterface in networkInterfaces)
            {
                if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                {
                    MacAddr = networkInterface.GetPhysicalAddress().ToString();
                    break;
                }
            }

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE MediaType = 'Fixed hard disk media'");

            foreach (ManagementObject managementObject in searcher.Get())
            {
                HDDAddr = managementObject["SerialNumber"].ToString();
                break;
            }

            if (Properties.Settings.Default.Now_HDDAddr == HDDAddr)
                rtn = true;

            //SetMonitor( "Set Mac: " + Properties.Settings.Default.Now_MacAddr + "\r\n");
            //SetMonitor( "Get Mac: " + MacAddr + "\r\n");
            //SetMonitor( "Set Hdd: " + Properties.Settings.Default.Now_HDDAddr + "\r\n");
            //SetMonitor( "Get Hdd: " + HDDAddr + "\r\n");

            //SetMonitor( "Set Day: " + Properties.Settings.Default.Now_LicenceDay.ToString() + "\r\n");

            TimeSpan diff = DateTime.Now - Properties.Settings.Default.Now_LicenceDay;

            //SetMonitor( "Set Day: " + Properties.Settings.Default.Now_LicenceCount.ToString() + "\r\n");
            if (Properties.Settings.Default.Now_LicenceCount < diff.Days)
            {
                rtn = false;
                SetMonitor("License Expiration");
            }

            return rtn;
        }

        public void StatusNowCount(bool get)
        {
            if(get)
            {
                GetNowCountVal();
                label_TestCnt.Text = AutoCount.ToString();
                label_PassCnt.Text = Auto_PassCount.ToString();
                label_FailCnt.Text = Auto_FailCount.ToString();
                textBox_FileName.Text = Auto_SaveFilename;
            }
            else
            {
                SetNowCountVal();
            }
        }

        public void GetNowCountVal()
        {
            AutoCount = Properties.Settings.Default.Now_AutoCount;
            Auto_PassCount = Properties.Settings.Default.Now_Auto_PassCount;
            Auto_FailCount = Properties.Settings.Default.Now_Auto_FailCount;
            Auto_SaveFilename = Properties.Settings.Default.SaveFileNames;
            Total_Count = Properties.Settings.Default.Now_TotalCount;
            NowDsys = Properties.Settings.Default.Now_Days;
        }

        public void SetNowCountVal()
        {
            Properties.Settings.Default.Now_AutoCount = AutoCount;
            Properties.Settings.Default.Now_Auto_PassCount = Auto_PassCount;
            Properties.Settings.Default.Now_Auto_FailCount = Auto_FailCount;
            Properties.Settings.Default.SaveFileNames = Auto_SaveFilename;
            Properties.Settings.Default.Now_TotalCount = Total_Count;
            Properties.Settings.Default.Now_Days = NowDsys;
            Properties.Settings.Default.Save();
        }

        public bool CheckSavefolder()
        {
            DirectoryInfo di = new DirectoryInfo(GlobalClass.g_sFilepath);
            bool rtn = true;
            
            if(!di.Exists)
            {
                //MessageBox.Show("Save CSV File Error....");
                SetXYZData(textBox_Monitor, "Save CSV File Error....File save Fail");
                rtn = false;
            }

            return rtn;
        }

        public static bool IsRunningAppCheck()
        {
            System.Diagnostics.Process Process = System.Diagnostics.Process.GetCurrentProcess();
            string ProcName = Process.ProcessName;
            if (System.Diagnostics.Process.GetProcessesByName(ProcName).Length > 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public void SetOpenAudPort(string m_sPortNum, int m_nBaudRate, int m_nBitsNum, string m_nStopNum)
        {
            // todo: 시리얼 포트 오픈 함수
            try
            {
                if (m_sPortNum == "0")
                    return;

                m_srAudPort.PortName = m_sPortNum;
                m_srAudPort.BaudRate = m_nBaudRate;

                if (m_nStopNum == "1bit")
                    m_srAudPort.StopBits = StopBits.One;
                else
                    m_srAudPort.StopBits = StopBits.Two;

                m_srAudPort.DataBits = m_nBitsNum;
                m_srAudPort.Parity = Parity.None;
                m_srAudPort.Handshake = Handshake.None;
                m_srAudPort.DataReceived += new SerialDataReceivedEventHandler(GetAudDataReciveHandler);

                m_srAudPort.Open();
                m_boolAudZPort = true;
                label_Serial.Text = "ON";
                //MessageBox.Show("Resistance Serial Port Open");

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Serial.Text = "OFF";
                m_boolAudZPort = false;
            }
        }

        bool Mar_Manual = false;
        string m_sReciveData = "";
        private void GetAudDataReciveHandler(object sender, SerialDataReceivedEventArgs e)
        {
            
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {
                
                m_sReciveData += m_srAudPort.ReadExisting();
                //ReciveBuffer.Append(m_sReciveData);

                if(m_sReciveData.Contains("\n"))
                {
                    if (m_sReciveData.Contains("EMC"))
                    {
                        TimeSet = false;
                        TimeCount = 0;
                        SetXYZData(textBox_Monitor, "EMC Mode.....");
                        //AgingRun = false;
                        SetAgingCnt = 0;
                        Aging_PassCount = 0;
                        Aging_FailCount = 0;
                    }

                    if (m_sReciveData.Contains("Auto"))
                    {
                        ControlMode = 1;
                        SetModeTxt("Auto");
                        SetXYZData(textBox_Monitor, "Auto Mode Set...");
                    }
                    else if (m_sReciveData.Contains("Manual"))
                    {
                        ControlMode = 2;
                        SetModeTxt("Manual");
                        SetXYZData(textBox_Monitor, "Manual Mode Set...");
                    }
                    else if (m_sReciveData.Contains("Aging"))
                    {
                        ControlMode = 3;
                        SetModeTxt("Aging");
                        SetXYZData(textBox_Monitor, "Aging Mode Set...");
                    }

                    if (ControlMode == 1)
                    {
                        if (m_sReciveData.Contains("Vacuum"))
                        {
                            SetXYZData(textBox_Monitor, "Auto Vacuum  : On");
                        }
                        else if (m_sReciveData.Contains("Contact"))
                        {
                            SetXYZData(textBox_Monitor, "Auto Contact : On");
                            SetXYZData(textBox_Monitor, "Test Start.....");
                            TimeCount = 0;
                            //timer_Measur.Start();
                            TimeSet = true;
                        }
                        else if (m_sReciveData.Contains("Marking"))
                        {
                            SendAud("OK");
                        }
                    }
                    else if (ControlMode == 2)
                    {
                        if (m_sReciveData.Contains("Vacuum"))
                        {
                            Mar_Manual = false;
                            SetXYZData(textBox_Monitor, "Manual Vacuum  : On, Contact : Off");
                        }
                        else if (m_sReciveData.Contains("Contact"))
                        {
                            Mar_Manual = true;
                            SetXYZData(textBox_Monitor, "Manual Vacuum  : On, Contact : On");
                        }
                        else if (m_sReciveData.Contains("Clear"))
                        {
                            Mar_Manual = false;
                            SetXYZData(textBox_Monitor, "Manual Vacuum  : Off, Contact : Off");
                        }
                        else if (m_sReciveData.Contains("Marking"))
                        {
                            if (ManualMarking)
                            {
                                ManualMarking = false;
                                SendAud("AG2");
                            }
                            else
                            {
                                SendAud("OK");
                            }
                        }
                    }
                    else if (ControlMode == 3)
                    {
                        if (m_sReciveData.Contains("Vacuum"))
                        {
                            SetXYZData(textBox_Monitor, "Aging Vacuum  : On, Contact : Off");
                            Thread.Sleep(1000);
                            
                            if (AgingCount == SetAgingCnt)
                            {
                                SendAud("AG0");
                            }
                            else
                            {
                                if(AgingCount == 0)
                                    SendAud("AG2");
                                else
                                    AgingStep = 2;
                            }
                        }
                        else if (m_sReciveData.Contains("Contact"))
                        {
                            //SetXYZData(textBox_Monitor, "Aging Vacuum  : On, Contact : On");
                            if(AgingStep != 3)
                            {
                                SetXYZData2(textBox_Monitor, "Aging Test.....");
                                AgingStep = 3;
                            }
                        }
                        else if (m_sReciveData.Contains("Clear"))
                        {
                            AgingStep = 1;
                        }
                    }

                    m_sReciveData = "";
                }

                
            }
            catch
            {

            }
        }

        void SetXYZData(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox_Monitor.Text += data1 + "\r\n";
                textBox_Monitor.Select(textBox_Monitor.Text.Length, 0);
                textBox_Monitor.ScrollToCaret();
            }));
        }

        void SetXYZData2(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox_Monitor.Text = data1 + "\r\n";
            }));
        }

        void SetModeTxt(string txt)
        {
            this.Invoke(new System.Action(delegate ()
            {
                label_CntMode.Text = txt;
            }));
        }

        public void ConnectRsZNB()
        {
            try
            {
                GlobalClass.instrument = new RsInstrument("TCPIP::" + GlobalClass.g_sIPAddress + "::hislip0", false, false);
                //driver = new RsZnx("TCPIP::" + GlobalClass.g_sIPAddress + "::hislip0", false, false);
                GlobalClass.g_ZNB_driver = true;
                label_ZNB_Con.Text = "ON";
                SetMonitor("VNA Connect \r\n");
            }
            catch
            {
                SetMonitor("VNA Connect Error \r\n");
            }
        }

        public void SetMonitor(string txt)
        {
            textBox_Monitor.Text += txt;
            textBox_Monitor.Select(textBox_Monitor.Text.Length, 0);
            textBox_Monitor.ScrollToCaret();
        }

        public void GetZNB_Data()
        {
            try
            {
                if (!GlobalClass.g_ZNB_driver)
                {
                    TimeSet = false;
                    SetMonitor("VNA Connect Error \r\n");
                    SetResult(2);
                    return;
                }

                if (!CheckSavefolder())
                {
                    TimeSet = false;
                    SetMonitor("Test End.... \r\n");
                    SetResult(2);
                    return;
                }

                String Y_val = "";

                double marker = 0.0;
                double delta = 0.0;

                double start = 0.0;
                double stop = 0.0;

                double CheckPlus = 0.0;
                double CheckMinus = 0.0;

                int index = 0;
                int fail_num = 0;
                int sweepPoints = 0;
                Fail_Count = 0;

                for (Measur_Count = 1; Measur_Count < GlobalClass.g_nTrace + 1; Measur_Count++)
                {
                    Thread.Sleep(50);
                    GlobalClass.g_sGetRS_Data[Measur_Count].TraceName = GlobalClass.g_sSpecRS_Data[Measur_Count].TraceName;

                    GlobalClass.instrument.WriteString("CALC1:PAR:SEL '" + GlobalClass.g_sSpecRS_Data[Measur_Count].TraceName + "'");
                    GlobalClass.instrument.Write("SENS1:SWE:POIN 201");
                    Y_val = GlobalClass.instrument.QueryString("SENS1:SWE:POIN?");

                    start = double.Parse(GlobalClass.instrument.QueryString("CALC1:TRAN:TIME:STAR?"));  // ex: 0.160
                    stop = double.Parse(GlobalClass.instrument.QueryString("CALC1:TRAN:TIME:STOP?"));  // ex: 0.360
                    sweepPoints = Convert.ToInt32(Y_val);
                    //driver.Channel.Channels[GlobalClass.g_nChnnel].Trace.Select = GlobalClass.g_sSpecRS_Data[Measur_Count].TraceName;
                    //SetMonitor(GlobalClass.g_sGetRS_Data[Measur_Count].TraceName + "Test....");
                    fail_num = 0;

                    GlobalClass.instrument.WriteString("FORM REAL,32");

                    byte[] rawData = GlobalClass.instrument.Binary.QueryData("CALC1:DATA? FDAT");
                    float[] values = new float[rawData.Length / 4];
                    Buffer.BlockCopy(rawData, 0, values, 0, rawData.Length);

                    /*
                    for(int i = 1; i < sweepPoints + 1; i++)
                    {
                        CheckPlus = (GlobalClass.g_Standard_Val[Measur_Count].Value[i] * (1 + (GlobalClass.g_nMargin * 0.01) ) );
                        CheckMinus = (GlobalClass.g_Standard_Val[Measur_Count].Value[i] * (1 - (GlobalClass.g_nMargin * 0.01) ) );

                        if ( (CheckPlus < values[i - 1]) || (CheckMinus > values[i - 1]) )
                        {
                            //fail_num++;
                        }
                    }
                    */

                    switch (GlobalClass.g_sSpecRS_Data[Measur_Count].MK_Count)
                    {
                        case 1:

                            marker = double.Parse(GlobalClass.instrument.QueryString("CALC1:MARK1:X?")); // 단위: m
                            delta = (stop - start) / (sweepPoints - 1);
                            index = (int)Math.Round((marker - start) / delta);
                            index = (index < 0) ? 0 : (index > sweepPoints - 1 ? sweepPoints - 1 : index);

                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = marker * 1000;
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round(Convert.ToDouble(values[index]));
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                                fail_num++;

                            if (fail_num == 0)
                                SetPassFailLabel(Measur_Count, 1);
                            else
                                SetPassFailLabel(Measur_Count, 0);

                            break;
                        case 2:
                            for (int m = 1; m <= 2; m++)
                            {
                                marker = double.Parse(GlobalClass.instrument.QueryString("CALC1:MARK" + m + ":X?")); // 단위: m
                                delta = (stop - start) / (sweepPoints - 1);
                                index = (int)Math.Round((marker - start) / delta);
                                index = (index < 0) ? 0 : (index > sweepPoints - 1 ? sweepPoints - 1 : index);

                                if( m == 1)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if(m == 2)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                            }

                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                                fail_num++;

                            if (fail_num == 0)
                                SetPassFailLabel(Measur_Count, 1);
                            else
                                SetPassFailLabel(Measur_Count, 0);

                            break;
                        case 3:
                            for (int m = 1; m <= 3; m++)
                            {
                                marker = double.Parse(GlobalClass.instrument.QueryString("CALC1:MARK" + m + ":X?")); // 단위: m
                                delta = (stop - start) / (sweepPoints - 1);
                                index = (int)Math.Round((marker - start) / delta);
                                index = (index < 0) ? 0 : (index > sweepPoints - 1 ? sweepPoints - 1 : index);

                                if (m == 1)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 2)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 3)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                            }

                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                                fail_num++;

                            if (fail_num == 0)
                                SetPassFailLabel(Measur_Count, 1);
                            else
                                SetPassFailLabel(Measur_Count, 0);

                            break;
                        case 4:
                            for (int m = 1; m <= 4; m++)
                            {
                                marker = double.Parse(GlobalClass.instrument.QueryString("CALC1:MARK" + m + ":X?")); // 단위: m
                                delta = (stop - start) / (sweepPoints - 1);
                                index = (int)Math.Round((marker - start) / delta);
                                index = (index < 0) ? 0 : (index > sweepPoints - 1 ? sweepPoints - 1 : index);

                                if (m == 1)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 2)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 3)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 4)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK4_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                            }

                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y);

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result)
                                fail_num++;

                            if (fail_num == 0)
                                SetPassFailLabel(Measur_Count, 1);
                            else
                                SetPassFailLabel(Measur_Count, 0);

                            break;
                        case 5:
                            for (int m = 1; m <= 5; m++)
                            {
                                marker = double.Parse(GlobalClass.instrument.QueryString("CALC1:MARK" + m + ":X?")); // 단위: m
                                delta = (stop - start) / (sweepPoints - 1);
                                index = (int)Math.Round((marker - start) / delta);
                                index = (index < 0) ? 0 : (index > sweepPoints - 1 ? sweepPoints - 1 : index);

                                if (m == 1)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 2)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 3)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 4)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK4_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                                else if (m == 5)
                                {
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK5_X = marker * 1000;
                                    GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Y = Math.Round(Convert.ToDouble(values[index]));
                                }
                            }
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y);
                            GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK5_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK5_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Y);

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result)
                                fail_num++;

                            if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Result)
                                fail_num++;

                            if (fail_num == 0)
                                SetPassFailLabel(Measur_Count, 1);
                            else
                                SetPassFailLabel(Measur_Count, 0);

                            break;
                    }
                }

                if (ControlMode == 1)
                {
                    Total_Count++;
                    AutoCount++;
                    label_TestCnt.Text = AutoCount.ToString();

                    if (GlobalClass.g_nOKMarking == 1)
                    {
                        if (Fail_Count == 0)
                        {
                            Thread.Sleep(500);
                            SendAud("Marking");
                            SetMonitor("OK Marking....");
                        }
                        else
                        {
                            Thread.Sleep(500);
                            SendAud("OK");
                        }
                    }
                    else if (GlobalClass.g_nOKMarking == 2)
                    {
                        if (Fail_Count != 0)
                        {
                            Thread.Sleep(500);
                            SendAud("Marking");
                            SetMonitor("NG Marking....");
                        }
                        else
                        {
                            Thread.Sleep(500);
                            SendAud("OK");
                        }
                    }
                    else
                    {
                        Thread.Sleep(500);
                        SendAud("OK");
                    }
                }
                else if (ControlMode == 2)
                {
                    ManualCount++;
                    Thread.Sleep(500);
                    SendAud("OK");
                }
                else if (ControlMode == 3)
                {
                    AgingCount++;
                    label_TestCnt.Text = AgingCount.ToString();

                    Thread.Sleep(500);
                    SendAud("AG1");
                    AgingTimeCount = 0;
                    AgingStep = 0;
                }
                

                if (ControlMode == 1)
                {
                    Time_Check.Stop();
                    Time_Value = Time_Check.ElapsedMilliseconds * 0.001;
                    // Time_Check.Reset();
                    SetMonitor("Tact time " + Time_Value.ToString("N2"));
                }

                if (ControlMode == 1)
                {
                    if (AutoCount % (SaveLimiteCoiunt + 1) == 0)
                    {
                        string[] st;
                        FileNameChange = false;

                        st = Auto_SaveFilename.Split('-');
                        Auto_SaveFilename = st[0] + "-" + (Total_Count - 1);
                        textBox_FileName.Text = Auto_SaveFilename;
                        AutoCount = 1;
                        label_TestCnt.Text = AutoCount.ToString();
                        Auto_PassCount = 0;
                        label_PassCnt.Text = Auto_PassCount.ToString();
                        Auto_FailCount = 0;
                        label_FailCnt.Text = Auto_FailCount.ToString();
                    }
                }

                if (Fail_Count == 0)
                    SetResult(1);
                else
                    SetResult(0);

                SaveExcelData();
                TimeSet = false;
                SetMonitor("Test End....\r\n");

            }
            catch (Ivi.Driver.IOException ex)
            {
                TimeSet = false;
                SetMonitor("Driver error occured: " + ex.Message);
                SetResult(2);
                return;
            }

        }

        public bool Check_MinMax(double MIN, double MAX, Double VAL)
        {
            bool rtn = false;

            if (VAL <= MAX && VAL >= MIN)
                rtn = true;
            else
            {
                Fail_Count++;
                rtn = false;
            }
            
            return rtn;
        }

        public void GetSettingVal()
        {
            string strLine;
            string[] strData;

            StreamReader srTxt = new StreamReader(GlobalClass.g_sFileNames);
            while ((strLine = srTxt.ReadLine()) != null)
            {
                strData = strLine.Split('/');

                switch(Convert.ToInt32(strData[0]))
                {
                    case 1:
                        GlobalClass.g_sPassword = strData[2];
                        break;
                    case 2:
                        GlobalClass.g_sIPAddress = strData[2];
                        break;
                    case 3:
                        GlobalClass.g_sSerialPort = strData[2];
                        break;
                    case 4:
                        GlobalClass.g_nDataMode = Convert.ToInt32(strData[2]);
                        if(GlobalClass.g_nDataMode == 1)
                            label_Mode.Text = "TDR";
                        else if (GlobalClass.g_nDataMode == 1)
                            label_Mode.Text = "TDR/S-para";
                        else if (GlobalClass.g_nDataMode == 1)
                            label_Mode.Text = "S-para";
                        break;
                    case 5:
                        GlobalClass.g_sFilepath = strData[2];
                        label_FilePath.Text = GlobalClass.g_sFilepath;
                        break;
                    case 6:
                        GlobalClass.g_nOKMarking = Convert.ToInt32(strData[2]);
                        if (GlobalClass.g_nOKMarking == 1)
                            label_OKMarking.Text = "OK";
                        else if(GlobalClass.g_nOKMarking == 2)
                            label_OKMarking.Text = "NG";
                        else 
                            label_OKMarking.Text = "OFF";
                        
                            break;
                    case 7:
                        GlobalClass.g_nDelayTime = Convert.ToInt32(strData[2]);
                        break;
                    case 8:
                        GlobalClass.g_nChnnel = strData[2];
                        break;
                    case 9:
                        GlobalClass.g_nAgingTime = Convert.ToInt32(strData[2]);
                        break;
                }
            }
            
            srTxt.Close();
        }

        public void GetSettingMarker()
        {
            string strLine;
            string[] strData;
            string[] strData2;
            int LineCnt = 0;

            StreamReader srTxt = new StreamReader(GlobalClass.g_sFileTrcae);

            while ((strLine = srTxt.ReadLine()) != null)
            {
                if (LineCnt == 0)
                {
                    strData = strLine.Split('/');
                    strData2 = strData[0].Split('=');
                    GlobalClass.g_nTrace = Convert.ToInt32(strData2[1]);
                    label_ChNum.Text = GlobalClass.g_nTrace.ToString();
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
                }
                LineCnt++;
            }

            srTxt.Close();
        }

        public void GetStandardData()
        {
            string strLine;
            FileInfo fi = new FileInfo(GlobalClass.g_sStandardData);
            int LineCnt = 0;
            string[] strData;
            int len = 0;

            if (!fi.Exists)
            {
                GlobalClass.g_Standard_Data_Check = false;
                return;
            }

            StreamReader srTxt = new StreamReader(GlobalClass.g_sStandardData);

            while ((strLine = srTxt.ReadLine()) != null)
            {
                if (LineCnt >= 1)
                {
                    strData = strLine.Split(',');
                    len = strData.Length;

                    GlobalClass.g_Standard_Val[LineCnt].TraceName = strData[0];
                    GlobalClass.g_Standard_Val[LineCnt].Point_Count = len - 2;
                    GlobalClass.g_Standard_Val[LineCnt].Value = new double[len];

                    for (int i = 1; i < len - 1; i++)
                    {
                        GlobalClass.g_Standard_Val[LineCnt].Value[i] = Convert.ToDouble(strData[i]);
                    }
                }
                else
                {
                    strData = strLine.Split(',');
                    GlobalClass.g_nMargin = Convert.ToDouble(strData[2]);
                }
                LineCnt++;
            }

            srTxt.Close();
        }

        private void button_Setting_Click(object sender, EventArgs e)
        {
            if (TimeSet)
                return;

            if (AgingRun)
                return;

            GlobalClass.g_bLoginCheck = false;
            Login LoginDlg = new Login();
            LoginDlg.ShowDialog();

            if(GlobalClass.g_bLoginCheck)
            {
                ShowSetDlg();
                //StatusNowCount(true);
                if (GlobalClass.g_TracechangeCheck)
                {
                    ChangeTraceSet();

                    Auto_SaveFilename = textBox_FileName.Text;

                    string[] std = Auto_SaveFilename.Split('-');
                    Auto_SaveFilename = std[0];

                    SameNameCount = Check_ExcelData(Auto_SaveFilename);

                    if (SameNameCount != 0)
                        Auto_SaveFilename += "-" + SameNameCount;

                    textBox_FileName.Text = Auto_SaveFilename;

                    FileNameChange = true;
                    Total_Count = 0;
                    AutoCount = 0;
                    label_TestCnt.Text = AutoCount.ToString();
                    Auto_PassCount = 0;
                    label_PassCnt.Text = Auto_PassCount.ToString();
                    Auto_FailCount = 0;
                    label_FailCnt.Text = Auto_FailCount.ToString();

                    GlobalClass.g_TracechangeCheck = false;
                }
            }
        }

        public void ChangeTraceSet()
        {
            string Months = "";
            string Days = "";

            if (DateTime.Now.Month < 10)
                Months = "0" + DateTime.Now.Month;
            else
                Months = DateTime.Now.Month.ToString();

            if (DateTime.Now.Day < 10)
                Days = "0" + DateTime.Now.Day;
            else
                Days = DateTime.Now.Day.ToString();

            string SavePath = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "_" + textBox_FileName.Text + ".csv";

            FileInfo fi = new FileInfo(SavePath);

            if (fi.Exists)
            {
                GlobalClass.g_nTraceChangeCnt++;
                textBox_FileName.Text += "_" + GlobalClass.g_nTraceChangeCnt;
            }
        }

        public void ShowSetDlg()
        {
            GlobalClass.g_bSettingComplete = false;
            Form_Setting SettingDlg = new Form_Setting();
            SettingDlg.ShowDialog();

            if(GlobalClass.g_bSettingComplete)
            {
                GetSettingVal();
                GetSettingMarker();
            }
        }

        public void SetComplete()
        {
            switch(GlobalClass.g_nDataMode)
            {
                case 1:
                   this.label_Mode.Text = "TDR";
                    break;
                case 2:
                    this.label_Mode.Text = "TDR/S-para";
                    break;
                case 3:
                    this.label_Mode.Text = "S-para";
                    break;
            }

            label_FilePath.Text = GlobalClass.g_sFilepath;
            label_ChNum.Text = GlobalClass.g_nTrace.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //TestZNB_data();
            TimeSet = true;
            TimeCount = 0;
            //GetZNB_Data();

        }

        public void TestZNB_data()
        {
            //ManualCount++;

            int fail_num = 0;

            if (!CheckSavefolder())
            {
                TimeSet = false;
                SetMonitor("Test End....\r\n");
                return;
            }

            /*
            else if (ControlMode == 2)
            {
                if (textBox_FileName.Text != Manual_Filename)
                {
                    ManualCount = 0;
                    label_TestCnt.Text = ManualCount.ToString();
                    label_PassCnt.Text = "0";
                    label_FailCnt.Text = "0";
                }
            }
            else if (ControlMode == 3)
            {
                if (textBox_FileName.Text != Aging_Filename)
                {
                    Aging_fileCnt = 0;
                    AgingCount = 0;
                    label_TestCnt.Text = AgingCount.ToString();
                    Aging_PassCount = 0;
                    label_PassCnt.Text = Aging_PassCount.ToString();
                    Aging_FailCount = 0;
                    label_FailCnt.Text = Aging_FailCount.ToString();
                }
            }
            */
            Fail_Count = 0;
            Time_Check = new Stopwatch();
            Time_Check.Start();

            //textBox_Monitor.Text += "\r\nTest Start...";
            
            double tes = Convert.ToDouble(textBox_tes.Text);
            
            for (Measur_Count = 1; Measur_Count < GlobalClass.g_nTrace + 1; Measur_Count++)
            {
                Thread.Sleep(300);
                GlobalClass.g_sGetRS_Data[Measur_Count].TraceName = GlobalClass.g_sSpecRS_Data[Measur_Count].TraceName;
                fail_num = 0;
                switch (GlobalClass.g_sSpecRS_Data[Measur_Count].MK_Count)
                {
                    case 1:
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = 250.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                            fail_num++;

                        if (fail_num == 0)
                            SetPassFailLabel(Measur_Count, 1);
                        else
                            SetPassFailLabel(Measur_Count, 0);
                        break;
                    case 2:
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                            fail_num++;

                        if (fail_num == 0)
                            SetPassFailLabel(Measur_Count, 1);
                        else
                            SetPassFailLabel(Measur_Count, 0);
                        break;
                    case 3:
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);
                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                            fail_num++;

                        if (fail_num == 0)
                            SetPassFailLabel(Measur_Count, 1);
                        else
                            SetPassFailLabel(Measur_Count, 0);
                        break;
                    case 4:
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y = Math.Round((25.0 + (2 * Measur_Count) * 0.2));
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y);

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result)
                            fail_num++;

                        if (fail_num == 0)
                            SetPassFailLabel(Measur_Count, 1);
                        else
                            SetPassFailLabel(Measur_Count, 0);
                        break;
                    case 5:
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y = 25.0 + (2 * tes);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y = 25.0 + (2 * tes);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y = 25.0 + (2 * tes);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y = 25.0 + (2 * tes);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK5_X = 100.0;
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Y = 25.0 + (2 * tes);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK1_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK2_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK3_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK4_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Y);
                        GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Result = Check_MinMax(GlobalClass.g_sSpecRS_Data[Measur_Count].MK5_Y_MIN, GlobalClass.g_sSpecRS_Data[Measur_Count].MK5_Y_MAX, GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Y);

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK1_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK2_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK3_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK4_Result)
                            fail_num++;

                        if (!GlobalClass.g_sGetRS_Data[Measur_Count].MK5_Result)
                            fail_num++;

                        if (fail_num == 0)
                            SetPassFailLabel(Measur_Count, 1);
                        else
                            SetPassFailLabel(Measur_Count, 0);
                        break;
                }
            }

            if (ControlMode == 1)
            {
                Total_Count++;
                AutoCount++;
                label_TestCnt.Text = AutoCount.ToString();

                if (GlobalClass.g_nOKMarking == 1)
                {
                    Thread.Sleep(500);
                    SendAud("AutoMK");////
                    SetMonitor("Marking....\r\n");
                    //Thread.Sleep(800);
                    //SendAud("OK");
                }
                else if (GlobalClass.g_nOKMarking == 2)
                {
                    Thread.Sleep(500);
                    SendAud("AutoMK");/////
                    SetMonitor("Marking....\r\n");
                    //Thread.Sleep(800);
                    //SendAud("OK");
                }
                else
                {
                    Thread.Sleep(500);
                    SendAud("OK");
                }
            }
            else if (ControlMode == 2)
            {
                ManualCount++;
                Thread.Sleep(500);
                SendAud("OK");
            }
            else if (ControlMode == 3)
            {
                AgingCount++;
                label_TestCnt.Text = AgingCount.ToString();

                if (AgingCount == SetAgingCnt)
                {
                    //AgingCount = 0;
                    //timer_Aging.Stop();
                    //AgingRun = false;
                    //SetAgingStart(AgingRun);
                }

                Thread.Sleep(500);
                SendAud("AG1");
                AgingTimeCount = 0;
                AgingStep = 0;
            }

            if (ControlMode == 1)
            {
                Time_Check.Stop();
                Time_Value = Time_Check.ElapsedMilliseconds * 0.001;
                // Time_Check.Reset();
                SetMonitor("Tact time " + Time_Value.ToString("N2") + "\r\n");
            }

            if (ControlMode == 1)
            {
                if (AutoCount % (SaveLimiteCoiunt + 1) == 0)
                {
                    string[] st;
                    FileNameChange = false;

                    st = Auto_SaveFilename.Split('-');
                    Auto_SaveFilename = st[0] + "-" + (Total_Count - 1);
                    textBox_FileName.Text = Auto_SaveFilename;
                    AutoCount = 1;
                    label_TestCnt.Text = AutoCount.ToString();
                    Auto_PassCount = 0;
                    label_PassCnt.Text = Auto_PassCount.ToString();
                    Auto_FailCount = 0;
                    label_FailCnt.Text = Auto_FailCount.ToString();
                }
            }

            if (Fail_Count == 0)
                SetResult(1);
            else
                SetResult(0);

            SaveExcelData();
            TimeSet = false;
            SetMonitor("Test End....\r\n");
        }

        public void SaveExcelData()
        {
            FileInfo fileInfo;
            ExcelPackage pkg = new ExcelPackage();
            ExcelWorksheet ws;
            var worksheet = pkg.Workbook.Worksheets.Add("Sheet1");
            string SavePath = "";
            string Months = "";
            string Days = "";
            string Funtions = "";

            int col_Num = 1;
            int row_Num = 0;
            int avg_Num = 0;

            if (DateTime.Now.Month < 10)
                Months = "0" + DateTime.Now.Month;
            else
                Months = DateTime.Now.Month.ToString();

            if (DateTime.Now.Day < 10)
                Days = "0" + DateTime.Now.Day;
            else
                Days = DateTime.Now.Day.ToString();

            if (ControlMode == 1)
                SavePath = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "-" + Auto_SaveFilename + ".xlsx";
            else if (ControlMode == 2)
                SavePath = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "-" + Manual_Filename + ".xlsx";
            else if (ControlMode == 3)
                SavePath = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "-" + Aging_Filename + ".xlsx";

            FileInfo fi = new FileInfo(SavePath);

            if (!fi.Exists)
            {
                FileNameChange = false;
                worksheet.Cells[1, col_Num++].Value = "No";
                worksheet.Cells[1, col_Num++].Value = "Day";
                worksheet.Cells[1, col_Num++].Value = "Time";
                worksheet.Cells[1, col_Num++].Value = "Model";
                worksheet.Cells[1, col_Num++].Value = "Val";

                worksheet.Cells["A2:D3"].Merge = true;
                worksheet.Cells["A2"].Value = "기준 설정값";
                worksheet.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Cells["A2"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                worksheet.Cells["A4:D6"].Merge = true;
                worksheet.Cells["A4"].Value = "검사결과";
                worksheet.Cells["A4"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Cells["A4"].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                for (int num = 1; num <= GlobalClass.g_nTrace; num++)
                {
                    for (int i = 1; i <= GlobalClass.g_sSpecRS_Data[num].MK_Count; i++)
                    {
                        worksheet.Cells[1, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].TraceName + "_Mk" + i;
                    }
                }
                worksheet.Cells[1, col_Num++].Value = "Tact Time";
                worksheet.Cells[1, col_Num++].Value = "Result";

                col_Num = 5;
                worksheet.Cells[2, col_Num].Value = "MIN";
                worksheet.Cells[3, col_Num++].Value = "MAX";

                for (int num = 1; num <= GlobalClass.g_nTrace; num++)
                {
                    switch (GlobalClass.g_sSpecRS_Data[num].MK_Count)
                    {
                        case 1:
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MAX;
                            break;
                        case 2:
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MAX;
                            break;
                        case 3:
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MAX;
                            break;
                        case 4:
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK4_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK4_Y_MAX;
                            break;
                        case 5:
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK1_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK2_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK3_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK4_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK4_Y_MAX;
                            worksheet.Cells[2, col_Num].Value = GlobalClass.g_sSpecRS_Data[num].MK5_Y_MIN;
                            worksheet.Cells[3, col_Num++].Value = GlobalClass.g_sSpecRS_Data[num].MK5_Y_MAX;
                            break;
                    }
                    pkg.SaveAs(new FileInfo(SavePath));                    
                }
            }

            fileInfo = new FileInfo(SavePath);
            pkg = new ExcelPackage(fileInfo);
            ws = pkg.Workbook.Worksheets["Sheet1"];
            // var worksheet = pkg.Workbook.Worksheets.Add("Sheet1");

            col_Num = 1;
            if (ControlMode == 1)
            {
                row_Num = AutoCount + 6;
                ws.Cells[row_Num, col_Num++].Value = AutoCount;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Year + "-" + Months + "-" + Days;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                ws.Cells[row_Num, col_Num++].Value = Auto_SaveFilename;
            }
            else if (ControlMode == 2)
            {
                row_Num = ManualCount + 6;
                ws.Cells[row_Num, col_Num++].Value = ManualCount;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Year + "-" + Months + "-" + Days;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                ws.Cells[row_Num, col_Num++].Value = Manual_Filename;
            }
            else if (ControlMode == 3)
            {
                row_Num = AgingCount + 6;
                ws.Cells[row_Num, col_Num++].Value = AgingCount;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Year + "-" + Months + "-" + Days;
                ws.Cells[row_Num, col_Num++].Value = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                ws.Cells[row_Num, col_Num++].Value = Aging_Filename;
            }
            ws.Cells[row_Num, col_Num].Value = "";
            
            ws.Cells[4, col_Num].Value = "MIN";
            ws.Cells[5, col_Num].Value = "MAX";
            ws.Cells[6, col_Num++].Value = "AVG";

            var Start = ws.Cells[1, 1];
            var End = ws.Cells[1, 1];

            avg_Num = 6;
            for (int num = 1; num <= GlobalClass.g_nTrace; num++)
            {
                for(int i = 0; i < GlobalClass.g_sSpecRS_Data[num].MK_Count; i++)
                {
                    Start = ws.Cells[7, avg_Num];
                    End = ws.Cells[row_Num, avg_Num];
                    Funtions = $"MIN({Start.Address}:{End.Address})";
                    ws.Cells[4, avg_Num].Formula = Funtions;
                    ws.Cells[4, avg_Num].Style.Numberformat.Format = "0";
                    Funtions = $"MAX({Start.Address}:{End.Address})";
                    ws.Cells[5, avg_Num].Formula = Funtions;
                    ws.Cells[5, avg_Num].Style.Numberformat.Format = "0";
                    Funtions = $"AVERAGE({Start.Address}:{End.Address})";
                    ws.Cells[6, avg_Num].Formula = Funtions;
                    ws.Cells[6, avg_Num].Style.Numberformat.Format = "0";
                    avg_Num++;
                }

                switch (GlobalClass.g_sSpecRS_Data[num].MK_Count)
                {
                    case 1:
                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK1_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK1_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                        break;
                    case 2:
                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK1_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK1_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK2_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK2_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                        break;
                    case 3:
                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK1_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK1_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                           

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK2_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK2_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                           

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK3_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK3_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                        break;
                    case 4:
                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK1_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK1_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK2_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK2_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK3_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK3_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK4_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK4_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                        break;
                    case 5:
                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK1_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK1_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK2_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK2_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK3_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK3_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK4_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK4_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        }
                            

                        ws.Cells[row_Num, col_Num++].Value = GlobalClass.g_sGetRS_Data[num].MK5_Y;
                        if (!GlobalClass.g_sGetRS_Data[num].MK5_Result)
                        {
                            ws.Cells[row_Num, col_Num - 1].Style.Font.Color.SetColor(Color.Red);
                        } 
                        break;
                }
            }

            ws.Cells[row_Num, col_Num++].Value = Convert.ToDouble(Time_Value.ToString("N2"));

            if (Fail_Count == 0)
            {
                ws.Cells[row_Num, col_Num++].Value = "PASS";
            }
            else
            {
                ws.Cells[row_Num, col_Num++].Value = "FAIL";
            }

            pkg.Save();
            pkg.Dispose();
        }

        public void CheckDataOpen()
        {
            string Y_val;
            double start;
            double stop;
            int sweepPoints;
            int OpenCount = 0;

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

                if((GlobalClass.g_Standard_Val[i].Value[55] + 200) > values[54])
                {
                    OpenCount++;
                }
            }

            if(OpenCount == 0)
            {
                CheckLine = false;

                if (ControlMode == 1)
                {
                    SendAud("Next");
                    SetMonitor("Next Sample...\r\n");
                }
                else if (ControlMode == 3)
                {
                    SendAud("AG2");
                }
            }
        }

        public void SetPassFailLabel(int TrcNum, int Results)
        {
            Label Panel_Trc = Controls.Find("label_Trc" + TrcNum.ToString(), true)[0] as Label;
            if (Results == 0)
                Panel_Trc.BackColor = Color.Red;
            else if(Results == 1)
                Panel_Trc.BackColor = Color.LimeGreen;
            else if(Results == 2)
                Panel_Trc.BackColor = Color.DimGray;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SendAud("Next");
            //SaveRS_Data();
            //ConnectRsZNB();
        }

        private void button_Start_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            TraceSet dlg = new TraceSet();
            dlg.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SendAud(textBox_Send.Text);
        }

        public void SendAud(string strAud)
        {
            /*
                        sendByte[len++] = 0x2;
                        sendByte[len++] = (byte)strAud[0];
                        sendByte[len++] = (byte)strAud[1];
                        sendByte[len++] = (byte)strAud[2];
                        sendByte[len++] = 0x3;
            */
            if (m_boolAudZPort)
                m_srAudPort.Write(strAud);
        }

        private void button_AutoMode_Click(object sender, EventArgs e)
        {
            if (TimeSet)
                return;

            if (AgingRun)
                return;

            GlobalClass.g_bLoginCheck = false;
            Login LoginDlg = new Login();
            LoginDlg.ShowDialog();

            if (GlobalClass.g_bLoginCheck)
            {
                textBox_FileName.Text = Auto_SaveFilename;
                label_TestCnt.Text = AutoCount.ToString();
                label_PassCnt.Text = Auto_PassCount.ToString();
                label_FailCnt.Text = Auto_FailCount.ToString();

                ControlMode = 1;
                SendAud("Auto");
                label_CntMode.Text = "Auto";
                button_ManualMar.Visible = false;
                button_Marking.Visible = false;
                SetResult(2);
                AgingMode = false;
                SetAgingMode(AgingMode);
            }

        }

        private void button_ManualMode_Click(object sender, EventArgs e)
        {
            if (TimeSet)
                return;

            if (AgingRun)
                return;

            //       if (!m_boolAudZPort)
            //           return;

            GlobalClass.g_bLoginCheck = false;
            Login LoginDlg = new Login();
            LoginDlg.ShowDialog();

            if (GlobalClass.g_bLoginCheck)
            {
                string[] std = Auto_SaveFilename.Split('-');
                Manual_Filename = std[0] + "[Manual]";

                SameNameCount = Check_ExcelData(Manual_Filename);

                if (SameNameCount != 0)
                {
                    ManualCount = 0;
                    Manual_Filename += "-" + SameNameCount;
                }

                textBox_FileName.Text = Manual_Filename;

                label_TestCnt.Text = "0";
                label_PassCnt.Text = "0";
                label_FailCnt.Text = "0";

                Mar_Manual = false;
                ControlMode = 2;
                SendAud("Manual");
                label_CntMode.Text = "Manual";
                button_ManualMar.Visible = true;
                button_Marking.Visible = true;
                SetResult(2);
                AgingMode = false;
                SetAgingMode(AgingMode);
            }
        }

        public void SetResult(int res)
        {
            if(res == 1)
            { 
                label_Resual.Text = "PASS";
                panel_Result.BackColor = Color.LimeGreen;
                ResultVal = true;
                if (ControlMode == 1)
                {
                    Auto_PassCount++;
                    label_PassCnt.Text = Auto_PassCount.ToString();
                }
                else if(ControlMode == 3)
                {
                    Aging_PassCount++;
                    label_PassCnt.Text = Aging_PassCount.ToString();
                }
            }
            else if (res == 0)
            {
                label_Resual.Text = "FAIL";
                panel_Result.BackColor = Color.Red;
                ResultVal = false;
                if (ControlMode == 1)
                {
                    Auto_FailCount++;
                    label_FailCnt.Text = Auto_FailCount.ToString();
                }
                else if(ControlMode == 3)
                {
                    Aging_FailCount++;
                    label_FailCnt.Text = Aging_FailCount.ToString();
                }
            }
            else if (res == 2)
            {
                label_Resual.Text = "None";
                panel_Result.BackColor = Color.DimGray;

                for (int i = 1; i < GlobalClass.g_nTrace + 1; i++)
                    SetPassFailLabel(i,2);
            }
            else if (res == 4)
            {
                label_Resual.Text = "Test Progress";
                panel_Result.BackColor = Color.Navy;
            }
            else if (res == 5)
            {
                label_Resual.Text = "Test Progress";
                panel_Result.BackColor = Color.Lavender;
            }
        }
        
        public  void TextBoxControl(bool cont)
        {
            if(cont)
            {

            }
            else
            {

            }
        }

        bool CheckLine = false;
        private void timer_Measur_Tick(object sender, EventArgs e)
        {
            if(TimeSet)
            {
                if (TimeCount == 0)
                {
                    textBox_Monitor.Text = "Auto Test Start...\r\n";
                    Time_Check = new Stopwatch();
                    Time_Check.Start();
                    TimeCount++;
                    SetMonitor(TimeCount + "...");
                    SetResult(2);

                    if (NowDsys != DateTime.Now.Day.ToString())
                    {
                        string[] st = Auto_SaveFilename.Split('-');

                        Auto_SaveFilename = st[0];
                        textBox_FileName.Text = Auto_SaveFilename;
                        NowDsys = DateTime.Now.Day.ToString();

                        Total_Count = 0;
                        AutoCount = 0;
                        label_TestCnt.Text = AutoCount.ToString();
                        Auto_PassCount = 0;
                        label_PassCnt.Text = Auto_PassCount.ToString();
                        Auto_FailCount = 0;
                        label_FailCnt.Text = Auto_FailCount.ToString();
                    }

                    if (ControlMode == 1)
                    {
                        if (textBox_FileName.Text != Auto_SaveFilename)
                        {
                            Auto_SaveFilename = textBox_FileName.Text;

                            string[] std = Auto_SaveFilename.Split('-');
                            Auto_SaveFilename = std[0];

                            SameNameCount = Check_ExcelData(Auto_SaveFilename);

                            if (SameNameCount != 0)
                                Auto_SaveFilename += "-" + SameNameCount;

                            textBox_FileName.Text = Auto_SaveFilename;

                            FileNameChange = true;
                            Total_Count = 0;
                            AutoCount = 0;
                            label_TestCnt.Text = AutoCount.ToString();
                            Auto_PassCount = 0;
                            label_PassCnt.Text = Auto_PassCount.ToString();
                            Auto_FailCount = 0;
                            label_FailCnt.Text = Auto_FailCount.ToString();
                        }
                        else
                        {

                        }
                    }
                }
                else if (TimeCount == GlobalClass.g_nDelayTime)
                {
                    CheckLine = true;
                    CheckLineCount = 0;
                    SetMonitor("\r\n");
                    TimeCount = 0;
                    GetZNB_Data();
                    //TestZNB_data();
                    TimeCount++;
                }
                else
                {
                    TimeCount++;
                    SetMonitor(TimeCount + "...");
                    if ((TimeCount % 2) == 0)
                        SetResult(4);
                    else
                        SetResult(5);

                    if(TimeCount == 3)
                    {
                        //SendAud("AutoOff");
                    }
                }
            }
            else
            {
                if(CheckLine)
                {
                    if (CheckLineCount == 2)
                    {
                        CheckLineCount = 0;
                        CheckDataOpen();
                    }
                    else
                    {
                        CheckLineCount++;
                    }
                }
            }
        }

        private void button_ManualMar_Click(object sender, EventArgs e)
        {
            if(Mar_Manual)
            {
                if (textBox_FileName.Text != Manual_Filename)
                {
                    ManualCount = 0;
                    string[] std = textBox_FileName.Text.Split('-');
                    Manual_Filename = std[0];
                    SameNameCount = Check_ExcelData(Manual_Filename);

                    if (SameNameCount != 0)
                    {
                        std = textBox_FileName.Text.Split('-');
                        Manual_Filename = std[0] + "-" + SameNameCount; ;
                    }
                    textBox_FileName.Text = Manual_Filename;
                }

                textBox_Monitor.Text = "Manual Test Start...\r\n";
                //TestZNB_data();
                GetZNB_Data();
            }
            //TestZNB_data();
        }

        int Znb_cont_Count = 0;
        private void label_ZNB_Con_Click(object sender, EventArgs e)
        {
            Znb_cont_Count++;
            if(Znb_cont_Count == 6)
            {
                SetMonitor("TCP/IP Reconnect \r\n");
                ConnectRsZNB();
                Znb_cont_Count = 0;
            }
        }

        int Cnt_cont_Count = 0;
        private void label_Serial_Click(object sender, EventArgs e)
        {
            Cnt_cont_Count++;
            if(Cnt_cont_Count == 6)
            {
                SetMonitor("Control Board Reconnect \r\n");
                SetOpenAudPort(GlobalClass.g_sSerialPort, 9600, 8, "1bit");
                Cnt_cont_Count = 0;
            }
        }

        private void button_Aging_Click(object sender, EventArgs e)
        {
            if (TimeSet)
                return;

            if (AgingRun)
                return;

         //   if (!m_boolAudZPort)
         //       return;

            GlobalClass.g_bLoginCheck = false;
            Login LoginDlg = new Login();
            LoginDlg.ShowDialog();

            if (GlobalClass.g_bLoginCheck)
            {
                string[] std = Auto_SaveFilename.Split('-');
                Aging_Filename = std[0] + "[Aging]";

                SameNameCount = Check_ExcelData(Aging_Filename);

                if (SameNameCount != 0)
                    Aging_Filename += "-" + SameNameCount;

                textBox_FileName.Text = Aging_Filename;

                AgingStep = 0;
                AgingTimeCount = 0;
                AgingCount = 0;
                Aging_FailCount = 0;
                Aging_PassCount = 0;

                label_TestCnt.Text = AgingCount.ToString();
                label_PassCnt.Text = Aging_PassCount.ToString();
                label_FailCnt.Text = Aging_FailCount.ToString();

                SendAud("Aging");
                label_CntMode.Text = "Aging";
                button_ManualMar.Visible = false;
                button_Marking.Visible = false;
                ControlMode = 3;
                AgingMode = true;
                SetResult(2);
                SetAgingMode(AgingMode);
            }
        }

        int SameNameCount = 0;
        public int Check_ExcelData(string checkNames)
        {
            int rtnNum = 0;
            string Months;
            string Days;
            string[] st;

            if (DateTime.Now.Month < 10)
                Months = "0" + DateTime.Now.Month;
            else
                Months = DateTime.Now.Month.ToString();

            if (DateTime.Now.Day < 10)
                Days = "0" + DateTime.Now.Day;
            else
                Days = DateTime.Now.Day.ToString();

            st = checkNames.Split('-');
            checkNames = st[0];

            string filepaths = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "-" + checkNames + ".xlsx";

            FileInfo fi = new FileInfo(filepaths);
            
            if (fi.Exists)
            {
                for(; ; )
                {
                    rtnNum++;
                    filepaths = GlobalClass.g_sFilepath + "\\" + DateTime.Now.Year + Months + Days + "-" + checkNames + "-" + rtnNum + ".xlsx";
                    FileInfo fis = new FileInfo(filepaths);
                    if (!fis.Exists)
                    {
                        break;
                    }
                }
            }

            return rtnNum;
        }

        public void SetAgingMode(bool AgingMode)
        {
            if(AgingMode)
            {
                panel_Result.Size = new Size(336, 130);
                label_Resual.Location = new Point(3, 40);
                label_Resual.Size = new Size(336, 60);
                label_Aging.Visible = true;
                textBox_AgingCnt.Visible = true;
                button_AgingStart.Visible = true;
                timer_Measur.Stop();
                timer_Aging.Start();
            }
            else
            {
                panel_Result.Size = new Size(560, 130);
                label_Resual.Location = new Point(105, 40);
                label_Resual.Size = new Size(340, 60);
                label_Aging.Visible = false;
                textBox_AgingCnt.Visible = false;
                button_AgingStart.Visible = false;
                timer_Measur.Start();
                timer_Aging.Stop();
            }
        }

        int CheckLineCount = 0;
        int AgingTimeCount = 0;
        private void timer_Aging_Tick(object sender, EventArgs e)
        {
            if(AgingRun)
            {
                switch(AgingStep)
                {
                    case 1:
                        AgingRun = false;
                        SetAgingStart(AgingRun);
                        AgingStep = 2;
                        break;
                    case 2:
                        if(CheckLineCount == 2)
                        {
                            CheckLineCount = 0;
                            CheckDataOpen();
                        }
                        else
                        {
                            CheckLineCount++;
                        }                        
                        break;
                    case 3:
                        if (AgingTimeCount == GlobalClass.g_nAgingTime)
                        {
                            CheckLineCount = 0;
                            CheckLine = true;
                            SetMonitor("\r\nTest Start....");
                            GetZNB_Data();
                            //TestZNB_data();
                            AgingStep = 4;
                        }
                        else
                        {
                            if (AgingTimeCount == 0)
                                SetResult(2);

                            AgingTimeCount++;
                            SetMonitor(AgingTimeCount + "...");
                            if ((AgingTimeCount % 2) == 0)
                                SetResult(4);
                            else
                                SetResult(5);

                            if (AgingTimeCount == 3)
                            {
                               // SendAud("AutoOff");
                            }

                        }

                        break;
                }
            }
        }

        int SetAgingCnt = 0;
        private void button_AgingStart_Click(object sender, EventArgs e)
        {
            if(!AgingRun)
            {
                AgingRun = true;
                SetAgingStart(AgingRun);
            }
            else
            {
                AgingRun = false;
                SetAgingStart(AgingRun);
            }
        } 

        public void SetAgingStart(bool Chbool)
        {
            if (Chbool)
            {
                AgingStep = 0;
                AgingTimeCount = 0;
                AgingCount = 0;
                Aging_FailCount = 0;
                Aging_PassCount = 0;

                label_TestCnt.Text = AgingCount.ToString();
                label_PassCnt.Text = Aging_FailCount.ToString();
                label_FailCnt.Text = Aging_PassCount.ToString();

                if(textBox_FileName.Text != Aging_Filename)
                {
                    string[] std = textBox_FileName.Text.Split('-');
                    Aging_Filename = std[0];
                }

                SameNameCount = Check_ExcelData(Aging_Filename);

                if (SameNameCount != 0)
                {
                    string[] std = textBox_FileName.Text.Split('-');
                    Aging_Filename = std[0] + "-" + SameNameCount; ;
                }

                textBox_FileName.Text = Aging_Filename;

                //Thread.Sleep(500);
                SendAud("AG1");
                SetAgingCnt = Convert.ToInt32(textBox_AgingCnt.Text); 
                timer_Aging.Start();
                button_AgingStart.Text = "Aging Stop";
            }
            else
            {
                AgingTimeCount = 0;
                //Thread.Sleep(500);
                SendAud("AG0");
                SetAgingCnt = Convert.ToInt32(textBox_AgingCnt.Text);
                Aging_PassCount = 0;
                Aging_FailCount = 0;
                timer_Aging.Stop();
                SetMonitor("Aging Test Stop....\r\n");
                button_AgingStart.Text = "Aging Start";
            }
        }
        bool ManualMarking = false;
        private void button_Marking_Click(object sender, EventArgs e)
        {
            if (Mar_Manual)
            {
                ManualMarking = true;
                SendAud("Marking");
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            StatusNowCount(false);
        }

        private void button_testCount_Click(object sender, EventArgs e)
        {
            AutoCount = 0;
            Auto_PassCount = 0;
            Auto_FailCount = 0;

            label_TestCnt.Text = AutoCount.ToString();
            label_PassCnt.Text = Auto_PassCount.ToString();
            label_FailCnt.Text = Auto_FailCount.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SaveExcelData();
        }

        private void textBox_FileName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '-')
            {
                e.Handled = true; // 입력 차단
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AgingRun = true;
            AgingStep = 3;
        }
    }
}
