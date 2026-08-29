using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading;

namespace MOM_manage
{
    class MysqlControl
    {
        public static string m_nCheckUserID = "";
        public static Boolean m_bCheckUserID = false;
        public static int m_nTrnproSetNum = 0;
        public static int m_nTrnproNum = 0;

        static string strConn = "Server=fly-up.synology.me;database=exe;uid=flyupdata;pwd=emoth0507";
        //static string strConnLocal = "Server=localhost;database=exe;uid=root;pwd=1q2w3e";
        public static MySqlConnection DBconn;

        public static NetworkManager networkManager = new NetworkManager();

        public static void DBopen()
        {
            DBconn = new MySqlConnection(strConn);
            DBconn.Open();
        }

        public static Boolean Join_CheckUSerID(string userID)
        {
            //string str = "select USER_ID from USER_INFO;";
            // Boolean check = true;
            /*
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if (userID == DBread[0].ToString())
                        check = false;
                }
                DBread.Close();
            }
            */
            m_bCheckUserID = false;
            m_nCheckUserID = userID;
            Dictionary<string, object> dtQuery = new Dictionary<string, object>();
            dtQuery.Add("USER_ID", userID);

            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("USER_ID", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "CheckUserID");
            dtRequest.Add("Collection", "USER_INFO");

            dtRequest.Add("Query", dtQuery);
            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 1);

            networkManager.RequestServer(dtRequest, responseLogin);

            return m_bCheckUserID;
        }

