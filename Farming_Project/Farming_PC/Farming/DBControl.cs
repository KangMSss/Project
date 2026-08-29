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
        static string strConn = "Server=flyup.synology.me;database=farming;uid=flyupdb;pwd=emoth2013";
        //static string strConnLocal = "Server=localhost;database=farming;uid=root;pwd=12345";
        public static MySqlConnection DBconn;
        //public static MySqlConnection DBconnLocal;
        static int NodeNum = 0;
        public static Mutex dbMutex = new Mutex();

        public static void DBopen()
        {
            DBconn = new MySqlConnection(strConn);
            DBconn.Open();
        }

        //**********************DB table data insert*********************************************
        public static void insertDB(string DB_insert, bool serverCnt)
        {
            dbMutex.WaitOne();
            if (DBconn.Ping())
            {   //DB 연결 확인
                MySqlCommand cmd = new MySqlCommand(DB_insert, DBconn);
                cmd.ExecuteNonQuery();
            }
            dbMutex.ReleaseMutex();
        }

        //**********************DB table SensorNode Data Read*********************************************
        public static void SerchDBNode()
        {
            string serchSpl = "select SINK_NODE_ID,SNSR_NODE_ID,SNSR_NUM,SNSR_NODE_STATE from tb_snsr_node;";
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNum].SINK_NODE_ID = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_ID = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_NUM = Convert.ToInt32(DBread[2].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].NODE_STATE = Convert.ToInt32(DBread[3].ToString());
                    NodeNum++;
                }

                DBread.Close();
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
                GCLASS.gSensorNode_Data[i].Sensor_Min = new double[3];
                GCLASS.gSensorNode_Data[i].Sensor_Max = new double[3];
                GCLASS.gSensorNode_Data[i].Sensor_Set_USE = new int[3];
                GCLASS.gSensorNode_Data[i].Sensor_Value = new double[3];
                GCLASS.gSensorNode_Data[i].Alarm_Cnt = new int[3];
                GCLASS.gSensorNode_Data[i].ResetAlarm_Cnt = new int[3];
                GCLASS.gSensorNode_Data[i].Sensor_State = new int[3];
            }
        }

        //**********************DB table Sensor data Read*********************************************
        public static void SerchDBsensorID(int NodeID, int NodeNum)
        {
            int num = 0;
            string serchSpl = "select SNSR_ID,SNSR_TYPE,SNSR_MIN,SNSR_MAX,SNSR_SET_USE,SNSR_STATE,REG_DT,SNSR_VAL from tb_snsr where SNSR_NODE_ID=" + NodeID + ";";
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_ID[num] = Convert.ToInt32(DBread[0].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Type[num] = Convert.ToInt32(DBread[1].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Min[num] = Convert.ToDouble(DBread[2].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Max[num] = Convert.ToDouble(DBread[3].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Set_USE[num] = Convert.ToInt32(DBread[4].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_State[num] = Convert.ToInt32(DBread[5].ToString());
                    GCLASS.gSensorNode_Data[NodeNum].REG_Date[num] = DBread[6].ToString();
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Value[num] = Convert.ToDouble(DBread[7].ToString());
                    num++;
                }
                DBread.Close();
            }
        }

        //**********************DB table SensorNode & Sensor data Read*********************************************
        public static void SensorDataSet()
        {
            dbMutex.WaitOne();

            SerchDBNode();
            SensorSet();
            SensorState();
            //SensorValue();
            dbMutex.ReleaseMutex();
        }

        public static void SensorState()
        {
            for (int i = 0; i < NodeNum; i++)
            {
                SerchDBsensorID(GCLASS.gSensorNode_Data[i].NODE_ID, i);
            }
        }

        //**********************DB table Serch Max Row number*********************************************
        public static int SerchDBrcdRow(int NodeID, int SensorID)
        {
            int num = 0;
            string serchSpl = "select MAX(SNSR_DATA_NO) from tb_snsr_rcd where SNSR_NODE_ID=" + NodeID + " AND SNSR_ID=" + SensorID;
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[0].ToString());
                }
                DBread.Close();
            }
            return num;
        }

        public static void SensorDataRcd(int NodeNum, int SensorNum, int DataNum)
        {
            string serchSpl = "select SNSR_DATA,day(REG_DT),hour(REG_DT),minute(REG_DT) from tb_snsr_rcd where SNSR_DATA_NO=" + DataNum + ";";
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchSpl, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    GCLASS.gSensorNode_Data[NodeNum].Sensor_Value[SensorNum] = Convert.ToDouble(DBread[0].ToString());
                }
                DBread.Close();
            }
        }

        public static void SensorValue()
        {
            int i = 0, Row = 0, j = 0;
            for (i = 0; i < NodeNum; i++)
            {
                for (j = 0; j < GCLASS.gSensorNode_Data[i].NODE_NUM; j++)
                {
                    Row = SerchDBrcdRow(GCLASS.gSensorNode_Data[i].NODE_ID, GCLASS.gSensorNode_Data[i].Sensor_ID[j]);
                    SensorDataRcd(i , j , Row);
                    SensorControl.AlarmState(i, j);
                }
            }
        }

        public static int WeatherTimeCheck(int nowTime)
        {
            int times = 0;
            string serchData = "select hour(REG_DT),day(REG_DT) from tb_weather where NO=" + nowTime + ";";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchData, DBconn).ExecuteReader();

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

            return times;
        }

        public static int WeatherCnt()
        {
            int count = 0;
            string serchData = "select MAX(NO) from tb_weather";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(serchData, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if(DBread[0].ToString() != "")
                        count = Convert.ToInt32(DBread[0].ToString());
                }
                DBread.Close();
            }

            return count;
        }
    }
}
