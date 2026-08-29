using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Windows.Forms;
using FASTECH;
using System.IO.Ports;
using System.IO;
using System.Threading;
using System.Text;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;


namespace EziMOTIONTest
{
	public partial class Form1 : Form
	{
        SerialPort m_srResPort = new SerialPort();
        SerialPort m_srWeightPort = new SerialPort();

        byte m_nPortNo;
		bool m_bConnected;
        byte iSlaveNo;

        bool m_LoopStart = false;
        bool m_bResValueCheck = false;
        bool m_boolWeightPort = false;
        bool m_boolResPort = false;
        Boolean m_bJogMove = false;

        bool m_boolSetZero = false;

        bool m_boolSetOrigin = false;

        bool m_TimeMeaTime = false;
        
        bool m_SendRes = false;

        bool m_boolOriginCheck = false;

        double n_Manual_Pos;
        double n_NOW_Pos;
        double n_Send_Pos;
        string n_sFilepath;
        double n_LimitePosMove = 150.0;
        
        int Test_Per_Count = 0;
        int Stay_Count = 0;
        int Per_Count = 0;

        int m_ErrorCount = 0;

        int m_nTodayCount = 0;

        int loop_Start_Cololr = 0;

        double m_TimeCount = 0.0;


        double StepModeUP = 0;
        double StepModeValue = 0;
        double StepModeDownValue = 0;
        double ModePressValue = 0;
        double m_Test_ForceValue = 0;

        double FastModeUP = 0;
        double FastModeDown = 0;
        int FastModeStep = 0;

        double m_StepValueSetCount = 0;//

        int StepModeStep = 0;
        int StepModeStep_Count = 0;
        int m_nTestTotalCount = 0;

        int m_nResCheckValue = 0;

        int m_nStepCounts = 0;

        int m_nCheckTotalCount = 0;

        double m_nWeightValue = 0.0;
        double m_nResValue = 0.0;

        string m_sResValueCheck;

        string m_sTestPinName;
        string m_sSelectpath = "";

        double[] m_nStepMoveValue;

        DateTime startTime, nowTime;

        FileInfo LogFile;

        public Form1()
		{
			InitializeComponent();

			m_nPortNo = 0;
			m_bConnected = false;

            SavePositionData();
            ComboBoxSettind();
            SerchPort();
            ChartSetting();
            SavePathData();
            //  GetForceSetData();
            OpenLogData();
        }

        int m_nNowDays = 0;
        string n_sdays = "";
        string n_sReadpath = "";

        public void OpenLogData()
        {
            m_nNowDays = Convert.ToInt32(DateTime.Now.Day.ToString());

            n_sdays = DateTime.Now.Year.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Day.ToString();
            n_sReadpath = System.Windows.Forms.Application.StartupPath + "\\Log_" + n_sdays + ".txt";

            LogFile = new FileInfo(n_sReadpath);

            if (!LogFile.Exists)
            {
                FileStream fs = LogFile.Create();
                fs.Close();
            }
            //Writepath = System.Windows.Forms.Application.StartupPath + "\\SerialData.xlsx";
        }

        public void insertLogData(string insertData)
        {
            try
            {
                File.AppendAllText(n_sReadpath, insertData);
            }
            catch
            {

            }
            
        }

        public void ChartSetting()
        {
            chart.Series[0].Points.Clear();
            chart.Series[1].Points.Clear();

            chart.Series[0].LegendText = "Force";
            chart.Series[1].LegendText = "Resistance";

            chart.Series[0].Color = Color.Firebrick;
            chart.Series[1].Color = Color.RoyalBlue;

            chart.ChartAreas[0].AxisY.Minimum = 0;
            chart.ChartAreas[0].AxisY.Maximum = Convert.ToInt32(comboBox_chart_Res.Text);
            chart.ChartAreas[0].AxisY.Interval = Convert.ToInt32(comboBox_chart_Res.Text) / 5;


            //label15.Visible = false;
            // label13.Visible = false;

            //  label_Y2_1.Visible = true;
            //  label_Y2_2.Visible = true;
            //  label_Y2_3.Visible = true;
            //  label_Y2_4.Visible = true;
            //  label_Y2_5.Visible = true;

            //    pictureBox2.Visible = true;

            //     label_Y2_1.Text = " ㅡ " + ((Convert.ToInt32(comboBox_chart_Force.Text) / 5) * 1);
            //     label_Y2_2.Text = " ㅡ " + ((Convert.ToInt32(comboBox_chart_Force.Text) / 5) * 2);
            //     label_Y2_3.Text = " ㅡ " + ((Convert.ToInt32(comboBox_chart_Force.Text) / 5) * 3);
            //     label_Y2_4.Text = " ㅡ " + ((Convert.ToInt32(comboBox_chart_Force.Text) / 5) * 4);
            //     label_Y2_5.Text = " ㅡ " + ((Convert.ToInt32(comboBox_chart_Force.Text) / 5) * 5);
            /*
                        if (comboBox_chart_Force.Text == "50")
                            n_nForceSetValue = 1;
                        else if (comboBox_chart_Force.Text == "100")
                            n_nForceSetValue = 2;
                        else if (comboBox_chart_Force.Text == "150")
                            n_nForceSetValue = 3;
                        else if (comboBox_chart_Force.Text == "200")
                            n_nForceSetValue = 4;
            */

            //   n_nForceSetValue = (Convert.ToInt32(comboBox_chart_Res.Text)) / (Convert.ToInt32(comboBox_chart_Force.Text));

        }

        Boolean SerialPortEnable = false;
        private void buttonConnect_Click(object sender, EventArgs e)
		{
            
            if(m_sSelectpath.Length < 2)
            {
                MessageBox.Show("폴더 경로를 선택하세요");
                return;
            }

            if (m_LoopStart)
                return;

            if (!m_boolResPort)
            {
                SetOpenResPort(comboBox_RES.Text, 9600, 8, "1bit");
                //timer1.Start();

            }

            
            if(!m_bConnected)
            {
                if (comboBox_ACT.Text == "0")
                    return;

                if(SetOpenMotorPort())
                {
                    Thread.Sleep(1000);
                    ServoON();
                    label_Status_Act.Text = "ON";
                }
                else
                {
                    MessageBox.Show("Port Select Error");
                }
            }
            
            if (!m_boolWeightPort)
            {
                SetOpenWeightPort(comboBox_FORCE.Text, 9600, 8, "1bit");
                //timer1.Start();
            }

            MessageBox.Show("Serial port connect");
            button_Origin.Enabled = true;

            //timer1.Start();
        }

