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
        public static string SNODE_HOST_IP = "192.168.1.101";
        public static string CNODE_HOST_IP = "192.168.1.102";
        public static string ONODE_HOST_IP = "192.168.1.103";
        public static int HOST_PORT = 1470;
        public static Socket gClientSocket_S;
        public static Socket gClientSocket_C;
        public static Socket gClientSocket_O;

        public static Boolean gConnectNetwork_S = false;
        public static Boolean gConnectNetwork_C = false;
        public static Boolean gConnectNetwork_O = false;
        public static Boolean gNetworkState = false;
        
        public static Boolean gInsertDBData = false;

        public static int gSyncNodeS_ID = 1;
        public static int gSyncNodeC_ID = 2;
        public static int gSyncNodeO_ID = 3;

        //public static Socket gCbSock;
        public static byte[] gRecvBuffer_S = new byte[1024];
        public static byte[] gRecvBuffer_C = new byte[1024];
        public static byte[] gRecvBuffer_O = new byte[1024];
        public static int gRecvLength_S = 0;
        public static int gRecvLength_C = 0;
        public static int gRecvLength_O = 0;
        
        public static int gWeatherNum = 0;
        public static bool gWeatherNumber = false;
        public static int gSelectNum = 0;
        public static int gDays = 0;
        public static int gBorderSize = 0;
        public static int gKeepaliveCnt = 0;
        
        public static int gAlarmSNodeID = 0;
        public static int gSnsrNodeNum = 0;
        public static int gInSnsrNodeNum = 0;
        public static int gContNodeNum = 0;

        public static int gNodeDelete = 0;
        public static Boolean gDeleteSelect = false;

        public static Boolean gShowSensorData = false;

        public static string gMsgText = "";

        public static byte mProcessTrxFlag = CONST.MSG.MSG_ELSE;
        public static NODE_DATA_t[] gSensorNode_Data = new NODE_DATA_t[35];
        public static WEATHER_RCD_t[] gWeather_Data = new WEATHER_RCD_t[35];
        public static ALARM_DATA_t[] gAlarm_Data = new ALARM_DATA_t[35];
        public static CONT_NODE_t[] gControlNode_Data = new CONT_NODE_t[35];
        public static AUTO_CTRL_t[] gAutoControl_Data = new AUTO_CTRL_t[10];
        public static double[] gGraphData = new double[100];
        public static string[] gGraphDataTime = new string[100];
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
