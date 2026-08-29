using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Xml;

namespace Farming
{
    class DateTimer
    {
        public static string[] GetCurrentTime()
        {
            string[] strArray = new string[4];
            DateTime time;

            time = DateTime.Now;
            int hour = 0;

            if (time.Hour > 12)
            {
                strArray[0] = "오후";
                hour = time.Hour - 12;
                if (hour == 0)
                    hour = 12;

                strArray[2] = hour.ToString("00") + "시 " + DateTime.Now.ToString("mm분 ss초");
            }
            else
            {
                strArray[0] = "오전";
                strArray[2] = DateTime.Now.ToString("HH시 mm분 ss초");
            }
            strArray[1] = DateTime.Now.ToString("yyyy년 MM월 dd일");
            strArray[3] = DateTime.Now.ToString("MM월 dd일");

            return strArray;
        }

        public static string LunisolarDate1(DateTime dateConvert)
        {
            bool leapMonthed = false;

            KoreanLunisolarCalendar ksc = new KoreanLunisolarCalendar();

            int lunarYear = ksc.GetYear(dateConvert);
            int lunarMonth = ksc.GetMonth(dateConvert);
            int lunarDay = ksc.GetDayOfMonth(dateConvert);

            if (ksc.GetMonthsInYear(lunarYear) > 12)
            {
                leapMonthed = ksc.IsLeapMonth(lunarYear, lunarMonth);
                int leapMonth = ksc.GetLeapMonth(lunarYear);

                if (lunarMonth >= leapMonth)
                    lunarMonth--;
            }

            return (leapMonthed ? "*" : "") + lunarMonth.ToString() + "월" + lunarDay.ToString() + "일";
        }

        public static void NetworkCheck()
        {
            XmlDocument xDoc = new System.Xml.XmlDocument();

            try
            {
                xDoc.Load("http://www.kma.go.kr/wid/queryDFSRSS.jsp?zone=4127361000");
                GCLASS.gNetworkState = true;
            }
            catch
            {
                GCLASS.gNetworkState = false;
                return;
            }
        }

        public static void GetWeatherData()
        {
            /*
            XMLCLASS.hourList = null;
            XMLCLASS.dayList = null;
            XMLCLASS.tempList = null;
            XMLCLASS.tempMaxList = null;
            XMLCLASS.tempMinList = null;
            XMLCLASS.weatherList = null;
            XMLCLASS.wsList = null;
            XMLCLASS.rainList = null;
            XMLCLASS.humiList = null;
            XMLCLASS.wdList = null;
            XMLCLASS.wdEnList = null;
            XMLCLASS.skyList = null;
            */
            XmlDocument xDoc = new System.Xml.XmlDocument();

            try
            {
                xDoc.Load("http://www.kma.go.kr/wid/queryDFSRSS.jsp?zone=4127361000");
            }
            catch
            {
                return;
            }
            
            XMLCLASS.hourList = xDoc.GetElementsByTagName("hour");
            XMLCLASS.dayList = xDoc.GetElementsByTagName("day");
            XMLCLASS.tempList = xDoc.GetElementsByTagName("temp");
            XMLCLASS.tempMaxList = xDoc.GetElementsByTagName("tmx");
            XMLCLASS.tempMinList = xDoc.GetElementsByTagName("tmn");
            XMLCLASS.weatherList = xDoc.GetElementsByTagName("wfKor");
            XMLCLASS.wsList = xDoc.GetElementsByTagName("ws");
            XMLCLASS.rainList = xDoc.GetElementsByTagName("pop");
            XMLCLASS.humiList = xDoc.GetElementsByTagName("reh");
            XMLCLASS.wdList = xDoc.GetElementsByTagName("wdKor");
            XMLCLASS.wdEnList = xDoc.GetElementsByTagName("wdEn");
            XMLCLASS.skyList = xDoc.GetElementsByTagName("sky");
        }

        public static void ClearNowweather()
        {
            DBControl.insertDB("delete from tb_weather_now;", true);
            DBControl.insertDB("delete from tb_weather_now;", false);
        }

        public static void InsertNowweather()
        {
            string insertW = "";
            string date = "";
            int dayNum = 0;

            for (int i = 0; i < XMLCLASS.hourList.Count; i++)
            {
                dayNum = Convert.ToInt32(XMLCLASS.dayList[i].InnerText);
                if (dayNum == 0)
                    if (XMLCLASS.hourList[i].InnerText != "24")
                        date = System.DateTime.Now.ToString("yyyy") + "-" + System.DateTime.Now.ToString("MM") + "-" + System.DateTime.Now.ToString("dd") + " " + XMLCLASS.hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(1).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(1).ToString("MM") + "-" + System.DateTime.Now.AddDays(1).ToString("dd") + " 00:00:00";
                else if (dayNum == 1)
                    if (XMLCLASS.hourList[i].InnerText != "24")
                        date = System.DateTime.Now.AddDays(1).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(1).ToString("MM") + "-" + System.DateTime.Now.AddDays(1).ToString("dd") + " " + XMLCLASS.hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(2).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(2).ToString("MM") + "-" + System.DateTime.Now.AddDays(2).ToString("dd") + " 00:00:00";
                else
                    if (XMLCLASS.hourList[i].InnerText != "24")
                        date = System.DateTime.Now.AddDays(2).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(2).ToString("MM") + "-" + System.DateTime.Now.AddDays(2).ToString("dd") + " " + XMLCLASS.hourList[i].InnerText + ":00:00";
                    else
                        date = System.DateTime.Now.AddDays(3).ToString("yyyy") + "-" + System.DateTime.Now.AddDays(3).ToString("MM") + "-" + System.DateTime.Now.AddDays(3).ToString("dd") + " 00:00:00";

                insertW = "insert into tb_weather_now values(" + (i+1) + ", " + XMLCLASS.tempList[i].InnerText + ", " + XMLCLASS.humiList[i].InnerText + ", " +
                   XMLCLASS.rainList[i].InnerText + ", " + XMLCLASS.skyList[i].InnerText + ", " + XMLCLASS.wsList[i].InnerText + ", '" + XMLCLASS.wdEnList[i].InnerText + "', '" + date + "');";

                DBControl.insertDB(insertW, true);
                DBControl.insertDB(insertW, false);
            }
        }
    }
}
