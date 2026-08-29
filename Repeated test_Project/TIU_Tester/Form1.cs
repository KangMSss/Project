using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using System.IO;

namespace TIU_Tester
{
    public partial class Form1 : Form
    {
        int SetTestCount = 0;
        int NowCount = 0;
        int TimeMode = 0;
        int Steps = 0;
        double Res_Val = 100.0;

        int SensorMode = 0;

        bool LockOn = false;
        bool LockOff = false;

        SerialPort m_srAudPort = new SerialPort();
        Boolean m_boolAudZPort = false;

        SerialPort m_srResPort = new SerialPort();
        Boolean m_boolResPort = false;
        bool m_bResValueCheck = false;

        int n_Sensor1 = 0;
        int n_Sensor2 = 0;
        int n_Sensor5 = 0;
        int n_Sensor6 = 0;

        int n_Sensor1_Cnt = 0;
        int n_Sensor2_Cnt = 0;
        int n_Sensor5_Cnt = 0;
        int n_Sensor6_Cnt = 0;

        double n_Sensor5_1 = 0.0;
        double n_Sensor3 = 0.0;
        double n_Sensor4 = 0.0;
        double n_Sensor6_1 = 0.0;

        int n_Sensor_Z1 = 0;
        int n_Sensor_Z2 = 0;

        Boolean n_Sensor1_ON = false;
        Boolean n_Sensor2_ON = false;
        Boolean n_Sensor5_ON = false;
        Boolean n_Sensor6_ON = false;
        Boolean n_SensorZ1_ON = false;
        Boolean n_SensorZ2_ON = false;

        bool m_bSensorSend = false;

        Boolean Sensor_Data_Recive = false;

        Double fixedResistor = 1.62;

        public Form1()
        {
            InitializeComponent();
        }

        private void button_Cont_Click(object sender, EventArgs e)
        {
            SetOpenAudPort(textBox_Com.Text, 115200, 8, "1bit");
            SetOpenResPort(textBox_Res.Text, 9600, 8, "1bit");
        }

        public void SetOpenResPort(string m_sPortNum, int m_nBaudRate, int m_nBitsNum, string m_nStopNum)
        {
            // todo: 시리얼 포트 오픈 함수
            try
            {
                if (m_sPortNum == "0")
                    return;

                m_srResPort.PortName = m_sPortNum;
                m_srResPort.BaudRate = m_nBaudRate;

                if (m_nStopNum == "1bit")
                    m_srResPort.StopBits = StopBits.One;
                else
                    m_srResPort.StopBits = StopBits.Two;

                m_srResPort.DataBits = m_nBitsNum;
                m_srResPort.Parity = Parity.None;
                m_srResPort.Handshake = Handshake.None;
                m_srResPort.DataReceived += new SerialDataReceivedEventHandler(GetResDataReciveHandler);

                m_srResPort.Open();
                m_boolResPort = true;
                label_Rcon.Text = "Res : ON";
                //MessageBox.Show("Resistance Serial Port Open");


                //m_TimerSave.Start();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Rcon.Text = "Res : OFF";
            }
        }

        Boolean ResDataCheckBOOL = false;
        private void GetResDataReciveHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string m_sReciveData;
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {
                m_sReciveData = m_srResPort.ReadExisting();
                //m_sPartData = m_sReciveData.Split('-');
                Res_Val = ParsingResData(m_sReciveData);

                if(m_bResValueCheck)
                    SetTextData(label_Res, Res_Val.ToString("N3"));

            }
            catch
            {

            }
        }

        public void SendResValue()
        {
            m_sResValueCheck = "";
            //m_SendRes = true;
            SetResDataSend(":FETch? LIMit\r\n");
        }

        public void SetResDataSend(string sends)//컨트롤 보드 리셋 함수
        {
            try
            {
                int len = 0;

                byte[] sendByte = new byte[30];
                for (int i = 0; i < sends.Length; i++)
                {
                    sendByte[len++] = (byte)sends[i];
                }

                if (m_boolResPort)
                    m_srResPort.Write(sendByte, 0, len);
                //sendByte[len++] = 0x3;
                Thread.Sleep(100);
            }
            catch
            {

            }
            // todo: 컨트롤 보드로 리셋 신호 전송 함수
        }

