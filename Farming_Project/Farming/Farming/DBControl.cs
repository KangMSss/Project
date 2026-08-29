using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading;

namespace Farming
{
    class DBControl
    {
        static string strConn = "Server=flyup.synology.me;database=test2;uid=flyupdb;pwd=emoth2013";
        static string strConnLocal = "Server=localhost;database=farming;uid=root;pwd=12345";
        public static MySqlConnection DBconn;
        public static MySqlConnection DBconnLocal;
        public static Mutex dbMutex = new Mutex();
        static int NodeNum = 0;

        public static void LocalDBopen()
        {
            DBconnLocal = new MySqlConnection(strConnLocal);
            DBconnLocal.Open();
        }

        public static void serverDBopen()
        {
            DBconn = new MySqlConnection(strConn);   
            if (GCLASS.gNetworkState)
                DBconn.Open();
        }

        //**********************DB table data insert*********************************************
        public static void insertDB(string DB_insert, bool serverCnt)
        {
            dbMutex.WaitOne();
            if (serverCnt)
            {
                if (DBconn.Ping())
                {   //DB 연결 확인
                    MySqlCommand cmd = new MySqlCommand(DB_insert, DBconn);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    DBconn.Close();
                    serverDBopen();
                }
            }
            else
            {
                if (DBconnLocal.Ping())
                {   //DB 연결 확인
                    MySqlCommand cmds = new MySqlCommand(DB_insert, DBconnLocal);
                    cmds.ExecuteNonQuery();
                }
                else
                {
                    DBconnLocal.Close();
                    LocalDBopen();
                }
            }
            dbMutex.ReleaseMutex();
        }

