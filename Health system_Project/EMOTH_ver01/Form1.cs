using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO.Ports;

namespace EMOTH_ver01
{
    public partial class Form1 : Form
    {
        int Sleep_Time = 100;
        int nPeakPower_Data;
        double nSpeed_Data;

        int set_nPeakPower_Data = 0;
        double set_nSpeed_Data = 0;

        string strInsert = "";
        
        string Serial_Port = "";
        SerialPort m_Port = new SerialPort();
        public delegate void HandleEvent(int Data_Length, byte[] Recive_Data);
        public event HandleEvent RX_Data_Recive;
        int setData_turn = 0;

        int set_Timer_SEC = 10;
        int set_REP_Coint = 10, now_REP_Coint = 1;
        int set_SET_Coint = 3, now_SET_Coint = 1;
        int set_Select_Num = 0;

        int set_Img_List_Num1 = 0, set_Img_List_Num2 = 0, set_Img_List_Num3 = 0, set_Img_List_Num4 = 0, set_Img_List_Num5 = 0;
        int set_Img_ADD_Num1 = 0, set_Img_ADD_Num2 = 0, set_Img_ADD_Num3 = 0, set_Img_ADD_Num4 = 0, set_Img_ADD_Num5 = 0;

        int set_Img_List_Select = 0;
        int set_Img_List_Type = 1;

        int set_Img_List_Min = 1;
        int set_Img_List_Max = 1;
        int set_Img_List_Count = 0;

        int set_Img_ADD_Min = 1;
        int set_Img_ADD_Max = 1;
        int set_Main2_Img_Num = 1;

        int set_ExerPro_Pos_Num1 = 0, set_ExerPro_Pos_Num2 = 1, set_ExerPro_Pos_Num3 = 2, set_ExerPro_Pos_Num4 = 3, set_ExerPro_Pos_Num5 = 4;
        int set_ExerPro_Pos_Num6 = 5, set_ExerPro_Pos_Num7 = 6, set_ExerPro_Pos_Num8 = 7, set_ExerPro_Pos_Num9 = 8;
        int set_ExerPro_Pos_Select;

        Boolean set_Img_Switch = true;

        Boolean updateExe = false;
        System.Windows.Forms.Timer usb_Timer = new System.Windows.Forms.Timer();

        //Microsoft.DirectX.AudioVideoPlayback.Video set_Video;]

        public Form1()
        { 
            //LoadingScreenShow();
            InitializeComponent();
   
           
            //this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            //this.SetStyle(ControlStyles.UserPaint, true);
            //this.UpdateStyles();
            //this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            //this.SetStyle(ControlStyles.EnableNotifyMessage, true);
            /*
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(System.Windows.Forms.ControlStyles.UserPaint, true);
            this.SetStyle(System.Windows.Forms.ControlStyles.OptimizedDoubleBuffer | System.Windows.Forms.ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(System.Windows.Forms.ControlStyles.EnableNotifyMessage, true);
            this.UpdateStyles();
            Invalidate();
            */
           // p_Login.SetSt

            labelParentSet();

            this.Size = new Size(768, 1366);

            //------------------------------------------------------------------
            //ScreenViewChange(1, true);
            //------------------------------------------------------------------

            SerialPortOpen();
            ClassMysql.DBopen();
            SetWebBrowser();

            string Time_Data = "";
            int Hour = 0;
            Hour = Convert.ToInt32(System.DateTime.Now.ToString("HH"));
    
            if (Hour > 13)
            {
                Hour = Hour - 12;
                Time_Data = Hour + ":" + System.DateTime.Now.ToString("mm") + " PM";
            }
            else
                Time_Data = Hour + ":" + System.DateTime.Now.ToString("mm") + " AM";

            lb_Timer_View.Text = System.DateTime.Now.ToString("yyyy") + " / " + System.DateTime.Now.ToString("MM") + " / " + System.DateTime.Now.ToString("dd") + " " + Time_Data;

            usb_Timer.Tick += new EventHandler(Date_Timer);
            usb_Timer.Interval = 1000;
            usb_Timer.Start();

            MultiScreenCheck();
        }

        protected override void OnNotifyMessage(Message m)
        {
            if(m.Msg != 0x14)
                base.OnNotifyMessage(m);
        }

        public void LoadingScreenShow()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LoadingForm lf1 = new LoadingForm();
            Application.Run(lf1);
            Application.Run(new Form1());
        }

        public void MultiScreenCheck()
        {
            if (Screen.AllScreens.Count() > 1)
            {
                Screen[] sc;
                sc = Screen.AllScreens;

                this.Left = sc[1].Bounds.Width;
                this.Top = sc[1].Bounds.Height;
                this.Size = new Size(768, 1366);
                this.StartPosition = FormStartPosition.Manual;
                this.Location = sc[1].Bounds.Location;
                Point p = new Point(sc[1].Bounds.Location.X, sc[1].Bounds.Location.Y);
                this.Location = p;

            }
        }

        public void labelParentSet()
        {
            lb_FreeExe.Parent = pic_FreeExe;        //프리 트레이닝 선택 이미지 텍스트
            lb_AdminExe.Parent = pic_AdminExe;      //전문가 트레이닝 선택 이미지 텍스트
            lb_ProgramExe.Parent = pic_ProgramExe;  //프로그램 트레이닝 선택 이미지 텍스트

            lb_PeakPower.Parent = pic_PeakPower;    //프리 트레이닝 선택 이미지 텍스트
            lb_Speed.Parent = pic_Speed;            //전문가 트레이닝 선택 이미지 텍스트
            lb_Timer.Parent = pic_Timer;            //프로그램 트레이닝 선택 이미지 텍스트

            lb_eW_Weight_Set.Parent = pic_eW_Weight_Set;            //프로그램 트레이닝 선택 이미지 텍스트

            lb_Meter1.Parent = pic_Meter1;            //운동 데이터 표시 1
            lb_Meter2.Parent = pic_Meter2;            //운동 데이터 표시 2
            lb_Meter3.Parent = pic_Meter3;            //운동 데이터 표시 3
            lb_Meter_Set.Parent = Pic_Meter_Set;      //측정 완료 후 운동 화면 페이전환 텍스트

            lb_Time_Set.Parent = pic_Time_Set;      //측정 완료 후 운동 화면 페이전환 텍스트

            lb_Main_Start.Parent = pic_Main_Start;      //측정 완료 후 운동 화면 페이전환 텍스트
            lb_Main_Weight.Parent = pic_Main_Weight;      //측정 완료 후 운동 화면 페이전환 텍스트

            lb_Select_Sport.Parent = pic_Select_Sport;      //스포츠 트레이닝 화면 전환 텍스트
            lb_Select_Pro.Parent = pic_Select_Pro;      //퍼스널 트레이닝 화면 전환 텍스트

            lb_SelectMode_1.Parent = pic_SelectMode_1;      //운동 프로그램 선택 화면 텍스트 1
            lb_SelectMode_2.Parent = pic_SelectMode_2;      //운동 프로그램 선택 화면 텍스트 2
            lb_SelectMode_3.Parent = pic_SelectMode_3;      //운동 프로그램 선택 화면 텍스트 3
            lb_SelectMode_4.Parent = pic_SelectMode_4;      //운동 프로그램 선택 화면 텍스트 4
            lb_SelectMode_5.Parent = pic_SelectMode_5;      //운동 프로그램 선택 화면 텍스트 5 
            lb_SelectMode_6.Parent = pic_SelectMode_6;      //운동 프로그램 선택 화면 텍스트 6
            lb_SelectMode_7.Parent = pic_SelectMode_7;      //운동 프로그램 선택 화면 텍스트 7
            lb_SelectMode_8.Parent = pic_SelectMode_8;      //운동 프로그램 선택 화면 텍스트 8
            lb_SelectMode_9.Parent = pic_SelectMode_9;      //운동 프로그램 선택 화면 텍스트 9

            lb_ADD_1.Parent = pic_ADD_1;      //운동 이지미 텍스트 1
            lb_ADD_2.Parent = pic_ADD_2;      //운동 이지미 텍스트 2
            lb_ADD_3.Parent = pic_ADD_3;      //운동 이지미 텍스트 3
            lb_ADD_4.Parent = pic_ADD_4;      //운동 이지미 텍스트 4
            lb_ADD_5.Parent = pic_ADD_5;      //운동 이지미 텍스트 5
            lb_ADD_LIST_1.Parent = pic_ADD_LIST_1;      //운동 이지미 리스트 텍스트 1
            lb_ADD_LIST_2.Parent = pic_ADD_LIST_2;      //운동 이지미 리스트 텍스트 2
            lb_ADD_LIST_3.Parent = pic_ADD_LIST_3;      //운동 이지미 리스트 텍스트 3
            lb_ADD_LIST_4.Parent = pic_ADD_LIST_4;      //운동 이지미 리스트 텍스트 4
            lb_ADD_LIST_5.Parent = pic_ADD_LIST_5;      //운동 이지미 리스트 텍스트 5
            lb_Height.Parent = pic_Height;          //상체 이미지 표시
            lb_Low.Parent = pic_Low;                //하체 이미지 표시
            lb_Middle.Parent = pic_Middle;          //상하체 이미지 표시
            lb_ADD_Image.Parent = pic_ADD_Image;      //이미지 리스트 추가
            lb_DEL_Image.Parent = pic_DEL_Image;      //이미지 리스트 삭제
            lb_CLEAR_Image.Parent = pic_CLEAR_Image;    //이미지 리스트 초기화
            lb_SelExer_Set.Parent = pic_SelExer_Set;    //메인2 운동화면 으로 전환

            lb_Main2_Start.Parent = pic_Main2_Start;    //메인2 운동화면 으로 전환
            lb_Main2_Set.Parent = pic_Main2_Set;    //메인2 운동화면 으로 전환

            lb_Music.Parent = Pic_Music;
            lb_Video.Parent = Pic_Video;
            lb_Web.Parent = Pic_Web;

            lb_eW_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
            lb_Main_Weight_Txt.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
            lb_Main2_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);

