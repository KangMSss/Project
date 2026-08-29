using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Farming
{
    class SensorControl
    {
        public static string WDText(string WD)
        {
            string WD_Text = "";
            int i = 0;

            for (i = 0; i < WD.Length; i++)
            {
                if (WD[i].ToString() == "N")
                    WD_Text += "북";
                else if (WD[i].ToString() == "S")
                    WD_Text += "남";
                else if (WD[i].ToString() == "W")
                    WD_Text += "서";
                else if (WD[i].ToString() == "E")
                    WD_Text += "동";
            }

            WD_Text += "풍";
            return WD_Text;
        }

        public static int alarmCheck(double NowData, double minData, double maxData)
        {
            int rtn = CONST.MSG.ALARM_NARMAL;
            double vals = 0;

            if (NowData < minData)
            {
                vals = minData - NowData;
                if (vals > 1 && vals < 2)
                    rtn = CONST.MSG.ALARM_MIN_1;
                else if (vals > 2 && vals < 3)
                    rtn = CONST.MSG.ALARM_MIN_2;
                else if (vals > 3 && vals < 4)
                    rtn = CONST.MSG.ALARM_MIN_3;
                else if (vals > 4)
                    rtn = CONST.MSG.ALARM_MIN_4;
            }
            else if (NowData > maxData)
            {
                vals = NowData - maxData;
                if (vals > 1 && vals < 2)
                    rtn = CONST.MSG.ALARM_MAX_1;
                else if (vals > 2 && vals < 3)
                    rtn = CONST.MSG.ALARM_MAX_2;
                else if (vals > 3 && vals < 4)
                    rtn = CONST.MSG.ALARM_MAX_3;
                else if (vals > 4)
                    rtn = CONST.MSG.ALARM_MAX_4;
            }
            else if (NowData > minData + 1)
                rtn = CONST.MSG.ALARM_NARMAL;
            else if (NowData < maxData - 1)
                rtn = CONST.MSG.ALARM_NARMAL;

            return rtn;
        }

        public static string SensorUnit(int SensorType)
        {
            string rtnUnit = "";
            if (SensorType == 1)
                rtnUnit = "℃";
            else if (SensorType == 2)
                rtnUnit = "%";
            else if (SensorType == 3)
                rtnUnit = "ppm";
            else if (SensorType == 4)
                rtnUnit = "Lx";
            else if (SensorType == 5)
                rtnUnit = "℃";
            else if (SensorType == 6)
                rtnUnit = "%";
            else if (SensorType == 7)
                rtnUnit = "℃";
            else if (SensorType == 8)
                rtnUnit = "%";
            else if (SensorType == 9)
                rtnUnit = "W";
            else if (SensorType == 10)
                rtnUnit = "m/s";
            else if (SensorType == 11)
                rtnUnit = "mm";
            else if (SensorType == 12)
                rtnUnit = "Lx";
            return rtnUnit;
        }

        public static string SensorName(int SensorType)
        {
            string rtnUnit = "";
            if (SensorType == 1)
                rtnUnit = "온도";
            else if (SensorType == 2)
                rtnUnit = "습도";
            else if (SensorType == 3)
                rtnUnit = "Co2";
            else if (SensorType == 4)
                rtnUnit = "조도";
            else if (SensorType == 5)
                rtnUnit = "토양온도";
            else if (SensorType == 6)
                rtnUnit = "토양습도";
            else if (SensorType == 7)
                rtnUnit = "외부온도";
            else if (SensorType == 8)
                rtnUnit = "외부습도";
            else if (SensorType == 9)
                rtnUnit = "풍향";
            else if (SensorType == 10)
                rtnUnit = "풍속";
            else if (SensorType == 11)
                rtnUnit = "강우";
            else if (SensorType == 12)
                rtnUnit = "일사량";
            else if (SensorType == 13)
                rtnUnit = "온습도";
            return rtnUnit;
        }

        public static int SensorNodePoint(int pos)
        {
            int rtn = 0;

            for (int i = 0; i < 6; i++)
            {
                if (GCLASS.gSensorNode_Data[i].NODE_ID == pos)
                {
                    rtn = i + 1;
                    break;
                }
            }
            return rtn;
        }

        public static string DBinsertUpdateSql(int sink_node_id, int snsr_node_id, int snsr_id, int snsr_type, int alarmsNo, int types)
        {
            string rtnSql = "";

            if (types == 1)
                rtnSql = "insert into tb_snsr_alarm(SINK_NODE_ID, SNSR_NODE_ID, SNSR_ID, SNSR_TYPE, ALARM_NUM, REG_DT) value(" + sink_node_id + " , " +
                            snsr_node_id + " , " + snsr_id + " , " + snsr_type + " , " + alarmsNo + ", NOW());";
            else
                rtnSql = "update tb_snsr set SNSR_STATE=" + alarmsNo + ",UPDT_DT=NOW() where SINK_NODE_ID=" + sink_node_id + " AND SNSR_NODE_ID=" + snsr_node_id +
                            " AND SNSR_ID=" + snsr_id + ";";

            return rtnSql;
        }

        public static string AlarmValName(int num, int type)
        {
            string rtnStr = "";

            switch (num)
            {
                case CONST.MSG.ALARM_MIN_NARMAL:
                case CONST.MSG.ALARM_MAX_NARMAL:
                case CONST.MSG.ALARM_NARMAL:
                    rtnStr = "정상";
                    break;
                case CONST.MSG.ALARM_MIN_1:
                    if(type == 1)
                        rtnStr = "저온 위험 1단계";
                    else
                        rtnStr = "저습 위험 1단계";
                    break;
                case CONST.MSG.ALARM_MIN_2:
                    if (type == 1)
                        rtnStr = "저온 위험 2단계";
                    else
                        rtnStr = "저습 위험 2단계";
                    break;
                case CONST.MSG.ALARM_MIN_3:
                    if (type == 1)
                        rtnStr = "저온 위험 단계";
                    else
                        rtnStr = "저습 위험 단계";
                    break;
                case CONST.MSG.ALARM_MIN_4:
                    if (type == 1)
                        rtnStr = "저온 위험 단계";
                    else
                        rtnStr = "저습 위험 단계";
                    break;
                case CONST.MSG.ALARM_MAX_1:
                    if (type == 1)
                        rtnStr = "고온 위험 단계";
                    else
                        rtnStr = "다습 위험 단계";
                    break;
                case CONST.MSG.ALARM_MAX_2:
                    if (type == 1)
                        rtnStr = "고온 위험 2단계";
                    else
                        rtnStr = "다습 위험 2단계";
                    break;
                case CONST.MSG.ALARM_MAX_3:
                    if (type == 1)
                        rtnStr = "고온 위험 3단계";
                    else
                        rtnStr = "다습 위험 3단계";
                    break;
                case CONST.MSG.ALARM_MAX_4:
                    if (type == 1)
                        rtnStr = "고온 위험 4단계";
                    else
                        rtnStr = "다습 위험 4단계";
                    break;
            }

            return rtnStr;
        }

        public static void AlarmState(int NodeNum, int SensorNum)
        {
            string alarminsert = "";
            string alarmUpdate = "";

            if (GCLASS.gSensorNode_Data[NodeNum].Sensor_Set_USE[SensorNum] == 0)
                return;

            if (GCLASS.gSensorNode_Data[NodeNum].NODE_STATE == 2)
                return;

            int alarm_No = SensorControl.alarmCheck(GCLASS.gSensorNode_Data[NodeNum].Sensor_Value[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Min[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Max[SensorNum]);

            if(GCLASS.gSensorNode_Data[NodeNum].Sensor_State[SensorNum] == alarm_No)
                return;

            if (alarm_No != CONST.MSG.ALARM_NARMAL)
            {                    //센서 알람 저장
                if (GCLASS.gSensorNode_Data[NodeNum].Sensor_State[SensorNum] != alarm_No)
                {
                    alarminsert = DBinsertUpdateSql(GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID, GCLASS.gSensorNode_Data[NodeNum].NODE_ID, GCLASS.gSensorNode_Data[NodeNum].Sensor_ID[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Type[SensorNum], alarm_No, 1);
                    alarmUpdate = DBinsertUpdateSql(GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID, GCLASS.gSensorNode_Data[NodeNum].NODE_ID, GCLASS.gSensorNode_Data[NodeNum].Sensor_ID[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Type[SensorNum], alarm_No, 2);

                    DBControl.insertDB(alarminsert, true);      //서버에 데이터 저장
                    DBControl.insertDB(alarminsert, false);     //로컬 DB에 데이터 저장

                    DBControl.insertDB(alarmUpdate, true);      //서버에 데이터 저장
                    DBControl.insertDB(alarmUpdate, false);     //로컬 DB에 데이터 저장
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_State[SensorNum] = alarm_No;
                }
            }
            else
            {
                alarminsert = DBinsertUpdateSql(GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID, GCLASS.gSensorNode_Data[NodeNum].NODE_ID, GCLASS.gSensorNode_Data[NodeNum].Sensor_ID[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Type[SensorNum], CONST.MSG.ALARM_NARMAL, 1);
                alarmUpdate = DBinsertUpdateSql(GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID, GCLASS.gSensorNode_Data[NodeNum].NODE_ID, GCLASS.gSensorNode_Data[NodeNum].Sensor_ID[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Type[SensorNum], CONST.MSG.ALARM_NARMAL, 2);

                DBControl.insertDB(alarminsert, true);      //서버에 데이터 저장
                DBControl.insertDB(alarminsert, false);     //로컬 DB에 데이터 저장

                DBControl.insertDB(alarmUpdate, true);      //서버에 데이터 저장
                DBControl.insertDB(alarmUpdate, false);     //로컬 DB에 데이터 저장
                GCLASS.gSensorNode_Data[NodeNum].Sensor_State[SensorNum] = CONST.MSG.ALARM_NARMAL;
            }

        }

        public static int CompareData(int sYear, int eYear, int sMon, int eMon, int sday, int eDay, int sTime, int eTime)
        {
            int rtn = 0;

            if (sYear < eYear)
                rtn = CONST.MSG.DB_SERCH_MONTH;
            else if (sMon < eMon)
            {
                if (sday - eDay == 30 || sday - eDay == 31)
                    rtn = CONST.MSG.DB_SERCH_HOUR1;
                else if (sday - eDay == 29)
                    rtn = CONST.MSG.DB_SERCH_HOUR2;
                else if (sday - eDay == 28)
                    rtn = CONST.MSG.DB_SERCH_HOUR3;
                else if (sday - eDay == 27)
                    rtn = CONST.MSG.DB_SERCH_HOUR4;
                else if (sday - eDay == 26)
                    rtn = CONST.MSG.DB_SERCH_HOUR6;
                else if (sday - eDay == 25)
                    rtn = CONST.MSG.DB_SERCH_HOUR8;
                else if (sday - eDay == 24)
                    rtn = CONST.MSG.DB_SERCH_HOUR12;
                else
                    rtn = CONST.MSG.DB_SERCH_DAY;
            }
            else if (sYear == eYear)
            {
                if (eDay - sday == 0)
                {
                    if (eTime - sTime == 0)
                        rtn = 0;
                    else if (eTime - sTime == 1 || eTime - sTime == 2)
                        rtn = CONST.MSG.DB_SERCH_MINUTE10;
                    else if (eTime - sTime == 3 || eTime - sTime == 4)
                        rtn = CONST.MSG.DB_SERCH_MINUTE15;
                    else if (eTime - sTime == 5 || eTime - sTime == 6)
                        rtn = CONST.MSG.DB_SERCH_MINUTE20;
                    else if (eTime - sTime == 7 || eTime - sTime == 8 || eTime - sTime == 9)
                        rtn = CONST.MSG.DB_SERCH_MINUTE30;
                    else
                        rtn = CONST.MSG.DB_SERCH_HOUR1;
                }
                else if (eDay - sday == 1)
                {
                    if ((eTime + 24) - sTime == 1 || (eTime + 24) - sTime == 2)
                        rtn = CONST.MSG.DB_SERCH_MINUTE10;
                    else if ((eTime + 24) - sTime == 3 || (eTime + 24) - sTime == 4 || (eTime + 24) - sTime == 5)
                        rtn = CONST.MSG.DB_SERCH_MINUTE15;
                    else if ((eTime + 24) - sTime == 6 || (eTime + 24) - sTime == 7 || (eTime + 24) - sTime == 8)
                        rtn = CONST.MSG.DB_SERCH_MINUTE20;
                    else if ((eTime + 24) - sTime == 9 || (eTime + 24) - sTime == 10 || (eTime + 24) - sTime == 11)
                        rtn = CONST.MSG.DB_SERCH_MINUTE30;
                    else if ((eTime + 24) - sTime > 12)
                        rtn = CONST.MSG.DB_SERCH_HOUR1;
                }
                else if (eDay - sday == 2)
                    rtn = CONST.MSG.DB_SERCH_HOUR2;
                else if (eDay - sday == 3)
                    rtn = CONST.MSG.DB_SERCH_HOUR3;
                else if (eDay - sday == 4)
                    rtn = CONST.MSG.DB_SERCH_HOUR4;
                else if (eDay - sday == 5)
                    rtn = CONST.MSG.DB_SERCH_HOUR6;
                else if (eDay - sday == 6)
                    rtn = CONST.MSG.DB_SERCH_HOUR8;
                else if (eDay - sday == 7)
                    rtn = CONST.MSG.DB_SERCH_HOUR12;
                else
                    rtn = CONST.MSG.DB_SERCH_DAY;
            }

            return rtn;
        }
          
    }
}
