using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Farming
{
    public partial class MainForm : Form
    {
        Boolean WeatherView = true;
        int SetMin = 0;
        int select_SnsrID = 0;
        private int mCurrLvTextLabel = 0;
        private int mSelectSensor = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void houseBtnBorderStyle()
        {
            try
            {
                int btnNo = 6, i;
                Button btn1, btn2;

                for (i = 0; i < btnNo; i++)
                {
                    btn1 = Controls.Find("btnSenText" + (i + 1).ToString(), true)[0] as Button;
                    btn2 = Controls.Find("btn_SensorVal" + (i + 1).ToString(), true)[0] as Button;

                    btn1.FlatAppearance.BorderColor = Color.White;
                    btn1.FlatAppearance.BorderSize = GCLASS.gBorderSize;
                    btn2.FlatAppearance.BorderColor = Color.White;
                    btn2.FlatAppearance.BorderSize = GCLASS.gBorderSize;
                }

                btnNo = 3;
                for (i = 0; i < btnNo; i++)
                {
                    btn1 = Controls.Find("btnIOText" + (i + 1).ToString(), true)[0] as Button;
                    btn2 = Controls.Find("btnIOVal" + (i + 1).ToString(), true)[0] as Button;

                    btn1.FlatAppearance.BorderColor = Color.White;
                    btn1.FlatAppearance.BorderSize = GCLASS.gBorderSize;
                    btn2.FlatAppearance.BorderColor = Color.White;
                    btn2.FlatAppearance.BorderSize = GCLASS.gBorderSize;
                }

                this.button_Oper.FlatAppearance.BorderColor = Color.White;
                this.button_Oper.FlatAppearance.BorderSize = GCLASS.gBorderSize;

                this.button_Control.FlatAppearance.BorderColor = Color.White;
                this.button_Control.FlatAppearance.BorderSize = GCLASS.gBorderSize;

                this.button_Position.FlatAppearance.BorderColor = Color.White;
                this.button_Position.FlatAppearance.BorderSize = GCLASS.gBorderSize;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void DoubleBuffer()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            houseBtnBorderStyle();
            OutWeatherVisible(WeatherView , 1);
            DBControl.DBopen();
            DBControl.SensorDataSet();
            GetWeather();
            WeatherLabelSet();
            SetTimeLabelText();
            DoubleBuffer();
            buttonSensorTextSet();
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

        private void GetWeather()
        {
            DateTimer.GetWeatherData();
            WeatherLabelSet();

            int nowNum = Convert.ToInt32(XMLCLASS.hourList[0].InnerText) + System.DateTime.Now.Day;
            int countNum = DBControl.WeatherCnt();
            /*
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
             */ 
        }

        private void WeatherLabelSet()
        {
            double ws = 0.0;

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

            int num = 2, alarmCnt = 0;
            lvSnsrVal1.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
            string alarmDate = "";

            for (int i = 0; i < GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_NUM; i++)
            {
                System.Windows.Forms.Label lvText1 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvTextval1 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvText2 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvTextval2 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);

                lvText1.Visible = true;     lvTextval1.Visible = true;
                lvText2.Visible = true;     lvTextval2.Visible = true;
                lvText2.Height = 41;        lvTextval2.Height = 41;

                lvText1.Text = "센서타입" + (i + 1) + "번";
                lvTextval1.Text = SensorControl.SensorName(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
                lvText2.Text = "센서값" + (i + 1) + "번";

                if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Set_USE[i] == 1)
                {
                    alarmCnt += alarmBtnSet(lvTextval2, GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_State[i]);
                    alarmDate = GCLASS.gSensorNode_Data[mSelectSensor - 1].REG_Date[i];
                }
                else
                {
                    lvTextval2.ForeColor = Color.White;
                    lvTextval2.BackColor = Color.Transparent;
                }
                lvTextval2.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Value[i].ToString("N1") + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[i]);
            }

            if (alarmCnt != 0)
            {
                System.Windows.Forms.Label alText1 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alTextval1 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alText2 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alTextval2 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);

                alText1.Visible = true; alTextval1.Visible = true;
                alText2.Visible = true; alTextval2.Visible = true;
                alText2.Height = 70;   alTextval2.Height = 70;

                alText1.Text = "알람발생시간";
                alTextval1.Text = alarmDate;

                alText2.Text = "알람발생시간";
                alTextval2.Text = "센서노드 1번 문제";
            }

            for (int j = num; j < 10; j++)
            {
                System.Windows.Forms.Label lvText1 = (Controls.Find("lvSnsrText" + (num).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label lvTextval1 = (Controls.Find("lvSnsrVal" + (num++).ToString(), true)[0] as System.Windows.Forms.Label);
                lvText1.Visible = false;
                lvTextval1.Visible = false;
            }
        }

        private void weatherTimer_Tick(object sender, EventArgs e)
        {
            GetWeather();
        }

        private void lvText_TimeDayClear()
        {
            this.label_Weather_Time1.Text = "";
            this.label_Weather_Time2.Text = "";
            this.label_Weather_Time3.Text = "";
        }

        private void lvTextTimeColor()
        {
            this.label_Weather_Time2.BackColor = Color.White;
            this.label_Weather_Time2.ForeColor = Color.Black;

            this.label_day0.BackColor = Color.White;
            this.label_day0.ForeColor = Color.Black;
        }

        private void lvTextdayColor(int day)
        {
            for (int i = 0; i < 3; i++)
            {
                System.Windows.Forms.Label lv = (Controls.Find("label_day" + i.ToString(), true)[0] as System.Windows.Forms.Label);
                if (i == day)
                {
                    lv.BackColor = Color.White;
                    lv.ForeColor = Color.Black;
                }
                else
                {
                    lv.BackColor = Color.Transparent;
                    lv.ForeColor = Color.White;
                }
            }
        }

        private void SetTimeLabelText()
        {
            int labelIdx = 0, labelCount = 0;
            int idx = 0;

            lvText_TimeDayClear();
            if (mCurrLvTextLabel == 0)
            {
                labelIdx = 1;
                labelCount = 3;
            }
            else if (mCurrLvTextLabel == XMLCLASS.dayList.Count - 1)
            {
                labelIdx = 0;
                labelCount = 2;
            }
            else
            {
                labelIdx = 0;
                labelCount = 3;
            }
            lvTextTimeColor();

            if (mCurrLvTextLabel > 0)
                idx = mCurrLvTextLabel - 1;
            else mCurrLvTextLabel = 0;

            for (int i = labelIdx; i < labelCount; i++)
            {
                System.Windows.Forms.Label lv = (Controls.Find("label_Weather_Time" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                if (i == 1)
                {
                    if (XMLCLASS.dayList[idx].InnerText == "0")
                        lvTextdayColor(0);
                    else if (XMLCLASS.dayList[idx].InnerText == "1")
                        lvTextdayColor(1);
                    else lvTextdayColor(2);
                }
                lv.Text = XMLCLASS.hourList[idx++].InnerText + "시";
            }
        }

        private void label_Weather_Time1_Click(object sender, EventArgs e)
        {
            if (mCurrLvTextLabel > 0)
                mCurrLvTextLabel -= 1;
            SetTimeLabelText();
            WeatherLabelSet();
        }

        private void label_Weather_Time3_Click(object sender, EventArgs e)
        {
            if (mCurrLvTextLabel < XMLCLASS.dayList.Count - 1)
                mCurrLvTextLabel += 1;
            SetTimeLabelText();
            WeatherLabelSet();
        }

        private void label_Today_Click(object sender, EventArgs e)
        {
            mCurrLvTextLabel = 0;
            SetTimeLabelText();
            WeatherLabelSet();
        }

        private void label_Tommorrow_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "1")
                {
                    mCurrLvTextLabel = i;
                    break;
                }
            }
            SetTimeLabelText();
            WeatherLabelSet();
        }

        private void label_ThreeDay_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < XMLCLASS.dayList.Count; i++)
            {
                if (XMLCLASS.dayList[i].InnerText == "2")
                {
                    mCurrLvTextLabel = i;
                    break;
                }
            }
            SetTimeLabelText();
            WeatherLabelSet();
        }

        private void houseBtnClear()
        {
            int btnNo = 6, i;
            Button btn1, btn2;
            label_SensorTxt.Text = "-";
            lvSnsrMIN.Text = "-";
            lvSnsrMAX.Text = "-";
            lvSnsrUSE.Text = "사용안함";
            for (i = 0; i < btnNo; i++)
            {
                btn1 = Controls.Find("btnSenText" + (i + 1).ToString(), true)[0] as Button;
                btn2 = Controls.Find("btn_SensorVal" + (i + 1).ToString(), true)[0] as Button;
                btn1.BackColor = Color.Transparent;
                btn1.ForeColor = Color.White;
                btn2.BackColor = Color.Transparent;
                btn2.ForeColor = Color.White;
            }

            btnNo = 3;
            for (i = 0; i < btnNo; i++)
            {
                btn1 = Controls.Find("btnIOText" + (i + 1).ToString(), true)[0] as Button;
                btn2 = Controls.Find("btnIOVal" + (i + 1).ToString(), true)[0] as Button;
                btn1.BackColor = Color.Transparent;
                btn1.ForeColor = Color.White;
                btn2.BackColor = Color.Transparent;
                btn2.ForeColor = Color.White;
            }
        }

        private void label_Weather_Click(object sender, EventArgs e)
        {
            WeatherExp Wep = new WeatherExp();
            Wep.ShowDialog();
        }

        private void OutWeatherVisible(bool flag, int lvText)
        {
            this.lbText7.Visible = flag;
            this.lbText8.Visible = flag;
            this.lbVal7.Visible = flag;
            this.lbVal8.Visible = flag;
            this.panel_TimeDay.Visible = flag;

            if (lvText == 1)
            {
                lbText1.Text = "날씨";
                lbText2.Text = "기온";
                lbText3.Text = "최저온도";
                lbText4.Text = "최고온도";
                lbText5.Text = "강수확률";
                lbText6.Text = "습도";
                lbText7.Text = "풍향";
                lbText8.Text = "풍속";
            }
            else if (lvText == 2)
            {
                lbText1.Text = "온도";
                lbText2.Text = "습도";
                lbText3.Text = "강우";
                lbText4.Text = "광량";
                lbText5.Text = "풍향";
                lbText6.Text = "풍속";
            }
            else if (lvText == 3)
            {
                lbText1.Text = "노드번호";
                lbText2.Text = "위치번호";
                lbText3.Text = "센서타입";
                lbText4.Text = "센서값";
                lbText5.Text = "등록일자";
                lbText6.Text = "알람";
            }
        }

        private void label_OutSensot_Click(object sender, EventArgs e)
        {
            if (WeatherView)
            {
                houseBtnClear();
                buttonSensorTextSet();
                WeatherView = false;
                label_OutSensot.Text = "실외센서 정보";
                OutWeatherVisible(WeatherView, 2);
                tabControl.SelectedTab = tabPage1;
                mSelectSensor = 0;
            }
            else
            {
                houseBtnClear();
                buttonSensorTextSet();
                WeatherView = true;
                WeatherLabelSet();
                label_OutSensot.Text = "기상 정보";
                OutWeatherVisible(WeatherView, 1);
                tabControl.SelectedTab = tabPage1;
                mSelectSensor = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
            DBControl.DBconn.Close();
        }

        private void buttonSensorTextSet()
        {
            bool alarmColor = false;
            for (int i = 0; i < 6 ; i++)
            {
                System.Windows.Forms.Button btnText = (Controls.Find("btnSenText" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Button);
                System.Windows.Forms.Button btnValue = (Controls.Find("btn_SensorVal" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Button);
                btnText.Text = "";
                btnValue.Text = "";
                if (GCLASS.gSensorNode_Data[i].NODE_NUM != 0)
                {
                    if (GCLASS.gSensorNode_Data[i].NODE_ID != 0)
                    {
                        for (int j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                        {
                            btnText.Text += SensorControl.SensorName(GCLASS.gSensorNode_Data[i].Sensor_Type[j]) + "\n\r";
                            if(GCLASS.gSensorNode_Data[i].Sensor_Type[j] == 3 || GCLASS.gSensorNode_Data[i].Sensor_Type[j] == 7)
                                btnValue.Text += GCLASS.gSensorNode_Data[i].Sensor_Value[j] + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[i].Sensor_Type[j]);
                            else
                                btnValue.Text += GCLASS.gSensorNode_Data[i].Sensor_Value[j].ToString("N1") + SensorControl.SensorUnit(GCLASS.gSensorNode_Data[i].Sensor_Type[j]);

                            if (j + 1 != GCLASS.gSensorNode_Data[i].NODE_NUM)
                                btnValue.Text += "\n\r";

                            if(!alarmColor)
                                if (GCLASS.gSensorNode_Data[i].Sensor_Set_USE[j] == 1)
                                {
                                    if (GCLASS.gSensorNode_Data[i].Sensor_State[j] == CONST.MSG.ALARM_NARMAL || GCLASS.gSensorNode_Data[i].Sensor_State[j] == CONST.MSG.ALARM_MIN_NARMAL || GCLASS.gSensorNode_Data[i].Sensor_State[j] == CONST.MSG.ALARM_MAX_NARMAL)
                                    {
                                        if (mSelectSensor == i + 1)
                                        {
                                            btnText.BackColor = Color.White; btnValue.BackColor = Color.White;
                                        }
                                        else
                                        {
                                            btnText.BackColor = Color.Transparent; btnValue.BackColor = Color.Transparent;
                                        }
                                    }
                                    else
                                    {
                                        btnText.BackColor = Color.Red; btnValue.BackColor = Color.Red;
                                        alarmColor = true;
                                    }
                                }
                        }

                        btnText.Text += "" + GCLASS.gSensorNode_Data[i].NODE_ID;

                        if (GCLASS.gSensorNode_Data[i].NODE_STATE == 2)
                        {
                            btnText.BackColor = Color.RosyBrown; btnValue.BackColor = Color.RosyBrown;
                        }
                    }
                }
                else
                {
                    btnValue.Visible = false;
                    btnText.Visible = false;
                }
            }
        }

        private void btnSenIO_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            houseBtnClear();
            lvSenvalClear();

            switch (btn.Name)
            {
                case "btnSenText1":
                case "btn_SensorVal1":
                    this.btnSenText1.BackColor = Color.White; this.btnSenText1.ForeColor = Color.Black;
                    this.btn_SensorVal1.BackColor = Color.White; this.btn_SensorVal1.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 1;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnSenText2":
                case "btn_SensorVal2":
                    this.btnSenText2.BackColor = Color.White; this.btnSenText2.ForeColor = Color.Black;
                    this.btn_SensorVal2.BackColor = Color.White; this.btn_SensorVal2.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 2;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnSenText3":
                case "btn_SensorVal3":
                    this.btnSenText3.BackColor = Color.White; this.btnSenText3.ForeColor = Color.Black;
                    this.btn_SensorVal3.BackColor = Color.White; this.btn_SensorVal3.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 3;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnSenText4":
                case "btn_SensorVal4":
                    this.btnSenText4.BackColor = Color.White; this.btnSenText4.ForeColor = Color.Black;
                    this.btn_SensorVal4.BackColor = Color.White; this.btn_SensorVal4.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 4;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnSenText5":
                case "btn_SensorVal5":
                    this.btnSenText5.BackColor = Color.White; this.btnSenText5.ForeColor = Color.Black;
                    this.btn_SensorVal5.BackColor = Color.White; this.btn_SensorVal5.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 5;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnSenText6":
                case "btn_SensorVal6":
                    this.btnSenText6.BackColor = Color.White; this.btnSenText6.ForeColor = Color.Black;
                    this.btn_SensorVal6.BackColor = Color.White; this.btn_SensorVal6.ForeColor = Color.Black;
                    SensorSet.setData = CONST.MSG.SENSOR_MIN_SELECT;
                    mSelectSensor = 6;
                    label_OutSensot.Text = "센서노드" + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID.ToString();
                    WeatherView = false;
                    tabControl.SelectedTab = tabPage2;
                    break;

                case "btnIOText1":
                case "btnIOVal1":
                    this.btnIOText1.BackColor = Color.White; this.btnIOText1.ForeColor = Color.Black;
                    this.btnIOVal1.BackColor = Color.White; this.btnIOVal1.ForeColor = Color.Black;
                    SensorSet.setData = 0;
                    break;

                case "btnIOText2":
                case "btnIOVal2":
                    this.btnIOText2.BackColor = Color.White; this.btnIOText2.ForeColor = Color.Black;
                    this.btnIOVal2.BackColor = Color.White; this.btnIOVal2.ForeColor = Color.Black;
                    SensorSet.setData = 0;
                    break;

                case "btnIOText3":
                case "btnIOVal3":
                    this.btnIOText3.BackColor = Color.White; this.btnIOText3.ForeColor = Color.Black;
                    this.btnIOVal3.BackColor = Color.White; this.btnIOVal3.ForeColor = Color.Black;
                    SensorSet.setData = 0;
                    break;
            }

            OutWeatherVisible(WeatherView, 3);
            SensorLabelSet();
            buttonSensorTextSet();

            this.lvSnsrText2.BackColor = Color.White; this.lvSnsrText2.ForeColor = Color.Black;
            this.lvSnsrVal2.BackColor = Color.White; this.lvSnsrVal2.ForeColor = Color.Black;
            label_SensorTxt.Text = lvSnsrVal2.Text;
            select_SnsrID = 1;

            lvMinMaxSet();
        }

        private void button_Oper_Click(object sender, EventArgs e)
        {
            SensorSet f3 = new SensorSet();
            if (SensorSet.setData != 0)
                f3.ShowDialog();
            else
                MessageBox.Show("센서, 장비를 선택하세요");
        }

        private void networkTimer_Tick(object sender, EventArgs e)
        {
            //lvDB_Cnt.Text = "DB 검색중";
            //lvDB_Cnt.ForeColor = Color.Red;

            buffering buff = new buffering();
            buff.Show();

            DBControl.SensorDataSet();
            buttonSensorTextSet();
            SensorLabelSet();

            buff.Close();
            //lvDB_Cnt.Text = "DB 검색완료";
        }

        private void label26_Click(object sender, EventArgs e)
        {
            KmaDataForm kma = new KmaDataForm();
            kma.Show();
        }

        private void lvSenvalClear()
        {
            Label btn1, btn2;
            for (int i = 0; i < 9; i++)
            {
                btn1 = Controls.Find("lvSnsrText" + (i + 1).ToString(), true)[0] as Label;
                btn2 = Controls.Find("lvSnsrVal" + (i + 1).ToString(), true)[0] as Label;
                btn1.BackColor = Color.Transparent;
                btn1.ForeColor = Color.White;
                btn2.BackColor = Color.Transparent;
                btn2.ForeColor = Color.White;
            }
            lvSnsrMIN.ForeColor = Color.White;
            lvSnsrMAX.ForeColor = Color.White;
        }

        private void lvSenVal_Click(object sender, EventArgs e)
        {
            Label lv = sender as Label;
            lvSenvalClear();

            switch (lv.Name)
            {
                case "lvSnsrText2":
                case "lvSnsrVal2":
                    this.lvSnsrText2.BackColor = Color.White; this.lvSnsrText2.ForeColor = Color.Black;
                    this.lvSnsrVal2.BackColor = Color.White; this.lvSnsrVal2.ForeColor = Color.Black;
                    label_SensorTxt.Text = lvSnsrVal2.Text;
                    select_SnsrID = 1;
                    break;

                case "lvSnsrText4":
                case "lvSnsrVal4":
                    this.lvSnsrText4.BackColor = Color.White; this.lvSnsrText4.ForeColor = Color.Black;
                    this.lvSnsrVal4.BackColor = Color.White; this.lvSnsrVal4.ForeColor = Color.Black;
                    label_SensorTxt.Text = lvSnsrVal4.Text;
                    select_SnsrID = 2;
                    break;

                case "lvSnsrText6":
                case "lvSnsrVal6":
                    this.lvSnsrText6.BackColor = Color.White; this.lvSnsrText6.ForeColor = Color.Black;
                    this.lvSnsrVal6.BackColor = Color.White; this.lvSnsrVal6.ForeColor = Color.Black;
                    label_SensorTxt.Text = lvSnsrVal6.Text;
                    select_SnsrID = 3;
                    break;
            }
            lvMinMaxSet();
            SensorLabelSet();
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

        private void lvMinMaxSet()
        {
            if (GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Set_USE[select_SnsrID - 1] == 0)
            {
                lvSnsrMIN.Text = "20.0";
                lvSnsrMAX.Text = "25.0";
                lvSnsrUSE.Text = "미등록";
            }
            else
            {
                lvSnsrMIN.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Min[select_SnsrID - 1].ToString("N1");
                lvSnsrMAX.Text = GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Max[select_SnsrID - 1].ToString("N1");
                lvSnsrUSE.Text = "등록";
            }
        }

        private void lvSnsrMIN_Click(object sender, EventArgs e)
        {
            lvSnsrMIN.ForeColor = Color.Yellow;
            lvSnsrMAX.ForeColor = Color.White;
            SetMin = 1;
        }

        private void lvSnsrMAX_Click(object sender, EventArgs e)
        {
            lvSnsrMIN.ForeColor = Color.White;
            lvSnsrMAX.ForeColor = Color.Yellow;
            SetMin = 2;
        }

        private void lvSnsrPLUS_Click(object sender, EventArgs e)
        {
            double nums = 0;
            if (SetMin == 1)
            {
                nums = Convert.ToDouble(lvSnsrMIN.Text);
                if (nums != 50)
                    nums += 0.5;

                lvSnsrMIN.Text = nums.ToString("N1");
            }
            else if (SetMin == 2)
            {
                nums = Convert.ToDouble(lvSnsrMAX.Text);
                if (nums != 50)
                    nums += 0.5;

                lvSnsrMAX.Text = nums.ToString("N1");
            }
        }

        private void lvSnsrMINUS_Click(object sender, EventArgs e)
        {
            double nums = 0;
            if (SetMin == 1)
            {
                nums = Convert.ToDouble(lvSnsrMIN.Text);
                if (nums != 0)
                    nums -= 0.5;

                lvSnsrMIN.Text = nums.ToString("N1");
            }
            else if (SetMin == 2)
            {
                nums = Convert.ToDouble(lvSnsrMAX.Text);
                if (nums != 0)
                    nums -= 0.5;

                lvSnsrMAX.Text = nums.ToString("N1");
            }
        }

        private void lvSnsrSet_Click(object sender, EventArgs e)
        {
            string updateData = "update tb_snsr set SNSR_MIN = " + lvSnsrMIN.Text + ", SNSR_MAX = " + lvSnsrMAX.Text + ", SNSR_SET_USE = 1 where SNSR_NODE_ID = "
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + " AND SNSR_ID =" + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[select_SnsrID - 1] + ";";

            DBControl.insertDB(updateData, false);

            updateData = "insert into tb_snsr_alarm_his(SINK_NODE_ID, SNSR_NODE_ID, SNSR_ID, SNSR_TYPE, SNSR_MIN, SNSR_MAX, REG_DT) VALUE(" 
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].SINK_NODE_ID + "," + GCLASS.gSensorNode_Data[mSelectSensor - 1].NODE_ID + "," + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_ID[select_SnsrID - 1] + ","
                + GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Type[select_SnsrID - 1] + "," + lvSnsrMIN.Text + "," + lvSnsrMAX.Text + ",NOW());";

            DBControl.insertDB(updateData, false);

            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Set_USE[select_SnsrID - 1] = 1;
            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Min[select_SnsrID - 1] = Convert.ToDouble(lvSnsrMIN.Text);
            GCLASS.gSensorNode_Data[mSelectSensor - 1].Sensor_Max[select_SnsrID - 1] = Convert.ToDouble(lvSnsrMAX.Text);
            lvSnsrUSE.Text = "사용중";
            SensorLabelSet();
            buttonSensorTextSet();
        }

        private void button_Position_Click(object sender, EventArgs e)
        {
            position pos1 = new position();
            pos1.ShowDialog();
        }
    }
}
