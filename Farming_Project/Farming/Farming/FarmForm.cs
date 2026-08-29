using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Xml;


namespace Farming
{
    public partial class MainForm : Form
    {
        Boolean WeatherView = true;
        Boolean KeyPaduse = false;
        Boolean AlarmPaduse = false;
        Boolean dbSerch_Graph = false;
        Boolean mContrlOnOff = true;
        Boolean mAutoUpdate = false;
        Boolean mWeatListView = false;
        Boolean mSenSelect = false;
        Boolean mGraphLists = false;

        Boolean[] mWeek = new bool[10];
        Boolean[] mSelect = new bool[14];
        int mStartControl = 0;
        int mEndControl = 0;
        int mWeatherBtn = 0;
        int mAlarmvalType = 0;

        int mStartData = 0;
        int mAlarmPos = 0;
        int mSensorNodeNum = 0;
        int mSelectList_num = 0;
        int mSerchSelect = 0;
        int mSelectAutoNo = 0;
        int[] mSelectType = new int[5];
        int mNodeREG_ID = 0;
        int mNodeREG_Cnt = 0;
        string[] mActREG_Type;
        
        string[] SerchDBList = new string[5];

        int select_SnsrID = 0;
        int mContNum = 0;
        private int mCurrLvTextLabel = 0;
        private int mSelectSensor = 0;
        private int[] mWetNumber = new int[3];
        System.Windows.Forms.Label mSetLavel_Val;

        int mNodeREG = 0;

        string mAlarmVal = "";

        public MainForm()
        {
            InitializeComponent();
        }

        private void DoubleBuffer()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();
        }

        private void setChart(int area)
        {
            for (int i = 0; i < 5; i++)
            {
                chart1.Series[i].Points.Clear();
                chart1.Series[i].IsVisibleInLegend = false;
                chart1.Series[i].IsValueShownAsLabel = true;
            }

            chart1.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            chart1.BorderlineColor = Color.FromArgb(26, 59, 105);
            chart1.BorderlineWidth = 3;
            chart1.BackColor = Color.SkyBlue;
            chart1.ChartAreas[0].AxisY.TitleFont = new System.Drawing.Font("Verdana", 11, System.Drawing.FontStyle.Bold);
            if (area == 1)
            {
                chart1.ChartAreas[0].AxisY.Minimum = 0;
                chart1.ChartAreas[0].AxisY.Maximum = 50;
                chart1.ChartAreas[0].AxisY.Interval = 5;
                chart1.ChartAreas[0].AxisX.Interval = 1;
            }
            else if (area == 2)
            {
                chart1.ChartAreas[0].AxisY.Minimum = 0;
                chart1.ChartAreas[0].AxisY.Maximum = 100;
                chart1.ChartAreas[0].AxisY.Interval = 10;
                chart1.ChartAreas[0].AxisX.Interval = 1;
            }
            else if (area == 3)
            {
                chart1.ChartAreas[0].AxisY.Minimum = 0;
                chart1.ChartAreas[0].AxisY.Maximum = 1200;
                chart1.ChartAreas[0].AxisY.Interval = 100;
                chart1.ChartAreas[0].AxisX.Interval = 1;
            }
        }

        public void InitControl()
        {
            this.LV_MENU1.Parent = this.pictureBox1;
            this.LV_MENU2.Parent = this.pictureBox1;
            this.LV_MENU3.Parent = this.pictureBox1;
            this.LV_MENU4.Parent = this.pictureBox1;

            this.label_TimeText.Parent = this.pictureBox2;
            this.label_Time.Parent = this.pictureBox2;
            this.label_DAY.Parent = this.pictureBox2;
            this.label_Cont.Parent = this.pictureBox2;

            this.Pl_inSensor_1.Parent = this.picMainStatus;
            this.Pl_inSensor_2.Parent = this.picMainStatus;
            this.Pl_inSensor_3.Parent = this.picMainStatus;
            this.Pl_inSensor_4.Parent = this.picMainStatus;
            this.Pl_inSensor_5.Parent = this.picMainStatus;
            this.Pl_inSensor_6.Parent = this.picMainStatus;
            this.Pl_outSensor_1.Parent = this.picMainStatus;
            this.Pl_outSensor_2.Parent = this.picMainStatus;
            this.Pl_outSensor_3.Parent = this.picMainStatus;
            this.Pl_Control_1.Parent = this.picMainStatus;
            this.Pl_Control_2.Parent = this.picMainStatus;
            this.Pl_Control_3.Parent = this.picMainStatus;

            this.label_1.Parent = this.pictureBox6;
            this.panel4.Parent = this.pictureBox6;

            this.label_day1.Parent = this.pictureBox10;
            this.label_day2.Parent = this.pictureBox10;
            this.label_day3.Parent = this.pictureBox10;
            this.label_Weather_Time1.Parent = this.pictureBox10;
            this.label_Weather_Time2.Parent = this.pictureBox10;
            this.label_Weather_Time3.Parent = this.pictureBox10;
            this.lv_WeatherText.Parent = this.pictureBox10;

            this.panel27.Parent = this.pictureBox10;
            this.label2.Parent = this.pictureBox10;

            this.label1.Parent = this.pictureBox11;
            this.label8.Parent = this.pictureBox11;
            this.label11.Parent = this.pictureBox11;
            this.label21.Parent = this.pictureBox11;
            this.label83.Parent = this.pictureBox11;
            this.Lv_ContVal1.Parent = this.pictureBox11;
            this.Lv_ContVal2.Parent = this.pictureBox11;
            this.Lv_ContVal3.Parent = this.pictureBox11;
            this.Lv_ContVal4.Parent = this.pictureBox11;
            this.panel1.Parent = this.pictureBox11;
            this.label12.Parent = this.pictureBox11;

            this.label4.Parent = this.pictureBox8;
            this.Lv_Sensor_REG.Parent = this.pictureBox8;
            this.Lv_Control_REG.Parent = this.pictureBox8;
            this.Lv_REG_Text.Parent = this.pictureBox8;

            this.label5.Parent = this.pictureBox7;
            this.Lv_GraphSensor.Parent = this.pictureBox7;
            this.Lv_GraphContrl.Parent = this.pictureBox7;
            this.Lv_GraphText.Parent = this.pictureBox7;
            this.Lv_GraphText2.Parent = this.pictureBox7;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DateTimer.NetworkCheck();
            DBControl.LocalDBopen();
            DBControl.serverDBopen();
            DBControl.AlarmDataSet();
            DBControl.SensorDataSet();
            GetWeather();
            WeatherLabelSet();
            DoubleBuffer();
            buttonSensorTextSet();
            buttonControlTextSet();
            buttonOutSensorTextSet();
            tabMenu.SelectedTab = m_Weather;
            tabMain.SelectedTab = main_Status;
            HourLavelSet(0);

            //DateTimer.ClearNowweather();
            //DateTimer.InsertNowweather();
            setChart(1);
            InitControl();
            LV_MENU1.Image = Properties.Resources.운영정보_down;

            TCPServer.ServerTh1.Start();
        }

        private void dateTimer_Tick(object sender, EventArgs e)
        {
            string[] timeStr = new string[4];
            string luniStr = "";

            timeStr = DateTimer.GetCurrentTime();
            luniStr = DateTimer.LunisolarDate1(DateTime.Parse(timeStr[3]));

            this.label_TimeText.Text = timeStr[0];
            this.label_Time.Text = timeStr[2];
            this.label_DAY.Text = timeStr[1] + "(음력 : " + luniStr + ")";
        }

        private Boolean WeatherDataCheck()
        {
            Boolean rtn = true;

            if (XMLCLASS.dayList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.hourList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.humiList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.rainList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.skyList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.tempList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.tempMaxList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.tempMinList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.wdEnList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.wdList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.weatherList[mCurrLvTextLabel] == null)
                rtn = false;
            else if (XMLCLASS.wsList[mCurrLvTextLabel] == null)
                rtn = false;

            return rtn;
        }

        private void GetWeather()
        {
            DateTimer.GetWeatherData();

            if (!GCLASS.gNetworkState)
                return;
            
            for (int i = 0; i < 3; i++)
                mWetNumber[i] = i;

            mCurrLvTextLabel = mWetNumber[0];
            
            if(!WeatherDataCheck())
                DateTimer.GetWeatherData();

            WeatherLabelSet();

            int nowNum = Convert.ToInt32(XMLCLASS.hourList[0].InnerText) + System.DateTime.Now.Day;
            int countNum = DBControl.WeatherCnt();
            string updata = "";
            if (countNum != 0)
            {
                if (DBControl.WeatherTimeCheck(countNum) == nowNum)
                {
                    updata = "update tb_weather set TEMP=" + XMLCLASS.tempList[0].InnerText + ", HUMI=" + XMLCLASS.humiList[0].InnerText + ", RAIN=" + XMLCLASS.rainList[0].InnerText +
                        ", CLOUD=" + XMLCLASS.skyList[0].InnerText + ", WINDSPEED=" + XMLCLASS.wsList[0].InnerText + ", DIRECTION='" + XMLCLASS.wdEnList[0].InnerText +
                        "' where NO=" + countNum + ";";

                    DBControl.insertDB(updata, true);
                    DBControl.insertDB(updata, false);
                }
                else
                {
                    if (XMLCLASS.hourList[0].InnerText != "24")
                    {
                        updata = "insert into tb_weather values(" + (countNum + 1) + ", " + XMLCLASS.tempList[0].InnerText + ", " + XMLCLASS.humiList[0].InnerText + ", " + XMLCLASS.rainList[0].InnerText +
                        ", " + XMLCLASS.skyList[0].InnerText + ", " + XMLCLASS.wsList[0].InnerText + ", '" + XMLCLASS.wdEnList[0].InnerText + "', '" +
                        System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString() + "-" + System.DateTime.Now.Day.ToString() + " " +
                        XMLCLASS.hourList[0].InnerText + ":00:00');";
                    }
                    else
                    {
                        updata = "insert into tb_weather values(" + (countNum + 1) + ", " + XMLCLASS.tempList[0].InnerText + ", " + XMLCLASS.humiList[0].InnerText + ", " + XMLCLASS.rainList[0].InnerText +
                        ", " + XMLCLASS.skyList[0].InnerText + ", " + XMLCLASS.wsList[0].InnerText + ", '" + XMLCLASS.wdEnList[0].InnerText + "', '" +
                        System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString() + "-" + System.DateTime.Now.AddDays(1).Day.ToString() + " " +
                        "00:00:00');";
                    }

                    DBControl.insertDB(updata, true);
                    DBControl.insertDB(updata, false);
                }
            }
            else
            {
                if (XMLCLASS.hourList[0].InnerText != "24")
                {
                    updata = "insert into tb_weather values(" + (countNum + 1) + ", " + XMLCLASS.tempList[0].InnerText + ", " + XMLCLASS.humiList[0].InnerText + ", " + XMLCLASS.rainList[0].InnerText +
                    ", " + XMLCLASS.skyList[0].InnerText + ", " + XMLCLASS.wsList[0].InnerText + ", '" + XMLCLASS.wdEnList[0].InnerText + "', '" +
                    System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString() + "-" + System.DateTime.Now.Day.ToString() + " " +
                    XMLCLASS.hourList[0].InnerText + ":00:00');";
                }
                else
                {
                    updata = "insert into tb_weather values(" + (countNum + 1) + ", " + XMLCLASS.tempList[0].InnerText + ", " + XMLCLASS.humiList[0].InnerText + ", " + XMLCLASS.rainList[0].InnerText +
                    ", " + XMLCLASS.skyList[0].InnerText + ", " + XMLCLASS.wsList[0].InnerText + ", '" + XMLCLASS.wdEnList[0].InnerText + "', '" +
                    System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString() + "-" + System.DateTime.Now.AddDays(1).Day.ToString() + " " +
                    "00:00:00');";
                }

                DBControl.insertDB(updata, true);
                DBControl.insertDB(updata, false);
            }     
        }

        public void WeatherText()
        {
            string Texts = "";
            int num = 0;

            if (XMLCLASS.dayList[mCurrLvTextLabel].InnerText == "0")
            {
                num = Convert.ToInt32(XMLCLASS.hourList[mCurrLvTextLabel].InnerText);
                if(num > 10)
                    Texts = "오늘 " + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
                else
                    Texts = "오늘 0" + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
            }
            else if (XMLCLASS.dayList[mCurrLvTextLabel].InnerText == "1")
            {
                num = Convert.ToInt32(XMLCLASS.hourList[mCurrLvTextLabel].InnerText);
                if (num > 10)
                    Texts = "내일 " + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
                else
                    Texts = "내일 0" + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
            }
            else
            {
                num = Convert.ToInt32(XMLCLASS.hourList[mCurrLvTextLabel].InnerText);
                if (num > 10)
                    Texts = "모레 " + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
                else
                    Texts = "모레 0" + XMLCLASS.hourList[mCurrLvTextLabel].InnerText + "시 예측 기상";
            }
            lv_WeatherText.Text = Texts;
        }

