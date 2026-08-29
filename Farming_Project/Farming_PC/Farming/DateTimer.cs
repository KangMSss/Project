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

            if (time.Hour >= 12)
            {
                strArray[0] = "오후";
                hour = time.Hour - 12;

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

        public static void GetWeatherData()
        {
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
    }
}