        public void ResetConector()
        {
            m_bConnected = false;
            if (!m_bConnected)
            {
                if (comboBox_ACT.Text == "0")
                    return;

                if (SetOpenMotorPort())
                {
                    Thread.Sleep(1000);
                    ServoON();
                    label_Status_Act.Text = "ON";
                }
                else
                {
                    MessageBox.Show("Port Select Error");
                }
            }
        }

        public Boolean SetOpenMotorPort()
        {
            Boolean rtnBools = false;
            try
            {
                uint dwBaud = uint.Parse("115200");
                string[] PortNum = comboBox_ACT.Text.Split('M');

                m_nPortNo = byte.Parse(PortNum[1]);

                if (EziMOTIONPlusRLib.FAS_Connect(m_nPortNo, dwBaud) == 0)
                {
                    // Failed to connect
                    MessageBox.Show("Failed to connect");
                }
                else
                {
                    m_bConnected = true;
                    for (byte i = 0; i < EziMOTIONPlusRLib.MAX_SLAVE_NUMS; i++)
                    {
                        if (EziMOTIONPlusRLib.FAS_IsSlaveExist(m_nPortNo, i) != 0)
                        {
                            iSlaveNo = byte.Parse(i.ToString());
                            break;
                        }
                    }
                }
                rtnBools = true;
                return rtnBools;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                rtnBools = false;
                return rtnBools;
            }
        }

        public void ServoON()
        {
            int nRtn;

            if (m_bConnected == false)
                return;

            nRtn = EziMOTIONPlusRLib.FAS_ServoEnable(m_nPortNo, iSlaveNo, 1);
            if (nRtn != EziMOTIONPlusRLib.FMM_OK)
            {
                string strMsg;
                strMsg = "FAS_ServoEnable() \nReturned: " + nRtn.ToString();
                MessageBox.Show(strMsg, "Function Failed");
            }
        }
        
        public void SetOpenWeightPort(string m_sPortNum, int m_nBaudRate, int m_nBitsNum, string m_nStopNum)
        {
            // todo: 시리얼 포트 오픈 함수
            try
            {
                if (m_sPortNum == "0")
                    return;

                m_srWeightPort.PortName = m_sPortNum;
                m_srWeightPort.BaudRate = m_nBaudRate;

                if (m_nStopNum == "1bit")
                    m_srWeightPort.StopBits = StopBits.One;
                else
                    m_srWeightPort.StopBits = StopBits.Two;

                m_srWeightPort.DataBits = m_nBitsNum;
                m_srWeightPort.Parity = Parity.None;
                m_srWeightPort.Handshake = Handshake.None;
                m_srWeightPort.DataReceived += new SerialDataReceivedEventHandler(GetWeightDataReciveHandler);

                m_srWeightPort.Open();
                //MessageBox.Show("Weight Serial Port Open");
                m_boolWeightPort = true;
                label_Status_Force.Text = "ON";
                timer2.Start();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Status_Force.Text = "OFF";
            }
        }

        public double ParsingWeightData(string str)
        {
            double rtn = 0.0;
            string strs = "";

            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '?')
                    ReciveWeightVals = 1;

                if (ReciveWeightVals == 1)
                    switch (str[i])
                    {
                        case '1':
                            strs += "1";
                            break;
                        case '2':
                            strs += "2";
                            break;
                        case '3':
                            strs += "3";
                            break;
                        case '4':
                            strs += "4";
                            break;
                        case '5':
                            strs += "5";
                            break;
                        case '6':
                            strs += "6";
                            break;
                        case '7':
                            strs += "7";
                            break;
                        case '8':
                            strs += "8";
                            break;
                        case '9':
                            strs += "9";
                            break;
                        case '0':
                            strs += "0";
                            break;
                        case 'k':
                            ReciveWeightVals = 2;
                            break;
                    }
            }

