using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;

namespace EMOTH_ver01
{
    class ClassMysql
    {
        public static MySqlConnection DBconn;
        static string strConn = "Server=fly-up.synology.me;database=exe;uid=flyupdata;pwd=emoth0507";

        public static void DBopen()
        {
            DBconn = new MySqlConnection(strConn);
            DBconn.Open();
        }

        public static void DBClose()
        {
            //DBconn = new MySqlConnection(strConn);
            DBconn.Close();
        }

        public static void InsertDB_Data(string str)
        {
            if (DBconn.Ping())
            {   //DB 연결 확인
                MySqlCommand cmd = new MySqlCommand(str, DBconn);
                cmd.ExecuteNonQuery();
            }
        }

        public static Boolean checkLogin(string str)
        {
            Boolean rtn = false;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    rtn = true;
                }
                DBread.Close();
            }

            return rtn;
        }

        public static void SerchTrnPro(int trnType)
        {
            string str = "select * from TRN_PRO_SET where TRN_ID=" + trnType;
            ClassCont.g_Exe_Trn_Pro_Count = 0;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    ClassCont.g_Exe_Trn_Pro[ClassCont.g_Exe_Trn_Pro_Count].gTRN_Mode = Convert.ToInt32(DBread[1].ToString());
                    ClassCont.g_Exe_Trn_Pro[ClassCont.g_Exe_Trn_Pro_Count].gTRN_ID = Convert.ToInt32(DBread[2].ToString());
                    ClassCont.g_Exe_Trn_Pro[ClassCont.g_Exe_Trn_Pro_Count].gTRN_Name = DBread[3].ToString();
                    ClassCont.g_Exe_Trn_Pro_Count++;
                }
                DBread.Close();
            }
        }

        public static void SerchTrnProData(int trnID)
        {
            string str = "select * from TRN_PRO_NUM where TRN_PRO_ID=" + trnID;
            ClassCont.g_Exe_Trn_Pro_Data_Count = 0;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    ClassCont.g_Exe_Trn_Pro_Data[ClassCont.g_Exe_Trn_Pro_Data_Count].gTRN_ID = trnID;
                    ClassCont.g_Exe_Trn_Pro_Data[ClassCont.g_Exe_Trn_Pro_Data_Count].gTRN__PRO_ID = Convert.ToInt32(DBread[1].ToString());
                    ClassCont.g_Exe_Trn_Pro_Data[ClassCont.g_Exe_Trn_Pro_Data_Count].gTRN_Num = Convert.ToInt32(DBread[2].ToString());
                    ClassCont.g_Exe_Trn_Pro_Data_Count++;
                }
                DBread.Close();
            }
        }

    }
}
