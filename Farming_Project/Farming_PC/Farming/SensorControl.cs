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
                rtn = CONST.MSG.ALARM_MIN_NARMAL;
            else if (NowData < maxData - 1)
                rtn = CONST.MSG.ALARM_MAX_NARMAL;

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
                rtnUnit = "lx";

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
                rtnUnit = "C02";
            else if (SensorType == 4)
                rtnUnit = "조도";

            return rtnUnit;
        }

        public static string DBinsertUpdateSql(int sink_node_id, int snsr_node_id, int snsr_id, int snsr_type, int alarmsNo, int types)
        {
            string rtnSql = "";

            if (types == 1)
                rtnSql = "insert into tb_snsr_alarm(SINK_NODE_ID, SNSR_NODE_ID, SNSR_ID, SNSR_TYPE, ALARM_NUM, REG_DT) value(" + sink_node_id + " , " +
                            snsr_node_id + " , " + snsr_id + " , " + snsr_type + " , " + alarmsNo + ", NOW());";
            else
                rtnSql = "update tb_snsr set SNSR_STATE=" + alarmsNo + ",REG_DT=NOW() where SINK_NODE_ID=" + sink_node_id + " AND SNSR_NODE_ID=" + snsr_node_id +
                            " AND SNSR_ID=" + snsr_id + ";";

            return rtnSql;
        }

        public static void AlarmState(int NodeNum, int SensorNum)
        {
            string alarminsert = "";
            string alarmUpdate = "";

            if (GCLASS.gSensorNode_Data[NodeNum].Sensor_Set_USE[SensorNum] == 0)
                return;

            int alarm_No = SensorControl.alarmCheck(GCLASS.gSensorNode_Data[NodeNum].Sensor_Value[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Min[SensorNum], GCLASS.gSensorNode_Data[NodeNum].Sensor_Max[SensorNum]);

            if (GCLASS.gSensorNode_Data[NodeNum].Sensor_State[SensorNum] == CONST.MSG.ALARM_NARMAL)
            {
                if (alarm_No != CONST.MSG.ALARM_NARMAL)
                {
                    if (GCLASS.gSensorNode_Data[NodeNum].Alarm_Cnt[SensorNum] == 3)
                    {
                        //센서 알람 저장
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
                        if (alarm_No == CONST.MSG.ALARM_MAX_NARMAL)
                            return;
                        else if (alarm_No == CONST.MSG.ALARM_MIN_NARMAL)
                            return;
                        else
                        GCLASS.gSensorNode_Data[NodeNum].Alarm_Cnt[SensorNum]++;
                    }
                }
            }
            else
            {
                if (alarm_No == CONST.MSG.ALARM_MIN_NARMAL || alarm_No == CONST.MSG.ALARM_MAX_NARMAL)
                {
                    GCLASS.gSensorNode_Data[NodeNum].ResetAlarm_Cnt[SensorNum]++;
                    if (GCLASS.gSensorNode_Data[NodeNum].ResetAlarm_Cnt[SensorNum] == 3)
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
                else
                {
                    GCLASS.gSensorNode_Data[NodeNum].ResetAlarm_Cnt[SensorNum] = 0;
                }
            }

        }
          
    }
}