        void SetTextData(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                txts.Text = data1;
            }));
        }

        string m_sResValueCheck;
        int m_nResDefualt = 0;
        public double ParsingResData(string str)
        {
            double rtn = 0.0;
            string val = "";

            for (int i = 0; i < str.Length; i++)
            {
                switch (str[i])
                {
                    case '1':
                        m_sResValueCheck += "1";
                        break;
                    case '2':
                        m_sResValueCheck += "2";
                        break;
                    case '3':
                        m_sResValueCheck += "3";
                        break;
                    case '4':
                        m_sResValueCheck += "4";
                        break;
                    case '5':
                        m_sResValueCheck += "5";
                        break;
                    case '6':
                        m_sResValueCheck += "6";
                        break;
                    case '7':
                        m_sResValueCheck += "7";
                        break;
                    case '8':
                        m_sResValueCheck += "8";
                        break;
                    case '9':
                        m_sResValueCheck += "9";
                        break;
                    case '0':
                        m_sResValueCheck += "0";
                        break;
                    case '.':
                        m_sResValueCheck += ".";
                        break;
                    case 'E':
                        m_bResValueCheck = true;
                        break;
                }

                if (m_bResValueCheck)
                {
                    if (str[i] == 'E')
                        val = "";
                    else if (str[i] == ',')
                        m_nResDefualt = Convert.ToInt32(val);
                    else
                        val += str[i];
                }
            }

            /*
            if(0.0 > Convert.ToDouble(val))
                rtn = Convert.ToDouble(m_sResValueCheck);
            else if (0.0 == Convert.ToDouble(val))
                rtn = Convert.ToDouble(m_sResValueCheck) * 1000;
            else if (3.0 == Convert.ToDouble(val))
                rtn = Convert.ToDouble(m_sResValueCheck);
            else
                rtn = Convert.ToDouble(m_sResValueCheck) * 0;

            if (m_bResValueCheck)
                rtn = Convert.ToDouble(m_sResValueCheck);
                */

            rtn = Convert.ToDouble(m_sResValueCheck);
            return rtn;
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
                label_Cont.Text = "Relay Board : ON";
                MessageBox.Show("Serial Port Open");

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Cont.Text = "Relay Board : OFF";
                m_boolAudZPort = false;
            }
        }

        string m_sReciveData = "";
        private void GetAudDataReciveHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string[] sPl;
            string Strs;
            DateTime now = DateTime.Now; ;
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {
                m_sReciveData += m_srAudPort.ReadExisting();
                //ReciveBuffer.Append(m_sReciveData);

                if (m_sReciveData.Contains("\n"))
                {
                    if (m_sReciveData.Contains("DVM"))
                    {
                        SetText(textBox_Monitor, "DVM Check");
                        Steps++;
                    }
                    
                    if (m_sReciveData.Contains("End"))
                    {
                        Steps = 12;
                        //SetText(textBox_Monitor, NowCount + "회 종료");
                    }

                    if (m_sReciveData.Contains("SN"))
                    {
                        SetTextVal(textBox_ResVal, m_sReciveData);

                        Sensor_Data_Recive = true;
                        sPl = m_sReciveData.Split('-');

                        n_Sensor1 = Convert.ToInt32(sPl[2]);
                        n_Sensor2 = Convert.ToInt32(sPl[3]);
                        n_Sensor5 = Convert.ToInt32(sPl[4]);
                        n_Sensor6 = Convert.ToInt32(sPl[5]);

  
                        n_Sensor5_1 = Convert.ToDouble(sPl[6]);
                        n_Sensor3 = Convert.ToDouble(sPl[7]);
                        n_Sensor4 = Convert.ToDouble(sPl[8]);
                        n_Sensor6_1 = Convert.ToDouble(sPl[9]);

                        n_Sensor_Z1 = Convert.ToInt32(sPl[10]);
                        n_Sensor_Z2 = Convert.ToInt32(sPl[11]);

                        SetTextSenVal();

                        if (TimeMode == 1)
                        {
                            if(Steps == 0)
                            {
                               if(n_Sensor_Z1 == 11)
                                {
                                    n_SensorZ1_ON = true;
                                    n_SensorZ2_ON = false;
                                }
                            }
                            else if (Steps == 1)
                            {
                                if (n_Sensor1 == 11 && n_Sensor2 == 11)
                                {
                                    n_Sensor1_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 1,2 : HIGH \r\n");
                                    n_Sensor1_ON = true;
                                }
                            }
                            else if (Steps == 5)
                            {
                                if (n_Sensor5 == 11)
                                {
                                    n_Sensor5_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 5 : HIGH \r\n");
                                    n_Sensor5_ON = true;
                                }
                            }
                            else if (Steps == 8)
                            {
                                if (n_Sensor6 == 11)
                                {
                                    n_Sensor6_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 6 : HIGH \r\n");
                                    n_Sensor6_ON = true;
                                }
                            }
                        }
                        else if (TimeMode == 3)
                        {
                            if (Steps == 2)
                            {
                                if (n_Sensor6 == 10)
                                {
                                    n_Sensor6_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 6 : LOW \r\n");
                                    n_Sensor6_ON = false;
                                }
                            }
                            else if (Steps == 5)
                            {
                                if(n_Sensor5 == 10)
                                {
                                    n_Sensor5_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 5 : LOW \r\n");
                                    n_Sensor5_ON = false;
                                }
                             }
                            else if (Steps == 9)
                            {
                                if (n_Sensor1 == 10 && n_Sensor2 == 10)
                                {
                                    n_Sensor1_Cnt++;
                                    SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : Sensor 1,2 : LOW \r\n");
                                    n_Sensor1_ON = false;
                                }
                            }
                            else if (Steps == 12)
                            {
                                if (n_Sensor_Z2 == 11)
                                {
                                    n_SensorZ2_ON = true;
                                    n_SensorZ1_ON = false;
                                }
                            }
                        }

                    }
                    else
                    {
                        SetText(textBox_Monitor, now.ToString("HH:mm:ss.ff") + " : ");
                        SetText(textBox_Monitor, m_sReciveData);

                        if(m_sReciveData.Contains("[0]"))
                            Steps = 0;
                        else if (m_sReciveData.Contains("[1]"))
                            Steps = 1;
                        else if (m_sReciveData.Contains("[2]"))
                            Steps = 2;
                        if (m_sReciveData.Contains("[3]"))
                            Steps = 3;
                        else if (m_sReciveData.Contains("[4]"))
                            Steps = 4;
                        else if (m_sReciveData.Contains("[5]"))
                            Steps = 5;
                        if (m_sReciveData.Contains("[6]"))
                            Steps = 6;
                        else if (m_sReciveData.Contains("[7]"))
                            Steps = 7;
                        else if (m_sReciveData.Contains("[8]"))
                            Steps = 8;
                        if (m_sReciveData.Contains("[9]"))
                            Steps = 9;
                        else if (m_sReciveData.Contains("[10]"))
                            Steps = 10;
                        else if (m_sReciveData.Contains("[11]"))
                            Steps = 11;

                    }
                    m_sReciveData = "";

                    GetSensorData();
                }
            }
            catch
            {

            }
        }

        public void GetSensorData()
        {

        }

        public void SendAud(string strAud)
        {
            if (m_boolAudZPort)
                m_srAudPort.Write(strAud + "\n");
        }

        void SetText(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox_Monitor.Text += data1;
                textBox_Monitor.Select(textBox_Monitor.Text.Length, 0);
                textBox_Monitor.ScrollToCaret();
            }));
        }

        void SetTextVal(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox_ResVal.Text = data1;
            }));
        }

        void SetTextSenVal()
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                if(n_Sensor1 == 11)
                    label_S1_A3_VAL.Text = "ON";
                else
                    label_S1_A3_VAL.Text = "OFF";

                if (n_Sensor2 == 11)
                    label_S2_A4_VAL.Text = "ON";
                else
                    label_S2_A4_VAL.Text = "OFF";

                if (n_Sensor5 == 11)
                    label_S5_A18_VAL.Text = "ON";
                else
                    label_S5_A18_VAL.Text = "OFF";

                if (n_Sensor6 == 11)
                    label_S6_A17_VAL.Text = "ON";
                else
                    label_S6_A17_VAL.Text = "OFF";

                if (n_Sensor_Z1 == 11)
                    label_S_Z1_VAL.Text = "ON";
                else
                    label_S_Z1_VAL.Text = "OFF";

                if (n_Sensor_Z2 == 11)
                    label_S_Z2_VAL.Text = "ON";
                else
                    label_S_Z2_VAL.Text = "OFF";

                /*
                label_S3_A10_VAL.Text = ((fixedResistor * n_Sensor3) / (1024.0 - n_Sensor3)).ToString();
                label_S4_A12_VAL.Text = ((fixedResistor * n_Sensor4) / (1024.0 - n_Sensor4)).ToString();

                label_S5_1_VAL.Text = ((fixedResistor * n_Sensor5_1) / (1024.0 - n_Sensor5_1)).ToString();
                label_S6_1_VAL.Text = ((fixedResistor * n_Sensor6_1) / (1024.0 - n_Sensor6_1)).ToString();
                */
                label_S3_A10_VAL.Text = n_Sensor3.ToString("N1");
                label_S4_A12_VAL.Text = n_Sensor4.ToString("N1");

                label_S5_1_VAL.Text = n_Sensor5_1.ToString("N1");
                label_S6_1_VAL.Text =  n_Sensor6_1.ToString("N1");

            }));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer_Tick(object sender, EventArgs e)
        {
           if(TimeMode == 1)
            {// DVM Check 후 off 신호 전송, Res Check 체크시
                LockOnSqu(Steps);
            }
            else if (TimeMode == 3)
            {
                LockOffSqu(Steps);
            }
        }

        bool b_Res_Check = false;
        int Res_Check = 0;
        int Delay_Count = 0;
        public void LockOnSqu(int sNum)
        {
            switch(sNum)
            {
                case 0://1초 딜레이, 센서4 2.1kΩ±5%, C1 On
                    if (!LockOn)
                    {
                        //SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                        SetText(textBox_Monitor, "      [ Aging Count : " + NowCount +  " ]\r\n");
                        SendAud("On");
                        LockOn = true;
                        Res_Check = 0;
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        //if((m_bSensor_C1 == 11) && (85 < Sensor4_Val) && (Sensor4_Val < 95))
                        //    SendAud("Step");

                        //test Code
                        /*
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            if (m_bSensor_C1 == 11)
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + Sensor4_Val + ", C1 HIGH" + "\r\n");
                                SendAud("Step");
                            }
                            Delay_Count = 0;
                        }
                        */
                        
                        if(checkBox_RES_VAL.Checked)
                        {
                            if (Sensor_Data_Recive)
                            {
                                if (500 <= n_Sensor4 && n_Sensor4 <= 560 && n_SensorZ1_ON)
                                {
                                    //Delay_Count++;
                                    //if (Delay_Count == 2)
                                    //{
                                        SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                        SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                        SendAud("Step");

                                        Delay_Count = 0;
                                    //}
                                }
                                Sensor_Data_Recive = false;
                            }
                            else
                            {
                                SendAud("SS");
                            }
                        }
                        else
                        {
                            if (Sensor_Data_Recive)
                            {
                                if (n_SensorZ1_ON)
                                {
                                    //Delay_Count++;
                                    //if (Delay_Count == 2)
                                    //{
                                        SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                        SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                        SendAud("Step");

                                    //    Delay_Count = 0;
                                    //}
                                }
                                Sensor_Data_Recive = false;
                            }
                            else
                            {
                                SendAud("SS");
                            }
                        }

                    }

                    break;
                case 1://1초 딜레이, 볼-락
                       //Delay_Count++;
                       //if (Delay_Count == 2)
                       // {
                       /*
                    Delay_Count++;
                    if (Delay_Count == 2)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }
                    */
                    if (Sensor_Data_Recive)
                    {
                        if (n_Sensor1_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                            n_Sensor1_Cnt = 0;
                        }
                        Sensor_Data_Recive = false; 
                    }
                    else
                    {
                        SendAud("SS");
                    }
                    
                    
                    //}

                    break;
                case 2://2초 딜레이
                       //Delay_Count++;
                       //if (Delay_Count == 2)
                       // {
                    n_Sensor1_Cnt = 0;
                    Delay_Count++;
                    if (Delay_Count == 2)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }

                    //}
                    break;
                case 3://1초 딜레이, 센서3 4.9kΩ±5%
                    //SendAud("Step");

                    //test Code
                    /*
                    if (Sensor_Data_Recive)
                    {
                        if ((760 <= n_Sensor3 ) && (n_Sensor3 <= 810))
                        {
                            SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                            SetText(textBox_Monitor, "Sensor3 : " + n_Sensor3 + "\r\n");
                            SendAud("Step");
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }
                    */

                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if ((760 <= n_Sensor3) && (n_Sensor3 <= 810))
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor3 : " + n_Sensor3 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }
                    //SendAud("Step");

                    break;
                case 4://1초 딜레이, 센서 4 3.17kΩ±5%
                       //SendAud("Step");

                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if ((610 <= n_Sensor4) && (n_Sensor4 <= 670))
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

/*                    


                    /*
                    Delay_Count++;
                    if (Delay_Count == 3)
                    {
                       SendAud("Step");
                       Delay_Count = 0;
                    }
                    */
                    break;
                case 5://1초 딜레이, 센서 5 On
                       //SendAud("Step");

                    if (Sensor_Data_Recive)
                    {
                        if (n_Sensor5_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }
 

                    break;
                case 6://1초 딜레이, 센서4 2.1kΩ±5%
                       //SendAud("Step");
                    n_Sensor5_Cnt = 0;

                    //Delay_Count = 0;
                    //if ((83 < Sensor4_Val) && (Sensor4_Val < 93))
                    //    SetText(textBox_Monitor, "Sensor4 : " + Sensor4_Val + "\r\n");
                    
                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if (500 <= n_Sensor4 && n_Sensor4 <= 560)
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

                    break;
                case 7://6초 딜레이

                    Delay_Count++;
                    if (Delay_Count == 5)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                        SendResValue();
                    }

                    break;
                case 8://1초 딜레이, 센서 6 On
                       //SendAud("Step");
                       //SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                       //SetText(textBox_Monitor, "Resistance Press " + Res_Val.ToString("N3") + " \r\n");

                    if (Sensor_Data_Recive)
                    {
                        if (n_Sensor6_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }


                    //SetText(textBox_Monitor, "Sensor6 : HIGH \r\n");

                    break;
                case 9://6초 딜레이
                    n_Sensor6_Cnt = 0;
                    Delay_Count++;

                    if (Delay_Count == 5)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                        SendResValue();
                        Delay_Count = 0;
                    }

                    break;
                case 10://1초 딜레이, 센서4 3.17kΩ±5%
                        //SendAud("Step");

                    //SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                    //SetText(textBox_Monitor, "Resistance Unpress " + Res_Val.ToString("N3") + " \r\n");
                    //if ((98 < Sensor4_Val) && (Sensor4_Val < 110))
                    //{
                    //    SetText(textBox_Monitor, "Sensor4 : " + Sensor4_Val + "\r\n");
                    //SendAud("Step");
                    //}
                    
                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if ((610 <= n_Sensor4) && (n_Sensor4 <= 670))
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                                Delay_Count = 0;
                            }
                            Sensor_Data_Recive = false;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

                    break;
                case 11://5초 딜레이 후DMV 측정 후 Lock Off 시작 
                    Delay_Count++;
                    if (Delay_Count == 2)
                    {
                        //Res 측정
                        SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                        SetText(textBox_Monitor, "---------RES-------------\r\n");
                        SendResValue();

                        //SendAud("Off");
                        //Delay_Count = 0;
                        //LockOn = false;
                        //TimeMode = 3;
                        //Steps = 0;
                        //Delay_Count = 0;
                    }
                    else if (Delay_Count == 4)
                    {
                        /*
                        if(Res_Val >= 0.990)
                        {
                            SetText(textBox_Monitor, ":::::Contact Error:::::  \r\n");
                            timer.Stop();
                            //NowCount--;
                            //Res_Check++;
                            //if (Res_Check >= 3)
                            //{
                            //     timer.Stop();
                            //    return;
                            // }
                            /*
                            Delay_Count = 0;
                            
                            //timer.Stop();
                            //Delay_Count = 0;

                            if(Res_Check >= 3)
                            {
                                Res_Check = 0;
                                timer.Stop();
                                return;
                            }
                            else
                            {
                                return;
                            }
                            
                        }
                        else
                        {
                            Res_Check = 0;

                            SaveCSVData();
                            SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                            SetText(textBox_Monitor, "Save Excel  \r\n");
                        }
                        */
                        Res_Check = 0;

                        SaveCSVData();
                        SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                        SetText(textBox_Monitor, "Save Excel  \r\n");

                        SendAud("Off");
                        Delay_Count = 0;
                        LockOn = false;
                        TimeMode = 3;
                        Steps = 0;
                    }
                    break;
            }
        }

        public void LockOffSqu(int sNum)
        {
            switch (sNum)
            {
                case 0://2초 딜레이, 센서4 2.1kΩ±5%

                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if (500 <= n_Sensor4 && n_Sensor4 <= 560)
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }
                    
                    //SendAud("Step");

                    break;
                case 1://6초 딜레이

                    Delay_Count++;
                    if (Delay_Count == 5)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }

                    break;
                case 2://1초 딜레이, 센서6 Off
                       //SendAud("Step");

                    if (Sensor_Data_Recive)
                    {
                        if (!n_Sensor6_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }

                    break;
                case 3://6초 딜레이
                    n_Sensor6_Cnt = 0;
                    Delay_Count++;
                    if (Delay_Count == 5)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }

                    break;
                case 4://1초 딜레이, 센서4 3.17kΩ±5%
                       //SendAud("Step");
                       //if ((98 < Sensor4_Val) && (Sensor4_Val < 110))
                       //{
                       //    SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                       //    SetText(textBox_Monitor, "Sensor4 : " + Sensor4_Val + "\r\n");
                       //    SendAud("Step");
                       // }
                    
                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if ((610 <= n_Sensor4) && (n_Sensor4 <= 670))
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

                    
                    /*


                    /*
                    Delay_Count++;
                    if (Delay_Count == 3)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }
                    */
                    break;
                case 5://1초 딜레이, 센서5 Off
                    //SendAud("Step");

                    if (Sensor_Data_Recive)
                    {
                        if (!n_Sensor5_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }

                    break;
                case 6://2초 딜레이, 센서4 2.1kΩ±5%
                    //SendAud("Step");
                    n_Sensor5_Cnt = 0;

                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if (500 <= n_Sensor4 && n_Sensor4 <= 560)
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor4 : " + n_Sensor4 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

                    break;
                case 7://1초 딜레이, 센서3 3.2kΩ±5%
                    //if ((120 < Sensor3_Val) && (Sensor3_Val < 134))
                    //{
                    //    SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                    //    SetText(textBox_Monitor, "Sensor3 : " + Sensor3_Val + "\r\n");
                    //   SendAud("Step");
                    //}
                    
                    if(checkBox_RES_VAL.Checked)
                    {
                        if (Sensor_Data_Recive)
                        {
                            if ((670 <= n_Sensor3) && (n_Sensor3 <= 720))
                            {
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "Sensor3 : " + n_Sensor3 + "\r\n");
                                SendAud("Step");
                            }
                            Sensor_Data_Recive = false;
                            Delay_Count = 0;
                        }
                        else
                        {
                            SendAud("SS");
                        }
                    }
                    else
                    {
                        Delay_Count++;
                        if (Delay_Count == 2)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                    }

                    break;
                case 8://1초 딜레이

                    Delay_Count++;
                    if (Delay_Count == 2)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }

                    break;
                case 9:
                    /*
                    Delay_Count++;
                    if (Delay_Count == 2)
                    {
                        SendAud("Step");
                        Delay_Count = 0;
                    }
                    */
                    
                    if (Sensor_Data_Recive)
                    {
                        if (!n_Sensor1_ON)
                        {
                            SendAud("Step");
                            Delay_Count = 0;
                        }
                        Sensor_Data_Recive = false;
                    }
                    else
                    {
                        SendAud("SS");
                    }
                    
                    break;
                case 12:
                    n_Sensor1_Cnt = 0;

                    Delay_Count++;
                    if (Delay_Count >= 2)
                    {
                        if(n_SensorZ2_ON)
                        {
                            if (SetTestCount <= NowCount)
                            {
                                timer.Stop();
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "---Test End---  \r\n");
                            }
                            else
                            {
                                LockOn = false;
                                TimeMode = 1;
                                Steps = 0;
                                NowCount++;
                                label_Count.Text = NowCount.ToString();
                                Delay_Count = 0;
                            }

                            SaveLogData();
                            Delay_Count = 0;
                            
                            Sensor_Data_Recive = false;

                            if (Off_time)
                            {
                                timer.Stop();
                                Off_time = false;
                                SetText(textBox_Monitor, "---Timer Stop---  \r\n");
                            }
                            else
                            {
                                textBox_Monitor.Text = "";
                            }
                        }
                    }
                    
                    /*
                    if (m_bSensor_C2 == 11)
                    {
                        SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                        SetText(textBox_Monitor, "Sensor C2 : HIGH \r\n");
                        
                        Delay_Count++;
                        if (Delay_Count >= 2)
                        {
                            if (SetTestCount <= NowCount)
                            {
                                timer.Stop();
                                SetText(textBox_Monitor, DateTime.Now.Month + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second + " ");
                                SetText(textBox_Monitor, "---Test End---  \r\n");
                            }
                            else
                            {
                                LockOn = false;
                                TimeMode = 1;
                                Steps = 0;
                                NowCount++;
                                label_Count.Text = NowCount.ToString();
                                Delay_Count = 0;
                            }

                            SaveLogData();
                            Delay_Count = 0;
                            textBox_Monitor.Text = "";
                           
                        }
                    }
                    */
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetTestCount = Convert.ToInt32(textBox_SetCnt.Text);
            LockOn = false;
            timer.Start();
            TimeMode = 1;
            NowCount = 1;
            label_Count.Text = NowCount.ToString();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SendAud("Step");
        }

        string SavePath;
        string SaveImagePath;
        Boolean TextNameCheck = false;
        public void SaveCSVData()
        {
            string[] readDatas = new string[10];
            FileStream fs;
            StreamWriter sw = null;
            SavePath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\SaveTestData\\" + textBox_Patch.Text + ".csv";
            string sTmp = "Count,RES_Data";

            fs = new FileStream(SavePath, FileMode.Append, FileAccess.Write);
            sw = new StreamWriter(fs, Encoding.UTF8);

            sTmp = "Count," + NowCount + ",RES_Data," + Res_Val.ToString("N3") + ",Date Time," + DateTime.Now.ToString() ;
            sw.WriteLine(sTmp);

            sw.Close();
            fs.Close();
        }

        public void SaveLogData()
        {
            string[] readDatas = new string[10];
            FileStream fs;
            StreamWriter sw = null;
            SavePath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\SaveTestData\\" + textBox_Patch.Text + "_Log.txt";
            string sTmp = "";

            fs = new FileStream(SavePath, FileMode.Append, FileAccess.Write);
            sw = new StreamWriter(fs, Encoding.UTF8);

            sTmp = textBox_Monitor.Text;
            sw.WriteLine(sTmp);

            sw.Close();
            fs.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SendResValue();
            SetText(textBox_Monitor, "RES Val  \r\n");
        }

        private void button_s_Click(object sender, EventArgs e)
        {
            SaveCSVData();
            SetText(textBox_Monitor, "Save Excel  \r\n");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SaveLogData();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer.Start();
        }

        bool Off_time = false;
        private void button6_Click(object sender, EventArgs e)
        {
            Off_time = true;
            SendAud("Off");
            Delay_Count = 0;
            LockOn = false;
            TimeMode = 3;
            Steps = 1;

            timer.Start();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SendAud(textBox_relay.Text);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox_Monitor.Text = "";
        }

        private void timer_Sensor_Tick(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            n_Sensor1_Cnt = 0;
            n_Sensor2_Cnt = 0;
            n_Sensor5_Cnt = 0;
            n_Sensor6_Cnt = 0;
        }
    }
}