        public static void responseLogin(Dictionary<string, object> dtResponse)
        {

            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("USER_ID"))
                    {
                        // 로그인 완료.
                        string sUserID = dtData["USER_ID"].ToString();

                        if (sUserID == m_nCheckUserID)
                            m_bCheckUserID = true;
                        else
                            m_bCheckUserID = false;
                    }

                }

            }
            finally
            {

            }

        }

        public static void InsertDB_Data(string str)
        {
            if (DBconn.Ping())
            {   //DB 연결 확인
                MySqlCommand cmd = new MySqlCommand(str, DBconn);
                cmd.ExecuteNonQuery();
            }
        }

        public static void serchUserData(string userID)
        {
            /*
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(strDB, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    UserData.gSerchData.serch_ID = DBread[1].ToString();
                    UserData.gSerchData.serch_Name = DBread[3].ToString();
                    UserData.gSerchData.serch_Se = DBread[5].ToString();
                    UserData.gSerchData.serch_Age = DBread[4].ToString();
                    UserData.gSerchData.serch_Phone = DBread[9].ToString();
                    UserData.gSerchData.serch_Weight = DBread[7].ToString();
                    UserData.gSerchData.serch_Height = DBread[6].ToString();
                    UserData.gSerchData.serch_BMI = DBread[8].ToString();
                }
                DBread.Close();
            }
            */

            Dictionary<string, object> dtQuery = new Dictionary<string, object>();
            dtQuery.Add("USER_ID", userID);

            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("USER_ID", 1);
            dtFidlds.Add("USER_NAME", 1);
            dtFidlds.Add("USER_AGE", 1);
            dtFidlds.Add("USER_GENDER", 1);
            dtFidlds.Add("USER_HEIGHT", 1);
            dtFidlds.Add("USER_WEIGHT", 1);
            dtFidlds.Add("USER_BMI", 1);
            dtFidlds.Add("USER_PHONE", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "CheckUserID");
            dtRequest.Add("Collection", "USER_INFO");

            dtRequest.Add("Query", dtQuery);
            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 1);

            networkManager.RequestServer(dtRequest, responseUSERdata);
        }

        public static void responseUSERdata(Dictionary<string, object> dtResponse)
        {
            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("USER_ID"))
                    {
                        // 로그인 완료.
                        UserData.gSerchData.serch_ID = dtData["USER_ID"].ToString();
                        UserData.gSerchData.serch_Name = dtData["USER_NAME"].ToString();
                        UserData.gSerchData.serch_Gender = dtData["USER_GENDER"].ToString();
                        UserData.gSerchData.serch_Age = dtData["USER_AGE"].ToString();
                        UserData.gSerchData.serch_Phone = dtData["USER_PHONE"].ToString();
                        UserData.gSerchData.serch_Weight = dtData["USER_WEIGHT"].ToString();
                        UserData.gSerchData.serch_Height = dtData["USER_HEIGHT"].ToString();
                        UserData.gSerchData.serch_BMI = dtData["USER_BMI"].ToString();
                    }

                }

            }
            finally
            {

            }
        }


        public static void selectUserDate(string userID)
        {
            string str = "select REG_DT from " + userID + "_TRN_ACT;";
            string strCheck = "                ";
            Boolean ch = false;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    if (ch)
                    {
                        if (strCheck.Substring(0, 10) != DBread[0].ToString().Substring(0 , 10))
                        {
                            strCheck = DBread[0].ToString();
                            UserData.gUSerExeDate[UserData.DATE_Count].gUserDate = strCheck.Substring(0, 10);
                            UserData.DATE_Count++;
                        }
                    }
                    else
                    {
                        strCheck = DBread[0].ToString();
                        UserData.gUSerExeDate[UserData.DATE_Count].gUserDate = strCheck.Substring(0, 10);
                        UserData.DATE_Count++;
                        ch = true;
                    }
                }
                DBread.Close();
            }
        }

        public static Boolean CountExeData(string strID)
        {
            Boolean rtn = false;
            string str = "select COUNT(NO) from " + strID + "_TRN_ACT";
            int num = 0;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[0].ToString());
                    if (num != 0)
                        rtn = true;
                }
                DBread.Close();
            }

            return rtn;
        }

        public static void selectUserEXE(string strID, string strDate)
        {
            string str = "select * from " + strID + "_TRN_ACT where DATE(REG_DT) = '" + strDate + "';";
            
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    UserData.gExeData[UserData.EXE_Count].gNo = DBread[0].ToString();
                    UserData.gExeData[UserData.EXE_Count].gMode = Convert.ToInt32(DBread[2].ToString());
                    UserData.gExeData[UserData.EXE_Count].gWeight = Convert.ToInt32(DBread[3].ToString());
                    UserData.gExeData[UserData.EXE_Count].gRepNo = Convert.ToInt32(DBread[4].ToString());
                    UserData.gExeData[UserData.EXE_Count].gSetNo = Convert.ToInt32(DBread[5].ToString());
                    UserData.gExeData[UserData.EXE_Count].gSpeed = Convert.ToDouble(DBread[6].ToString());
                    UserData.gExeData[UserData.EXE_Count].gPower = Convert.ToInt32(DBread[7].ToString());
                    UserData.gExeData[UserData.EXE_Count].gDateTime = DBread[8].ToString();

                    UserData.EXE_Count++;
                }
                DBread.Close();
            }
        }

        public static void selectUserEXEdata(string strID, string sNo, string endNo)
        {
            string str = "select * from " + strID + "_TRN_ACT where NO>=" + sNo + " AND NO<=" + endNo + ";" ;

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    UserData.gExeData[UserData.EXE_Count].gNo = DBread[0].ToString();
                    UserData.gExeData[UserData.EXE_Count].gMode = Convert.ToInt32(DBread[2].ToString());
                    UserData.gExeData[UserData.EXE_Count].gWeight = Convert.ToInt32(DBread[3].ToString());
                    UserData.gExeData[UserData.EXE_Count].gRepNo = Convert.ToInt32(DBread[4].ToString());
                    UserData.gExeData[UserData.EXE_Count].gSetNo = Convert.ToInt32(DBread[5].ToString());
                    UserData.gExeData[UserData.EXE_Count].gSpeed = Convert.ToDouble(DBread[6].ToString());
                    UserData.gExeData[UserData.EXE_Count].gPower = Convert.ToInt32(DBread[7].ToString());
                    UserData.gExeData[UserData.EXE_Count].gDateTime = DBread[8].ToString();

                    UserData.EXE_Count++;
                }
                DBread.Close();
            }
        }

        public static void selectUserName()
        {
            /*
            string str = "select USER_ID,USER_NAME from USER_INFO;";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    UserData.gUserData[UserData.ID_Count].gUserID = DBread[0].ToString();
                    UserData.gUserData[UserData.ID_Count++].gUserName = DBread[1].ToString();
                }
                DBread.Close();
            }
            */

            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("USER_ID", 1);
            dtFidlds.Add("USER_NAME", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "UserIDSerch");
            dtRequest.Add("Collection", "USER_INFO");

            //dtRequest.Add("Query", dtQuery);
            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 1000);

            networkManager.RequestServer(dtRequest, responseUSERID);
        }

        public static void responseUSERID(Dictionary<string, object> dtResponse)
        {
            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("USER_ID"))
                    {

                        UserData.gUserData[UserData.ID_Count].gUserID = dtData["USER_ID"].ToString();
                        UserData.gUserData[UserData.ID_Count++].gUserName = dtData["USER_NAME"].ToString();

                    }

                }

            }
            finally
            {

            }
        }

        public static void exeImageDataSet()
        {
            /*
            string str = "select * from EXE_INFO;";
            
            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();

                while (DBread.Read() == true)
                {
                    UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_No = Convert.ToInt32(DBread[1].ToString());
                    UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_Name = DBread[2].ToString();
                    UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_POS = Convert.ToInt32(DBread[3].ToString());
                    UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_INFO = DBread[4].ToString();
                    UserData.EXE_INFO_Count++;
                }
                DBread.Close();
            }
            */
            UserData.EXE_INFO_Count = 1;
            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("EXE_ID", 1);
            dtFidlds.Add("EXE_NAME", 1);
            dtFidlds.Add("EXE_POS", 1);
            dtFidlds.Add("EXE_INFO", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "responseImageData");
            dtRequest.Add("Collection", "EXE_INFO");

            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 100);

            networkManager.RequestServer(dtRequest, responseImageData);
        }

        public static void responseImageData(Dictionary<string, object> dtResponse)
        {
            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("EXE_ID"))
                    {

                        UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_No = Convert.ToInt32(dtData["EXE_ID"].ToString());
                        UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_Name = dtData["EXE_NAME"].ToString();
                        UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_POS = Convert.ToInt32(dtData["EXE_POS"].ToString());
                        UserData.gEXEinfo[UserData.EXE_INFO_Count].gEXE_INFO = dtData["EXE_INFO"].ToString();
                        UserData.EXE_INFO_Count++;

                    }

                }

            }
            finally
            {

            }
        }

        public static int exeImageDataCount()
        {
            int num = 0;
            string str = "select COUNT(NO) from TRN_PRO_SET;";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    num = Convert.ToInt32(DBread[0].ToString());
                }
                DBread.Close();
            }

            return num;
        }

        public static int TrnProSetData()
        {
            /*string str = "select * from TRN_PRO_SET;";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    UserData.gEXEProSet[num].gTRN_Mode = Convert.ToInt32(DBread[1].ToString());
                    UserData.gEXEProSet[num].gTRN_ID = Convert.ToInt32(DBread[2].ToString());
                    UserData.gEXEProSet[num].gTRN_Name = DBread[3].ToString();
                    num++;
                }
                DBread.Close();
            }
            */
            m_nTrnproSetNum = 0;
            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("TRN_ID", 1);
            dtFidlds.Add("TRN_PRO_ID", 1);
            dtFidlds.Add("TRN_PRO_NAME", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "responseImageData");
            dtRequest.Add("Collection", "TRN_PRO_SET");

            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 100);

            networkManager.RequestServer(dtRequest, responseTrnProSet);

            return m_nTrnproSetNum;
        }

        public static void responseTrnProSet(Dictionary<string, object> dtResponse)
        {
            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("TRN_ID"))
                    {

                        UserData.gEXEProSet[m_nTrnproSetNum].gTRN_Mode = Convert.ToInt32(dtData["TRN_ID"].ToString());
                        UserData.gEXEProSet[m_nTrnproSetNum].gTRN_ID = Convert.ToInt32(dtData["TRN_PRO_ID"].ToString());
                        UserData.gEXEProSet[m_nTrnproSetNum++].gTRN_Name = dtData["TRN_PRO_NAME"].ToString();

                    }

                }

            }
            finally
            {

            }
        }

        public static int TrnProSetNumData(int proID)
        {
            /*
            string str = "select * from TRN_PRO_NUM WHERE TRN_PRO_ID=" + proID + ";";

            if (DBconn.Ping())
            {
                MySqlDataReader DBread = new MySqlCommand(str, DBconn).ExecuteReader();
                while (DBread.Read() == true)
                {
                    UserData.gEXEProSetNum[num].gTRN_ID = Convert.ToInt32(DBread[1].ToString());
                    UserData.gEXEProSetNum[num].gEXE_NUM = Convert.ToInt32(DBread[2].ToString());
                    num++;
                }
                DBread.Close();
            }
            */
            m_nTrnproNum = 0;
            Dictionary<string, object> dtQuery = new Dictionary<string, object>();
            dtQuery.Add("TRN_PRO_ID", proID);

            Dictionary<string, object> dtFidlds = new Dictionary<string, object>();
            dtFidlds.Add("TRN_PRO_ID", 1);
            dtFidlds.Add("EXE_ID", 1);

            Dictionary<string, object> dtSort = new Dictionary<string, object>();
            dtFidlds.Add("_id", -1);

            Dictionary<string, object> dtRequest = new Dictionary<string, object>();
            dtRequest.Add("Type", "MongoDB");
            dtRequest.Add("SubType", "Find");
            dtRequest.Add("Name", "responseImageData");
            dtRequest.Add("Collection", "TRN_PRO_NUM");

            dtRequest.Add("Query", dtQuery);
            dtRequest.Add("Fields", dtFidlds);
            dtRequest.Add("Sort", dtSort);
            dtRequest.Add("Limit", 100);

            networkManager.RequestServer(dtRequest, responseTrnProSetNum);

            return m_nTrnproNum;
        }


        public static void responseTrnProSetNum(Dictionary<string, object> dtResponse)
        {
            var sData = MiniJSON.Json.Serialize(dtResponse);

            try
            {

                if (!dtResponse.ContainsKey("data")) return;

                foreach (var data in (List<object>)dtResponse["data"])
                {

                    var dtData = (Dictionary<string, object>)data;

                    if (dtData.ContainsKey("TRN_PRO_ID"))
                    {

                        UserData.gEXEProSetNum[m_nTrnproNum].gTRN_ID = Convert.ToInt32(dtData["TRN_PRO_ID"].ToString());
                        UserData.gEXEProSetNum[m_nTrnproNum].gEXE_NUM = Convert.ToInt32(dtData["EXE_ID"].ToString());
                        m_nTrnproNum++;
                    }

                }

            }
            finally
            {

            }
        }

    }
}