        private void WeatherLabelSet()
        {
            double ws = 0.0;

            if (!GCLASS.gNetworkState)
                return;

            WeatherText();
            lbVal1.Text = XMLCLASS.weatherList[mCurrLvTextLabel].InnerText;
            lbVal2.Text = XMLCLASS.tempList[mCurrLvTextLabel].InnerText + " ℃";

            if (double.Parse(XMLCLASS.tempMinList[mCurrLvTextLabel].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[mCurrLvTextLabel].InnerText) > 100.0)
                lbVal3.Text = " - ";
            else
                lbVal3.Text = XMLCLASS.tempMinList[mCurrLvTextLabel].InnerText + " ℃";

            if (double.Parse(XMLCLASS.tempMaxList[mCurrLvTextLabel].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMaxList[mCurrLvTextLabel].InnerText) > 100.0)
                lbVal4.Text = " - ";
            else
                lbVal4.Text = XMLCLASS.tempMaxList[mCurrLvTextLabel].InnerText + " ℃";

            lbVal5.Text = XMLCLASS.rainList[mCurrLvTextLabel].InnerText + " %";
            lbVal6.Text = XMLCLASS.humiList[mCurrLvTextLabel].InnerText + " %";
            lbVal7.Text = XMLCLASS.wdList[mCurrLvTextLabel].InnerText + "풍";

            ws = double.Parse(XMLCLASS.wsList[mCurrLvTextLabel].InnerText);
            lbVal8.Text = String.Format("{0:0.0} m/s", ws);
        }

        private int alarmBtnSet(Label val, int Level)
        {
            int rtn = 0;
            switch (Level)
            {
                case CONST.MSG.ALARM_NARMAL:
                case CONST.MSG.ALARM_MIN_NARMAL:
                case CONST.MSG.ALARM_MAX_NARMAL:
                    val.BackColor = Color.Transparent;
                    break;
                case CONST.MSG.ALARM_MIN_1:
                    val.BackColor = Color.Gold;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MIN_2:
                    val.BackColor = Color.Orange;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MIN_3:
                    val.BackColor = Color.Tomato;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MIN_4:
                    val.BackColor = Color.Red;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MAX_1:
                    val.BackColor = Color.Gold;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MAX_2:
                    val.BackColor = Color.Orange;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MAX_3:
                    val.BackColor = Color.Tomato;
                    rtn = 1; 
                    break;
                case CONST.MSG.ALARM_MAX_4:
                    val.BackColor = Color.Red;
                    rtn = 1; 
                    break;
            }
            return rtn;
        }