            rtn = Convert.ToDouble(strs);
            return rtn;
        }

        Boolean RecivesLenght = false;
        int ReciveWeightVals = 0;
        string CheckVals = "";
        Boolean CheckWeightB00L = false;
        double CheckWeightDAta = 0.0;
        private void GetWeightDataReciveHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string m_sReciveData;
            byte[] array = new byte[32];
            int rcv = 0;
            // todo: 컨트롤 보드 데이터 수신 함수
            try
            {

                m_sReciveData = m_srWeightPort.ReadExisting();

                if (CheckVals.Length < 20)
                    CheckVals += m_sReciveData;

                if (CheckVals.Length >= 20)
                {
                    //m_nWeightValue = ParsingWeightData(CheckVals);
                    m_nWeightValue = ParsingWeightData(CheckVals) * 0.1;
                    SetTextData(label_Force, m_nWeightValue.ToString("N1"));
                    CheckVals = "";
                }

                if (m_nWeightValue > 10000.0)
                {

                }
                else if (m_nWeightValue > 900.0)
                {
                    MotorSTOP();
                    Thread.Sleep(500);
                    MotorMove("5", "0.000");

                    LoopEndButtonSet();
                    MessageBox.Show("Force Value Over");
                }
            }
            catch
            {

            }
        }

        public void SendWeightData()
        {
            int len = 0;

            byte[] sendByte = new byte[30];

            sendByte[len++] = 0x00;
            sendByte[len++] = 0x01;
            sendByte[len++] = 0x52;
            sendByte[len++] = 0x57;
            sendByte[len++] = 0x0D;
            sendByte[len++] = 0x0A;

            if (m_boolWeightPort)
                m_srWeightPort.Write(sendByte, 0, len);
            //sendByte[len++] = 0x3;
            Thread.Sleep(100);
        }

        string RcvDatas = "";
        public void ReciveDataCheck(string strData)
        {
            for (int i = 0; i < strData.Length; i++)
            {
                if (strData[i] == '-')
                {
                    RcvDatas = "";
                    continue;
                }
                else if (strData[i] == '*')
                {
                    m_nWeightValue = Convert.ToDouble(RcvDatas);
                    return;
                }

                RcvDatas += strData[i];
            }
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
                label_Status_Res.Text = "ON";
                //MessageBox.Show("Resistance Serial Port Open");
                

                //m_TimerSave.Start();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                label_Status_Res.Text = "OFF";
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
                m_nResValue = ParsingResData(m_sReciveData) * 1000;
                
                SetXYZData(textBox, m_sReciveData);

                if (m_bResValueCheck)
                {
                    
                    m_bResValueCheck = false;
                    SetTextData(label_Res, m_nResValue.ToString("N2"));
                    SetXYZData1(textBox1, m_nResValue.ToString("N2"));

                    if (m_LoopStart)
                    {
                        if (m_nResDefualt > 10)
                        {
                            ResDataCheckBOOL = true;

//                            m_nResValue = 10000.0;
 //                           if (radioBtn_Mode_1.Checked == true)
 //                               m_nCheckTotalCount--;
 //                           else
 //                           {
                         //       ResDataCheckBOOL = true;
                                /*
                                                             m_nCheckTotalCount = 0;
                                StepModeStep = 0;
                                /
                                MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));    
                             */
                                //  MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));
  //                          }

     //                       return;
                        }
                        else
                        {
                            ResDataCheckBOOL = false;
                        }

                        if (m_SendRes)
                        {
                            if(radioBtn_Mode_1.Checked)
                                insertLogData("Recive RES : [" + m_nResValue + "], Check : [" + m_nResDefualt + "], datetime : [" + DateTime.Now.ToString() + "], FAST COUNT : [" + m_nCheckTotalCount + "] \r\n");
                            else
                                insertLogData("Recive RES : [" + m_nResValue + "], Check : [" + m_nResDefualt + "], datetime : [" + DateTime.Now.ToString() + "], STEP COUNT : [" + m_nCheckTotalCount + "] \r\n");

                            SetDataView(label16);
                            FastModeStep = 1;

                        }
                    }
                    else
                    {
                        insertLogData("Recive RES : [" + m_nResValue + "], Check : [" + m_nResDefualt + "], datetime : [" + DateTime.Now.ToString() + "], NO \r\n");
                    }
                }
                /*
                SetTextData(label_Res, m_nResValue.ToString("N2"));

                SetXYZData(textBox, m_nResValue.ToString("N2"));
                
                if (m_LoopStart)
                {
                    if (m_SendRes)
                    {
                        SetDataView(label16);
                        FastModeStep = 1;

                    }
                }
                */
                ///m_srResPort.DiscardOutBuffer();
               // m_srResPort.DiscardInBuffer();
            }
            catch
            {

            }
        }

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

                if(m_bResValueCheck)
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

        private void buttonMoveABS_Click(object sender, EventArgs e)
        {
            if (!m_boolSetOrigin)
            {
                MessageBox.Show("Take the Set Origin");
                return;
            }
            n_NOW_Pos_Backup = false;

            MotorMove("4", "0.000");
            /*
             if (m_LoopStart)
                 return;

             if (m_bConnected == false)
                 return;

             if(120 < Convert.ToInt32(comboBox_M_Speed.Text))
             {
                 MessageBox.Show("Move range over");
             }
             else
             {
                 MotorMove(comboBox_M_Speed.Text, textBox_M_Point.Text);
             }
             */
        }

        private void buttonSTOP_Click(object sender, EventArgs e)
		{
            MotorSTOP();
        }

        public void MotorSTOP()
        {
            int nRtn;

            if (m_bConnected == false)
                return;

            nRtn = EziMOTIONPlusRLib.FAS_MoveStop(m_nPortNo, iSlaveNo);
            if (nRtn != EziMOTIONPlusRLib.FMM_OK)
            {
                string strMsg;
                strMsg = "FAS_MoveStop() \nReturned: " + nRtn.ToString();
                MessageBox.Show(strMsg, "Function Failed");
            }
        }

        Boolean n_NOW_Pos_Backup = false;
        Boolean StartEndPoints = false;
        private void timer1_Tick(object sender, EventArgs e)
        {
            int nums = 0;
            EziMOTIONPlusRLib.FAS_GetActualPos(m_nPortNo, iSlaveNo, ref nums);
            n_NOW_Pos = nums * 0.0005;
            lbXpoint.Text = n_NOW_Pos.ToString("N3");

            if (n_NOW_Pos_Backup)
            {
                if(n_NOW_Pos == 0.0)
                {
                    ResetConector();
                }
            }

            if(JogMoving)
            {
                if(n_NOW_Pos > n_LimitePosMove)
                {
                    MotorSTOP();
                    JogMoving = false;
                }
            }
            
            /*
            if(StartEndPoints)
            {
                if(n_Send_Pos != Convert.ToDouble(lb_SetZero.Text))
                {
                    MotorMove(comboBox_F_Speed.Text, FastModeUP.ToString("N3"));
                }
                StartEndPoints = false;
            }
            */

            if (!m_boolSetOrigin)
            {
                if(n_NOW_Pos.ToString("N3") == "0.000")
                {
                    m_boolSetOrigin = true;
                    buttonSTOP.Enabled = true;
                    buttonMoveABS.Enabled = true;
                    button_Plus.Enabled = true;
                    button_Minus.Enabled = true;
                    button_Test_Start.Enabled = true;
                    button_LoopClear.Enabled = true;
                    button_PathSet.Enabled = true;
                    buttonMoveUP.Enabled = true;
                    buttonMoveDOWN.Enabled = true;
                    //buttonMoveDOWN.Enabled = true;
                    button_SetZero.Enabled = true;
                    button2.Enabled = true;
                    textBox_defult1_up.Enabled = true;
                    textBox_defult2_up.Enabled = true;
                    textBox_defult3_up.Enabled = true;
                    textBox_defult1_down.Enabled = true;
                    textBox_defult2_down.Enabled = true;
                    textBox_defult3_down.Enabled = true;
                    button3.Enabled = true;
                    button_R_CAL.Enabled = true;
                    //groupBox9.Enabled = true;
                    MessageBox.Show("Origin complete");
                }
            }
            else
            {
                if (n_NOW_Pos < 0)
                {
                    MotorSTOP();
                    Thread.Sleep(200);
                    MotorMove("3", "0");
                    //MessageBox.Show("Control Range Over");
                }
                else if (n_NOW_Pos > 200)
                {
                    MotorSTOP();
                    Thread.Sleep(200);
                    MotorMove("3", "120");
                    //MessageBox.Show("Control Range Over");
                }
            }
            
            if (!m_LoopStart)
            {
                if (n_bRcal)
                {
                    m_nResCheckValue++;
                    if (m_nResCheckValue == 6)
                    {
                        SendResValue();
                        m_nResCheckValue = 0;
                    }
                }
            }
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
                Thread.Sleep(1000);
                SetOpenResPort(comboBox_RES.Text, 9600, 8, "1bit");
            }
            // todo: 컨트롤 보드로 리셋 신호 전송 함수
        }

        public void SetWeightSend(string sends)//컨트롤 보드 리셋 함수
        {
            try
            {
                int len = 0;

                byte[] sendByte = new byte[30];
                for (int i = 0; i < sends.Length; i++)
                {
                    sendByte[len++] = (byte)sends[i];
                }

                if (m_boolWeightPort)
                    m_srWeightPort.Write(sendByte, 0, len);
                //sendByte[len++] = 0x3;
                Thread.Sleep(100);
            }
            catch
            {
                Thread.Sleep(1000);
                SetOpenWeightPort(comboBox_FORCE.Text, 9600, 8, "1bit");
            }
            // todo: 컨트롤 보드로 리셋 신호 전송 함수

        }

        public void ComboBoxSettind()
        {
            for (int i = 1; i < 11; i++)
            {
                comboBox_M_Speed.Items.Add(i);
                comboBox_F_Speed.Items.Add(i);
            }

            comboBox_chart_Force.Items.Add(50);
            comboBox_chart_Force.Items.Add(100);
            comboBox_chart_Force.Items.Add(150);
            comboBox_chart_Force.Items.Add(200);

            comboBox_chart_Res.Items.Add(200);
            comboBox_chart_Res.Items.Add(400);
            comboBox_chart_Res.Items.Add(600);
            comboBox_chart_Res.Items.Add(800);
            comboBox_chart_Res.Items.Add(1000);
        }

        double n_nForceSetValue = 0.0;
        public void GetForceSetData()
        {
            string force_Filepath = System.Windows.Forms.Application.StartupPath + "\\force.txt";
            StreamReader srTxt = new StreamReader(force_Filepath);
            string strLine;

            while ((strLine = srTxt.ReadLine()) != null)
            {
                n_nForceSetValue = Convert.ToDouble(strLine);
            }

            srTxt.Close();
        }

        public void SavePositionData()
        {
            n_sFilepath = System.Windows.Forms.Application.StartupPath + "\\Position.txt";
            string strLine;
            LogFile = new FileInfo(n_sFilepath);
            int nums = 0;

            if (!LogFile.Exists)
            {
                FileStream fs = LogFile.Create();
                fs.Close();
            }

            StreamReader srTxt = new StreamReader(n_sFilepath);
            while ((strLine = srTxt.ReadLine()) != null)
            {
                if(nums==0)
                    comboBox_RES.Text = strLine;
                else if (nums == 1)
                    comboBox_FORCE.Text = strLine;
                else if (nums == 2)
                    comboBox_ACT.Text = strLine;
                nums++;
            }
            srTxt.Close();

            if(m_boolOriginCheck)
            {
                File.WriteAllText(n_sFilepath, string.Empty);
                File.AppendAllText(n_sFilepath, "120");
            }
        }

        public void SavePathData()
        {
            n_sFilepath = System.Windows.Forms.Application.StartupPath + "\\Path.txt";
            string strLine;
            LogFile = new FileInfo(n_sFilepath);
            int nums = 0;

            if (!LogFile.Exists)
            {
                FileStream fs = LogFile.Create();
                fs.Close();
            }

            StreamReader srTxt = new StreamReader(n_sFilepath);
            while ((strLine = srTxt.ReadLine()) != null)
            {
                m_sSelectpath = strLine;
                label_Path.Text = m_sSelectpath;
            }
            srTxt.Close();

            if (m_boolOriginCheck)
            {
                File.WriteAllText(n_sFilepath, string.Empty);
                File.AppendAllText(n_sFilepath, "120");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_bConnected)
            {

                if(m_boolSetOrigin)
                    MotorMove("4", "-10.0");
            }
            /*
            if (m_boolOriginCheck)
            {
                File.WriteAllText(n_sFilepath, string.Empty);
                File.AppendAllText(n_sFilepath, "110");
            }
            */
            Thread.Sleep(2000);
        }

        
        private void button_Plus_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos += Convert.ToDouble(textBox_M_Point.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
            
        }

        private void button_Minus_Click(object sender, EventArgs e)
        {
            try 
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos -= Convert.ToDouble(textBox_M_Point.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
            
        }

        public void ValueMath(Boolean bRounds)
        {
            double maths = 0.0;
            if (bRounds)
            {
                maths = Math.Ceiling(n_NOW_Pos * 100) / 100;
                textBox_M_Point.Text = maths.ToString("N3");
            }
            else
            {
                maths = Math.Truncate(n_NOW_Pos * 100) / 100;
                textBox_M_Point.Text = maths.ToString("N3");
            }
        }

        public void SerchPort()
        {
            string[] Serial_Port_List = System.IO.Ports.SerialPort.GetPortNames();

            if (Serial_Port_List.Length > 0)
            {
                comboBox_RES.Items.AddRange(Serial_Port_List);
                comboBox_FORCE.Items.AddRange(Serial_Port_List);
                comboBox_ACT.Items.AddRange(Serial_Port_List);
            }
        }

        private void button_Serch_Click(object sender, EventArgs e)
        {
            if (m_LoopStart)
                return;

            //SerchPort();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            //EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(m_nPortNo, iSlaveNo);

            TimeSpan span = new TimeSpan(DateTime.Now.Ticks - startTime.Ticks);
            label_Time.Text = span.ToString("dd\\.hh\\:mm\\:ss");
            //SendWeightData();

            if (loop_Start_Cololr == 2)
            {
                label_Status.ForeColor = Color.Red;
            }
            else if (loop_Start_Cololr == 4)
            {
                label_Status.ForeColor = Color.Black;
                loop_Start_Cololr = 0;
            }
            loop_Start_Cololr++;

            if(radioBtn_Mode_1.Checked == true)
                FastTestMode();
            else
                StepTestMode();
        }

        private void button_Origin_Click(object sender, EventArgs e)
        {
            if (m_LoopStart)
                return;

            if (m_bConnected == false)
                return;

            if(!m_boolSetOrigin)
            {
                EziMOTIONPlusRLib.FAS_SetParameter(m_nPortNo, iSlaveNo, 20, 1);
                Thread.Sleep(200);
                EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(m_nPortNo, iSlaveNo);
                Thread.Sleep(1500);
                timer1.Start();
                buttonSTOP.Enabled = true;
                button_Origin.Enabled = false;
                n_NOW_Pos_Backup = false;

               // GetForceSetData();
                SetWeightSend("4");
            }
            else
            {
                MessageBox.Show("Origin complete");
            }
        }

        int nums = 0;
        int WeightReset = 0;
        Boolean Res = false;
        public void FastTestMode()
        {
            switch (FastModeStep)
            {
                case 1:
                    if (FastModeUP.ToString("N3") == n_NOW_Pos.ToString("N3"))
                    {
                        /*
                        if (WeightReset == 1000)            //**************************************************************
                        {
                            SetWeightSend("4");
                            Thread.Sleep(3000);
                            WeightReset = 0;
                        }
                        else
                        {
                            WeightReset++;
                        }
                        */

                        if(StartEndPoints)
                        {
                            //time_Loop.Stop();
                            LoopEndButtonSet();
                            return;
                        }

                        if (Per_Count == m_nCheckTotalCount)
                        {
                            //label_Count.Text = m_nCheckTotalCount.ToString();
                            FastModeStep = 3;
                            m_nCheckTotalCount = 0;

                            LoopEndButtonSet();
                            MotorMove("3", FastModeUP.ToString("N3"));
                            return;
                        }

                        Res = false;
                        MotorMove(comboBox_F_Speed.Text, FastModeDown.ToString("N3"));
                        FastModeStep = 2;
                    }
                    break;
                case 2:
                    if (FastModeDown.ToString("N3") == n_NOW_Pos.ToString("N3"))
                    {
                        /*
                        if (Per_Count == m_nCheckTotalCount)
                        {
                            //label_Count.Text = m_nCheckTotalCount.ToString();
                            FastModeStep = 3;
                            m_nCheckTotalCount = 0;

                            LoopEndButtonSet();
                            MotorMove("3", FastModeUP.ToString("N3"));
                        }
                        */

                        //Thread.Sleep(Convert.ToInt32(text_DelayTime.Text));
                        if(n_TimeCounts == nums)
                        {
                            //label_Count.Text = m_nCheckTotalCount.ToString();
                            SendResValue();
                            m_Test_ForceValue = m_nWeightValue;
                            m_nCheckTotalCount++;
                            Res = true;
                            nums = 0;
                        }
                        else
                        {
                            nums += 100;
                        }

                        if(Res)
                        {
                            FastModeStep = 1;
                            MotorMove(comboBox_F_Speed.Text, FastModeUP.ToString("N3"));
                            Res = false;
                        }
                            
                        //Thread.Sleep(300);
                        // m_nResValue = 75.0;
                    }
                    break;
            }
        }

        double ModePressValuePos = 0.0;
        public void StepTestMode()
        {
            if(ResDataCheckBOOL)
            {
                ResDataCheckBOOL = false;
                m_nCheckTotalCount = 0;
                StepModeStep = 0;

                Thread.Sleep(1000);
                MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));
            }
            else if (m_nStepMoveValue[StepModeStep].ToString("N3") == n_NOW_Pos.ToString("N3"))
            {
                
                if (StepModeStep  == 0)
                {
                    /*
                    if (StepModeStep > 2)
                    {
                        if (m_nResDefualt > 10)
                        {
                            StepModeStep = 0;
                            m_nCheckTotalCount = 0;
                        }
                    }
                    */
                    StepModeStep++;
                    MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));
                    
                }
                else
                {
                    if (n_TimeCounts == nums)
                    {
                        //label_Count.Text = m_nCheckTotalCount.ToString();
                        ModePressValue = m_nStepMoveValue[StepModeStep] - StepModeValue;
                        ModePressValuePos = m_nStepMoveValue[StepModeStep];
                        SendResValue();
                        m_Test_ForceValue = m_nWeightValue;
                        m_nCheckTotalCount++;
                        Res = true;
                        nums = 0;

                        if (StartEndPoints)
                        {
                            LoopEndButtonSet();

                            MotorMove(comboBox_F_Speed.Text, StepModeUP.ToString("N3"));
                            return;
                        }
                    }
                    else
                    {
                        nums += 100;
                    }

                    if (Res)
                    {
                        StepModeStep++;

                        if(StepModeStep > m_nStepCounts)
                        {
                            StepModeStep = 0;
                        }
                        
                        Res = false;

                        if (m_nCheckTotalCount > m_StepValueSetCount)
                        {
                           // label_Count.Text = m_nCheckTotalCount.ToString();
                            MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[0].ToString("N3"));
                            LoopEndButtonSet();
                        }
                        else
                        {
                           // label_Count.Text = m_nCheckTotalCount.ToString();
                            MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));
                        }
                    }
                }
            }
        }

        public void SendResValue()
        {
            m_sResValueCheck = "";
            m_SendRes = true;
            SetResDataSend(":FETch? LIMit\r\n");
        }

        public void MotorMove(string Speeds, string Positions)
        {
            try
            {
                int nRtn;
                int lPosition;
                uint lVelocity;
                n_Send_Pos = Convert.ToDouble(Positions);

                if (m_bConnected == false)
                    return;

                if (Convert.ToDouble(Positions) > 120.0)
                {
                    MessageBox.Show("Z Position value overflow");
                    return;
                }

                if (Convert.ToInt32(Speeds) > 10)
                {
                    MessageBox.Show("Speed value overflow");
                    return;
                }

                n_Manual_Pos = Convert.ToDouble(Positions) * 2000;
                lPosition = Convert.ToInt32(n_Manual_Pos);
                int speed = 2000 * Convert.ToInt32(Speeds);

                lVelocity = uint.Parse(speed.ToString());

                nRtn = EziMOTIONPlusRLib.FAS_MoveSingleAxisAbsPos(m_nPortNo, iSlaveNo, lPosition, lVelocity);
                if (nRtn != EziMOTIONPlusRLib.FMM_OK)
                {
                    string strMsg;
                    strMsg = "FAS_MoveSingleAxisAbsPos() \nReturned: " + nRtn.ToString();
                    MessageBox.Show(strMsg, "Function Failed");

                    if(nRtn == 5)
                    {
                        ResetConector();
                    }
                }
                else
                {
                    n_NOW_Pos_Backup = true;
                }
            }
            catch
            {
                MessageBox.Show("Z Position value Error");
            }
            
        }

        int n_TimeCounts = 0;
        private void button_Test_Start_Click(object sender, EventArgs e)
        {
            try
            {

                if (!m_boolSetOrigin)
                {
                    MessageBox.Show("Take the Set Origin");
                    return;
                }

                if(!m_boolSetZero)
                {
                    MessageBox.Show("Take the Set Zero");
                    return;
                }

                if (m_bConnected == false)
                    return;

                if (m_sTestPinName != textBox_PinName.Text)
                {
                    m_sTestPinName = textBox_PinName.Text;
                    ChartSetting();
                    listView_Data.Items.Clear();
                }

                if(m_sSelectpath == "")
                {
                    MessageBox.Show("Please Storage Path Setting");
                    return;
                }
                CheckWeightB00L = false;
                ResDataCheckBOOL = false;

                m_nCheckTotalCount = 0;
                

                if (radioBtn_Mode_1.Checked == true)
                {
                    if (!m_LoopStart)
                    {
                        FastModeUP = Convert.ToDouble(lb_SetZero.Text);
                        FastModeDown = Convert.ToDouble(lb_SetZero.Text) + Convert.ToDouble(textBox_E_Point.Text);
                        Per_Count = Convert.ToInt32(textBox_Per_Count.Text);
                        startTime = DateTime.Now;
                        n_TimeCounts = Convert.ToInt32(text_DelayTime.Text);
                        BackupCount = 0;
                        FastModeStep = 1;
                        ModePressValue = Convert.ToDouble(textBox_E_Point.Text);

                        LoopStartButtonSet();
                        MotorMove(comboBox_F_Speed.Text, FastModeUP.ToString("N3"));
                        StartEndPoints = false;
                      //  GetForceSetData();
                        //SetWeightSend("4");
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        StartEndPoints = true;
                        //LoopEndButtonSet();
                        /*
                        Thread.Sleep(5000);

                        if (n_Send_Pos != Convert.ToDouble(lb_SetZero.Text))
                        {
                            MotorMove(comboBox_F_Speed.Text, FastModeUP.ToString("N3"));
                        }
                        */
                    }
                }
                else
                {
                    if (!m_LoopStart)
                    {
                        double setpVal = 0.0;
                        //FastModeUP = Convert.ToDouble(lb_SetZero.Text);
                        StepModeUP = Convert.ToDouble(lb_SetZero.Text);
                        StepModeValue = Convert.ToDouble(lb_SetZero.Text);
                        StepModeDownValue = Convert.ToDouble(textBox_E_Point.Text) / Convert.ToDouble(textBox_Setp_Count.Text);
                        m_nStepCounts = Convert.ToInt32(textBox_Setp_Count.Text);
                        n_TimeCounts = Convert.ToInt32(text_DelayTime.Text);
                        BackupCount = 0;
                        m_nStepMoveValue = new double[m_nStepCounts + 1];
                        m_StepValueSetCount = m_nStepCounts * Convert.ToInt32(textBox_Per_Count.Text);

                        startTime = DateTime.Now;
                        setpVal = StepModeValue;
                        StartEndPoints = false;

                        m_nStepMoveValue[0] = StepModeUP;
                        for (int i = 1; i < m_nStepCounts + 1; i++)
                        {
                            setpVal += StepModeDownValue;
                            m_nStepMoveValue[i] = setpVal;
                        }

                        StepModeStep = 0;

                        LoopStartButtonSet();
                        MotorMove(comboBox_F_Speed.Text, m_nStepMoveValue[StepModeStep].ToString("N3"));

                     //   GetForceSetData();
                        //SetWeightSend("4");
                        Thread.Sleep(2000);
                    }
                    else
                    {
                        
                        StartEndPoints = true;
                        /*
                        LoopEndButtonSet();

                        Thread.Sleep(5000);

                        if (n_Send_Pos != Convert.ToDouble(lb_SetZero.Text))
                        {
                            MotorMove(comboBox_F_Speed.Text, StepModeUP.ToString("N3"));
                        }
                        */
                    }
                }
            }
            catch
            {
                MessageBox.Show("Test Mode Setting Value Error");
            }

        }

        public void LoopStartButtonSet()
        {
            time_Loop.Start();
            m_LoopStart = true;
            SetTextData(label_Status, "Test Start");
            SetTextData(button_Test_Start, "Test END");
            m_nTodayCount++;

            insertLogData("-------------------------TEST START---------------------------------------- \r\n");

            buttonMoveABS.Enabled = false;
            button_Origin.Enabled = false;
            buttonConnect.Enabled = false;
            groupBox8.Enabled = false;
            groupBox6.Enabled = false;
        }

        public void LoopEndButtonSet()
        {
            time_Loop.Stop();
            m_LoopStart = false;
            SetTextData(label_Status, "Test Ready");
            SetTextData(button_Test_Start, "Test Start");
            m_nCheckTotalCount = 0;
            StepModeStep = 0;
            Test_Per_Count = 0;

            //lb_SetZero.Text = "0.0";
            //m_boolSetZero = false;

            insertLogData("-------------------------TEST END---------------------------------------- \r\n");

            SaveCSV(textBox_PinName.Text);
            SetLoopData();
        }

        private void text_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '.'))
            {
                e.Handled = true;
            }
        }

        private void button_LoopClear_Click(object sender, EventArgs e)
        {
            if (m_LoopStart)
                return;

            //lb_SetZero.Text = "0.0";
            //m_boolSetZero = false;

            
            m_nCheckTotalCount = 0;
            label_Count.Text = m_nCheckTotalCount.ToString();
            label_Time.Text = "00-00:00:00";
            ChartSetting();
            listView_Data.Items.Clear();
            
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            if (m_LoopStart)
                return;

            ChartSetting();
            listView_Data.Items.Clear();
            
            //m_Count = 1;
            //b_TestStart = false;

            //m_nNowTestPin = 1;
            //m_nTestTotalCount = 0;
            //m_nTestPinCount = new int[128];

            //m_nSetCount = 0;
            //m_nCountup = 0;
            //m_Count = 1;
        }

        void SetLoopData()
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                buttonMoveABS.Enabled = true;
                button_Origin.Enabled = true;
                buttonConnect.Enabled = true;
                groupBox8.Enabled = true;
                groupBox6.Enabled = true;
                label_Status.ForeColor = Color.Black;
                loop_Start_Cololr = 0;
            }));
        }

        void SetTextData(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                txts.Text = data1;
            }));
        }

        int BackupCount = 0;
        void SetDataView(Control txts)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                ListViewItem Litem;
                string[] viewData = new string[10];
                string strRes;

                //insertLogData("Pin Number : " + m_nNowTestPin.ToString() + " , Count : " + m_nTestPinCount[m_nNowTestPin].ToString() + " , Total Count : " + m_nTestTotalCount.ToString() + " , Force : " + data4 + " , Res : " + m_nResValue.ToString("N2") + " , DateTime" + data7 + " \r\n");
                /*
                if (Convert.ToDouble(data5) > 1.0)
                {
                    if (radioBtn_Mode_1.Checked)
                        Stay_Count = 10;
                    else
                        StepModeStep_Count = 6;
                }
                else
                {
                    return;
                }
                */
                if (m_nCheckTotalCount == 0)
                    return;
                /*
                if(m_nResValue < 10.0)
                {
                    m_nCheckTotalCount -= 1;
                    return;
                }
                */
                BackupCount++;
                // label15.Visible = true;
                // label13.Visible = true;

                label_Count.Text = m_nCheckTotalCount.ToString();

                viewData[0] = m_nTodayCount.ToString();
                viewData[1] = textBox_PinName.Text;

                if (!StartEndPoints)
                    viewData[2] = m_nCheckTotalCount.ToString();
                else
                    viewData[2] = BackupCount.ToString();

                viewData[3] = m_Test_ForceValue.ToString("N1");
                viewData[3] = viewData[3].Replace(",", "");

                viewData[4] = ModePressValue.ToString("N3");

                if(ResDataCheckBOOL)
                    viewData[5] = "Ovr Rng";
                else
                    viewData[5] = m_nResValue.ToString("N1");

                viewData[5] = viewData[5].Replace(",","");

                if (radioBtn_Mode_1.Checked)
                    viewData[6] = FastModeDown.ToString("N3");
                else
                    viewData[6] = ModePressValuePos.ToString("N3");

                viewData[7] = comboBox_F_Speed.Text;
                viewData[8] = text_DelayTime.Text;
                viewData[9] = DateTime.Now.ToString();

                if(m_nResValue < 2.0)
                {
                    m_nCheckTotalCount--;
                    return;
                }

                chart.Series[0].Points.AddXY("", m_Test_ForceValue.ToString("N2"));
                chart.Series[1].Points.AddXY("", m_nResValue.ToString("N2"));

                Litem = new ListViewItem(viewData);
                listView_Data.Items.Add(Litem);
                listView_Data.Items[listView_Data.Items.Count - 1].EnsureVisible();
                m_SendRes = false;
                //SetTestData(label5, " : Pin Number 1 증가 \r\n");
                
            }));
        }
        
        public void SaveCSV(string PinName)
        {
            //저장 위치 결정.
            /*
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = System.Environment.CurrentDirectory;
            saveDlg.Filter = "csv (*.csv)|*.csv|txt (*txt)|*.txt|All files (*.*)|*.*";
            if (saveDlg.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }
            
            */
            //MessageBox.Show(saveDlg.FileName);

            try
            {

                string SavePath;
                SavePath = label_Path.Text + "\\" + PinName + "_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".csv";

                if (CheckFileName(PinName + "_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day))
                {
                    File.Delete(SavePath);
                }
                
                Point m_points = new Point(this.Location.X + 925, this.Location.Y + 150);
                FormCapture(950, 300, m_points, PinName);

                string[] readDatas = new string[10];
                //이어쓰기 모드로 스트림을 생성.
                //한줄씩 입력하기 위해서 이어쓰기(Append) 모드로 한다.
                FileStream fs = new FileStream(SavePath, FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

                //listBox 에 있는 items 를 ","로 구분지어서 line 에저장.

                string sTmp = ",";

                sw.WriteLine(sTmp);
                sTmp = ",No ,Model No ,Count ,Force ,Stroke ,Resistance ,Position ,Move Speed ,Delay Time ,Date Time ";
                sw.WriteLine(sTmp);

                foreach (ListViewItem lvItem in listView_Data.Items)
                {
                    readDatas[0] = lvItem.SubItems[0].Text;
                    readDatas[1] = lvItem.SubItems[1].Text;
                    readDatas[2] = lvItem.SubItems[2].Text;
                    readDatas[3] = lvItem.SubItems[3].Text;
                    readDatas[4] = lvItem.SubItems[4].Text;
                    readDatas[5] = lvItem.SubItems[5].Text;
                    readDatas[6] = lvItem.SubItems[6].Text;
                    readDatas[7] = lvItem.SubItems[7].Text;
                    readDatas[8] = lvItem.SubItems[8].Text;
                    readDatas[9] = lvItem.SubItems[9].Text;

                    sTmp = "," + readDatas[0] + "," + readDatas[1] + "," + readDatas[2] + "," + readDatas[3] + "," + readDatas[4] + "," + readDatas[5] + "," + readDatas[6] + "," + readDatas[7] + "," + readDatas[8] + "," + readDatas[9];
                    sw.WriteLine(sTmp);
                }


                string line = string.Join(",", listView_Data.Items.Cast<object>());

                List<double> Yval = new List<double>();

                line = string.Join(",", Yval);
                sw.WriteLine(line);

                sw.Close();
                fs.Close();
            }
            catch
            {
                MessageBox.Show("Save Error");
            }

        }

        public Boolean CheckFileName(string fileName)
        {
            Boolean rtn = false;

            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(label_Path.Text);
            foreach (System.IO.FileInfo File in di.GetFiles())
            {
                String FileNameOnly = File.Name.Substring(0, File.Name.Length - 4);
                if (fileName == FileNameOnly)
                {
                    rtn = true;
                    break;
                } 
            }

            return rtn;
        }

        private void buttonMoveUP_MouseDown(object sender, MouseEventArgs e)
        {
            if (JogMoving)
            {
                MotorSTOP();
                JogMoving = false;
                return;
            }

            if (n_NOW_Pos > 5.0)
                MoveJog(false);
        }

        private void buttonMoveDOWN_MouseDown(object sender, MouseEventArgs e)
        {
            if (JogMoving)
            {
                MotorSTOP();
                JogMoving = false;
                return;
            }

            if (n_NOW_Pos < n_LimitePosMove)
                MoveJog(true);
        }

        Boolean JogMoving = false;
        public void MoveJog(Boolean Up_Down)
        {
            int nRtn;
            uint lVelocity;
            int speed = 0;

            if (m_bConnected == false)
                return;

            JogMoving = true;

            speed = 2000 * Convert.ToInt32(comboBox_M_Speed.Text);

            lVelocity = uint.Parse(speed.ToString());
            
            if(Up_Down)
                nRtn = EziMOTIONPlusRLib.FAS_MoveVelocity(m_nPortNo, iSlaveNo, lVelocity, 1);
            else
                nRtn = EziMOTIONPlusRLib.FAS_MoveVelocity(m_nPortNo, iSlaveNo, lVelocity, 0);

            if (nRtn != EziMOTIONPlusRLib.FMM_OK)
            {
                string strMsg;
                strMsg = "FAS_MoveVelocity() \nReturned: " + nRtn.ToString();
                MessageBox.Show(strMsg, "Function Failed");

                if (nRtn == 5)
                {
                    ResetConector();
                }
            }
            else
            {
                n_NOW_Pos_Backup = true;
            }
        }

        private void buttonMoveDOWN_Click(object sender, EventArgs e)
        {
            //m_bJogMove = true;
            JogMoving = false;
            MotorSTOP();
        }

        private void buttonMoveUP_Click(object sender, EventArgs e)
        {
            //m_bJogMove = true;
            JogMoving = false;
            MotorSTOP();
        }

        private void button_PathSet_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.ShowDialog();
            m_sSelectpath = dialog.SelectedPath;
            /*
            if (dialog.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }
            */
            label_Path.Text = m_sSelectpath;
            string[] lines = { m_sSelectpath };
            File.WriteAllLines(System.Windows.Forms.Application.StartupPath + "\\Path.txt", lines);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        Boolean sa = false;
        private void button1_Click(object sender, EventArgs e)
        {

            //SendResValue();
            /*
            Point m_points = new Point(this.Location.X + 610, this.Location.Y + 30);
            FormCapture(800,650, m_points, "test");
            */

            

            if (!sa)
            {
                ChartSetting();
                sa = true;
            }

            m_nTodayCount++;
            
            ModePressValue = 0.7;
            m_Test_ForceValue = 21.0;
            m_nResValue = 52.0;
            m_nCheckTotalCount++;

            SetDataView(label16);
        }

        int TimeCounts = 0;

        private void button_SetZero_Click(object sender, EventArgs e)
        {
            lb_SetZero.Text = n_NOW_Pos.ToString("N3");
            m_boolSetZero = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //buttonMoveDOWN.Enabled = true;
            //if (m_bConnected == false)
            //    return;

            if (m_ErrorCount == 5)
            {
                buttonMoveUP.Enabled = true;

            }
            else
                m_ErrorCount++;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetWeightSend("4");
        }

        void SetXYZData(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox.Text += data1 + "\r\n";
                textBox.Select(textBox.Text.Length, 0);
                textBox.ScrollToCaret();
            }));
        }

        void SetXYZData1(Control txts, string data1)
        {
            // todo: 스레트 충돌없이 Text 컨트롤 할수 있는 함수, 메인 화면 전용
            this.Invoke(new System.Action(delegate ()
            {
                textBox1.Text += data1 + "\r\n";
                textBox1.Select(textBox.Text.Length, 0);
                textBox1.ScrollToCaret();
            }));
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MotorMove(comboBox_F_Speed.Text, lb_SetZero.Text);
        }

        private void textBox_defult1_down_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos += Convert.ToDouble(textBox_defult1.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void textBox_defult2_down_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos += Convert.ToDouble(textBox_defult2.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void textBox_defult3_down_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos += Convert.ToDouble(textBox_defult3.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void textBox_defult1_up_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos -= Convert.ToDouble(textBox_defult1.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void textBox_defult2_up_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos -= Convert.ToDouble(textBox_defult2.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void textBox_defult3_up_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_LoopStart)
                    return;

                n_NOW_Pos -= Convert.ToDouble(textBox_defult3.Text);
                MotorMove(comboBox_M_Speed.Text, n_NOW_Pos.ToString("N3"));

            }
            catch
            {
                MessageBox.Show("입력값이 잘못 되었습니다.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string SavePath;
            SavePath = label_Path.Text + "\\" + textBox_PinName.Text + "_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".csv";

            if (CheckFileName(textBox_PinName.Text + "_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day))
            {
                File.Delete(SavePath);
            }

            Point m_points = new Point(this.Location.X + 914, this.Location.Y + 97);
            FormCapture(800, 300, m_points, textBox_PinName.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //SaveCSV();
            if (m_LoopStart)
                return;

            if (listView_Data.Items.Count < 1)
            {
                MessageBox.Show("측정된 데이터가 없습니다.");
            }
            else
            {
                SaveCSV2();
                //WriteExcelData();
            }
        }

        public void SaveCSV2()
        {
            //저장 위치 결정.
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = label_Path.Text;
            saveDlg.Filter = "csv (*.csv)|*.csv|txt (*txt)|*.txt|All files (*.*)|*.*";
            if (saveDlg.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }
            string[] readDatas = new string[10];

            MessageBox.Show(saveDlg.FileName);

            Point m_points = new Point(this.Location.X + 925, this.Location.Y +150);
            FormCapture(950, 300, m_points, Path.GetFileNameWithoutExtension(saveDlg.FileName));

            //이어쓰기 모드로 스트림을 생성.
            //한줄씩 입력하기 위해서 이어쓰기(Append) 모드로 한다.
            FileStream fs = new FileStream(saveDlg.FileName, FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

            //listBox 에 있는 items 를 ","로 구분지어서 line 에저장.

            string sTmp = ",";
            sw.WriteLine(sTmp);
            sTmp = ",No ,Model No ,Count ,Force ,Stroke ,Resistance ,Position ,Move Speed ,Delay Time ,Date Time ";
            sw.WriteLine(sTmp);

            foreach (ListViewItem lvItem in listView_Data.Items)
            {
                readDatas[0] = lvItem.SubItems[0].Text;
                readDatas[1] = lvItem.SubItems[1].Text;
                readDatas[2] = lvItem.SubItems[2].Text;
                readDatas[3] = lvItem.SubItems[3].Text;
                readDatas[4] = lvItem.SubItems[4].Text;
                readDatas[5] = lvItem.SubItems[5].Text;
                readDatas[6] = lvItem.SubItems[6].Text;
                readDatas[7] = lvItem.SubItems[7].Text;
                readDatas[8] = lvItem.SubItems[8].Text;
                readDatas[9] = lvItem.SubItems[9].Text;

                sTmp = "," + readDatas[0] + "," + readDatas[1] + "," + readDatas[2] + "," + readDatas[3] + "," + readDatas[4] + "," + readDatas[5] + "," + readDatas[6] + "," + readDatas[7] + "," + readDatas[8] + "," + readDatas[9];
                sw.WriteLine(sTmp);
            }

            string line = string.Join(",", listView_Data.Items.Cast<object>());

            List<double> Yval = new List<double>();

            line = string.Join(",", Yval);
            sw.WriteLine(line);

            sw.Close();
            fs.Close();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void timer2_Tick_1(object sender, EventArgs e)
        {
            SendWeightData();
        }

        Boolean n_bRcal = true;
        private void button_R_CAL_Click(object sender, EventArgs e)
        {
            if(n_bRcal)
            {
                n_bRcal = false;
                button_R_CAL.Text = "R-CAL ON";
            }
            else
            {
                n_bRcal = true;
                button_R_CAL.Text = "R-CAL OFF";
            }
        }

        public void FormCapture(int imgWicth, int imgHeight, Point imgPoint, string pinmane)
        {
            Bitmap bitmapImg = new Bitmap(imgWicth, imgHeight);
            Graphics g = Graphics.FromImage(bitmapImg);

            g.CopyFromScreen(imgPoint, new Point(0, 0), new Size(imgWicth, imgHeight));
            bitmapImg.Save(@""+ label_Path.Text + "\\" + pinmane + "_" + DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day + ".bmp", ImageFormat.Png);
        }
    }
}