        //**********************DB table SensorNode Data Read*********************************************
        public static void SerchDBNode()
        {
            
            string serchSpl = "select SINK_NODE_ID,SNSR_NODE_ID,SNSR_NUM,SNSR_NODE_STATE from tb_snsr_node;";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_ID = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_NUM = Convert.ToInt32(DBread[2].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_STATE = Convert.ToInt32(DBread[3].ToString());
                    //GCLASS.gSensorNode_Data[NodeNum].DataRecive = false;
                    if (GCLASS.gSensorNode_Data[NodeNum].NODE_ID < 31)
                        GCLASS.gInSnsrNodeNum++;

                    NodeNum++;
                }
                GCLASS.gSnsrNodeNum = NodeNum;
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        public static void SensorSet()
        {
            int i;

            for (i = 0; i < NodeNum; i++)
            {
                GCLASS.gSensorNode_Data[i].Sensor_ID = new int[3];
                GCLASS.gSensorNode_Data[i].Sensor_Type = new int[3];
                GCLASS.gSensorNode_Data[i].REG_Date = new string[3];
                GCLASS.gSensorNode_Data[i].Alarm_Date = new string[3];
                GCLASS.gSensorNode_Data[i].Sensor_Min = new double[3];
                GCLASS.gSensorNode_Data[i].Sensor_Max = new double[3];
                GCLASS.gSensorNode_Data[i].Sensor_Set_USE = new int[3];
                GCLASS.gSensorNode_Data[i].Sensor_Value = new double[3];
                GCLASS.gSensorNode_Data[i].Sensor_State = new int[3];
            }
        }

        public static void AlarmDataSet()
        {
            int i;

            for (i = 0; i < 35; i++)
            {
                GCLASS.gAlarm_Data[i].Sensor_ID = new int[3];
                GCLASS.gAlarm_Data[i].Alarm_Cnt = new int[3];
                GCLASS.gAlarm_Data[i].ResetAlarm_Cnt = new int[3];
            }
        }

        //**********************DB table Sensor data Read*********************************************
        public static void SerchDBsensorID(int NodeID, int NodeNums)
        {
            int num = 0;
            string serchSpl = "select SNSR_ID,SNSR_TYPE,SNSR_MIN,SNSR_MAX,SNSR_SET_USE,SNSR_STATE,REG_DT,SNSR_VAL,UPDT_DT from tb_snsr where SNSR_NODE_ID=" + NodeID + ";";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_ID[num] = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gAlarm_Data[NodeNums].Sensor_ID[num] = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_Type[num] = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_Min[num] = Convert.ToDouble(DBread[2].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_Max[num] = Convert.ToDouble(DBread[3].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_Set_USE[num] = Convert.ToInt32(DBread[4].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_State[num] = Convert.ToInt32(DBread[5].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].REG_Date[num] = DBread[6].ToString();
                    GCLASS.gSensorNode_Data[NodeNums].Sensor_Value[num] = Convert.ToDouble(DBread[7].ToString());
                    GCLASS.gSensorNode_Data[NodeNums].Alarm_Date[num] = DBread[8].ToString();
                    num++;
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        //**********************DB table SensorNode & Sensor data Read*********************************************
        public static void SensorDataSet()
        {
            dbMutex.WaitOne();
            GCLASS.gControlNode_Data = new CONT_NODE_t[35];
            GCLASS.gSensorNode_Data = new NODE_DATA_t[35];
            GCLASS.gInSnsrNodeNum = 0;
            SerchDBNode();
            SensorSet();
            SensorState();
            SensorValue();
            SerchControlNode();
            SerchControl();
            NodeNum = 0;
            dbMutex.ReleaseMutex();
        }

        public static void SerchControlNode()
        {
            int num = 0, cnt = 0 ;
            string serchSpl = "select * from tb_cont_node;";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gControlNode_Data[num].SINK_NODE_ID = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gControlNode_Data[num].NODE_ID = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gControlNode_Data[num].NODE_STATE = Convert.ToInt32(DBread[2].ToString());
                    GCLASS.gControlNode_Data[num].REG_DT = DBread[5].ToString();
                    cnt++;
                }
                DBread.Close();
                GCLASS.gContNodeNum = cnt;
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        public static void SerchServerCheck()
        {
            int num = 0, cnt = 0;
            string serchSpl = "select * from tb_snsr_node;";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num++;
                }
                DBread.Close();
                insertDB("insert into tb_test(STATE,REG_DT) value(2,NOW());", true);
                insertDB("insert into tb_test(STATE,REG_DT) value(2,NOW());", false);
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        public static void SerchControl()
        {
            int num = 0;
            string serchSpl = "select * from tb_cont;";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gControlNode_Data[num].Control_ID = Convert.ToInt32(DBread[2].ToString());
                    GCLASS.gControlNode_Data[num].Control_Type = Convert.ToInt32(DBread[3].ToString());
                    GCLASS.gControlNode_Data[num].Control_Val = Convert.ToInt32(DBread[4].ToString());
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        public static void SensorState()
        {
            for (int i = 0; i < NodeNum; i++)
            {
                SerchDBsensorID(GCLASS.gSensorNode_Data[i].NODE_ID, i);
            }
        }

        public static void SerchAutoCtrl(int SinknodeID, int ContrnodeID)
        {
            int num  = 1;
            GCLASS.gAutoControl_Data = new AUTO_CTRL_t[10];
            string serchSpl = "select * from tb_auto_ctrl where SINK_NODE_ID=" + SinknodeID + " AND CONT_NODE_ID=" + ContrnodeID;
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();
                while (DBread.Read() == true)
                {
                    GCLASS.gAutoControl_Data[num].AUTO_CTRL_NO = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gAutoControl_Data[num].SINK_NODE_ID = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gAutoControl_Data[num].NODE_ID = Convert.ToInt32(DBread[2].ToString());
                    GCLASS.gAutoControl_Data[num].Control_ID = Convert.ToInt32(DBread[3].ToString());
                    GCLASS.gAutoControl_Data[num].Control_Type = Convert.ToInt32(DBread[4].ToString());
                    GCLASS.gAutoControl_Data[num].Control_Start = Convert.ToInt32(DBread[5].ToString());
                    GCLASS.gAutoControl_Data[num].Control_End = Convert.ToInt32(DBread[6].ToString());
                    GCLASS.gAutoControl_Data[num].Start_Day = DBread[7].ToString();
                    GCLASS.gAutoControl_Data[num].End_Day = DBread[8].ToString();
                    GCLASS.gAutoControl_Data[num].Set_Week = DBread[9].ToString();
                    GCLASS.gAutoControl_Data[num].Start_Time = DBread[10].ToString();
                    GCLASS.gAutoControl_Data[num].End_Time = DBread[11].ToString();
                    num++;
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        //**********************DB table Serch Max Row number*********************************************
        public static int SerchDBrcdRow(int NodeID, int SensorID)
        {
            int num = 0;
            string serchSpl = "select MAX(SNSR_DATA_NO) from tb_snsr_rcd where SNSR_NODE_ID=" + NodeID + " AND SNSR_ID=" + SensorID;
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[0].ToString());
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
            return num;
        }

        public static void SensorDataRcd(int NodeNum, int SensorNum, int DataNum)
        {
            string serchSpl = "select SNSR_DATA,day(REG_DT),hour(REG_DT),minute(REG_DT) from tb_snsr_rcd where SNSR_DATA_NO=" + DataNum + ";";
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconnLocal).ExecuteReader();
                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Value[SensorNum] = Convert.ToDouble(DBread[0].ToString());
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
        }

        public static void SensorValue()
        {
            int i = 0, j = 0;
            for (i = 0; i < NodeNum; i++)
            {
                for (j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                {
                    SensorControl.AlarmState(i, j);
                }
            }
        }

        public static int WeatherTimeCheck(int nowTime)
        {
            int times = 0;
            string serchData = "select hour(REG_DT),day(REG_DT) from tb_weather where NO=" + nowTime + ";";

            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchData, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    times = Convert.ToInt32(DBread[0].ToString());
                    if (times == 0)
                        times = 24 + Convert.ToInt32(DBread[1].ToString()) -1;
                    else
                        times += Convert.ToInt32(DBread[1].ToString()) ;

                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }

            return times;
        }

        public static int WeatherCnt()
        {
            int count = 0;
            string serchData = "select MAX(NO) from tb_weather";

            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchData, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if(DBread[0].ToString() != "")
                        count = Convert.ToInt32(DBread[0].ToString());
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
            return count;
        }

        public static int SerchRcd_Minute(int nodeID, int ID, string start, string end, int range)
        {
            string SerchData = "SELECT DATE_FORMAT(REG_DT, '%c/%d %H'), FLOOR(MINUTE(REG_DT)/10), AVG(SNSR_DATA) FROM tb_snsr_rcd WHERE SNSR_NODE_ID=" + nodeID + " AND SNSR_ID=" + ID +
                " AND REG_DT BETWEEN '" + start + "' AND '" + end;

            if (range == CONST.MSG.DB_SERCH_MINUTE10)
                SerchData += "' GROUP BY HOUR(REG_DT), FLOOR(MINUTE(REG_DT)/10);";
            else if (range == CONST.MSG.DB_SERCH_MINUTE15)
                SerchData += "' GROUP BY HOUR(REG_DT), FLOOR(MINUTE(REG_DT)/20);";
            else if (range == CONST.MSG.DB_SERCH_MINUTE20)
                SerchData += "' GROUP BY HOUR(REG_DT), FLOOR(MINUTE(REG_DT)/30);";
            else if (range == CONST.MSG.DB_SERCH_MINUTE30)
                SerchData += "' GROUP BY HOUR(REG_DT), FLOOR(MINUTE(REG_DT)/30);";

            int num = 0;
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(SerchData, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if (DBread[0].ToString() != "")
                    {
                        GCLASS.gGraphDataTime[num] = DBread[0].ToString() + ":" + DBread[1].ToString() + "0";
                        GCLASS.gGraphData[num++] = Convert.ToDouble(DBread[2].ToString());
                    }
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
            return num;
        }

        public static int SerchRcd_Hour(int nodeID, int ID, string start, string end, int range)
        {
            string SerchData = SerchData = "SELECT DATE_FORMAT(REG_DT, '%c/%d %H'), AVG(SNSR_DATA) FROM tb_snsr_rcd WHERE SNSR_NODE_ID=" + nodeID + " AND SNSR_ID=" + ID +
                " AND REG_DT BETWEEN '" + start + "' AND '" + end;
            if(range == CONST.MSG.DB_SERCH_HOUR1)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR2)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/2) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR3)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/3) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR4)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/4) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR6)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/6) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR8)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/8) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_HOUR12)
                SerchData += "' GROUP BY DAY(REG_DT), FLOOR(HOUR(REG_DT)/12) ORDER BY REG_DT ASC;";
            else if (range == CONST.MSG.DB_SERCH_DAY)
                SerchData += "' GROUP BY DATE_FORMAT(REG_DT, '%Y %c/%d');";

            int num = 0;
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(SerchData, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if (DBread[0].ToString() != "")
                    {
                        GCLASS.gGraphDataTime[num] = DBread[0].ToString();
                        GCLASS.gGraphData[num++] = Convert.ToDouble(DBread[1].ToString());
                    }
                }
                DBread.Close();
            }
            else
            {
                DBconnLocal.Close();
                LocalDBopen();
            }
            return num;
        }

        public static void SerchRcd_Day(int nodeID, int ID, string start, string end)
        {
            string SerchData = "SELECT DATE_FORMAT(REG_DT, '%Y %c/%d'), AVG(SNSR_DATA) FROM tb_snsr_rcd WHERE SNSR_NODE_ID=" + nodeID + " AND SNSR_ID=" + ID +
                " AND REG_DT BETWEEN '" + start + "' AND '" + end + "' GROUP BY DATE_FORMAT(REG_DT, '%Y %c/%d'); ";

            double se = 0;
            if (DBconnLocal.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(SerchData, DBconnLocal).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if (DBread[0].ToString() != "")
                        se = Convert.ToDouble(DBread[1].ToString());
                }
                DBread.Close();
            }
        }

    }
}
