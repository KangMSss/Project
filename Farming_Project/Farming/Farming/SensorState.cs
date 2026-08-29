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
    public partial class SensorState : Form
    {
        public static int SensorNode_ID_AL = 0;

        public SensorState()
        {
            InitializeComponent();
        }

        private void SensorState_Load(object sender, EventArgs e)
        {
            LavelSetting();
        }

        public void LavelSetting()
        {
            LV_SnsrNode.Text = "센서노드 " + GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].NODE_ID;
            for (int i = 0; i < 3; i++)
            {
                System.Windows.Forms.Label LvSnsrID = (Controls.Find("LvSnsrID_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label LvSnsrVal = (Controls.Find("LvSnsrVal_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label LvSnsrMin = (Controls.Find("LvSnsrMin_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label LvSnsrMax = (Controls.Find("LvSnsrMax_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label LvSnsrReg = (Controls.Find("LvSnsrReg_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label LvSnsrDate = (Controls.Find("LvSnsrDate_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                
                System.Windows.Forms.Label SnsrIDTxt = (Controls.Find("SnsrDateTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label SnsrValTxt = (Controls.Find("SnsrIDTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label SnsrMinTxt = (Controls.Find("SnsrValTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label SnsrMaxTxt = (Controls.Find("SnsrMinTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label SnsrRegTxt = (Controls.Find("SnsrMaxTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label SnsrDateTxt = (Controls.Find("SnsrRegTxt_" + (i + 1).ToString(), true)[0] as System.Windows.Forms.Label);
                

                System.Windows.Forms.Label alarm_MAX4 = (Controls.Find("SNSR" + (i + 1) + "_MAX4".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MAX3 = (Controls.Find("SNSR" + (i + 1) + "_MAX3".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MAX2 = (Controls.Find("SNSR" + (i + 1) + "_MAX2".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MAX1 = (Controls.Find("SNSR" + (i + 1) + "_MAX1".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_Normal = (Controls.Find("SNSR" + (i + 1) + "_NORMAL".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MIN1 = (Controls.Find("SNSR" + (i + 1) + "_MIN1".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MIN2 = (Controls.Find("SNSR" + (i + 1) + "_MIN2".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MIN3 = (Controls.Find("SNSR" + (i + 1) + "_MIN3".ToString(), true)[0] as System.Windows.Forms.Label);
                System.Windows.Forms.Label alarm_MIN4 = (Controls.Find("SNSR" + (i + 1) + "_MIN4".ToString(), true)[0] as System.Windows.Forms.Label);

                if (i + 1 > GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].NODE_NUM)
                {
                    LvSnsrID.Visible = false;
                    LvSnsrVal.Visible = false;
                    LvSnsrMin.Visible = false;
                    LvSnsrMax.Visible = false;
                    LvSnsrReg.Visible = false;
                    LvSnsrDate.Visible = false;

                    SnsrIDTxt.Visible = false;
                    SnsrValTxt.Visible = false;
                    SnsrMinTxt.Visible = false;
                    SnsrMaxTxt.Visible = false;
                    SnsrRegTxt.Visible = false;
                    SnsrDateTxt.Visible = false;

                    alarm_MAX4.Visible = false;
                    alarm_MAX3.Visible = false;
                    alarm_MAX2.Visible = false;
                    alarm_MAX1.Visible = false;
                    alarm_Normal.Visible = false;
                    alarm_MIN1.Visible = false;
                    alarm_MIN2.Visible = false;
                    alarm_MIN3.Visible = false;
                    alarm_MIN4.Visible = false;
                }
                else
                {
                    LvSnsrID.Visible = true;
                    LvSnsrVal.Visible = true;
                    LvSnsrMin.Visible = true;
                    LvSnsrMax.Visible = true;
                    LvSnsrReg.Visible = true;
                    LvSnsrDate.Visible = true;
                    alarm_MAX4.Visible = true;
                    alarm_MAX3.Visible = true;
                    alarm_MAX2.Visible = true;
                    alarm_MAX1.Visible = true;
                    alarm_Normal.Visible = true;
                    alarm_MIN1.Visible = true;
                    alarm_MIN2.Visible = true;
                    alarm_MIN3.Visible = true;
                    alarm_MIN4.Visible = true;
                }

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MAX4.Text = "고온 위험 4단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MAX4.Text = "다습 위험 4단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MAX3.Text = "고온 위험 3단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MAX3.Text = "다습 위험 3단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MAX2.Text = "고온 위험 2단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MAX2.Text = "다습 위험 2단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MAX1.Text = "고온 위험 1단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MAX1.Text = "다습 위험 1단계";

                alarm_Normal.Text = "정상";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MIN1.Text = "저온 위험 1단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MIN1.Text = "저습 위험 1단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MIN2.Text = "저온 위험 2단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MIN2.Text = "저습 위험 2단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MIN3.Text = "저온 위험 3단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MIN3.Text = "저습 위험 3단계";

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 1)
                    alarm_MIN4.Text = "저온 위험 4단계";
                else if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Type[i] == 2)
                    alarm_MIN4.Text = "저습 위험 4단계";

                switch (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_State[i])
                {
                    case CONST.MSG.ALARM_MIN_NARMAL:
                    case CONST.MSG.ALARM_MAX_NARMAL:
                    case CONST.MSG.ALARM_NARMAL:
                        alarm_Normal.BackColor = Color.Green;
                        break;
                    case CONST.MSG.ALARM_MIN_1:
                        alarm_MAX1.BackColor = Color.Gold;
                        break;
                    case CONST.MSG.ALARM_MIN_2:
                        alarm_MAX2.BackColor = Color.Orange;
                        break;
                    case CONST.MSG.ALARM_MIN_3:
                        alarm_MAX3.BackColor = Color.Tomato;
                        break;
                    case CONST.MSG.ALARM_MIN_4:
                        alarm_MAX4.BackColor = Color.Red;
                        break;
                    case CONST.MSG.ALARM_MAX_1:
                        alarm_MAX1.BackColor = Color.Gold;
                        break;
                    case CONST.MSG.ALARM_MAX_2:
                        alarm_MAX2.BackColor = Color.Orange;
                        break;
                    case CONST.MSG.ALARM_MAX_3:
                        alarm_MAX3.BackColor = Color.Tomato;
                        break;
                    case CONST.MSG.ALARM_MAX_4:
                        alarm_MAX4.BackColor = Color.Red;
                        break;
                }

                LvSnsrID.Text = GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_ID[i].ToString();
                LvSnsrVal.Text = GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Value[i].ToString("N1");
                LvSnsrMin.Text = GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Min[i].ToString("N1");
                LvSnsrMax.Text = GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Max[i].ToString("N1");

                if (GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].Sensor_Set_USE[i] == 1)
                {
                    LvSnsrReg.Text = "등록";
                    LvSnsrDate.Text = GCLASS.gSensorNode_Data[GCLASS.gAlarmSNodeID - 1].REG_Date[i];
                }
                else
                {
                    LvSnsrReg.Text = "미등록";
                    LvSnsrDate.Text = "-";
                }

                
            }
        }

        private void LV_SnsrNode_Click(object sender, EventArgs e)
        {

        }
    }
}