            ch_Main1_Chart.Visible = false;
            ch_Main2_Chart.Visible = false;
        }

        public void SetWebBrowser()
        {
            webBrowser.Navigate("https://www.naver.com/");
            txt_WebAdr.Text = "https://www.naver.com/";
        }

        public void ChartSetting(int xMax, int yMax, int xInter, int yInter, Boolean main)
        {
            if (main)
            {
                ch_Main1_Chart.Visible = true;
                ch_Main1_Chart.Series[0].Points.Clear();
                ch_Main1_Chart.Series[1].Points.Clear();
                ch_Main1_Chart.ChartAreas[0].AxisY.Minimum = 0;
                ch_Main1_Chart.ChartAreas[0].AxisY.Maximum = yMax;
                ch_Main1_Chart.ChartAreas[0].AxisY.Interval = yInter;

                ch_Main1_Chart.ChartAreas[0].AxisX.Minimum = 0;
                ch_Main1_Chart.ChartAreas[0].AxisX.Maximum = xMax + 2;
                ch_Main1_Chart.ChartAreas[0].AxisX.Interval = xInter;
            }
            else
            {
                ch_Main2_Chart.Visible = true;
                ch_Main2_Chart.Series[0].Points.Clear();
                ch_Main2_Chart.Series[1].Points.Clear();
                ch_Main2_Chart.ChartAreas[0].AxisY.Minimum = 0;
                ch_Main2_Chart.ChartAreas[0].AxisY.Maximum = yMax;
                ch_Main2_Chart.ChartAreas[0].AxisY.Interval = yInter;

                ch_Main2_Chart.ChartAreas[0].AxisX.Minimum = 0;
                ch_Main2_Chart.ChartAreas[0].AxisX.Maximum = xMax + 2;
                ch_Main2_Chart.ChartAreas[0].AxisX.Interval = xInter;
            }
        }

        public void ChartUpdate(string dataX, string speedY, string powerY, Boolean main, Boolean fails, int pos)
        {
            this.Invoke(new Action(delegate()
            {
                if (main)
                {
                    ch_Main1_Chart.Series[0].Points.AddXY(dataX, speedY);
                    ch_Main1_Chart.Series[1].Points.AddXY(dataX, powerY);
                    if (!fails)
                    {
                        ch_Main1_Chart.Series[0].Points[pos].Color = Color.Red;
                        ch_Main1_Chart.Series[1].Points[pos].Color = Color.Red;
                    }
                }
                else
                {
                    ch_Main2_Chart.Series[0].Points.AddXY(dataX, speedY);
                    ch_Main2_Chart.Series[1].Points.AddXY(dataX, powerY);
                }
            }));
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            ClassMysql.DBClose();
            this.Close();
        }

        public void ScreenViewChange(int View_Num , Boolean Screen_Show)
        {
            if (Screen_Show)
            {
                switch (View_Num)
                {
                    case 1: ScreenControl(p_Login, true);       break;
                    case 2: ScreenControl(p_TrnSelect, true);   break;
                    case 3: ScreenControl(p_exerMethod, true);  break;
                    case 4: ScreenControl(p_exerWeight, true);  break;
                    case 5: ScreenControl(p_exerMeter, true);   break;
                    case 6: ScreenControl(p_timeSet, true);     break;
                    case 7: ScreenControl(p_exerMain, true);    break;
                    case 8: ScreenControl(p_selKind, true);     break;
                    case 9: ScreenControl(p_selPro, true);      break;
                    case 10: ScreenControl(p_selExer, true);    break;
                    case 11: ScreenControl(p_exetMain2, true);  break;
                }
            }
            else
            {
                switch (View_Num)
                {
                    case 1: ScreenControl(p_Login, false);      break;
                    case 2: ScreenControl(p_TrnSelect, false);  break;
                    case 3: ScreenControl(p_exerMethod, false); break;
                    case 4: ScreenControl(p_exerWeight, false); break;
                    case 5: ScreenControl(p_exerMeter, false);  break;
                    case 6: ScreenControl(p_timeSet, false);    break;
                    case 7: ScreenControl(p_exerMain, false);   break;
                    case 8: ScreenControl(p_selKind, false);    break;
                    case 9: ScreenControl(p_selPro, false);     break;
                    case 10: ScreenControl(p_selExer, false);   break;
                    case 11: ScreenControl(p_exetMain2, false); break;
                }
            }
        }

        public void ControlWeight(Boolean Adds)
        {
            if (Adds)
            {
                if (ClassCont.g_Weight < 205)
                {
                    ClassCont.g_Weight += 5;
                    lb_eW_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                    lb_Main_Weight_Txt.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                    lb_Main2_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                }
            }
            else
            {
                if (ClassCont.g_Weight > 0)
                {
                    ClassCont.g_Weight -= 5;
                    lb_eW_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                    lb_Main_Weight_Txt.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                    lb_Main2_Weight.Text = (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10);
                }
            }
        }

        public void ResetBord()
        {
            int len = 0, i;

            byte[] sendByte = new byte[10];
            sendByte[len++] = 0x2;
            sendByte[len++] = (byte)'R';
            sendByte[len++] = (byte)'S';
            sendByte[len++] = 0x3;

            m_Port.Write(sendByte, 0, len);

            Thread.Sleep(100);
        }

        public void SendBordData()
        {
            int len = 0, i;

            byte[] sendByte = new byte[10];
            sendByte[len++] = 0x2;
            sendByte[len++] = (byte)'A';
            sendByte[len++] = (byte)'D';
            sendByte[len++] = 0x3;

            m_Port.Write(sendByte, 0, len);

            Thread.Sleep(100);
        }

        public void DataSend(double pSendData)
        {
            int len = 0, i;
            pSendData = pSendData * 10;

            string str;
            str = pSendData.ToString();

            byte[] sendByte = new byte[10];
            sendByte[len++] = 0x2;
            sendByte[len++] = (byte)'M';
            sendByte[len++] = (byte)'W';

            if (str.Length == 0)
            {
                MessageBox.Show("Please g Value");
                return;
            }
            else if (str.Length == 1)
            {
                sendByte[len++] = (byte)'0';
                sendByte[len++] = (byte)'0';
                sendByte[len++] = (byte)'0';
            }
            else if (str.Length == 2)
            {
                sendByte[len++] = (byte)'0';
                sendByte[len++] = (byte)'0';
            }
            else if (str.Length == 3)
            {
                sendByte[len++] = (byte)'0';
            }
            for (i = 0; i < str.Length; i++)
                sendByte[len++] = (byte)str[i];
            sendByte[len++] = 0x3;

            m_Port.Write(sendByte, 0, len);

            Thread.Sleep(100);
        }

        public void SetExerTextData(double Speed, int PK, Label lb_Speed, Label lb_PK)
        {
            SetLabelMeter(lb_Speed , Speed.ToString("N1"));
            SetLabelMeter(lb_PK, PK.ToString());
            //lb_Speed.Text = Speed.ToString("N1");
            //lb_PK.Text = PK.ToString();

            SetLabelMeter(lb_Main2_Speed, Speed.ToString("N1"));
            SetLabelMeter(lb_Main2_PK, PK.ToString());
            //lb_Main2_Speed.Text = Speed.ToString("N1");
            //lb_Main2_PK.Text = PK.ToString();
        }

        public void meterTextSet(Boolean txt1, Boolean txt2, Boolean txt3)
        {
            if (txt1)
                lb_MeterTxt_1.ForeColor = Color.Red;
            else
                lb_MeterTxt_1.ForeColor = Color.Black;

            if (txt2)
                lb_MeterTxt_2.ForeColor = Color.Red;
            else
                lb_MeterTxt_2.ForeColor = Color.Black;

            if (txt3)
                lb_MeterTxt_3.ForeColor = Color.Red;
            else
                lb_MeterTxt_3.ForeColor = Color.Black;
        }

        private string ConvertAscii(string Ascii_num)
        {
            int num = Convert.ToInt32(Ascii_num);
            string rtn = "";
            rtn = (num - 48).ToString();
            return rtn;
        }

        void Date_Timer(object sender, EventArgs e)
        {
            string Time_Data = "";
            int Hour = 0;
            Hour = Convert.ToInt32(System.DateTime.Now.ToString("HH"));

            if (Hour > 13)
            {
                Hour = Hour - 12;
                Time_Data = Hour + ":" + System.DateTime.Now.ToString("mm") + " PM";
            }
            else
                Time_Data = Hour + ":" + System.DateTime.Now.ToString("mm") + " AM";

            lb_Timer_View.Text = System.DateTime.Now.ToString("yyyy") + " / " + System.DateTime.Now.ToString("MM") + " / " + System.DateTime.Now.ToString("dd") + " " + Time_Data;
        }
        
        //스레드 충돌 없이 Control 할수 있는 함수
        void SetLabelMeter(Control txts, string datas)
        {
            this.Invoke(new Action(delegate ()
            {
                txts.Text = datas;
            }));
        }

        void SetLabelMeter2(Control txts, string datas)
        {
            this.Invoke(new Action(delegate()
            {
                txts.Text += datas;
            }));
        }

        void SetChartLists(Control txts, string datas)
        {
            this.Invoke(new Action(delegate()
            {
                txts.Text = datas;
            }));
        }

        void ts1(string ds)
        {
            lb_MeterTxt_1.Text = ds;
        }

        public string ParsingReciveDasta(string rcvData)
        {
            string rtnData = "";

            for (int i = 0; i < rcvData.Length; i++)
            {
                switch (rcvData[i])
                {
                    case '0':
                    case '1':
                    case '2':
                    case '3':
                    case '4':
                    case '5':
                    case '6':
                    case '7':
                    case '8':
                    case '9':
                        rtnData += rcvData[i];
                        break;
                }
            }

            return rtnData;
        }

        //데이터 수신 부분 이벤트 핸들러
        private void DataReciveHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int sLength = 0;
                int serchIdx = 0;
                string ReciveData, partData1, partData2, strl;
                //string OldText;
                sLength = m_Port.BytesToRead;
                byte[] sData = new byte[sLength];

                //m_Port.Read(sData, 0, sLength);
                
                ReciveData = m_Port.ReadExisting();
                strl = ParsingReciveDasta(ReciveData);

                //strl = ReciveData.Split('S');
                //SetLabelMeter2(textBox1, ReciveData+"\n\r");
                
                Thread.Sleep(100);

                if (sLength > 0)
                {
                    if (ClassCont.g_Weight_Set)
                    {
                        //partData = ConvertAscii(sData[3].ToString()) + ConvertAscii(sData[4].ToString()) + ConvertAscii(sData[5].ToString()) + ConvertAscii(sData[6].ToString());
                        partData1 = strl.Substring(0, 4);
                        nSpeed_Data = Convert.ToDouble(partData1) * 0.1;

                        //partData = ConvertAscii(sData[8].ToString()) + ConvertAscii(sData[9].ToString()) + ConvertAscii(sData[10].ToString()) + ConvertAscii(sData[11].ToString());
                        partData2 = strl.Substring(5, 4);
                        nPeakPower_Data = (ClassCont.g_Weight / 2) * Convert.ToInt32(partData2) / 50;

                        if (nSpeed_Data > 100.0)
                        {
                            return;
                        }

                        if (nPeakPower_Data > 1100)
                        {
                            return;
                        }

                        switch (setData_turn)
                        {
                            case 0:
                                if (ClassCont.g_ExeMode == 1)
                                {
                                    SetLabelMeter(lb_MeterTxt_1, nPeakPower_Data.ToString());
                                    if (set_nPeakPower_Data < nPeakPower_Data)
                                    {
                                        set_nPeakPower_Data = nPeakPower_Data;
                                        meterTextSet(true, false, false);
                                    }
                                }
                                else if (ClassCont.g_ExeMode == 2)
                                {
                                    SetLabelMeter(lb_MeterTxt_1, nSpeed_Data.ToString("N1"));
                                    if (set_nSpeed_Data < nSpeed_Data)
                                    {
                                        set_nSpeed_Data = nSpeed_Data;
                                        meterTextSet(true, false, false);
                                    }
                                }
                                setData_turn++;
                                break;
                            case 1:
                                if (ClassCont.g_ExeMode == 1)
                                {
                                    SetLabelMeter(lb_MeterTxt_2, nPeakPower_Data.ToString());
                                    if (set_nPeakPower_Data < nPeakPower_Data)
                                    {
                                        set_nPeakPower_Data = nPeakPower_Data;
                                        meterTextSet(false, true, false);
                                    }
                                }
                                else if (ClassCont.g_ExeMode == 2)
                                {
                                    SetLabelMeter(lb_MeterTxt_2, nSpeed_Data.ToString("N1"));
                                    if (set_nSpeed_Data < nSpeed_Data)
                                    {
                                        set_nSpeed_Data = nSpeed_Data;
                                        meterTextSet(false, true, false);
                                    }
                                }
                                setData_turn++;
                                break;
                            case 2:
                                if (ClassCont.g_ExeMode == 1)
                                {
                                    SetLabelMeter(lb_MeterTxt_3, nPeakPower_Data.ToString());
                                    if (set_nPeakPower_Data < nPeakPower_Data)
                                    {
                                        set_nPeakPower_Data = nPeakPower_Data;
                                        meterTextSet(false, false, true);
                                    }
                                }
                                else if (ClassCont.g_ExeMode == 2)
                                {
                                    SetLabelMeter(lb_MeterTxt_3, nSpeed_Data.ToString("N1"));
                                    if (set_nSpeed_Data < nSpeed_Data)
                                    {
                                        set_nSpeed_Data = nSpeed_Data;
                                        meterTextSet(false, false, true);
                                    }
                                }
                                setData_turn++;
                                break;
                            case 4:
                                UpdateExeData_Main();
                                break;
                            case 5:
                                UpdateExeData_Main2();
                                break;
                        }
                    }
                    else
                    {
                        if (ReciveData[1] == 'P' || ReciveData[2] == 'C')
                        {
                            MessageBox.Show("무게 설정 완료, 확인 버튼을 누르시면 측정이 가능합니다.");
                            ClassCont.g_Weight_Set = true;
                            SendBordData();
                        }
                    }
                }
            }
            catch
            {

            }
        }

        public void UpdateExeData_Main()
        {
            Boolean fas = true;
            SetExerTextData(nSpeed_Data, nPeakPower_Data, lb_Main_Speed, lb_Main_PK);
            
            if (updateExe)
            {
                if (now_REP_Coint <= set_REP_Coint)
                {
                    SetLabelMeter(lb_Main_Rep, now_REP_Coint + "/" + set_REP_Coint);
                    //lb_Main_Rep.Text = now_REP_Coint + " / " + set_REP_Coint;

                    if (ClassCont.g_ExeMode == 1)
                    {
                        if (nPeakPower_Data < set_nPeakPower_Data)
                            fas = false;
                        else
                            fas = true;
                    }
                    else if (ClassCont.g_ExeMode == 2)
                    {
                        if (nSpeed_Data < set_nSpeed_Data)
                            fas = false;
                        else
                            fas = true;
                    }

                    ChartUpdate(now_REP_Coint.ToString(), nSpeed_Data.ToString("N1"), nPeakPower_Data.ToString(), true, fas, now_REP_Coint);

                    if (ClassCont.g_ExeMode == 1)
                    {
                        strInsert = "insert into " + ClassCont.g_User_ID + "_TRN_ACT(USER_ID , TRN_ID , WEIGHT , REP_NO , SET_NO , TRN_SPEED , TRN_PEAK_POWER , REG_DT, USER_SET,TRN_PRO_ID,PRO_NUM)" +
                            " VALUE('" + ClassCont.g_User_ID + "', " + ClassCont.g_ExeMode + ", " + ClassCont.g_Weight + ", " + now_REP_Coint + ", " + now_SET_Coint + ", " + nSpeed_Data.ToString("N1") +
                            ", " + nPeakPower_Data + ", NOW(), " + set_nPeakPower_Data + ", 0, 0) ;";
                    }
                    else if (ClassCont.g_ExeMode == 2)
                    {
                        strInsert = "insert into " + ClassCont.g_User_ID + "_TRN_ACT(USER_ID , TRN_ID , WEIGHT , REP_NO , SET_NO , TRN_SPEED , TRN_PEAK_POWER , REG_DT, USER_SET,TRN_PRO_ID,PRO_NUM)" +
                            " VALUE('" + ClassCont.g_User_ID + "', " + ClassCont.g_ExeMode + ", " + ClassCont.g_Weight + ", " + now_REP_Coint + ", " + now_SET_Coint + ", " + nSpeed_Data.ToString("N1") +
                            ", " + nPeakPower_Data + ", NOW(), " + set_nSpeed_Data.ToString("N1") + ", 0, 0) ;";
                    }
                    else
                    {
                         strInsert = "insert into " + ClassCont.g_User_ID + "_TRN_ACT(USER_ID , TRN_ID , WEIGHT , REP_NO , SET_NO , TRN_SPEED , TRN_PEAK_POWER , REG_DT, USER_SET,TRN_PRO_ID,PRO_NUM)" +
                            " VALUE('" + ClassCont.g_User_ID + "', " + ClassCont.g_ExeMode + ", " + ClassCont.g_Weight + ", " + now_REP_Coint + ", " + now_SET_Coint + ", " + nSpeed_Data.ToString("N1") +
                            ", " + nPeakPower_Data + ", NOW(), " + set_nSpeed_Data.ToString("N1") + ", 0, 0) ;";
                    }

                    ClassMysql.InsertDB_Data(strInsert);
                    now_REP_Coint++;
                    if (now_REP_Coint > set_REP_Coint)
                    {
                        now_REP_Coint = 1;
                        //lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
                        updateExe = false;
                        SetLabelMeter(lb_Main_Start, "Start");
                    }
                }
                else
                {
                    now_REP_Coint = 1;
                    //lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
                    updateExe = false;
                    SetLabelMeter(lb_Main_Start, "Start");
                }
            }
        }

        public void UpdateExeData_Main2()
        {
            Boolean fas = true;
            SetExerTextData(nSpeed_Data, nPeakPower_Data, lb_Main2_Speed, lb_Main2_PK);

            if (updateExe)
            {
                if (now_REP_Coint <= set_REP_Coint)
                {
                    SetLabelMeter(lb_Main2_REP, now_REP_Coint + "/" + set_REP_Coint);
                    //lb_Main_Rep.Text = now_REP_Coint + " / " + set_REP_Coint;

                    if (ClassCont.g_ExeMode == 1)
                    {
                        if (nPeakPower_Data < set_nPeakPower_Data)
                            fas = false;
                        else
                            fas = true;
                    }
                    else if (ClassCont.g_ExeMode == 2)
                    {
                        if (nSpeed_Data < set_nSpeed_Data)
                            fas = false;
                        else
                            fas = true;
                    }

                    ChartUpdate(now_REP_Coint.ToString(), nSpeed_Data.ToString("N1"), nPeakPower_Data.ToString(), false, fas, now_REP_Coint);
                    now_REP_Coint++;
                }
                else
                {
                    now_REP_Coint = 1;
                    //lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
                    updateExe = false;
                }
            }
        }

        public void OpenPort(string Port_num, int Baud_rate, int Bits_num, string Stop_num)
        {
            try
            {
                if (Port_num == "0")
                    return;

                m_Port.PortName = Port_num;
                m_Port.BaudRate = Baud_rate;

                if (Stop_num == "1bit")
                    m_Port.StopBits = StopBits.One;
                else
                    m_Port.StopBits = StopBits.Two;

                m_Port.DataBits = Bits_num;
                m_Port.Parity = Parity.None;
                m_Port.Handshake = Handshake.None;
                m_Port.DataReceived += new SerialDataReceivedEventHandler(DataReciveHandler);

                m_Port.Open();
                //textBox_Port.Text = Port_num;
                MessageBox.Show("Port Open " + Port_num);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
            }
        }

        public void SerialPortOpen()
        {
            string[] sPortName = SerialPort.GetPortNames();

            foreach (string portname in sPortName)
            {
                Serial_Port = portname;
            }
            OpenPort(Serial_Port, 115200, 8, "1bit");
        }

        public void ScreenControl(Panel p1, Boolean visibles)
        {
            p1.Location = new Point(0, 60);
            if (visibles)
            {
                p1.Size = new Size(768, 700);

                //p1.SendToBack();
                //p1.Visible = true;
                //p1.BringToFront();
            }
            else
            {
                p1.Size = new Size(0, 0);
                //p1.Visible = false;
                //p1.SendToBack();
            }
        }

        public void ScreenControlSec(Panel p2, Boolean visibles)
        {
            p2.Location = new Point(0, 770);
            p2.Size = new Size(768, 596);

            if (visibles)
            {
                //p2.SendToBack();
                p2.Visible = true;
            }
            else
                p2.Visible = false;
        }

        public void mainSelectSetText(Boolean sel1, Boolean sel2, Boolean sel3, string selData)
        {
            if (sel1)
            {
                lb_Main_Set.ForeColor = Color.Red;
                lb_Main2_Set_Txt.ForeColor = Color.Red;
                lb_Main_Set.Text = selData;
                lb_Main2_Set_Txt.Text = selData;
            }
            else
            {
                lb_Main_Set.ForeColor = Color.Black;
                lb_Main2_Set_Txt.ForeColor = Color.Black;
            }

            if (sel2)
            {
                lb_Main_Rep.ForeColor = Color.Red;
                lb_Main2_REP.ForeColor = Color.Red;
                lb_Main_Rep.Text = selData;
                lb_Main2_REP.Text = selData;
            }
            else
            {
                lb_Main_Rep.ForeColor = Color.Black;
                lb_Main2_REP.ForeColor = Color.Black;
            }

            if (sel3)
            {
                lb_Main_Weight_Txt.ForeColor = Color.Red;
                lb_Main2_Weight.ForeColor = Color.Red;
                lb_Main_Weight_Txt.Text = selData;
                lb_Main2_Weight.Text = selData;
            }
            else
            {
                lb_Main_Weight_Txt.ForeColor = Color.Black;
                lb_Main2_Weight.ForeColor = Color.Black;
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {   //로그인 버튼 기능
            ClassCont.g_User_ID = txt_LoginID.Text.ToString();
            strInsert = "select * from USER_INFO where USER_ID='" + ClassCont.g_User_ID + "' AND USER_PWD='" + txt_LoginPwd.Text.ToString() + "'";
            ClassCont.g_LoginCheck = ClassMysql.checkLogin(strInsert);

            if (ClassCont.g_LoginCheck)
            {
                ScreenViewChange(2, true);
                Thread.Sleep(Sleep_Time);
                ScreenViewChange(1, false);
            }
            else
                MessageBox.Show("아이디, 비밀번호를 확인하세요");
        }

        private void btn_Guest_Click(object sender, EventArgs e)
        {   //게스트 버튼 기능
            ScreenViewChange(2, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(1, false);
        }

        private void lb_FreeExe_Click(object sender, EventArgs e)//프리 트레이닝 화면 전환
        {   
            ScreenViewChange(3, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(2, false);
        }

        private void lb_AdminExe_Click(object sender, EventArgs e)//전문가 트레이닝 화면 전환
        {
            setImageList();
            setImageADDReset();

            ClassCont.g_ExeMode = 6;
            lb_Exe_Status.Text = "전문가 트레이닝";
            lb_Exe_Select_Count.Text = "0";
            lb_Main2_REP.Text = now_REP_Coint + "/" + set_REP_Coint;

            ScreenViewChange(10, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(2, false);
        }

        private void lb_ProgramExe_Click(object sender, EventArgs e)//프로그램 트레이닝 화면 전환
        {
            lb_Main2_REP.Text = now_REP_Coint + "/" + set_REP_Coint;
            ScreenViewChange(8, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(2, false);
        }

        private void lb_PeakPower_Click(object sender, EventArgs e)//무게설정 페이지 전환
        {
            ClassCont.g_ExeMode = 1;
            
            ScreenViewChange(4, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(3, false);
        }

        private void lb_Speed_Click(object sender, EventArgs e)//무게설정 페이지 전환
        {
            ClassCont.g_ExeMode = 2;
            
            ScreenViewChange(4, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(3, false);
        }

        private void lb_Timer_Click(object sender, EventArgs e)//타이머 설정 페이지 전환
        {
            ClassCont.g_ExeMode = 3;

            lb_Count.Text = set_REP_Coint.ToString();
            lb_Time.Text = set_Timer_SEC.ToString();

            ScreenViewChange(6, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(3, false);
        }

        private void pic_exerMethod_Back_Click(object sender, EventArgs e)//이전 운동 모드 선택 페이지로 전환
        {   
            ScreenViewChange(2, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(3, false);
        }

        private void pic_exerMethod_Skip_Click(object sender, EventArgs e)//프리 트레이닝 운동 설정 페이지로 전환
        {
            ClassCont.g_ExeMode = 4;
            lb_Main_Mode.Text = "자율운동";
            lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
            SetExerTextData(0, 0, lb_Main_Speed, lb_Main_PK);
            setData_turn = 4;
            ScreenViewChange(7, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(3, false);
        }

        private void pic_eW_Plus_Click(object sender, EventArgs e)//모드 설정할 무게값 +
        {
            ControlWeight(true);
        }

        private void pic_eW_Minus_Click(object sender, EventArgs e)//모드 설정할 무게값 -
        {
            ControlWeight(false);
        }

        private void pic_eW_Back_Click(object sender, EventArgs e)//이전 프리트레이닝 모드 설정 페이지로 전환
        {
            ScreenViewChange(3, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(4, false);
        }

        private void lb_eW_Weight_Set_Click(object sender, EventArgs e)//무게 설정 완료 후 테이터 표시 페이지로 전환
        {
            ClassCont.g_Weight_Set = false;
            //String strCmd = String.Format("%cMW" + (ClassCont.g_Weight * 10).ToString("N0")+ "%c", 0x02, 0x03);
            DataSend(ClassCont.g_Weight);

            if(ClassCont.g_ExeMode == 1)
                lb_Meter_Status.Text = "피크파워 설정 모드";
            else if (ClassCont.g_ExeMode == 2)
                lb_Meter_Status.Text = "스피드 설정 모드";

            lb_MeterTxt_1.Text = "0";
            lb_MeterTxt_2.Text = "0";
            lb_MeterTxt_3.Text = "0";
            meterTextSet(false, false, false);

            lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
            ScreenViewChange(5, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(4, false);
        }

        private void lb_Meter_Set_Click(object sender, EventArgs e)//데이터 측정 완료 후 프리 트레이닝 운동 데이터 표시 페이지 전환
        {
            if (setData_turn < 3)
            {
                MessageBox.Show("3회 측정 후 다시 눌러 주세요");
            }
            else
            {
                setData_turn = 4;

                if (ClassCont.g_ExeMode == 1)
                {
                    lb_Main_Mode.Text = "피크파워";
                    lb_Main_Status.Text = "설정 파워 : " + set_nPeakPower_Data + "";
                }
                else if (ClassCont.g_ExeMode == 2)
                {
                    lb_Main_Mode.Text = "스피드";
                    lb_Main_Status.Text = "설정 스피드 : " + set_nSpeed_Data + "";
                }

                SetExerTextData(0, 0, lb_Main_Speed, lb_Main_PK);
                lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
                ScreenViewChange(7, true);
                Thread.Sleep(Sleep_Time);
                ScreenViewChange(5, false);
            }
        }

        private void Pic_Meter_Back_Click(object sender, EventArgs e)//이전 무게설정 화면으로 전환
        {
            setData_turn = 0;
            lb_MeterTxt_1.Text = "0";
            lb_MeterTxt_2.Text = "0";
            lb_MeterTxt_3.Text = "0";
            meterTextSet(false, false, false);
            lb_Meter_Status.Text = "모드";

            ScreenViewChange(4, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(5, false);
        }

        private void pic_Time_Plus_Click(object sender, EventArgs e)//타이머 설정 +
        {
            set_Timer_SEC++;
            lb_Time.Text = set_Timer_SEC.ToString();
        }

        private void pic_Time_Minus_Click(object sender, EventArgs e)//타이머 설정 -
        {
            if(set_Timer_SEC > 1)
                set_Timer_SEC--;
            lb_Time.Text = set_Timer_SEC.ToString();
        }

        private void pic_Count_Plus_Click(object sender, EventArgs e)//카운트 설정 +
        {
            set_REP_Coint++;
            lb_Count.Text = set_REP_Coint.ToString();
        }

        private void pic_Count_Minus_Click(object sender, EventArgs e)//카운트 설정 - 
        {
            if (set_REP_Coint > 1)
                set_REP_Coint--;
            lb_Count.Text = set_REP_Coint.ToString();
        }

        private void lb_Time_Set_Click(object sender, EventArgs e)//타이머 설정 완료 후 프리 트레이닝 운동 데이터 표시 페이지 전환
        {
            lb_Main_Mode.Text = "타이머";
            lb_Main_Status.Text = "설정 시간 : " + set_Timer_SEC + " 초"; 
            lb_Main_Rep.Text = now_REP_Coint + "/" + set_REP_Coint;
            SetExerTextData(0, 0, lb_Main_Speed, lb_Main_PK);
            ScreenViewChange(7, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(6, false);
        }

        private void pic_Time_Back_Click(object sender, EventArgs e)//이전 설정모드 선택 화면으로 전환
        {
            ScreenViewChange(3, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(6, false);
        }

        private void lb_Main_Weight_Click(object sender, EventArgs e)//메인 운동 화면 무게 설정
        {
            ClassCont.g_Weight_Set = false;
            DataSend(ClassCont.g_Weight);
        }

        private void lb_Main_Start_Click(object sender, EventArgs e)//메인 운동 화면 운동 시작, 종료
        {
            if (!updateExe)
            {
                if (ClassCont.g_Weight_Set)
                {
                    lb_Main_Start.Text = "End";
                    ResetBord();
                    ChartSetting(set_REP_Coint, 1000, 1, 100, true);
                    ChartUpdate("0", "0", "0", true, true, 0);
                    updateExe = true;
                }
                else
                    MessageBox.Show("무게를 설정하세요");
            }
            else
            {
                updateExe = false;
                lb_Main_Start.Text = "Start";
            }
        }

        private void pic_Main_Plus_Click(object sender, EventArgs e)//메운 운동 화면 선택된 값 +
        {
            switch (set_Select_Num)
            {
                case 1 :
                    if (ClassCont.g_Weight < 205)
                    {
                        ClassCont.g_Weight += 5;
                        mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
                    }
                    break;
                case 2:
                    set_SET_Coint++;
                    mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
                    break;
                case 3:
                    set_REP_Coint++;
                    mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
                    break;
            }
        }

        private void pic_Main_Minus_Click(object sender, EventArgs e)//메인 운동 화면 선택된 값 -
        {
            switch (set_Select_Num)
            {
                case 1 :
                    if (ClassCont.g_Weight > 0)
                    {
                        ClassCont.g_Weight -= 5;
                        mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
                    }
                    break;
                case 2:
                    if (set_SET_Coint > 2)
                    {
                        set_SET_Coint--;
                        mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
                    }
                    break;
                case 3:
                    if (set_REP_Coint > 2)
                    {
                        set_REP_Coint--;
                        mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
                    }
                    break;
            }
        }

        private void lb_Main_Weight_Txt_Click(object sender, EventArgs e)//메인 운동 화면 무게 값 선택
        {
            set_Select_Num = 1;
            mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
        }

        private void lb_Main_Set_Click(object sender, EventArgs e)//메인 운동 화면 세트수 선택
        {
            set_Select_Num = 2;
            mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
        }

        private void lb_Main_Rep_Click(object sender, EventArgs e)//메인 운동 화면 반복 횟수 선택
        {
            set_Select_Num = 3;
            mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
        }

        private void pic_Main_Back_Click(object sender, EventArgs e)//운동 설정 모드 선택 화면으로 전환
        {
            setData_turn = 0;
            ch_Main1_Chart.Visible = false;
            ch_Main2_Chart.Visible = false;
            ScreenViewChange(3, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(7, false);
        }

        public void SetSelectMode()
        {
            lb_SelectMode_1.Text = ClassCont.g_Exe_Trn_Pro[0].gTRN_Name;
            lb_SelectMode_2.Text = ClassCont.g_Exe_Trn_Pro[1].gTRN_Name;
            lb_SelectMode_3.Text = ClassCont.g_Exe_Trn_Pro[2].gTRN_Name;
            lb_SelectMode_4.Text = ClassCont.g_Exe_Trn_Pro[3].gTRN_Name;
            lb_SelectMode_5.Text = ClassCont.g_Exe_Trn_Pro[4].gTRN_Name;
            lb_SelectMode_6.Text = ClassCont.g_Exe_Trn_Pro[5].gTRN_Name;
            lb_SelectMode_7.Text = ClassCont.g_Exe_Trn_Pro[6].gTRN_Name;
            lb_SelectMode_8.Text = ClassCont.g_Exe_Trn_Pro[7].gTRN_Name;
            lb_SelectMode_9.Text = ClassCont.g_Exe_Trn_Pro[8].gTRN_Name;
        }
        
        private void lb_Select_Sport_Click(object sender, EventArgs e)//스포츠 트레이닝 모드
        {
            ClassCont.g_ExeMode = 4;
            ClassMysql.SerchTrnPro(ClassCont.g_ExeMode);
            SetSelectMode();

            ScreenViewChange(9, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(8, false);
        }

        private void lb_Select_Pro_Click(object sender, EventArgs e)//퍼스널 트레이닝 모드
        {
            ClassCont.g_ExeMode = 5;
            ClassMysql.SerchTrnPro(ClassCont.g_ExeMode);
            SetSelectMode();

            ScreenViewChange(9, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(8, false);
        }

        private void pic_SelKind_Back_Click(object sender, EventArgs e)//이전 모드 선택 화면으로 전환
        {
            ScreenViewChange(2, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(8, false);
        }

        public void setlbSelectMode(int pos)
        {
            lb_Exe_Status.Text = "" + ClassCont.g_Exe_Trn_Pro[set_ExerPro_Pos_Select].gTRN_Name;
            ClassMysql.SerchTrnProData(ClassCont.g_Exe_Trn_Pro[pos].gTRN_ID);

            setImageList();
            setImageADDReset();

            ScreenViewChange(10, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(9, false);
            ClassCont.g_Add_List_Number = new int[20];
            ClassCont.g_Add_List_Count = 0;

            for (int i = 0; i < ClassCont.g_Exe_Trn_Pro_Data_Count; i++)
            {
                ClassCont.g_Add_List_Count++;
                ClassCont.g_Add_List_Number[ClassCont.g_Add_List_Count] = ClassCont.g_Exe_Trn_Pro_Data[i].gTRN_Num;
                AddImageAddList();
            }
        }

        private void lb_SelectMode_1_Click(object sender, EventArgs e)//운동 프로그램 선택 1
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num1;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_2_Click(object sender, EventArgs e)//운동 프로그램 선택 2
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num2;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_3_Click(object sender, EventArgs e)//운동 프로그램 선택 3
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num3;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_4_Click(object sender, EventArgs e)//운동 프로그램 선택 4
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num4;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_5_Click(object sender, EventArgs e)//운동 프로그램 선택 5
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num5;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_6_Click(object sender, EventArgs e)//운동 프로그램 선택 6
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num6;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_7_Click(object sender, EventArgs e)//운동 프로그램 선택 7
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num7;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_8_Click(object sender, EventArgs e)//운동 프로그램 선택 8
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num8;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void lb_SelectMode_9_Click(object sender, EventArgs e)//운동 프로그램 선택 9
        {
            set_ExerPro_Pos_Select = set_ExerPro_Pos_Num9;
            setlbSelectMode(set_ExerPro_Pos_Select);
        }

        private void pic_SelectAgain_Click(object sender, EventArgs e)//운동 프로그램 화면 우측 이동
        {
            ScreenViewChange(10, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(9, false);
        }

        private void pic_SelectNext_Click(object sender, EventArgs e)//운동 프로그램 화면 좌측 이동
        {
            ScreenViewChange(10, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(9, false);
        }

        private void pic_SelectMode_Back_Click(object sender, EventArgs e)//이전 화면으로 돌아가기
        {
            ScreenViewChange(8, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(9, false);
        }

        private void lb_ADD_1_Click(object sender, EventArgs e)//운동 이미지 1
        {
            set_Img_List_Select = set_Img_List_Num1;
            set_Img_Switch = true;
            showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
        }

        private void lb_ADD_2_Click(object sender, EventArgs e)//운동 이미지 2
        {
            set_Img_List_Select = set_Img_List_Num2;
            set_Img_Switch = true;
            showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
        }

        private void lb_ADD_3_Click(object sender, EventArgs e)//운동 이미지 3
        {
            set_Img_List_Select = set_Img_List_Num3;
            set_Img_Switch = true;
            showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
        }

        private void lb_ADD_4_Click(object sender, EventArgs e)//운동 이미지 4
        {
            set_Img_List_Select = set_Img_List_Num4;
            set_Img_Switch = true;
            showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
        }

        private void lb_ADD_5_Click(object sender, EventArgs e)//운동 이미지 5
        {
            if(set_Img_List_Num5 != 0)
            {
                set_Img_List_Select = set_Img_List_Num5;
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void lb_ADD_LIST_1_Click(object sender, EventArgs e)//운동이 리스트 이미지 1
        {
            if (set_Img_ADD_Num1 != 0)
            {
                set_Img_List_Select = ClassCont.g_Add_List_Number[set_Img_ADD_Num1];
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void lb_ADD_LIST_2_Click(object sender, EventArgs e)//운동이 리스트 이미지 2
        {
            if (set_Img_ADD_Num2 != 0)
            {
                set_Img_List_Select = ClassCont.g_Add_List_Number[set_Img_ADD_Num2];
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void lb_ADD_LIST_3_Click(object sender, EventArgs e)//운동이 리스트 이미지 3
        {
            if (set_Img_ADD_Num3 != 0)
            {
                set_Img_List_Select = ClassCont.g_Add_List_Number[set_Img_ADD_Num3];
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void lb_ADD_LIST_4_Click(object sender, EventArgs e)//운동이 리스트 이미지 4
        {
            if (set_Img_ADD_Num4 != 0)
            {
                set_Img_List_Select = ClassCont.g_Add_List_Number[set_Img_ADD_Num4];
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void lb_ADD_LIST_5_Click(object sender, EventArgs e)//운동이 리스트 이미지 5
        {
            if (set_Img_ADD_Num5 != 0)
            {
                set_Img_List_Select = ClassCont.g_Add_List_Number[set_Img_ADD_Num5];
                set_Img_Switch = true;
                showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
            }
        }

        private void pic_ADD_UP_Click(object sender, EventArgs e)//운동 이미지 UP
        {
            if (set_Img_List_Count > 5)
            {
                setImageListUpDown(false, false);
                setImageListUpdate();
            }
        }

        private void pic_ADD_DOWN_Click(object sender, EventArgs e)//운동 이미지 DOWN
        {
            if (set_Img_List_Count > 5)
            {
                setImageListUpDown(true, false);
                setImageListUpdate();
            }
        }

        private void pic_ADD_LIST_UP_Click(object sender, EventArgs e)//운동이 리스트 이미지 UP
        {
            if (ClassCont.g_Add_List_Count > 5)
            {
                setImageAddUpDown(false, false);
                setImageAddUpDownText();
            }
        }

        private void pic_ADD_LIST_DOWN_Click(object sender, EventArgs e)//운동이 리스트 이미지 DOWN
        {
            if (ClassCont.g_Add_List_Count > 5)
            {
                setImageAddUpDown(true, false);
                setImageAddUpDownText();
            }
        }

        private void lb_Height_Click(object sender, EventArgs e)//운동 이미지 상체
        {
            setImageListReset();
            set_Img_List_Type = 1;
            setImageList();
        }

        private void lb_Low_Click(object sender, EventArgs e)//운동 이미지 하체
        {
            setImageListReset();
            set_Img_List_Type = 2;
            setImageList();
        }

        private void lb_Middle_Click(object sender, EventArgs e)//운동 이미지 상하체
        {
            setImageListReset();
            set_Img_List_Type = 3;
            setImageList();
        }

        private void lb_ADD_Image_Click(object sender, EventArgs e)//운동 이미지 리스트에 추가
        {
            if(set_Img_List_Select != 0)
            {
                ClassCont.g_Add_List_Count++;
                ClassCont.g_Add_List_Number[ClassCont.g_Add_List_Count] = set_Img_List_Select;
                AddImageAddList();
            }
        }

        private void lb_DEL_Image_Click(object sender, EventArgs e)//운동 이미지 리스트에서 삭제
        {

        }

        private void lb_CLEAR_Image_Click(object sender, EventArgs e)//운동 이미지 리스트 초기화
        {

        }

        private void pic_Exe_Image_Click(object sender, EventArgs e)//운동 이미지 운동 자세, 운동 부위 시위칭
        {
            if (set_Img_Switch)
                set_Img_Switch = false;
            else
                set_Img_Switch = true;

            showExerImage(pic_Exe_Image, set_Img_List_Select, set_Img_Switch, lb_Exe_Name);
        }

        private void lb_SelExer_Set_Click(object sender, EventArgs e)//운동 이지미 선택 완료 후 운동 화면으러 전환
        {
            lb_Main2_Set_Txt.Text = now_SET_Coint + "/" + set_SET_Coint;
            lb_Main2_ImageCnt.Text = set_Main2_Img_Num + " / " + set_Img_ADD_Max;
            showExerImage(pic_Main2_Image, ClassCont.g_Add_List_Number[set_Main2_Img_Num], set_Img_Switch, lb_Main2_image_Name);
            setData_turn = 5;

            if (ClassCont.g_ExeMode == 4)
                lb_Main2_Status.Text = "스포츠 트레이닝 : " + ClassCont.g_Exe_Trn_Pro[set_ExerPro_Pos_Select].gTRN_Name;
            if (ClassCont.g_ExeMode == 5)
                lb_Main2_Status.Text = "퍼스널 트레이닝 : " + ClassCont.g_Exe_Trn_Pro[set_ExerPro_Pos_Select].gTRN_Name;
            if (ClassCont.g_ExeMode == 6)
                lb_Main2_Status.Text = "전문가 트레이닝";

            set_Img_Switch = true;

            SetExerTextData(0, 0, lb_Main_Speed, lb_Main_PK);
            ScreenViewChange(11, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(10, false);
        }

        private void pic_SelExer_Back_Click(object sender, EventArgs e)//이전 화면으로 돌아가기
        {
            ClassCont.g_Exe_Trn_Pro_Data = new ClassCont.EXE_TRN_PR0_DATA_t[1024];
            ClassCont.g_Exe_Trn_Pro_Data_Count = 0;
            ClassCont.g_Add_List_Number = new int[20];
            ClassCont.g_Add_List_Count = 0;

            ScreenViewChange(2, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(10, false);
        }

        private void pic_Main2_Plus_Click(object sender, EventArgs e)//메인2 화면 선택된 값 +
        {
            switch (set_Select_Num)
            {
                case 1:
                    if (ClassCont.g_Weight < 205)
                    {
                        ClassCont.g_Weight += 5;
                        mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
                    }
                    break;
                case 2:
                    set_SET_Coint++;
                    mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
                    break;
                case 3:
                    set_REP_Coint++;
                    mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
                    break;
            }
        }

        private void pic_Main2_Minus_Click(object sender, EventArgs e)//메인2 화면 선택된 값 -
        {
            switch (set_Select_Num)
            {
                case 1 :
                    if (ClassCont.g_Weight > 0)
                    {
                        ClassCont.g_Weight -= 5;
                        mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
                    }
                    break;
                case 2:
                    if (set_SET_Coint > 2)
                    {
                        set_SET_Coint--;
                        mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
                    }
                    break;
                case 3:
                    if (set_REP_Coint > 2)
                    {
                        set_REP_Coint--;
                        mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
                    }
                    break;
            }
        }

        private void lb_Main2_Set_Txt_Click(object sender, EventArgs e)//메인2 세트 수 선택
        {
            set_Select_Num = 2;
            mainSelectSetText(true, false, false, now_SET_Coint + "/" + set_SET_Coint);
        }

        private void lb_Main2_Weight_Click(object sender, EventArgs e)//메인2 무게 선택
        {
            set_Select_Num = 1;
            mainSelectSetText(false, false, true, (ClassCont.g_Weight / 10) + "." + (ClassCont.g_Weight % 10));
        }

        private void lb_Main2_REP_Click(object sender, EventArgs e)//메인2 반복횟수 선택
        {
            set_Select_Num = 3;
            mainSelectSetText(false, true, false, now_REP_Coint + "/" + set_REP_Coint);
        }

        private void lb_Main2_Start_Click(object sender, EventArgs e)//메인2 운동 시작 선택
        {
            if (ClassCont.g_Weight_Set)
            {
                ResetBord();
                ChartSetting(set_REP_Coint, 1000, 1, 100, false);
                ChartUpdate("0", "0", "0", false, true, 0);
                updateExe = true;
            }
            else
                MessageBox.Show("무게를 설정하세요");
        }

        private void lb_Main2_Set_Click(object sender, EventArgs e)//메인2 무게 설정 선택
        {
            ClassCont.g_Weight_Set = false;
            DataSend(ClassCont.g_Weight);
        }

        private void pic_Main2_Back_Click(object sender, EventArgs e)//메인2 이전 화면으로 돌아가기
        {
            ch_Main1_Chart.Visible = false;
            ch_Main2_Chart.Visible = false;

            ClassCont.g_Exe_Trn_Pro_Data = new ClassCont.EXE_TRN_PR0_DATA_t[1024];
            ClassCont.g_Exe_Trn_Pro_Data_Count = 0;
            ClassCont.g_Add_List_Number = new int[20];
            ClassCont.g_Add_List_Count = 0;

            ScreenViewChange(2, true);
            Thread.Sleep(Sleep_Time);
            ScreenViewChange(11, false);
        }

        private void pic_Main2_Again_Click(object sender, EventArgs e)//메인2 운동 이미지 좌측으로 이동
        {
            if (set_Main2_Img_Num > 1)
            {
                set_Main2_Img_Num--;
                lb_Main2_ImageCnt.Text = set_Main2_Img_Num + " / " + set_Img_ADD_Max;
                showExerImage(pic_Main2_Image, ClassCont.g_Add_List_Number[set_Main2_Img_Num], set_Img_Switch, lb_Main2_image_Name);
            }
        }

        private void pic_Main2_Next_Click(object sender, EventArgs e)//메인2 운동 이미지 우측으로 이동
        {
            if (set_Main2_Img_Num < set_Img_ADD_Max)
            {
                set_Main2_Img_Num++;
                lb_Main2_ImageCnt.Text = set_Main2_Img_Num + " / " + set_Img_ADD_Max;
                showExerImage(pic_Main2_Image, ClassCont.g_Add_List_Number[set_Main2_Img_Num], set_Img_Switch, lb_Main2_image_Name);
            }
        }

        private void pic_Main2_Image_Click(object sender, EventArgs e)//메인2 운동 화면 운동자세, 운동 부위 스위칭
        {
            if (set_Img_Switch)
                set_Img_Switch = false;
            else
                set_Img_Switch = true;

            showExerImage(pic_Main2_Image, ClassCont.g_Add_List_Number[set_Main2_Img_Num], set_Img_Switch, lb_Main2_image_Name);
        }

        public void setImageListReset()
        {
            lb_ADD_1.Text = "";
            pic_ADD_1.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_2.Text = "";
            pic_ADD_2.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_3.Text = "";
            pic_ADD_3.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_4.Text = "";
            pic_ADD_4.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_5.Text = "";
            pic_ADD_5.BackgroundImage = Properties.Resources.n_btn_select_no;

            set_Img_List_Num1 = 0;
            set_Img_List_Num2 = 0;
            set_Img_List_Num3 = 0;
            set_Img_List_Num4 = 0;
            set_Img_List_Num5 = 0;
        }

        public void setImageADDReset()
        {
            lb_ADD_LIST_1.Text = "";
            pic_ADD_LIST_1.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_LIST_2.Text = "";
            pic_ADD_LIST_2.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_LIST_3.Text = "";
            pic_ADD_LIST_3.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_LIST_4.Text = "";
            pic_ADD_LIST_4.BackgroundImage = Properties.Resources.n_btn_select_no;

            lb_ADD_LIST_5.Text = "";
            pic_ADD_LIST_5.BackgroundImage = Properties.Resources.n_btn_select_no;

            set_Img_ADD_Num1 = 0;
            set_Img_ADD_Num2 = 0;
            set_Img_ADD_Num3 = 0;
            set_Img_ADD_Num4 = 0;
            set_Img_ADD_Num5 = 0;
        }

        public void AddImageAddList()
        {
            int cnt = 0;
            for (int i = 1; i < ClassCont.g_Add_List_Count + 1; i++)
            {
                switch (cnt)
                {
                    case 0:
                        set_Img_ADD_Num1 = i;
                        setExerSelectText(ClassCont.g_Add_List_Number[i], lb_ADD_LIST_1, pic_ADD_LIST_1);
                        break;
                    case 1:
                        set_Img_ADD_Num2 = i;
                        setExerSelectText(ClassCont.g_Add_List_Number[i], lb_ADD_LIST_2, pic_ADD_LIST_2);
                        break;
                    case 2:
                        set_Img_ADD_Num3 = i;
                        setExerSelectText(ClassCont.g_Add_List_Number[i], lb_ADD_LIST_3, pic_ADD_LIST_3);
                        break;
                    case 3:
                        set_Img_ADD_Num4 = i;
                        setExerSelectText(ClassCont.g_Add_List_Number[i], lb_ADD_LIST_4, pic_ADD_LIST_4);
                        break;
                    case 4:
                        set_Img_ADD_Num5 = i;
                        setExerSelectText(ClassCont.g_Add_List_Number[i], lb_ADD_LIST_5, pic_ADD_LIST_5);
                        break;
                }
                cnt++;
                set_Img_ADD_Max = cnt;
                lb_Exe_Select_Count.Text = "" + set_Img_ADD_Max;
            }
        }

        public void DeleteImageAddList()
        {
            
        }

        public void setImageList()
        {
            setImageListReset();

            int cnt = 0;
            for (int i = 0; i < 30; i++)
            {
                if (ClassCont.g_BodyPart[i] == set_Img_List_Type)
                {
                    switch (cnt)
                    {
                        case 0:
                            set_Img_List_Num1 = i;
                            set_Img_List_Min = i;
                            setExerSelectText(set_Img_List_Num1, lb_ADD_1, pic_ADD_1);
                            break;
                        case 1:
                            set_Img_List_Num2 = i;
                            set_Img_List_Max = i;
                            setExerSelectText(set_Img_List_Num2, lb_ADD_2, pic_ADD_2);
                            break;
                        case 2:
                            set_Img_List_Num3 = i;
                            setExerSelectText(set_Img_List_Num3, lb_ADD_3, pic_ADD_3);
                            break;
                        case 3:
                            set_Img_List_Num4 = i;
                            setExerSelectText(set_Img_List_Num4, lb_ADD_4, pic_ADD_4);
                            break;
                        case 4:
                            set_Img_List_Num5 = i;
                            setExerSelectText(set_Img_List_Num5, lb_ADD_5, pic_ADD_5);
                            break;
                    }
                    cnt++;
                    set_Img_List_Count = cnt;
                    set_Img_List_Max = i;
                }
            }
        }

        public void setImageListUpdate()
        {
            setExerSelectText(set_Img_List_Num1, lb_ADD_1, pic_ADD_1);
            setExerSelectText(set_Img_List_Num2, lb_ADD_2, pic_ADD_2);
            setExerSelectText(set_Img_List_Num3, lb_ADD_3, pic_ADD_3);
            setExerSelectText(set_Img_List_Num4, lb_ADD_4, pic_ADD_4);
            setExerSelectText(set_Img_List_Num5, lb_ADD_5, pic_ADD_5);
        }

        public void setImageAddUpDown(Boolean type, Boolean reSet)
        {
            if (reSet)
            {
                set_Img_ADD_Num1 = 0;
                set_Img_ADD_Num2 = 0;
                set_Img_ADD_Num3 = 0;
                set_Img_ADD_Num4 = 0;
                set_Img_ADD_Num5 = 0;
            }
            else
            {
                if (type)
                {
                    if (set_Img_ADD_Num5 < set_Img_ADD_Max)
                    {
                        set_Img_ADD_Num1++;
                        set_Img_ADD_Num2++;
                        set_Img_ADD_Num3++;
                        set_Img_ADD_Num4++;
                        set_Img_ADD_Num5++;
                    }
                }
                else
                {
                    if (set_Img_ADD_Num1 > set_Img_ADD_Min)
                    {
                        set_Img_ADD_Num1--;
                        set_Img_ADD_Num2--;
                        set_Img_ADD_Num3--;
                        set_Img_ADD_Num4--;
                        set_Img_ADD_Num5--;
                    }
                }
            }
        }

        public void setImageListUpDown(Boolean type, Boolean reSet)
        {
            if (reSet)
            {
                set_Img_List_Num1 = 0;
                set_Img_List_Num2 = 0;
                set_Img_List_Num3 = 0;
                set_Img_List_Num4 = 0;
                set_Img_List_Num5 = 0;
            }
            else
            {
                if (type)
                {
                    if (set_Img_List_Num5 < set_Img_List_Max)
                    {
                        set_Img_List_Num1++;
                        set_Img_List_Num2++;
                        set_Img_List_Num3++;
                        set_Img_List_Num4++;
                        set_Img_List_Num5++;
                    }
                }
                else
                {
                    if (set_Img_List_Num1 > set_Img_List_Min)
                    {
                        set_Img_List_Num1--;
                        set_Img_List_Num2--;
                        set_Img_List_Num3--;
                        set_Img_List_Num4--;
                        set_Img_List_Num5--;
                    }
                }
            }
        }

        public void setImageAddUpDownText()
        {
            setExerSelectText(ClassCont.g_Add_List_Number[set_Img_ADD_Num1], lb_ADD_LIST_1, pic_ADD_LIST_1);
            setExerSelectText(ClassCont.g_Add_List_Number[set_Img_ADD_Num2], lb_ADD_LIST_2, pic_ADD_LIST_2);
            setExerSelectText(ClassCont.g_Add_List_Number[set_Img_ADD_Num3], lb_ADD_LIST_3, pic_ADD_LIST_3);
            setExerSelectText(ClassCont.g_Add_List_Number[set_Img_ADD_Num4], lb_ADD_LIST_4, pic_ADD_LIST_4);
            setExerSelectText(ClassCont.g_Add_List_Number[set_Img_ADD_Num5], lb_ADD_LIST_5, pic_ADD_LIST_5);
        }

        public void setExerSelectText(int PosNum, Label posName, PictureBox posImage)
        {
            posName.Text = ClassCont.g_StrBodyText[PosNum];
            switch (ClassCont.g_BodyPart[PosNum])
            {
                case 1:
                    posImage.BackgroundImage = Properties.Resources.n_btn_select1;
                    break;
                case 2:
                    posImage.BackgroundImage = Properties.Resources.n_btn_select2;
                    break;
                case 3:
                    posImage.BackgroundImage = Properties.Resources.n_btn_select3;
                    break;
            }
        }

        public void showExerImage(PictureBox pImage, int pNum, Boolean pPos, Label imgName)
        {
            imgName.Text = ClassCont.g_StrBodyText[pNum];
            switch (pNum)
            {
                case 1:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_01_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_01_2;
                    break;
                case 2:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_02_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_02_2;
                    break;
                case 3:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_03_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_03_2;
                    break;
                case 4:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_04_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_04_2;
                    break;
                case 5:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_05_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_05_2;
                    break;
                case 6:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_06_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_06_2;
                    break;
                case 7:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_07_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_07_2;
                    break;
                case 8:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_08_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_08_2;
                    break;
                case 9:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_09_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_09_2;
                    break;
                case 10:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_10_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_10_2;
                    break;
                case 11:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_11_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_11_2;
                    break;
                case 12:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_12_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_12_2;
                    break;
                case 13:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_13_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_13_2;
                    break;
                case 14:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_14_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_14_2;
                    break;
                case 15:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_15_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_15_2;
                    break;
                case 16:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_16_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_16_2;
                    break;
                case 17:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_17_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_17_2;
                    break;
                case 18:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_18_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_18_2;
                    break;
                case 19:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_19_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_19_2;
                    break;
                case 20:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_20_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_20_2;
                    break;
                case 21:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_21_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_21_2;
                    break;
                case 22:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_22_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_22_2;
                    break;
                case 23:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_23_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_23_2;
                    break;
                case 24:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_24_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_24_2;
                    break;
                case 25:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_25_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_25_2;
                    break;
                case 26:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_26_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_26_2;
                    break;
                case 27:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_27_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_27_2;
                    break;
                case 28:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_28_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_28_2;
                    break;
                case 29:
                    if (pPos) pImage.BackgroundImage = Properties.Resources.exe_motion_29_1;
                    else pImage.BackgroundImage = Properties.Resources.exe_motion_29_2;
                    break;
            }
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "File Open";

            DialogResult dr = ofd.ShowDialog();

            if (dr == DialogResult.OK)
            {
                lb_Filenames.Text = ofd.SafeFileName;
                axWindowsMediaPlayer1.URL = ofd.FileName;
            }
        }

        private void btn_WebBack_Click(object sender, EventArgs e)
        {
            webBrowser.GoBack();
        }

        private void btn_WebFront_Click(object sender, EventArgs e)
        {
            webBrowser.GoForward();
        }

        private void btn_WebHome_Click(object sender, EventArgs e)
        {
            webBrowser.Navigate("https://www.naver.com/");
        }

        private void btn_WebSerch_Click(object sender, EventArgs e)
        {
            webBrowser.Navigate(txt_WebAdr.Text);
        }

        private void btn_BackBtn1_Click(object sender, EventArgs e)
        {
            ScreenControlSec(p_Buttons, true);
            Thread.Sleep(Sleep_Time);
            ScreenControlSec(p_Video, false);
        }

        private void btn_BackBtn2_Click(object sender, EventArgs e)
        {
            ScreenControlSec(p_Buttons, true);
            Thread.Sleep(Sleep_Time);
            ScreenControlSec(p_Web, false);
        }

        private void lb_Music_Click(object sender, EventArgs e)
        {
            ScreenControlSec(p_Video, true);
            axWindowsMediaPlayer1.Size = new Size(768, 560);
            Thread.Sleep(Sleep_Time);
            ScreenControlSec(p_Buttons, false);
        }

        private void lb_Video_Click(object sender, EventArgs e)
        {
            ScreenControlSec(p_Video, true);
            axWindowsMediaPlayer1.Size = new Size(768, 560);
            Thread.Sleep(Sleep_Time);
            ScreenControlSec(p_Buttons, false);
        }

        private void lb_Web_Click(object sender, EventArgs e)
        {
            ScreenControlSec(p_Web, true);
            webBrowser.Size = new Size(768, 560);
            Thread.Sleep(Sleep_Time);
            ScreenControlSec(p_Buttons, false);
        }
    }
}