        private void SensorLabelSet()
        {
            if (mSelectSensor == 0)
                return;
            
            if (GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[0] == null)
            {
                DBControl.SensorDataSet();
                return;
            }

            string[] spl;

            int num = 2;
            lvSnsrVal1.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();

            for (int i = 0; i < CONST.MSG.SENSOR_NUM; i++)
            {
                System.Windows.Forms.Label lvText1 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvTextval1 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvText2 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvTextval2 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);

                if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[i] != 0)
                {
                    lvTextval1.Visible = true; lvText1.Visible = true;
                    lvTextval2.Visible = true; lvText2.Visible = true;

                    lvTextval1.Font = new Font("맑은고딕", 14, FontStyle.Bold);
                    lvTextval1.Font = new Font("맑은고딕", 14, FontStyle.Bold);

                    lvTextval1.BackColor = Color.LightCoral; lvText1.BackColor = Color.LightCoral;
                    lvTextval2.BackColor = Color.LightCoral; lvText2.BackColor = Color.LightCoral;

                    lvText1.Text = "센서" + (i + 1) + " 타입";
                    lvTextval1.Text = SensorControl.SensorName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
                    if (GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_STATE == 2)
                        lvTextval2.Text = "-";
                    else
                    {
                        if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i] != 3)
                            lvTextval2.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Value[i].ToString("N1") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
                        else
                            lvTextval2.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Value[i].ToString("N0") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
                    }
                }
                else
                {
                    lvTextval1.Visible = true; lvText1.Visible = true;
                    lvTextval2.Visible = false; lvText2.Visible = false;
                    lvText1.Text = "등록일자";
                    spl = GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[0].Split(' ');
                    lvTextval1.Text = spl[0] + "\r" + spl[1] + spl[2];
                    lvTextval1.Font = new Font("맑은고딕", 12, FontStyle.Bold);
                    System.Windows.Forms.Label lvText = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                    System.Windows.Forms.Label lvTextval = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
                    lvText.Visible = false; lvTextval.Visible = false;
                    return;
                }
            }
            System.Windows.Forms.Label lvText3 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
            System.Windows.Forms.Label lvTextval3 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
            lvText3.Visible = true;
            lvTextval3.Visible = true;
            spl = GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[0].Split(' ');
            lvTextval3.Text = spl[0] + "\r" + spl[1] + " " + spl[2];
        }

        private void AlarmStatusView()
        {
            //Lv_Alarm_tx1.Visible = false; Lv_Alarm_tx2.Visible = false;
            Lv_Alarm_val1.Visible = false; Lv_Alarm_val2.Visible = false; Lv_Alarm_val1.Visible = false;
            int num = 1, intime = 0;
            string[] spl;
            string[] spl2;

            if (GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_STATE == 2)
            {
                Lv_Alarm_val1.Visible = true;
                spl = GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[0].Split(' ');
                spl2 = spl[2].Split(':');
                Lv_Alarm_val1.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + "\r";
                if (spl[1] == "오후")
                    intime = Convert.ToInt32(spl2[0]) + 12;
                else
                    intime = Convert.ToInt32(spl2[0]);

                Lv_Alarm_val1.Text += spl[0] + " " + intime + "시" + spl2[1] + "분\r";
                Lv_Alarm_val1.Text += "연결상태 불량";
                return;
            }

            for (int i = 0; i < GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_NUM; i++)
            {
                System.Windows.Forms.Label val = (Controls.Find("Lv_Alarm_val" + num.ToString(), true)[0] as System.Windows.Forms.Label);
                if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_State[i] == CONST.MSG.ALARM_NARMAL)
                {
                    val.Visible = false;
                }
                else
                {
                    val.Visible = true;
                    val.Text = SensorControl.SensorName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]) + "센서\r";
                    spl = GCLASS.gSensorNode_Data[mSelectSensor - 1].Alarm_Date[i].Split(' ');
                    spl2 = spl[2].Split(':');
                    if (spl[1] == "오후")
                        intime = Convert.ToInt32(spl2[0]) + 12;
                    else
                        intime = Convert.ToInt32(spl2[0]);
                    val.Text += spl[0] + " " + intime + "시" + spl2[1] + "분\r";
                    val.Text += SensorControl.AlarmValName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_State[i], GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
                    num++;
                }
            }

            for (int i = num; i < 2; i++)
            {
                System.Windows.Forms.Label val = (Controls.Find("Lv_Alarm_val" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                val.Visible = false;
            }
        }

        private void weatherTimer_Tick(object sender, EventArgs e)
        {
            GetWeather(); 
            mCurrLvTextLabel = 0;
            WeatherLabelSet();
            HourLavelSet(0);
            label_Cont.Visible = true;
            timer1.Start();
        }

        private void lvTextdayColor(int day)
        {
            for (int i = 1; i < 4; i++)
            {
                System.Windows.Forms.Label lv = (Controls.Find("label_day" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                if (i == day + 1)
                    if (lv.Name == "label_day1")
                        lv.Image = Properties.Resources.예측버튼_down01;
                    else if (lv.Name == "label_day2")
                        lv.Image = Properties.Resources.예측버튼_down02;
                    else
                        lv.Image = Properties.Resources.예측버튼_down03;
                else
                    lv.Image = null;
            }
        }

        private void lvTextHourColor(int Hour)
        {
            for (int i = 1; i < 4; i++)
            {
                System.Windows.Forms.Label lv = (Controls.Find("label_Weather_Time" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                if (i == Hour + 1)
                {
                    if (lv.Name == "label_Weather_Time1")
                        lv.Image = Properties.Resources.예측버튼_down01;
                    else if (lv.Name == "label_Weather_Time2")
                        lv.Image = Properties.Resources.예측버튼_down02;
                    else
                        lv.Image = Properties.Resources.예측버튼_down03;
                }
                else
                {
                    lv.Image = null;
                }
            }
        }

        private void WeatherLvText(Boolean flags)
        {
            if (flags)
            {
                label_Weather_Time1.Text = XMLCLASS.hourList[0].InnerText + " 시";
                label_Weather_Time2.Text = XMLCLASS.hourList[1].InnerText + " 시";
                label_Weather_Time3.Text = XMLCLASS.hourList[2].InnerText + " 시";
            }
            else
            {
                label_Weather_Time1.Text = "6 시";
                label_Weather_Time2.Text = "12 시";
                label_Weather_Time3.Text = "18 시";
            }
        }

        private void label_Weather_Time1_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Label btn = sender as System.Windows.Forms.Label;
            int lv_Num = 0;
            switch (btn.Name)
            {
                case "label_Weather_Time1":
                    mCurrLvTextLabel = mWetNumber[0];
                    lv_Num = 0;
                break;
                case "label_Weather_Time2":
                    mCurrLvTextLabel = mWetNumber[1];
                    lv_Num = 1;
                break;
                case "label_Weather_Time3":
                    mCurrLvTextLabel = mWetNumber[2];
                    lv_Num = 2;
                break;
            }
            lvTextHourColor(lv_Num);
            WeatherLabelSet();
        }

        private void sSelectMenuReset()
        {
            for (int i = 1; i < 5; i++)
            {
                System.Windows.Forms.Label menu = (Controls.Find("LV_MENU" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                menu.Image = null;
            }
        }

        private void SelectMenu(object sender, EventArgs e)
        {
            System.Windows.Forms.Label menu = sender as System.Windows.Forms.Label;
            sSelectMenuReset();
            mNodeREG = 0;
            switch (menu.Name)
            {
                case "LV_MENU1":
                    tabMain.SelectedTab = main_Status;
                    tabMenu.SelectedTab = m_Weather;
                    mWeatherBtn = 0;
                    menu.Image = Properties.Resources.운영정보_down;
                    mSelectSensor = 0;
                    buttonSensorTextSet();
                    houseBtnClear();
                    break;
                case "LV_MENU2":
                    houseBtnClear();
                    tabMain.SelectedTab = main_Status;
                    tabMenu.SelectedTab = m_Control;
                    mWeatherBtn = 0;
                    menu.Image = Properties.Resources.관리장치_down;
                    Lv_ContAlarmTxt.Visible = false;
                    Lv_ContAlarmVal.Visible = false;
                    Lv_ContVal1.Text = "-";
                    Lv_ContVal2.Text = "-";
                    Lv_ContVal3.Text = "-";
                    Lv_ContVal4.Text = "-";
                    break;
                case "LV_MENU3":
                    tabMain.SelectedTab = main_Statis;
                    tabMenu.SelectedTab = m_Statis;
                    Lv_GraphSensor.Image = Properties.Resources.신규등록_센서장치선택;
                    Lv_GraphContrl.Image = null;;
                    mGraphLists = true;
                    dbSerch_Graph = true;
                    insertSensorList(true, true);
                    mWeatherBtn = 1;
                    menu.Image = Properties.Resources.이력조회_down;
                    showGraph(false);
                    break;
                case "LV_MENU4":
                    tabMain.SelectedTab = main_Reg;
                    tabMenu.SelectedTab = m_Reg;
                    PositionSet();
                    SelectAlarmReset();
                    insertSensorList(false, true);
                    Lv_REG_Text.Text = "센서명";
                    Lv_Sensor_REG.Image = Properties.Resources.신규등록_센서장치선택;
                    Lv_Control_REG.Image = null;
                    AlarmPaduse = false;
                    dbSerch_Graph = false;
                    mWeatherBtn = 0;
                    menu.Image = Properties.Resources.장치등록_down;
                    Lv_node2.Text = "-";
                    Lv_act2.Text = "-";
                    Lv_delete_2.Text = "-";
                    Lv_RegDT2.Text = "-";
                    Lv_delete_2.Text = "-";
                    Lv_Node_ID2.Text = "-";
                    Lv_Snode_Add.Text = "" + (CONST.MSG.MAX_SNSRNODE - GCLASS.gInSnsrNodeNum);
                    Lv_Cnode_Add.Text = "" + (CONST.MSG.MAX_CONTNODE - GCLASS.gContNodeNum);
                    break;
            }
        }

        private void SelectMenuReset()
        {
            lv_Start_Month.Image = null;
            lv_Start_Day.Image = null;
            lv_End_Month.Image = null;
            lv_End_Day.Image = null;
            lv_Start_Time.Image = null;
            lv_End_Time.Image = null;
            lv_Start_Year.Image = null;
            lv_End_Year.Image = null;

            LvSerch_sMonth.Image = null;
            LvSerch_sDay.Image = null;
            LvSerch_sTime.Image = null;
            LvSerch_eMonth.Image = null;
            LvSerch_eDay.Image = null;
            LvSerch_eTime.Image = null;
            LvSerch_sYear.Image = null;
            LvSerch_eYear.Image = null;
        }

        private void AutoSetValue(object sender, EventArgs e)
        {
            SelectMenuReset();
            mSetLavel_Val = sender as System.Windows.Forms.Label;
            mStartData = 0;
            switch (mSetLavel_Val.Name)
            {
                case "lv_Start_Month":
                case "LvSerch_sMonth":
                    mAlarmPos = 1;
                    break;
                case "lv_End_Month":
                case "LvSerch_eMonth":
                    mAlarmPos = 1;
                    break;
                case "lv_Start_Day":
                case "LvSerch_sDay":
                    mAlarmPos = 2;
                    break;
                case "lv_End_Day":
                case "LvSerch_eDay":
                    mAlarmPos = 2;
                    break;
                case "lv_Start_Time":
                case "LvSerch_sTime":
                    mAlarmPos = 3;
                    break;
                case "lv_End_Time":
                case "LvSerch_eTime":
                    mAlarmPos = 3;
                    break;
                case "lv_Start_Year":
                case "lv_End_Year":
                    mAlarmPos = 4;
                    break;
                case "LvSerch_sYear":
                case "LvSerch_eYear":
                    mAlarmPos = 4;
                    break;
            }
            AutoTimeComp();
            mSetLavel_Val.Image = Properties.Resources.알람내역_체크;
            KeyPaduse = true;
        }

        public void KeyPadReSet()
        {
            for (int i = 0; i < 12; i++)
            {
                System.Windows.Forms.Label keys = (Controls.Find("Lv_sKey_" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label key = (Controls.Find("Lv_Key_" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                keys.BackColor = Color.White;
                key.BackColor = Color.White;
            }
        }

        private void KeyPadNum(object sender, EventArgs e)
        {
            KeyPadReSet();
            if (KeyPaduse)
            {
                System.Windows.Forms.Label key = sender as System.Windows.Forms.Label;
                bool Lvupdate = false;
                string setNum = mSetLavel_Val.Text;
                string minusNum = "";
                int NowData = 0;
                int MaxNo = 0;
                int CompNum = 3;
                if (mAlarmPos == 1)
                    MaxNo = 13;
                else if (mAlarmPos == 2)
                    MaxNo = 32;
                else if (mAlarmPos == 3)
                    MaxNo = 25;
                else if (mAlarmPos == 4)
                {
                    CompNum = 5;
                    MaxNo = 2020;
                }
                key.BackColor = Color.PaleTurquoise;
                switch (key.Name)
                {
                    case "Lv_Key_1":
                    case "Lv_sKey_1":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "1";
                        else
                            setNum += "1";
                        if (mAlarmPos == 1 || mAlarmPos == 2 || mAlarmPos == 3)
                            if (setNum.Length == 1)
                            {
                                Lvupdate = true;
                                break;
                            }
                            else if (setNum.Length == CompNum)
                            {
                                setNum = "1";
                                Lvupdate = true;
                                break;
                            }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "1";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_2":
                    case "Lv_sKey_2":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "2";
                        else
                            setNum += "2";
                        if (mAlarmPos == 1 || mAlarmPos == 2 || mAlarmPos == 3)
                            if (setNum.Length == 1)
                            {
                                Lvupdate = true;
                                break;
                            }
                            else if (setNum.Length == CompNum)
                            {
                                setNum = "2";
                                Lvupdate = true;
                                break;
                            }

                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "2";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_3":
                    case "Lv_sKey_3":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "3";
                        else
                            setNum += "3";
                        if (mAlarmPos == 2)
                            if (setNum.Length == 1)
                            {
                                Lvupdate = true;
                                break;
                            }
                            else if (setNum.Length == CompNum)
                            {
                                setNum = "3";
                                Lvupdate = true;
                                break;
                            }

                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "3";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_4":
                    case "Lv_sKey_4":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "4";
                        else
                            setNum += "4";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "4";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "4";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_5":
                    case "Lv_sKey_5":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "5";
                        else
                            setNum += "5";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "5";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "5";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_6":
                    case "Lv_sKey_6":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "6";
                        else
                            setNum += "6";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "6";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "6";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_7":
                    case "Lv_sKey_7":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "7";
                        else
                            setNum += "7";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "7";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "7";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_8":
                    case "Lv_sKey_8":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "8";
                        else
                            setNum += "8";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "8";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "8";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_9":
                    case "Lv_sKey_9":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "9";
                        else
                            setNum += "9";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "9";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "9";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_0":
                    case "Lv_sKey_0":
                        if (mSetLavel_Val.Text == "-")
                            setNum = "0";
                        else
                            setNum += "0";
                        if (setNum.Length == CompNum)
                        {
                            setNum = "";
                            Lvupdate = true;
                            break;
                        }
                        NowData = Convert.ToInt32(setNum);
                        if (NowData < MaxNo)
                            Lvupdate = true;
                        else
                        {
                            setNum = "";
                            Lvupdate = true;
                            break;
                        }
                        break;
                    case "Lv_Key_11":
                    case "Lv_sKey_11":
                    for (int i = 0; i < setNum.Length - 1; i++)
                        minusNum += setNum[i];
                    setNum = minusNum;
                    Lvupdate = true;
                        break;
                    case "Lv_Key_10":
                    case "Lv_sKey_10":
                        if (setNum.Length == 0)
                        {
                            setNum += "-";
                            Lvupdate = true;
                        }
                        break;
                }
                if (Lvupdate)
                {
                    mSetLavel_Val.Text = setNum;
                    AutoTimeComp();
                }
            }
        }

        private void AutoTimeComp()
        {
            if (lv_Start_Time.Text != "" && lv_End_Time.Text != "" && lv_Start_Time.Text != "-" && lv_End_Time.Text != "-")
            {
                if ((Convert.ToInt32(lv_End_Time.Text) - Convert.ToInt32(lv_Start_Time.Text)) < 0)
                    Lv_ContTime.Text = (24 + (Convert.ToInt32(lv_End_Time.Text) - Convert.ToInt32(lv_Start_Time.Text))).ToString();
                else
                    Lv_ContTime.Text = (Convert.ToInt32(lv_End_Time.Text) - Convert.ToInt32(lv_Start_Time.Text)).ToString();
            }
            else
                Lv_ContTime.Text = "0";
        }

        private void sSelectWeekReset()
        {
            for (int i = 1; i < 9; i++)
            {
                System.Windows.Forms.Label menu = (Controls.Find("lv_Week" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                menu.Image = null;
            }
        }

        private void ClearSelectWeek()
        {
            for (int i = 0; i < 10; i++)
                mWeek[i] = false;
        }

        private void SelectWeek(object sender, EventArgs e)
        {
            System.Windows.Forms.Label Week = sender as System.Windows.Forms.Label;

            switch (Week.Name)
            {
                case "lv_Week1":
                    if (mWeek[1])
                    {
                        mWeek[1] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[1] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week2":
                    if (mWeek[2])
                    {
                        mWeek[2] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[2] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week3":
                    if (mWeek[3])
                    {
                        mWeek[3] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[3] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week4":
                    if (mWeek[4])
                    {
                        mWeek[4] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[4] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week5":
                    if (mWeek[5])
                    {
                        mWeek[5] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[5] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week6":
                    if (mWeek[6])
                    {
                        mWeek[6] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[6] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week7":
                    if (mWeek[7])
                    {
                        mWeek[7] = false; Week.Image = null;
                    }
                    else
                    {
                        mWeek[7] = true; Week.Image = Properties.Resources.알람내역_체크;
                    }
                    lv_Week8.Image = null;
                    break;
                case "lv_Week8":
                        for (int i = 1; i < 9; i++)
                        {
                            System.Windows.Forms.Label menu = (Controls.Find("lv_Week" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                            menu.Image = Properties.Resources.알람내역_체크;
                            mWeek[i] = true;
                        }
                    break;
            }
        }

        private void SelectStartReset()
        {
            for (int i = 0; i < 11; i++)
            {
                System.Windows.Forms.Label menu = (Controls.Find("Lv_Start_" + (i*10).ToString(), true)[0] as System.Windows.Forms.Label);
                menu.Image = null;
            }
        }

        private void SelectStartCnt(object sender, EventArgs e)
        {
            System.Windows.Forms.Label startCnt = sender as System.Windows.Forms.Label;
            SelectStartReset();
            startCnt.Image = Properties.Resources.알람내역_체크;

            if(startCnt.Name == "Lv_Start_0")
                mStartControl = 0;
            else if (startCnt.Name == "Lv_Start_10")
                mStartControl = 10;
            else if (startCnt.Name == "Lv_Start_20")
                mStartControl = 20;
            else if (startCnt.Name == "Lv_Start_30")
                mStartControl = 30;
            else if (startCnt.Name == "Lv_Start_40")
                mStartControl = 40;
            else if (startCnt.Name == "Lv_Start_50")
                mStartControl = 50;
            else if (startCnt.Name == "Lv_Start_60")
                mStartControl = 60;
            else if (startCnt.Name == "Lv_Start_70")
                mStartControl = 70;
            else if (startCnt.Name == "Lv_Start_80")
                mStartControl = 80;
            else if (startCnt.Name == "Lv_Start_90")
                mStartControl = 90;
            else if (startCnt.Name == "Lv_Start_100")
                mStartControl = 100;
        }

        private void selectStartOnoffReset()
        {
            Lv_Start_ON.Image = null;
            Lv_Start_OFF.Image = null;
        }
        private void selectStartOnoff(object sender, EventArgs e)
        {
            selectStartOnoffReset();
            System.Windows.Forms.Label startCnt = sender as System.Windows.Forms.Label;
            startCnt.Image = Properties.Resources.알람내역_체크;
            if (startCnt.Name == "Lv_Start_ON")
                mStartControl = 1;
            else if (startCnt.Name == "Lv_Start_OFF")
                mStartControl = 0;
        }

        private void PositionSet()
        {
            Label PosSet;
            int SenPosNum = 0;
            string name = "";
            for (int i = 1; i < 31; i++)
            {
                PosSet = Controls.Find("Lv_Pos_" + (i).ToString(), true)[0] as Label;
                name = "";
                if (GCLASS.gSensorNode_Data[SenPosNum].NODE_ID == i)
                {
                    for (int j = 0; j < GCLASS.gSensorNode_Data[SenPosNum].NODE_NUM; j++)
                    {
                        name += SensorControl.SensorName(GCLASS.gSensorNode_Data[SenPosNum].Sensor_Type[j]);
                        if (j + 1 != GCLASS.gSensorNode_Data[SenPosNum].NODE_NUM)
                            name += "\r";
                    }
                    PosSet.Text = name;
                    PosSet.Image = Properties.Resources.신규등록_센서노드선택_번호1;
                    SenPosNum++;
                    PosSet.Font = new Font("맑은고딕", 16, FontStyle.Bold);
                    PosSet.ForeColor = Color.Black;
                }
                else if (GCLASS.gControlNode_Data[i].NODE_ID == i)
                {
                    PosSet.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[i].Control_Type);
                    PosSet.Image = Properties.Resources.신규등록_센서노드선택_번호;
                    PosSet.Font = new Font("맑은고딕", 14, FontStyle.Bold);
                    PosSet.ForeColor = Color.White;
                }
                else
                {
                    PosSet.Text = i.ToString();
                    PosSet.Font = new Font("맑은고딕", 20, FontStyle.Bold);
                    PosSet.Image = Properties.Resources.신규등록_센서노드선택_번호3;
                    PosSet.ForeColor = Color.Black;
                }
            }
        }

        private void REG_AutoCtrlList()
        {
            for (int i = 1; i < 6; i++)
            {
                System.Windows.Forms.Label AutoCtrlNum = (Controls.Find("Lv_AutoCtrl_No" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                if (GCLASS.gAutoControl_Data[i].AUTO_CTRL_NO != 0)
                {
                    AutoCtrlNum.Text = "자동제어-" + i;
                    AutoCtrlNum.Visible = true;
                    AutoCtrlNum.BackColor = Color.LightCoral;
                }
                else
                {
                    AutoCtrlNum.Visible = false;
                }
            }
        }

        private void SelectAutoCtrl(object sender, EventArgs e)
        {
            REG_AutoCtrlList();
            SelectMenuReset();
            SelectStartReset();
            sSelectWeekReset();
            Lv_AutoCtrl_REG.Text = "수정";
            mAutoUpdate = true;
            System.Windows.Forms.Label lvPos = sender as System.Windows.Forms.Label;
            lvPos.BackColor = Color.RoyalBlue;
            string[] selectData = lvPos.Text.Split('-');
            mSelectAutoNo = Convert.ToInt32(selectData[1]);
            Lv_Add_Auto.BackColor = Color.LightCoral;

            string[] sDate = GCLASS.gAutoControl_Data[mSelectAutoNo].Start_Day.Split(' ');
            string[] eDate = GCLASS.gAutoControl_Data[mSelectAutoNo].End_Day.Split(' ');

            string[] sDay = sDate[0].Split('-');
            string[] eDay = eDate[0].Split('-');

            string[] sTime = GCLASS.gAutoControl_Data[mSelectAutoNo].Start_Time.Split(':');
            string[] eTime = GCLASS.gAutoControl_Data[mSelectAutoNo].End_Time.Split(':');

            lv_Start_Year.Text = sDay[0];
            lv_Start_Month.Text = sDay[1];
            lv_Start_Day.Text = sDay[2];
            lv_Start_Time.Text = sTime[0];

            lv_End_Year.Text = eDay[0];
            lv_End_Month.Text = eDay[1];
            lv_End_Day.Text = eDay[2];
            lv_End_Time.Text = eTime[0];
            AutoTimeComp();

            for (int i = 1; i < 8; i++)
            {
                System.Windows.Forms.Label week = (Controls.Find("lv_Week" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                if (GCLASS.gAutoControl_Data[mSelectAutoNo].Set_Week[i - 1] == '1')
                {
                    mWeek[i] = true;
                    week.Image = Properties.Resources.알람내역_체크;
                }
                else
                {
                    mWeek[i] = false;
                    week.Image = null;
                }
            }
            AutoCtrlRegSet(GCLASS.gAutoControl_Data[mSelectAutoNo].Control_Start, GCLASS.gAutoControl_Data[mSelectAutoNo].Control_End, AutoCtrlType(GCLASS.gControlNode_Data[mContNum].Control_Type));

            tabMain.SelectedTab = main_Auto;
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        }

        private void AutoCtrlRegSet(int sReg, int eReg, Boolean onOff)
        {
            if (onOff)
            {
                if (sReg == 1)
                {
                    mStartControl = 1;
                    Lv_Start_OFF.Image = null;
                    Lv_Start_ON.Image = Properties.Resources.알람내역_체크;
                }
                else
                {
                    mStartControl = 0;
                    Lv_Start_OFF.Image = Properties.Resources.알람내역_체크;
                    Lv_Start_ON.Image = null;
                }
            }
            else
            {
                System.Windows.Forms.Label strs = (Controls.Find("Lv_Start_" + sReg.ToString(), true)[0] as System.Windows.Forms.Label);
                strs.Image = Properties.Resources.알람내역_체크;
                mStartControl = sReg;
            }
        }

        private Boolean AutoCtrlType(int typeNum)
        {
            Boolean rtn = true;
            if (typeNum == 1 || typeNum == 2)
            {
                lv_Cont_Onoff.Image = Properties.Resources.알람내역_체크;
                Lv_Start_ON.Image = Properties.Resources.알람내역_체크;
                mStartControl = 0;
                lv_Cont_Pnt.Image = null;
                Pl_OnOffCtrl.Visible = true;
                Pl_OnOffCtrl.Location = new Point(226, 327);
                Pl_RangeCtrl.Visible = false;
                mContrlOnOff = true;
                rtn = true;
            }
            else if (typeNum == 3)
            {
                lv_Cont_Onoff.Image = null;
                lv_Cont_Pnt.Image = Properties.Resources.알람내역_체크;
                Lv_Start_0.Image = Properties.Resources.알람내역_체크;
                mStartControl = 0;
                Pl_RangeCtrl.Visible = true;
                Pl_RangeCtrl.Location = new Point(226, 327);
                Pl_OnOffCtrl.Visible = false;
                mContrlOnOff = false;
                rtn = false;
            }
            return rtn;
        }

        private void lvMinMaxSet()
        {
            for (int i = 1; i < 3; i++)
            {
                System.Windows.Forms.Label MIN = (Controls.Find("lvSnsr" + i.ToString() + "_MIN", true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label MAX = (Controls.Find("lvSnsr" + i.ToString() + "_MAX", true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label USE = (Controls.Find("lvSnsrUSE" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label TEXT = (Controls.Find("label_SensorTxt" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Panel PAN = (Controls.Find("Alarm_pl" + i.ToString(), true)[0] as System.Windows.Forms.Panel);
                TEXT.Text = SensorControl.SensorName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]) + " 센서";

                if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[i - 1] != 0)
                    PAN.Visible = true;
                else
                    PAN.Visible = false;

                if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Set_USE[i-1] == 0)
                {
                    if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1] == 1)
                    {
                        MIN.Text = "20.0 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        MAX.Text = "25.0 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        mAlarmvalType = 0;
                    }
                    else if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1] == 2)
                    {
                        MIN.Text = "40.0 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        MAX.Text = "50.0 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        mAlarmvalType = 0;
                    }
                    else if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1] == 3)
                    {
                        MIN.Text = "100 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        MAX.Text = "200 " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        mAlarmvalType = 1;
                    }
                    USE.Text = "미등록";
                }
                else
                {
                    if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1] != 3)
                    {
                        MIN.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Min[i - 1].ToString("N1") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        MAX.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Max[i - 1].ToString("N1") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        mAlarmvalType = 0;
                    }
                    else
                    {
                        MIN.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Min[i - 1].ToString("N0") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        MAX.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Max[i - 1].ToString("N0") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i - 1]);
                        mAlarmvalType = 1;
                    }
                    USE.Text = "등록됨";
                }
            }
        }

        public void REGTextSet(Boolean flag)
        {
            string[] spl;
            for (int i = 1; i < 4; i++)
            {
                System.Windows.Forms.Label Lv_node = (Controls.Find("Lv_node" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label Lv_act = (Controls.Find("Lv_act" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label Lv_Node_ID = (Controls.Find("Lv_Node_ID" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label Lv_RegDT = (Controls.Find("Lv_RegDT" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label Lv_del = (Controls.Find("Lv_delete_" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                Lv_node.Text = ""; Lv_act.Text = ""; Lv_Node_ID.Text = ""; Lv_RegDT.Text = "";
                if (flag)
                {
                    Lv_node.Text = "센서노드";
                    for (int j = 0; j < GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_NUM; j++)
                    {
                        Lv_act.Text += SensorControl.SensorName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[j]);
                        if (j + 1 != GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_NUM)
                            Lv_act.Text += ", ";
                    }
                    Lv_Node_ID.Text = "No : " + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    spl = GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[0].ToString().Split(' ');
                    Lv_RegDT.Text = "등록일 : " + spl[0];                    
                }
                else
                {
                    Lv_node.Text = "제어노드";
                    Lv_act.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[mContNum].Control_Type);
                    Lv_Node_ID.Text = "No : " + GCLASS.gControlNode_Data[mContNum].NODE_ID.ToString();
                    spl = GCLASS.gControlNode_Data[mContNum].REG_DT.Split(' ');
                    Lv_RegDT.Text = spl[0];
                }
                Lv_del.Text = "삭제";
            }
        }

        private void REGSelectList(object sender, EventArgs e)
        {
            System.Windows.Forms.Label lvPos = sender as System.Windows.Forms.Label;
            string[] posData = lvPos.Name.Split('_');

            if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
            {
                if (mNodeREG_Cnt < 2)
                {
                    mActREG_Type[mNodeREG_Cnt++] = posData[3];
                    if (mNodeREG_Cnt == 1)
                        Lv_act2.Text = SensorControl.SensorName(Convert.ToInt32(posData[3])) + "\r";
                    else
                        Lv_act2.Text += SensorControl.SensorName(Convert.ToInt32(posData[3]));
                    lvPos.BackColor = Color.RoyalBlue;
                }
                else
                {
                    insertSensorList(false, true);
                    Lv_act2.Text = SensorControl.SensorName(Convert.ToInt32(posData[3])) + "\r";
                    mNodeREG_Cnt = 1;
                    lvPos.BackColor = Color.RoyalBlue;
                }
            }
            else if (mNodeREG == CONST.MSG.CONT_NODE_REG)
            {
                insertSensorList(false, false);
                mNodeREG_Cnt = 1;
                mActREG_Type[mNodeREG_Cnt] = posData[3];
                Lv_act2.Text = ACTControl.ContrlName(Convert.ToInt32(posData[3]));
                lvPos.BackColor = Color.RoyalBlue;
            }
        }

        private void SelectPosition(object sender, EventArgs e)
        {
            System.Windows.Forms.Label lvPos = sender as System.Windows.Forms.Label;
            PositionSet();
            string[] posData = lvPos.Name.Split('_');
            lvPos.Image = Properties.Resources.신규등록_센서노드선택_번호2;
            lvPos.ForeColor = Color.White;
            if( SensorControl.SensorNodePoint(Convert.ToInt32(posData[2])) != 0)
            {
                mSelectSensor = SensorControl.SensorNodePoint(Convert.ToInt32(posData[2]));
                SensorLabelSet();
                AlarmStatusView();
                REGTextSet(true);
                tabMenu.SelectedTab = m_Sensor;
                lvMinMaxSet();
                tabMain.SelectedTab = main_Alarm;
                mNodeREG = 0;
                GCLASS.gNodeDelete = CONST.MSG.SNSR_NODE_REG;
            }
            else if (GCLASS.gControlNode_Data[Convert.ToInt32(posData[2])].NODE_ID != 0)
            {
                NowTimeSet();
                mContNum = Convert.ToInt32(posData[2]);
                Lv_NODE_NO.Text = "" + mContNum;
                LV_CONT_NAME.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[mContNum].Control_Type);
                DBControl.SerchAutoCtrl(GCLASS.gControlNode_Data[mContNum].SINK_NODE_ID, GCLASS.gControlNode_Data[mContNum].NODE_ID);
                REG_AutoCtrlList();
                REGTextSet(false);
                tabMenu.SelectedTab = m_Auto;
                KeyPaduse = false;
                mNodeREG = 0;
                GCLASS.gNodeDelete = CONST.MSG.CONT_NODE_REG;
            }
            else
            {
                mNodeREG = CONST.MSG.SNSR_NODE_REG;
                insertSensorList(false, true);
                tabMenu.SelectedTab = m_Reg;
                Lv_node2.Text = "센서노드";
                Lv_Node_ID2.Text = "No : "+posData[2];
                Lv_act2.Text = "-";
                mNodeREG_ID = Convert.ToInt32(posData[2]);
                mNodeREG_Cnt = 0;
                mActREG_Type = new string[3];
                Lv_RegDT2.Text = DateTime.Now.ToString("yyyy-MM-dd");
                Lv_Sensor_REG.Image = Properties.Resources.신규등록_센서장치선택;
                Lv_Control_REG.Image = null;
            }
        }

        private void NowTimeSet()
        {
            lv_Start_Year.Text = System.DateTime.Now.Year.ToString(); lv_End_Year.Text = System.DateTime.Now.Year.ToString();
            lv_Start_Month.Text = System.DateTime.Now.Month.ToString(); lv_End_Month.Text = System.DateTime.Now.Month.ToString();
            lv_Start_Day.Text = System.DateTime.Now.Day.ToString(); lv_End_Day.Text = System.DateTime.Now.Day.ToString();
            lv_Start_Time.Text = System.DateTime.Now.Hour.ToString(); lv_End_Time.Text = System.DateTime.Now.Hour.ToString();
        }

        private void HourLavelSet(int number)
        {
            if (number == 0)
                WeatherLvText(true);
            else
                WeatherLvText(false);

            mCurrLvTextLabel = mWetNumber[0];
            label_Weather_Time1.Image = Properties.Resources.예측버튼_down01;
            label_Weather_Time2.Image = null;
            label_Weather_Time3.Image = null;
            lvTextdayColor(number);
            WeatherLabelSet();
        }

        private void label_Today_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 3; i++)
                mWetNumber[i] = i;

            HourLavelSet(0);
        }

        private void label_Tommorrow_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "1")
                {
                    mWetNumber[0] = i + 1;
                    mWetNumber[1] = i + 3;
                    mWetNumber[2] = i + 5;
                    break;
                }
            }
            HourLavelSet(1);
        }

        private void label_ThreeDay_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "2")
                {
                    mWetNumber[0] = i + 1;
                    mWetNumber[1] = i + 3;
                    mWetNumber[2] = i + 5;
                    break;
                }
            }
            HourLavelSet(2);
        }

        private void houseBtnClear()
        {
            int btnNo = 3, i;
            Panel Pl, PI2;
            for (i = 0; i < btnNo; i++)
            {
                Pl = Controls.Find("Pl_outSensor_" + (i + 1).ToString(), true)[0] as Panel;
                PI2 = Controls.Find("Pl_Control_" + (i + 1).ToString(), true)[0] as Panel;
                Pl.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                PI2.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
            }
        }

        private void label_Weather_Click(object sender, EventArgs e)
        {
            if (mWeatherBtn == 0)
            {
                WeatherExp Wep = new WeatherExp();
                Wep.ShowDialog();
            }
            else if (mWeatherBtn == 1)
            {
                SerchDataRange();
            }
        }

        private void label_OutSensot_Click(object sender, EventArgs e)
        {
            houseBtnClear();
            WeatherView = true;
            WeatherLabelSet();
            //label_1.Text = "기상 정보";
            tabMenu.SelectedTab = m_Weather;
            mSelectSensor = 0;
            buttonSensorTextSet();
            sSelectMenuReset();
            LV_MENU1.Image = Properties.Resources.운영정보_down;
            houseBtnClear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
            //DBControl.DBconn.Close();
            DBControl.DBconnLocal.Close();
            //TCPServer.clientSock1.Close();
            TCPServer.server1.Close();
            TCPServer.ServerTh1.Abort();
            //TCPServer.ServerTh2.Abort();
        }

        private void buttonSensorTextSet()
        {
            bool alarmColor = false;
            string txt = "";
            for (int i = 0; i < 6 ; i++)
            {
                alarmColor = false;
                System.Windows.Forms.Label btnText = (Controls.Find("lv_SenText" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label btnValue = (Controls.Find("lv_SensorVal" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Panel plValue = (Controls.Find("Pl_inSensor_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Panel);
                btnValue.Text = "";
                txt = "";
                if (GCLASS.gSensorNode_Data[i].SINK_NODE_ID == 1)
                {
                    if (GCLASS.gSensorNode_Data[i].NODE_NUM != 0)
                    {
                        //btnText.Text = "실내 센서노드 " + GCLASS.gSensorNode_Data[i].NODE_ID;
                        for (int n = 0; n < GCLASS.gSensorNode_Data[i].NODE_NUM; n++)
                        {
                            if (GCLASS.gSensorNode_Data[i].Sensor_Type[0] == 1 && GCLASS.gSensorNode_Data[i].Sensor_Type[1] == 2)
                                txt = "토양" + SensorControl.SensorName(13);
                            else
                                txt += SensorControl.SensorName(GCLASS.gSensorNode_Data[i].Sensor_Type[n]);

                            if (TCPControl.Network_COnnect_OK && GCLASS.gSensorNode_Data[i].DataRecive)
                            {
                                if (GCLASS.gSensorNode_Data[i].Sensor_Type[n] == 3 || GCLASS.gSensorNode_Data[i].Sensor_Type[n] == 7)
                                {
                                    btnValue.Text += GCLASS.gSensorNode_Data[i].Sensor_Value[n] + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[i].Sensor_Type[n]);
                                }
                                else
                                {
                                    btnValue.Text += GCLASS.gSensorNode_Data[i].Sensor_Value[n].ToString("N1") + " " + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[i].Sensor_Type[n]);
                                }
                            }
                            else
                            {
                                btnValue.Text = "-";
                            }

                            if (n + 1 != GCLASS.gSensorNode_Data[i].NODE_NUM)
                            {
                                btnValue.Text += "\r";
                                txt += ",";
                            }

                            if (!alarmColor)
                            {
                                if (GCLASS.gSensorNode_Data[i].Sensor_State[n] == CONST.MSG.ALARM_NARMAL)
                                {
                                    plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_동작;
                                    btnText.ForeColor = Color.DimGray;
                                    btnValue.ForeColor = Color.DimGray;
                                }
                                else
                                {
                                    plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_경고;
                                    btnText.ForeColor = Color.White;
                                    btnValue.ForeColor = Color.White;
                                    alarmColor = true;
                                }
                            }

                            if (GCLASS.gSensorNode_Data[i].NODE_STATE == 2)
                                btnValue.Text = "-";

                            btnText.Text = txt + " (" +GCLASS.gSensorNode_Data[i].NODE_ID + ")";
                            plValue.Visible = true;
                        }

                        mSensorNodeNum++;
                        plValue.Visible = true;

                        if (!TCPControl.Network_COnnect_OK)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }

                        if (i + 1 == mSelectSensor)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }
                        else if (GCLASS.gSensorNode_Data[i].NODE_STATE == 2)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }
                    }
                }
                else
                {
                    plValue.Visible = false;
                }
            }
        }

        private void buttonSensorSelect()
        {
            bool alarmColor = false;

            for (int i = 0; i < 6; i++)
            {
                alarmColor = false;
                System.Windows.Forms.Label btnText = (Controls.Find("lv_SenText" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label btnValue = (Controls.Find("lv_SensorVal" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Panel plValue = (Controls.Find("Pl_inSensor_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Panel);

                if (GCLASS.gSensorNode_Data[i].SINK_NODE_ID == 1)
                {
                    if (GCLASS.gSensorNode_Data[i].NODE_NUM != 0)
                    {
                        //btnText.Text = "실내 센서노드 " + GCLASS.gSensorNode_Data[i].NODE_ID;
                        for (int n = 0; n < GCLASS.gSensorNode_Data[i].NODE_NUM; n++)
                        {
                            if (!alarmColor)
                            {
                                if (GCLASS.gSensorNode_Data[i].Sensor_State[n] == CONST.MSG.ALARM_NARMAL)
                                {
                                    plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_동작;
                                    btnText.ForeColor = Color.DimGray;
                                    btnValue.ForeColor = Color.DimGray;
                                }
                                else
                                {
                                    plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_경고;
                                    btnText.ForeColor = Color.White;
                                    btnValue.ForeColor = Color.White;
                                    alarmColor = true;
                                }
                            }
                            plValue.Visible = true;
                        }
                        plValue.Visible = true;

                        if (!TCPControl.Network_COnnect_OK)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }

                        if (i + 1 == mSelectSensor)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }
                        else if (GCLASS.gSensorNode_Data[i].NODE_STATE == 2)
                        {
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                            btnText.ForeColor = Color.White;
                            btnValue.ForeColor = Color.White;
                        }  
                    }
                    else
                    {
                        plValue.Visible = false;
                    }
                }
            }
        }

        private void buttonOutSensorTextSet()
        {
            int btnNum = 1;
            for (int i = mSensorNodeNum; i < 3 + mSensorNodeNum; i++)
            {
                System.Windows.Forms.Label btnText = (Controls.Find("Lv_OutSenTxt" + btnNum.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label btnValue = (Controls.Find("Lv_OutSenVal" + btnNum.ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Panel plValue = (Controls.Find("Pl_outSensor_" + btnNum.ToString(), true)[0] as System.Windows.Forms.Panel);
                btnValue.Text = "";
                btnNum++;
                if (GCLASS.gSensorNode_Data[i].NODE_ID != 0)
                {
                    btnText.Text = "외부 센서노드 " + GCLASS.gSensorNode_Data[i].NODE_ID;
                    for (int j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                    {
                        if (GCLASS.gSensorNode_Data[i].NODE_STATE == 2)
                        {
                            btnValue.Text = "-";
                            break;
                        }
                        btnValue.Text += GCLASS.gSensorNode_Data[i].Sensor_Value[j].ToString("N1") + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[i].Sensor_Type[j]);
                        if (GCLASS.gSensorNode_Data[i].NODE_NUM < i)
                            btnValue.Text += "\r";

                        if (i + 1 == mSelectSensor)
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                        else
                            plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                    }
                    plValue.Visible = true;
                }
                else
                {
                    plValue.Visible = false;
                }
            }
        }

        private void buttonControlTextSet()
        {
            int btnNum = 1;
            Panel plValue;
            
            for (int i = 1; i < 31; i++)
            {
                if (GCLASS.gControlNode_Data[i].NODE_ID == i)
                {
                    System.Windows.Forms.Label btnText = (Controls.Find("Lv_IOText" + btnNum.ToString(), true)[0] as System.Windows.Forms.Label);
                    System.Windows.Forms.Label btnValue = (Controls.Find("Lv_IOVal" + btnNum.ToString(), true)[0] as System.Windows.Forms.Label);
                    plValue = (Controls.Find("Pl_Control_" + btnNum.ToString(), true)[0] as System.Windows.Forms.Panel);
                    btnText.Text = "";
                    btnValue.Text = "";

                    plValue.BackgroundImage = Properties.Resources.운영정보_바탕화면_멈춤;
                    btnText.Text = "제어노드 " + GCLASS.gControlNode_Data[i].NODE_ID;
                    btnNum++;
                    if (GCLASS.gControlNode_Data[i].NODE_STATE == 2)
                    {
                        btnValue.Text = "-";
                    }
                    else if (GCLASS.gControlNode_Data[i].Control_Val == 0)
                        btnValue.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[i].Control_Type) + " : OFF";
                    else
                        btnValue.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[i].Control_Type) + " : ON";
                    plValue.Visible = true;
                }
            }

            for(int i = btnNum; i < 4; i++)
            {
                plValue = (Controls.Find("Pl_Control_" + i.ToString(), true)[0] as System.Windows.Forms.Panel);
                plValue.Visible = false;
            }
        }

        private void btnSenIO_Click(object sender, EventArgs e)
        {
            if (!TCPControl.Network_COnnect_OK)
                return;

            Label btn = sender as Label;
            houseBtnClear();
            string[] spl;
            string[] spl2;
            switch (btn.Name)
            {
                case "lv_SenText1":
                case "lv_SensorVal1":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText1.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
                case "lv_SenText2":
                case "lv_SensorVal2":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText2.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
                case "lv_SenText3":
                case "lv_SensorVal3":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText3.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
                case "lv_SenText4":
                case "lv_SensorVal4":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText4.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
                case "lv_SenText5":
                case "lv_SensorVal5":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText5.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
                case "lv_SenText6":
                case "lv_SensorVal6":
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    spl = lv_SenText6.Text.Split('(');
                    spl2 = spl[1].Split(')');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl2[0]));
                    break;
            }
            WeatherView = false;
            tabMenu.SelectedTab = m_Sensor;
            buttonSensorSelect();
            select_SnsrID = 1;
            SensorLabelSet();
            AlarmStatusView();
        }

        private void ContrlLabelSet(int contNum)
        {
            string[] spl;
            string[] spl2;
            Lv_ContVal1.Text = GCLASS.gControlNode_Data[contNum].NODE_ID + "";
            Lv_ContVal2.Text = ACTControl.ContrlName(GCLASS.gControlNode_Data[contNum].Control_Type);
            int intime = 0;
            if (GCLASS.gControlNode_Data[contNum].NODE_STATE == 2)
            {
                Lv_ContVal3.Text = "-";
                spl = GCLASS.gControlNode_Data[contNum].REG_DT.Split(' ');
                spl2 = spl[2].Split(':');
                if (spl[1] == "오후")
                    intime = Convert.ToInt32(spl2[0]) + 12;
                else
                    intime = Convert.ToInt32(spl2[0]);

                Lv_ContAlarmVal.Text = "제어노드" + GCLASS.gControlNode_Data[contNum].NODE_ID + "\r" + spl[0] + " " + intime + "시" + spl2[1] + "분\r연결상태 불량";
                Lv_ContAlarmVal.Visible = true;
                Lv_ContAlarmTxt.Visible = true;
            }
            else if (GCLASS.gControlNode_Data[contNum].Control_Val == 0)
                Lv_ContVal3.Text = "OFF";
            else
                Lv_ContVal3.Text = "ON";

            spl = GCLASS.gControlNode_Data[contNum].REG_DT.Split(' ');
            Lv_ContVal4.Text = spl[0] + "\r" + spl[1] + " " + spl[2];
        }

        private void btnContIO_Click(object sender, EventArgs e)
        {
            Label btn = sender as Label;
            houseBtnClear();
            string[] spl;
            int countNum = 0;
            switch (btn.Name)
            {
                case "Lv_IOText1":
                case "Lv_IOVal1":
                    spl = Lv_IOText1.Text.Split(' ');
                    countNum = Convert.ToInt32(spl[1]);
                    Pl_Control_1.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
                case "Lv_IOText2":
                case "Lv_IOVal2":
                    spl = Lv_IOText2.Text.Split(' ');
                    countNum = Convert.ToInt32(spl[1]);
                    Pl_Control_2.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
                case "Lv_IOText3":
                case "Lv_IOVal3":
                    spl = Lv_IOText3.Text.Split(' ');
                    countNum = Convert.ToInt32(spl[1]);
                    Pl_Control_3.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
            }
            WeatherView = false;
            mSelectSensor = 0;
            tabMenu.SelectedTab = m_Control;
            //ContrlLabelSet(countNum);
            buttonSensorTextSet();
        }

        private int SerchSelectSensorNum(int senNum)
        {
            int rtn = 0;
            //
            for (int i = 0; i < 10; i++)
            {
                if (GCLASS.gSensorNode_Data[i].NODE_ID == senNum)
                    rtn = i + 1;
            }
            return rtn;
        }
        private void btnOutSenIO_Click(object sender, EventArgs e)
        {
            Label btn = sender as Label;
            houseBtnClear();
            string[] spl;
            switch (btn.Name)
            {
                case "Lv_OutSenTxt1":
                case "Lv_OutSenVal1":
                    spl = Lv_OutSenTxt1.Text.Split(' ');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl[2]));
                    Pl_outSensor_1.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
                case "Lv_OutSenTxt2":
                case "Lv_OutSenVal2":
                    spl = Lv_OutSenTxt2.Text.Split(' ');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl[2]));
                    Pl_outSensor_2.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
                case "Lv_OutSenTxt3":
                case "Lv_OutSenVal3":
                    spl = Lv_OutSenTxt3.Text.Split(' ');
                    mSelectSensor = SerchSelectSensorNum(Convert.ToInt32(spl[2]));
                    Pl_outSensor_3.BackgroundImage = Properties.Resources.운영정보_바탕화면_알람;
                    break;
            }
            WeatherView = false;
            tabMenu.SelectedTab = m_Sensor;
            SensorLabelSet();
            buttonSensorTextSet();
            AlarmStatusView();
        }

        private void networkTimer_Tick_S(object sender, EventArgs e)
        {
            if (TCPControl.Network_Connect)
            {
                if (!TCPControl.Network_COnnect_OK)
                    TCPControl.usb_Timer_Network();
            }

            if (GCLASS.gConnectNetwork_S)
            {
                GCLASS.gKeepaliveCnt++;
                if (GCLASS.gKeepaliveCnt > CONST.MSG.KEEPALIVE_CNT)
                {
                    GCLASS.gConnectNetwork_S = false;
                    TCPControl.Network_Connect = false;
                    TCPControl.Network_COnnect_OK = false;
                    GCLASS.gClientSocket_S.Close();
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", true);
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", false);

                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", true);
                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", false);
                }
            }
            else
            {
                if (GCLASS.gNetworkState)
                    TCPControl.TcpConnect_S();
            }

            if (GCLASS.gShowSensorData)
            {
                buttonSensorTextSet();
                SensorLabelSet();
                GCLASS.gShowSensorData = false;
            }
        }

        private void networkTimer_Tick_C(object sender, EventArgs e)
        {
            if (TCPControlCnode.Network_Connect)
            {
                if (!TCPControlCnode.Network_COnnect_OK)
                    TCPControlCnode.usb_Timer_Network();
            }

            if (GCLASS.gConnectNetwork_C)
            {
                GCLASS.gKeepaliveCnt++;
                if (GCLASS.gKeepaliveCnt > CONST.MSG.KEEPALIVE_CNT)
                {
                    GCLASS.gConnectNetwork_C = false;
                    TCPControlCnode.Network_Connect = false;
                    TCPControlCnode.Network_COnnect_OK = false;
                    GCLASS.gClientSocket_C.Close();
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", true);
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", false);

                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", true);
                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", false);
                }
            }
            else
            {
                if (GCLASS.gNetworkState)
                    TCPControlCnode.TcpConnect_C();
            }
            //buttonSensorTextSet();
        }

        private void networkTimer_Tick_O(object sender, EventArgs e)
        {
            if (TCPControlOnode.Network_Connect)
            {
                if (!TCPControlOnode.Network_COnnect_OK)
                    TCPControlOnode.usb_Timer_Network();
            }

            if (GCLASS.gConnectNetwork_O)
            {
                GCLASS.gKeepaliveCnt++;
                if (GCLASS.gKeepaliveCnt > CONST.MSG.KEEPALIVE_CNT)
                {
                    GCLASS.gConnectNetwork_O = false;
                    TCPControlOnode.Network_Connect = false;
                    TCPControlOnode.Network_COnnect_OK = false;
                    GCLASS.gClientSocket_O.Close();
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", true);
                    DBControl.insertDB("insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) value(1,2,NOW());", false);

                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", true);
                    DBControl.insertDB("update tb_sink_node set SINK_NODE_STATE = 2, REG_DT=NOW();", false);
                }
            }
            else
            {
                if (GCLASS.gNetworkState)
                    TCPControlOnode.TcpConnect_O();
            }
            //buttonSensorTextSet();
        }

        private void lvSenVal_Click(object sender, EventArgs e)
        {
            Label lv = sender as Label;
            SensorLabelSet();
            switch (lv.Name)
            {
                case "lvSnsrText2":
                case "lvSnsrVal2":
                    lvSnsrText2.BackColor = Color.RoyalBlue;
                    lvSnsrVal2.BackColor = Color.RoyalBlue;
                    select_SnsrID = 1;
                    break;
                case "lvSnsrText5":
                case "lvSnsrVal5":
                    lvSnsrText5.BackColor = Color.RoyalBlue;
                    lvSnsrVal5.BackColor = Color.RoyalBlue;
                    select_SnsrID = 2;
                    break;
            }
            AlarmStatusView();
            //lvMinMaxSet();
        }

        private void SensorLavelSelect(object sender, EventArgs e)
        {
            Label lv = sender as Label;
            SensorState s_state = new SensorState();

            switch (lv.Name)
            {
                case "lvSnsrText3":
                case "lvSnsrVal3":
                    GCLASS.gAlarmSNodeID = mSelectSensor;
                    s_state.ShowDialog();
                    break;
                case "lvSnsrText5":
                case "lvSnsrVal5":
                    GCLASS.gAlarmSNodeID = mSelectSensor;
                    s_state.ShowDialog();
                    break;
                case "lvSnsrText7":
                case "lvSnsrVal7":
                    GCLASS.gAlarmSNodeID = mSelectSensor;
                    s_state.ShowDialog();
                    break;
            }
        }

        private void SelectAlarmReset()
        {
            lvSnsr1_MIN.ForeColor = Color.DimGray;
            lvSnsr1_MAX.ForeColor = Color.DimGray;
            lvSnsr2_MIN.ForeColor = Color.DimGray;
            lvSnsr2_MAX.ForeColor = Color.DimGray;
        }

        private void timer_UpDown_Tick(object sender, EventArgs e)
        {

        }

        private void AlarmValSet(object sender, EventArgs e)
        {
            if (AlarmPaduse)
            {
                System.Windows.Forms.Label Set = sender as System.Windows.Forms.Label;
                string[] spStr = mAlarmVal.Split(' ');
                string[] spStrCom;
                double Dalarm = 0;
                switch (Set.Name)
                {
                    case "Lv_UP1":
                    case "Lv_UP2":
                        Dalarm = Convert.ToDouble(spStr[0]);
                        if(mAlarmvalType == 0)
                            Dalarm += 0.5;
                        else
                            Dalarm += 1;
                        break;
                    case "Lv_DOWN1":
                    case "Lv_DOWN2":
                        Dalarm = Convert.ToDouble(spStr[0]);
                        if (mAlarmvalType == 0)
                            Dalarm -= 0.5;
                        else
                            Dalarm -= 1;
                        break;
                }
                if (mSetLavel_Val.Name == "lvSnsr1_MIN")
                {
                    spStrCom = lvSnsr1_MAX.Text.Split(' ');
                    if (Dalarm > Convert.ToDouble(spStrCom[0]))
                        return;
                }
                else if (mSetLavel_Val.Name == "lvSnsr1_MAX")
                {
                    spStrCom = lvSnsr1_MIN.Text.Split(' ');
                    if (Dalarm < Convert.ToDouble(spStrCom[0]))
                        return;
                }
                else if (mSetLavel_Val.Name == "lvSnsr2_MIN")
                {
                    spStrCom = lvSnsr2_MAX.Text.Split(' ');
                    if (Dalarm > Convert.ToDouble(spStrCom[0]))
                        return;
                }
                else
                {
                    spStrCom = lvSnsr2_MIN.Text.Split(' ');
                    if (Dalarm < Convert.ToDouble(spStrCom[0]))
                        return;
                }

                if (mAlarmvalType == 0)
                    mSetLavel_Val.Text = Dalarm.ToString("N1") + " " + spStr[1];
                else
                    mSetLavel_Val.Text = Dalarm.ToString("N0") + " " + spStr[1];
                mAlarmVal = mSetLavel_Val.Text;
            }
        }

        private void SelectAlarmData(object sender, EventArgs e)
        {
            SelectAlarmReset();
            mSetLavel_Val = sender as System.Windows.Forms.Label;
            mSetLavel_Val.ForeColor = Color.Red;
            AlarmPaduse = true;
            mAlarmVal = mSetLavel_Val.Text;
        }

        private void lvSnsrSet_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Label LvAl = sender as System.Windows.Forms.Label;

            string[] MinData;
            string[] MaxData;

            int m = 0;
            if (LvAl.Name == "lvSnsrSet1")
            {
                MinData = lvSnsr1_MIN.Text.Split(' ');
                MaxData = lvSnsr1_MAX.Text.Split(' ');
                m = 0;
                lvSnsrUSE1.Text = "등록됨";
            }
            else
            {
                MinData = lvSnsr2_MIN.Text.Split(' ');
                MaxData = lvSnsr2_MAX.Text.Split(' ');
                m = 1;
                lvSnsrUSE2.Text = "등록됨";
            }

            string updateData = "update tb_snsr set SNSR_MIN = " + MinData[0] + ", SNSR_MAX = " + MaxData[0] + ", SNSR_SET_USE = 1 where SNSR_NODE_ID = "
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + " AND SNSR_ID =" + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[m] + ";";

            DBControl.insertDB(updateData, true);
            DBControl.insertDB(updateData, false);

            updateData = "insert into tb_snsr_alarm_his(SINK_NODE_ID, SNSR_NODE_ID, SNSR_ID, SNSR_TYPE, SNSR_MIN, SNSR_MAX, REG_DT) VALUE("
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].SINK_NODE_ID + "," + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + "," + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[m] + ","
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[m] + "," + MinData[0] + "," + MaxData[0] + ",NOW());";

            DBControl.insertDB(updateData, true);
            DBControl.insertDB(updateData, false);

            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Set_USE[m] = 1;
            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Min[m] = Convert.ToDouble(MinData[0]);
            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Max[m] = Convert.ToDouble(MaxData[0]);
            lvSnsrUSE1.Text = "등록됨";
            SensorLabelSet();
            buttonSensorTextSet();
            MsgPopup msg = new MsgPopup();
            GCLASS.gMsgText = "알람 설정 완료";
            msg.ShowDialog();
        }

        private void button_Position_Click(object sender, EventArgs e)
        {
            position pos1 = new position();
            pos1.ShowDialog();
        }

        private Boolean checkTextAuto()
        {
            Boolean rtn = true;
            int start_year, end_year, start_mon, end_mon, start_day, end_day, start_time, end_time;
            if (lv_Start_Year.Text != "" && lv_Start_Year.Text != "-" && lv_End_Year.Text != "" && lv_End_Year.Text != "-")
            {
                start_year = Convert.ToInt32(lv_Start_Year.Text);
                end_year = Convert.ToInt32(lv_End_Year.Text);
                if (start_year > end_year)
                {
                    rtn = MessageBoxShow("년도 선택이 잘못되었습니다");
                    return rtn;
                }
            }
            else
            {
                rtn = MessageBoxShow("년도 선택이 잘못되었습니다");
                return rtn;
            }

            if (lv_Start_Month.Text != "" && lv_End_Month.Text != "" && lv_Start_Month.Text != "-" && lv_End_Month.Text != "-")
            {
                start_mon = Convert.ToInt32(lv_Start_Month.Text);
                end_mon = Convert.ToInt32(lv_End_Month.Text);
            }
            else
            {
                rtn = MessageBoxShow("월 선택이 잘못되었습니다");
                return rtn;
            }

            if (lv_Start_Day.Text != "" && lv_End_Day.Text != "" && lv_Start_Day.Text != "-" && lv_End_Day.Text != "-")
            {
                start_day = Convert.ToInt32(lv_Start_Day.Text);
                end_day = Convert.ToInt32(lv_End_Day.Text);
            }
            else
            {
                rtn = MessageBoxShow("일 선택이 잘못되었습니다");
                return rtn;
            }

            if (lv_Start_Time.Text != "" && lv_End_Time.Text != "" && lv_Start_Time.Text != "-" && lv_End_Time.Text != "-")
            {
                start_time = Convert.ToInt32(lv_Start_Time.Text);
                end_time = Convert.ToInt32(lv_End_Time.Text);
            }
            else
            {
                rtn = MessageBoxShow("시간 선택이 잘못되었습니다");
                return rtn;
            }

            DateTime stime = new DateTime(start_year, start_mon, start_day, start_time, 0, 0);
            DateTime etime = new DateTime(end_year, end_mon, end_day, end_time, 0, 0);
            DateTime ntime = DateTime.Now;

            int com = DateTime.Compare(stime, etime);

            if (com > 0)
            {
                rtn = MessageBoxShow("종료일이 시작일보다 빠릅니다");
                return rtn;
            }
            else
            {
                if (DateTime.Compare(ntime, stime) > 0)
                {
                    rtn = MessageBoxShow("시작일이 현재시간보다 느립니다");
                    return rtn;
                }
            }

            Boolean Week_Select = false;
            for (int i = 0; i < 10; i++)
            {
                if (mWeek[i])
                {
                    Week_Select = true;
                }
            }

            if (!Week_Select)
            {
                rtn = MessageBoxShow("요일을 선택하세요");
                return rtn;
            }

            if (Lv_ContTime.Text == "0")
            {
                rtn = MessageBoxShow("가동시간이 잘못되었습니다");
                return rtn;
            }

            return rtn;
        }

        public Boolean MessageBoxShow(string msgTxt)
        {
            Boolean rtn = false;
            MsgPopup msg = new MsgPopup();
            GCLASS.gMsgText = msgTxt;
            msg.ShowDialog();
            return rtn;
        }
        //*********************************************************************************************************************************************************
        private void Lv_AutoCtrl_REG_Click(object sender, EventArgs e)
        {
            if (!checkTextAuto())
                return;

            string insertAuto = "";
            string startDay = lv_Start_Year.Text + "-" + lv_Start_Month.Text + "-" + lv_Start_Day.Text;
            string endDay = lv_End_Year.Text + "-" + lv_End_Month.Text + "-" + lv_End_Day.Text;
            string week = "";

            for (int i = 1; i < 8; i++)
            {
                if (mWeek[i])
                    week += "1";
                else
                    week += "0";
            }

            if(mAutoUpdate)
                insertAuto = "update tb_auto_ctrl set START_CONTROL=" + mStartControl + ", END_CONTROL=" + GCLASS.gControlNode_Data[mContNum].Control_Val + ", START_DAY='" + startDay + "', END_DAY='" + endDay + "', SET_WEEK='" + week + "', START_TIME='" +
                    lv_Start_Time.Text + ":00:00', END_TIME='" + lv_End_Time.Text + ":00:00', UPDT_DT=NOW() where AUTO_CTRL_NO=" + GCLASS.gAutoControl_Data[mSelectAutoNo].AUTO_CTRL_NO;
            else
                insertAuto = "insert into tb_auto_ctrl(SINK_NODE_ID, CONT_NODE_ID, CONT_ID, CONT_TYPE, START_CONTROL, END_CONTROL, START_DAY, END_DAY, SET_WEEK, START_TIME, END_TIME, REG_DT) VALUE(" +
                    GCLASS.gControlNode_Data[mContNum].SINK_NODE_ID + ", " + GCLASS.gControlNode_Data[mContNum].NODE_ID + ", " + GCLASS.gControlNode_Data[mContNum].Control_ID + ", " + GCLASS.gControlNode_Data[mContNum].Control_Type + ", " + mStartControl + ", " +
                    GCLASS.gControlNode_Data[mContNum].Control_Val + ", '" + startDay + "', '" + endDay + "', '" + week + "', '" + lv_Start_Time.Text + ":00:00', '" + lv_End_Time.Text + ":00:00', NOW());";

            //DBControl.insertDB(insertAuto, true);
            DBControl.insertDB(insertAuto, false);

            DBControl.SerchAutoCtrl(GCLASS.gControlNode_Data[mContNum].SINK_NODE_ID, GCLASS.gControlNode_Data[mContNum].NODE_ID);
            REG_AutoCtrlList();
            if (mAutoUpdate)
                MessageBoxShow("자동제어 수정 완료");
            else
                MessageBoxShow("자동제어 등록 완료");
        }

        private void Lv_AutoCtrl_REG_Delete(object sender, EventArgs e)
        {
            Label lv = sender as Label;
            REG_AutoCtrlList();
            tabMain.SelectedTab = main_Auto;
            NowTimeSet();
            SelectMenuReset();
            SelectStartReset();
            sSelectWeekReset();
            ClearSelectWeek();
            Lv_AutoCtrl_REG.Text = "등록";
            mAutoUpdate = false;
            AutoCtrlType(GCLASS.gControlNode_Data[mContNum].Control_Type);
            Lv_ContTime.Text = "0";
            lv.BackColor = Color.RoyalBlue;
        }

        private void SelectClear()
        {
            for (int i = 0; i < 13; i++)
                mSelect[i] = false;
        }

        private void insertSensorList(Boolean flag1, Boolean flag2)
        {
            string tex = "";
            for (int i = 1; i < 13; i++)
            {
                if (flag1)
                    tex = "Lv_Select_";
                else
                    tex = "Lv_Select_Con_";

                System.Windows.Forms.Label sList = Controls.Find(tex + (i).ToString(), true)[0] as System.Windows.Forms.Label;
                if (flag2)
                {
                    sList.Text = SensorControl.SensorName(i);
                    if (flag1)
                    {
                        if (mSelect[i])
                            sList.BackColor = Color.RoyalBlue;
                        else
                            sList.BackColor = Color.LightCoral;
                    }
                    else
                        sList.BackColor = Color.LightCoral;
                }
                else
                {
                    sList.Text = ACTControl.ContrlName(i);
                    sList.BackColor = Color.LightCoral;
                }
            }
        }

        private void SelectList(object sender, EventArgs e)
        {
            Label sList = sender as Label;
            
            if (!mGraphLists)
            {
                mSerchSelect = 0;
                insertSensorList(true, false);
                sList.BackColor = Color.RoyalBlue;
                insertSelectList(mSerchSelect);
                return;
            }
            else
            {
                insertSensorList(true, true);
            }
            switch (sList.Name)
            {
                case "Lv_Select_1":
                    mSerchSelect = 1;
                    break;
                case "Lv_Select_2":
                    mSerchSelect = 2;
                    break;
                case "Lv_Select_3":
                    mSerchSelect = 3;
                    break;
                case "Lv_Select_4":
                    mSerchSelect = 4;
                    break;
                case "Lv_Select_5":
                    mSerchSelect = 5;
                    break;
                case "Lv_Select_6":
                    mSerchSelect = 6;
                    break;
                case "Lv_Select_7":
                    mSerchSelect = 7;
                    break;
                case "Lv_Select_8":
                    mSerchSelect = 8;
                    break;
                case "Lv_Select_9":
                    mSerchSelect = 9;
                    break;
                case "Lv_Select_10":
                    mSerchSelect = 10;
                    break;
                case "Lv_Select_11":
                    mSerchSelect = 11;
                    break;
                case "Lv_Select_12":
                    mSerchSelect = 12;
                    break;
            }
            sList.BackColor = Color.RoyalBlue;
            insertSelectList(mSerchSelect);
        }

        private void SelectListView(object sender, EventArgs e)
        {
            //SelectClear();
            Label sList = sender as Label;
            string[] sp;
            string[] spList;
            string List = "";
            Boolean adds = true;
            for (int i = 0; i < mSelectList_num; i++)
            {
                if (sList.Text == SerchDBList[i])
                {
                    adds = false;
                    SerchDBList[i] = "";
                }
                else
                    List += SerchDBList[i] + ",";
            }
            
            spList = List.Split(',');

            if (adds)
                if (mSelectList_num < 4)
                {
                    sp = sList.Text.Split('-');
                    mSelect[Convert.ToInt32(sp[2])] = true;
                    SerchDBList[mSelectList_num++] = sList.Text;
                }
            
            Lv_SerchDBList1.Text = "";
            Lv_SerchDBList2.Text = "";

            if (!adds)
            {
                mSelectList_num--;
                sp = sList.Text.Split('-');                
                mSelect[Convert.ToInt32(sp[2])] = false;
            }
            SelectClear();
            int num = 0;
            for (int i = 0; i < mSelectList_num; i++)
            {
                if (!adds)
                    SerchDBList[num] = spList[i];

                sp = SerchDBList[num].Split('-');
                mSelect[Convert.ToInt32(sp[2])] = true;

                if (num == 0)
                    Lv_SerchDBList1.Text = SerchDBList[num] + "\r";
                else if (num == 1)
                    Lv_SerchDBList2.Text += SerchDBList[num] + "\r";
                else if (num == 2)
                    Lv_SerchDBList1.Text += SerchDBList[num];
                else if (num == 3)
                    Lv_SerchDBList2.Text += SerchDBList[num];

                num++;
            }
            SerchDBList[num] = "";

            insertSelectList(mSerchSelect);
        }

        private void insertSelectList(int SelectNum)
        {
            int num = 1;
            for (int i = 0; i < GCLASS.gSnsrNodeNum; i++)
            {
                for (int j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                {
                    System.Windows.Forms.Label sList = Controls.Find("Lv_SelectList_" + (num).ToString(), true)[0] as System.Windows.Forms.Label;
                    if (GCLASS.gSensorNode_Data[i].Sensor_Type[j] == SelectNum)
                    {
                        sList.Text = SensorControl.SensorName(SelectNum) + "-" + GCLASS.gSensorNode_Data[i].NODE_ID + "-" + GCLASS.gSensorNode_Data[i].Sensor_ID[j];
                        sList.BackColor = Color.LightCoral;
                        
                        for (int h = 0; h < mSelectList_num; h++)
                            if (SerchDBList[h] == sList.Text)
                                sList.BackColor = Color.RoyalBlue;
                        
                        sList.Visible = true;
                        num++;
                    }
                }
            }

            for (int i = num; i < 9; i++)
            {
                System.Windows.Forms.Label sList = Controls.Find("Lv_SelectList_" + (i).ToString(), true)[0] as System.Windows.Forms.Label;
                sList.Visible = false;
            }
        }

        int mS_year = 0, mS_month = 0, mS_day = 0, mS_time = 0;
        private string StartSerchTime()
        {
            string sTime = "";

            if (Convert.ToInt32(LvSerch_sYear.Text) - 2016 < 0)
            {
                MessageBoxShow("년도 선택이 잘못되었습니다");
                return sTime = "NO";
            }

            if (LvSerch_sYear.Text == "-" || LvSerch_sYear.Text == "")
            {
                sTime = DateTime.Now.Year.ToString();
                mS_year = Convert.ToInt32(DateTime.Now.Year.ToString());
            }
            else if (LvSerch_sYear.Text == "0")
            {
                MessageBoxShow("년도 선택이 잘못되었습니다");
                return sTime = "NO";
            }
            else
            {
                sTime = LvSerch_sYear.Text;
                mS_year = Convert.ToInt32(LvSerch_sYear.Text);
            }

            if (LvSerch_sMonth.Text == "-" || LvSerch_sMonth.Text == "")
            {
                sTime += "-1";
                mS_month = 1;
            }
            else if (LvSerch_sMonth.Text == "0")
            {
                MessageBoxShow("월 선택이 잘못되었습니다");
                return sTime = "NO";
            }
            else
            {
                sTime += "-" + LvSerch_sMonth.Text;
                mS_month = Convert.ToInt32(LvSerch_sMonth.Text);

            }

            if (LvSerch_sDay.Text == "-" || LvSerch_sDay.Text == "")
            {
                sTime += "-1";
                mS_day = 1;
            }
            else if (LvSerch_sDay.Text == "0")
            {
                MessageBoxShow("일 선택이 잘못되었습니다");
                return sTime = "NO";
            }
            else
            {
                sTime += "-" + LvSerch_sDay.Text;
                mS_day = Convert.ToInt32(LvSerch_sDay.Text);
            }

            if (LvSerch_sTime.Text == "-" || LvSerch_sTime.Text == "")
            {
                sTime += " 00:00:00";
                mS_time = 0;
            }
            else
            {
                sTime += " " + LvSerch_sTime.Text + ":00:00";
                mS_time = Convert.ToInt32(LvSerch_sTime.Text);
            }

            return sTime;
        }

        int mE_year = 0, mE_month = 0, mE_day = 0, mE_time = 0;
        private string EndSerchTime()
        {
            int CompDay = 0;
            string eTime = "";
            DateTime lastDay = DateTime.Today.AddMonths(1).AddDays(0 - DateTime.Today.Day);

            if (Convert.ToInt32(LvSerch_eYear.Text) - 2016 < 0)
            {
                MessageBoxShow("년도 선택이 잘못되었습니다");
                return eTime = "NO";
            }

            if (LvSerch_eYear.Text == "-" || LvSerch_eYear.Text == "")
            {
                eTime = DateTime.Now.Year.ToString();
                mE_year = Convert.ToInt32(DateTime.Now.Year.ToString());
            }
            else if (LvSerch_eYear.Text == "0")
            {
                MessageBoxShow("년도 선택이 잘못되었습니다");
                return eTime = "NO";
            }
            else
            {
                eTime = LvSerch_sYear.Text;
                mE_year = Convert.ToInt32(LvSerch_sYear.Text);
            }

            if (LvSerch_eMonth.Text == "-" || LvSerch_eMonth.Text == "")
            {
                eTime += "-12";
                mE_month = 12;
            }
            else if (LvSerch_eMonth.Text == "0")
            {
                MessageBoxShow("월 선택이 잘못되었습니다");
                return eTime = "NO";
            }
            else
            {
                eTime += "-" + LvSerch_eMonth.Text;
                mE_month = Convert.ToInt32(LvSerch_eMonth.Text);
            }

            if (LvSerch_eDay.Text == "-" || LvSerch_eDay.Text == "")
            {
                eTime += "-" + lastDay.Day.ToString();
                CompDay = mE_month - Convert.ToInt32(DateTime.Now.Month.ToString()) + 1;
                lastDay = DateTime.Today.AddMonths(CompDay).AddDays(0 - DateTime.Today.Day);
                mE_day = Convert.ToInt32(lastDay.Day.ToString());
            }
            else if (LvSerch_eDay.Text == "0")
            {
                MessageBoxShow("일 선택이 잘못되었습니다");
                return eTime = "NO";
            }
            else
            {
                eTime += "-" + LvSerch_eDay.Text;
                mE_day = Convert.ToInt32(LvSerch_eDay.Text);
            }

            if (LvSerch_eTime.Text == "-" || LvSerch_eTime.Text == "")
            {
                eTime += " 23:59:59";
                mE_time = 23;
            }
            else
            {
                eTime += " " + LvSerch_eTime.Text + ":00:00";
                mE_time = Convert.ToInt32(LvSerch_eTime.Text);
            }

            return eTime;
        }

        private void SerchDataRange()
        {
            if (Lv_SerchDBList1.Text == "")
            {
                MessageBoxShow("검색 항목을 선택하세요");
                return;
            }

            string start = StartSerchTime();
            string end = EndSerchTime();

            if (start == "NO")
                return;
            if (end == "NO")
                return;

            string[] selectSensor;
            int max = 0;
            int range = 0;

            DateTime stime = new DateTime(mS_year, mS_month, mS_day, mS_time, 0, 0);
            DateTime etime = new DateTime(mE_year, mE_month, mE_day, mE_time, 59, 59);

            int com = DateTime.Compare(stime, etime);
            if (com > 0)
            {
                MessageBoxShow("검색 시작일이 종료일보다 빠릅니다");
                return;
            }

            range = SensorControl.CompareData(mS_year, mE_year, mE_month, mS_month, mS_day, mE_day, mS_time, mE_time);

            if (range == 0)
                return;

            if (mSelect[1])
                setChart(1);
            if (mSelect[2])
                setChart(2);
            if (mSelect[3])
                setChart(3);

            for (int i = 0; i < mSelectList_num; i++)
            {
                selectSensor = SerchDBList[i].Split('-');
                
                if(range < CONST.MSG.DB_SERCH_MINUTE10)
                    max = DBControl.SerchRcd_Hour(Convert.ToInt32(selectSensor[1]), Convert.ToInt32(selectSensor[2]), start, end, range);
                else
                    max = DBControl.SerchRcd_Minute(Convert.ToInt32(selectSensor[1]), Convert.ToInt32(selectSensor[2]), start, end, range);

                drawGraph(i, max, selectSensor[0]);
            }

            Lv_Serch_Date.Text = mS_year + "년 " + mS_month + "월 " + mS_day + "일 " + mS_time + "시" + "  ~  ";
            Lv_Serch_Date.Text += mE_year + "년 " + mE_month + "월 " + mE_day + "일 " + mE_time + "시";
            showGraph(true);
        }

        private void drawGraph(int num, int max, string txt)
        {
            double avg = 0;
            int n = 0;

            if (max > 15 && max < 18)
                n = 4;
            else if (max >= 18 && max < 22)
                n = 3;
            else if (max >= 22 && max <= 26)
                n = 2;
            
            for (int i = 0; i < max; i++)
            {
                if (n != 0)
                {
                    if (i % n != 0)
                    {
                        chart1.Series[num].Points.AddXY(GCLASS.gGraphDataTime[i], GCLASS.gGraphData[i].ToString("N1"));
                    }
                }
                else
                {
                    chart1.Series[num].Points.AddXY(GCLASS.gGraphDataTime[i], GCLASS.gGraphData[i].ToString("N1"));
                }
            }

            if (num == 0)
            {
                chart1.Series[num].Color = Color.Red;
                chart1.Series[num].LegendText = txt;
                chart1.Series[num].IsVisibleInLegend = true;
            }
            else if (num == 1)
            {
                chart1.Series[num].Color = Color.Blue;
                chart1.Series[num].LegendText = txt;
                chart1.Series[num].IsVisibleInLegend = true;
            }
            else if (num == 2)
            {
                chart1.Series[num].Color = Color.Green;
                chart1.Series[num].LegendText = txt;
                chart1.Series[num].IsVisibleInLegend = true;
            }
            else if (num == 3)
            {
                chart1.Series[num].Color = Color.Purple;
                chart1.Series[num].LegendText = txt;
                chart1.Series[num].IsVisibleInLegend = true;
            }
            else if (num == 4)
            {
                chart1.Series[num].Color = Color.Gray;
                chart1.Series[num].LegendText = txt;
                chart1.Series[num].IsVisibleInLegend = true;
            }
        }

        private void insertTimer_Tick(object sender, EventArgs e)
        {
            int num = Convert.ToInt32(System.DateTime.Now.Minute) % 10;
            //int num = 0;
            string inserts;
            if(GCLASS.gInsertDBData)
                if (num == 0)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        if (GCLASS.gSensorNode_Data[i].NODE_STATE == 1)
                        {
                            for (int j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                            {
                                inserts = "INSERT INTO tb_snsr_rcd(SINK_NODE_ID,SNSR_NODE_ID,SNSR_ID ,SNSR_TYPE, SNSR_DATA , REG_DT) VALUE("
                                        + GCLASS.gSensorNode_Data[i].SINK_NODE_ID + "," + GCLASS.gSensorNode_Data[i].NODE_ID + "," + GCLASS.gSensorNode_Data[i].Sensor_ID[j]
                                        + "," + GCLASS.gSensorNode_Data[i].Sensor_Type[j] + "," + GCLASS.gSensorNode_Data[i].Sensor_Value[j] + ", NOW());";
                                DBControl.insertDB(inserts, true);      //서버에 데이터 저장
                                DBControl.insertDB(inserts, false);     //로컬 DB에 데이터 저장
                            }
                        }
                    }
                    GCLASS.gInsertDBData = false;
                }
        }

        private void Lv_AutoCtrl_Delete_Click(object sender, EventArgs e)
        {
            string delete = "delete from tb_auto_ctrl where AUTO_CTRL_NO=" + GCLASS.gAutoControl_Data[mSelectAutoNo].AUTO_CTRL_NO;

            DBControl.insertDB(delete, false);
            
            DBControl.SerchAutoCtrl(GCLASS.gControlNode_Data[mContNum].SINK_NODE_ID, GCLASS.gControlNode_Data[mContNum].NODE_ID);
            REG_AutoCtrlList();

            NowTimeSet();
            SelectMenuReset();
            SelectStartReset();
            sSelectWeekReset();
            ClearSelectWeek();
            Lv_AutoCtrl_REG.Text = "등록";
            mAutoUpdate = false;
            AutoCtrlType(GCLASS.gControlNode_Data[mContNum].Control_Type);
            Lv_ContTime.Text = "0";
        }

        private void showGraph(Boolean flag)
        {
            if (flag)
            {
                Pl_Graph.Location = new Point(12, 17);
                Pl_Graph.Width = 1000;
                Pl_Graph.Height = 500;
                Pl_Graph.Visible = true;
                Pl_statis.Visible = false;
            }
            else
            {
                Pl_statis.Location = new Point(12, 17);
                Pl_statis.Width = 1000;
                Pl_statis.Height = 500;
                Pl_statis.Visible = true;
                Pl_Graph.Visible = false;
            }
        }

        private void lv_SerchGraph_Click(object sender, EventArgs e)
        {
            SerchDataRange();
        }

        private void Lv_Sensor_REG_Click(object sender, EventArgs e)
        {
            insertSensorList(false, true);
            Lv_REG_Text.Text = "센서명";
            Lv_Sensor_REG.Image = Properties.Resources.신규등록_센서장치선택;
            Lv_Control_REG.Image = null;

            if (mNodeREG == CONST.MSG.CONT_NODE_REG)
            {
                mNodeREG = CONST.MSG.SNSR_NODE_REG;
                Lv_node2.Text = "센서노드";
                Lv_act2.Text = "-";
                mNodeREG_Cnt = 0;
                mActREG_Type = new string[3];
            }
            else if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
            {
                Lv_act2.Text = "-";
                mNodeREG_Cnt = 0;
                mActREG_Type = new string[3];
            }
        }

        private void Lv_Control_REG_Click(object sender, EventArgs e)
        {
            insertSensorList(false, false);
            Lv_REG_Text.Text = "장치명";
            Lv_Sensor_REG.Image = null;
            Lv_Control_REG.Image = Properties.Resources.신규등록_장치선택;

            if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
            {
                mNodeREG = CONST.MSG.CONT_NODE_REG;
                Lv_node2.Text = "제어노드";
                Lv_act2.Text = "-";
                mNodeREG_Cnt = 0;
                mActREG_Type = new string[3];
            }
            else if (mNodeREG == CONST.MSG.CONT_NODE_REG)
            {
                Lv_act2.Text = "-";
                mNodeREG_Cnt = 0;
                mActREG_Type = new string[3];
            }
        }

        private void kamForm_Gradient(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            LinearGradientMode lgMode = LinearGradientMode.Horizontal;
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                SetBackgroundColor(1), SetBackgroundColor(0), lgMode);
            g.FillRectangle(brush, this.ClientRectangle);
        }

        private void ClearLvKma()
        {
            for (int i = 0; i < this.lvKma.Items.Count; i++)
            {
                for (int j = 0; j < this.lvKma.Items[i].SubItems.Count; j++)
                    this.lvKma.Items[i].SubItems[j].Text = "";
            }
        }

        private void ShowKmaList()
        {
            int itemIdx = 0, subItemIdx = 0;
            int first = 0;
            double ws = 0.0;

            DateTime time = DateTime.Now;

            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "0")
                {
                    if (first == 0)
                    {
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "오늘(" + time.Month.ToString() + "월 " + time.Day.ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍";
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
                else if (XMLCLASS.dayList[i].InnerText == "1")
                {
                    if (first == 1)
                    {
                        subItemIdx = 0;
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "내일(" + time.Month.ToString() + "월 " + (time.Day + 1).ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시"; ;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍"; ;
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
                else if (XMLCLASS.dayList[i].InnerText == "2")
                {
                    if (first == 2)
                    {
                        subItemIdx = 0;
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "모레(" + time.Month.ToString() + "월 " + (time.Day + 2).ToString() + "일)";
                        first++;
                    }
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.hourList[i].InnerText + "시"; ;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.weatherList[i].InnerText;
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMaxList[i].InnerText) > 100.0 || double.Parse(XMLCLASS.tempMaxList[i].InnerText) < -100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMaxList[i].InnerText + " ℃";

                    if (double.Parse(XMLCLASS.tempMinList[i].InnerText) < -100.0 || double.Parse(XMLCLASS.tempMinList[i].InnerText) > 100.0)
                        this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = "-";
                    else this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.tempMinList[i].InnerText + " ℃";

                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.rainList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.humiList[i].InnerText + " %";
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = XMLCLASS.wdList[i].InnerText + "풍";
                    ws = double.Parse(XMLCLASS.wsList[i].InnerText);
                    this.lvKma.Items[itemIdx].SubItems[subItemIdx++].Text = String.Format("{0:0.0} m/s", ws);  //XMLCLASS.wsList[i].InnerText;
                    itemIdx++;
                    subItemIdx = 1;
                }
            }
        }

        private Color SetBackgroundColor(int gradient)
        {
            if (gradient == 0)
                return Color.FromArgb(7, 17, 29);
            else return Color.FromArgb(39, 90, 159);

        }

        private void lv_WeatherText_Click(object sender, EventArgs e)
        {
            if (!mWeatListView)
            {
                ClearLvKma();
                ShowKmaList();
                tabMain.SelectedTab = main_Manage;
                mWeatListView = true;
            }
            else
            {
                tabMain.SelectedTab = main_Status;
                mWeatListView = false;
            }
        }

        private void Lv_DB_REG_Click(object sender, EventArgs e)
        {
            string reg = "";
            int posNum = 0;
            if (mNodeREG != 0)
            {
                if (mNodeREG_Cnt == 0)
                {
                    MessageBoxShow("등록할 센서,장비를 선택하세요");
                    return;
                }
                if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
                {
                    if (Lv_Snode_Add.Text == "0")
                    {
                        MessageBoxShow("센서노드는 6개까지 등록 가능합니다");
                        return;
                    }
                }
                else
                {
                    if (Lv_Cnode_Add.Text == "0")
                    {
                        MessageBoxShow("제어노드는 3개까지 등록 가능합니다");
                        return;
                    }
                }
                if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
                {
                    reg = "insert into tb_snsr_node values(" + mNodeREG + ", " + mNodeREG_ID + ", 2, 'FLYUP', " + mNodeREG_Cnt + ", NOW());";
                    DBControl.insertDB(reg, true);
                    DBControl.insertDB(reg, false);
                    for (int i = 0; i < mNodeREG_Cnt; i++)
                    {
                        reg = "insert into tb_snsr values(" + mNodeREG + ", " + mNodeREG_ID + ", " + (i + 1) + ", " + mActREG_Type[i] + ", 1, 0, 0, 0, 0, NOW(), NOW());";
                        DBControl.insertDB(reg, true);
                        DBControl.insertDB(reg, false);
                    }
                }
                else
                {
                    reg = "insert into tb_cont_node values(" + mNodeREG + ", " + mNodeREG_ID + ", 2, 'FLYUP', " + mNodeREG_Cnt + ", NOW());";
                    DBControl.insertDB(reg, false);
                    DBControl.insertDB(reg, true);
                    reg = "insert into tb_cont values(" + mNodeREG + ", " + mNodeREG_ID + ", 1," + mActREG_Type[1] + ",0 , NOW());";
                    DBControl.insertDB(reg, false);
                    DBControl.insertDB(reg, true);
                }
                DBControl.SensorDataSet();

                if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
                {
                    posNum = SensorControl.SensorNodePoint(mNodeREG_ID);
                    TCPControl.Send_Insert_Request_S(mNodeREG, posNum - 1);
                }
                else
                {
                    TCPControlCnode.Send_Insert_Request_C(mNodeREG, mNodeREG_ID);
                }
                PositionSet();

                if (mNodeREG == CONST.MSG.SNSR_NODE_REG)
                    buttonSensorTextSet();
                else
                    buttonControlTextSet();

                Lv_Snode_Add.Text = "" + (CONST.MSG.MAX_SNSRNODE - GCLASS.gInSnsrNodeNum);
                Lv_Cnode_Add.Text = "" + (CONST.MSG.MAX_CONTNODE - GCLASS.gContNodeNum);
                MessageBoxShow("등록 완료");
            }
            else
                return;
        }

        private void Lv_Cnode_Del_Click(object sender, EventArgs e)
        {
            string delete = "";
            GCLASS.gDeleteSelect = false;
            
            if (GCLASS.gNodeDelete == 0)
                return;

            NodeDelete delform = new NodeDelete();
            delform.ShowDialog();

            if (GCLASS.gDeleteSelect)
            {
                if (GCLASS.gNodeDelete == CONST.MSG.SNSR_NODE_REG)
                {
                    delete = "delete from tb_snsr where SNSR_NODE_ID=" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + ";";
                    DBControl.insertDB(delete, true);
                    DBControl.insertDB(delete, false);
                    delete = "delete from tb_snsr_node where SNSR_NODE_ID=" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + ";";
                    DBControl.insertDB(delete, true);
                    DBControl.insertDB(delete, false);
                    TCPControl.Send_Delete_Request_S(GCLASS.gSensorNode_Data[mSelectSensor - 1].SINK_NODE_ID, GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID);
                }
                else
                {
                    delete = "delete from tb_cont where CONT_NODE_ID=" + GCLASS.gControlNode_Data[mContNum].NODE_ID + ";";
                    DBControl.insertDB(delete, true);
                    DBControl.insertDB(delete, false);
                    delete = "delete from tb_cont_node where CONT_NODE_ID=" + GCLASS.gControlNode_Data[mContNum].NODE_ID + ";";
                    DBControl.insertDB(delete, true);
                    DBControl.insertDB(delete, false);
                    TCPControlCnode.Send_Delete_Request_C(GCLASS.gControlNode_Data[mContNum].SINK_NODE_ID, GCLASS.gControlNode_Data[mContNum].NODE_ID);
                }

                DBControl.SensorDataSet();
                PositionSet();
                Lv_act2.Text = "-";
                Lv_delete_2.Text = "-";
                tabMain.SelectedTab = main_Reg;
                tabMenu.SelectedTab = m_Reg;

                if (GCLASS.gNodeDelete == CONST.MSG.SNSR_NODE_REG)
                    buttonSensorTextSet();
                else
                    buttonControlTextSet();
                
                Lv_Snode_Add.Text = "" + (CONST.MSG.MAX_SNSRNODE - GCLASS.gInSnsrNodeNum);
                Lv_Cnode_Add.Text = "" + (CONST.MSG.MAX_CONTNODE - GCLASS.gContNodeNum);
            }
        }

        private void Lv_Serch_Date_Click(object sender, EventArgs e)
        {
            showGraph(false);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTimer.ClearNowweather();
            DateTimer.InsertNowweather();
            label_Cont.Visible = false;
            timer1.Stop();
        }

        private void Lv_GraphSensor_Click(object sender, EventArgs e)
        {
            insertSensorList(true, true);
            mGraphLists = true;
            Lv_GraphSensor.Image = Properties.Resources.신규등록_센서장치선택;
            Lv_GraphContrl.Image = null ;
            Lv_GraphText.Text = "센서명";
            Lv_GraphText2.Text = "등록된 센서";
        }

        private void Lv_GraphContrl_Click(object sender, EventArgs e)
        {
            insertSensorList(true, false);
            insertSelectList(0);
            mGraphLists = false;
            Lv_GraphSensor.Image = null;
            Lv_GraphContrl.Image = Properties.Resources.신규등록_장치선택;
            Lv_GraphText.Text = "장치명";
            Lv_GraphText2.Text = "등록된 장비";
        }

        private void timeNetworkChevk_Tick(object sender, EventArgs e)
        {
            DateTimer.NetworkCheck();

            if (GCLASS.gNetworkState)
                lvNetworkCheck.Text = "네트워트 연결상태 정상";
            else
                lvNetworkCheck.Text = "네트워트 연결상태 불량";

            DBControl.insertDB("insert into tb_test(STATE,REG_DT) value(1,NOW());", true);
            DBControl.insertDB("insert into tb_test(STATE,REG_DT) value(1,NOW());", false);

            DBControl.SerchServerCheck();
        }

    }
}
