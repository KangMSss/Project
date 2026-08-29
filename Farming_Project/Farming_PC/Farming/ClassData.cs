using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Xml;

namespace Farming
{
    public class GCLASS
    {
        public static string HOST_IP = "192.168.1.101";
        public static int HOST_PORT = 1470;
        public static Socket gClientSocket;
        public static Socket gCbSock;
        public static byte[] gRecvBuffer = new byte[1024];
        public static int gRecvLength = 0;
        public static int gSyncNode_ID = 1;
        public static int gWeatherNum = 0;
        public static bool gWeatherNumber = false;
        public static int gSelectNum = 0;
        public static int gDays = 0;
        public static int gBorderSize = 3;
        public static int gKeepaliveCnt = 0;
        public static Boolean gConnectNetwork = false;
        public static int gAlarmSNodeID = 0;

        public static byte mProcessTrxFlag = CONST.MSG.MSG_ELSE;
        public static NODE_DATA_t[] gSensorNode_Data = new NODE_DATA_t[35];
        public static WEATHER_RCD_t[] gWeather_Data = new WEATHER_RCD_t[35];
    }

    public class XMLCLASS
    {
        public static XmlNodeList hourList;
        public static XmlNodeList dayList;
        public static XmlNodeList tempList;
        public static XmlNodeList tempMaxList;
        public static XmlNodeList tempMinList;
        public static XmlNodeList weatherList;
        public static XmlNodeList wsList;
        public static XmlNodeList rainList;
        public static XmlNodeList humiList;
        public static XmlNodeList wdList;
        public static XmlNodeList wdEnList;
        public static XmlNodeList skyList;
    }

}
