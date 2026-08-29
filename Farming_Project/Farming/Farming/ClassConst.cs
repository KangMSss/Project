using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Farming
{
    class CONST
    {
        public class MSG
        {
            public const byte MSG_REQUEST = 0;
            public const byte MSG_RESPONSE = 1;
            public const byte MSG_MODE = 2;

            public const byte SENSOR_SINKNODE = 1;
            public const byte CONTROL_SINKNODE = 2;
            public const byte OUT_SINKNODE = 3;

            public const byte SENSOR_NUM = 2;

            public const byte SENSOR_NODE_NORAML = 1;
            public const byte SENSOR_NODE_ABNORMAL = 2;

            public const byte FRAME_SENSOR = 0;
            public const byte FRAME_CHANNEL = 1;
            public const byte FRAME_COMMON = 2;
            public const byte FRAME_CONTROL = 3;

            public const byte MAX_SNSRNODE = 6;
            public const byte MAX_CONTNODE = 3;

            public const byte MSG_UPDATE = 1;
            public const byte MSG_ELSE = 0;

            public const byte SNSR_NODE_REG = 1;
            public const byte CONT_NODE_REG = 2;

            public const byte PASSIVE_MODE = 0;
            public const byte ACTIVE_MODE = 1;
            public const byte EVENT_MODE = 2;
            public const byte PC_MODE = 3;
            public const byte GUI_MODE = 4;
            public const byte MANUAL_CTRL = 5;
            public const byte AUTO_CTRL = 6;
            public const byte SENSOR_RCD = 7;
            public const byte SENSOR_ALRM_RCD = 8;
            public const byte CHANNEL_RCD = 9;
            public const byte MIDDLE_UPDATE = 10;

            public const byte KEEPALIVE_CNT = 6;

            public const UInt16 RCD_START = 0xFA;
            public const UInt16 RCD_END = 0xFB;

            public const byte MIDD_START1 = 0xAA;
            public const byte MIDD_START2 = 0xAB;
            public const byte MIDD_START3 = 0xAC;

            public const byte MIDD_DATA1 = 0xBB;
            public const byte MIDD_DATA2 = 0xBC;
            public const byte MIDD_DATA3 = 0xBD;

            public const byte MIDD_END1 = 0xEC;
            public const byte MIDD_END2 = 0xED;
            public const byte MIDD_END3 = 0xEE;

            public const byte MIDD_SEND1 = 0xCA;
            public const byte MIDD_SEND2 = 0xCB;
            public const byte MIDD_SEND3 = 0xCC;

            public const byte CONT_RECIVE1 = 0xA1;
            public const byte CONT_RECIVE2 = 0xA2;
            public const byte CONT_RECIVE3 = 0xA3;
            public const byte CONT_RECIVE4 = 0xA4;
            public const byte CONT_RECIVE5 = 0xA5;
            public const byte CONT_RECIVE6 = 0xA6;
            public const byte CONT_RECIVE7 = 0xA7;
            public const byte CONT_RECIVE8 = 0xA8;
            public const byte CONT_RECIVE9 = 0xA9;

            public const byte MIDD_SEND4 = 0xA0;
            public const byte MIDD_SEND5 = 0x01;

            public const byte MIDD_CONTROL = 0x11;
            public const byte MIDD_CONT_ID = 0x01;
            public const byte MIDD_ACT1_ID = 0x01;
            public const byte MIDD_ACT2_ID = 0x02;
            public const byte MIDD_ACT_ON = 0x01;
            public const byte MIDD_ACT_OFF = 0x00;

            public const UInt16 HOST_ID = 0x30;

            public const int MAX_RCD_NO = 10000;

            public const int MAX_MSG_SIZE = 4096;

            public const UInt16 UPDATE_SIZE = 1024;

            //TCP 통신 싱크노드 관련
            public const byte SYNC_NODE_STX = 0xAA;
            public const byte SYNC_NODE_ETX = 0xCC;
            public const byte MESSAGE_DB_SEND = 0x01;
            public const byte MESSAGE_DB_RECV = 0x02;
            public const byte MESSAGE_KEEPALIVE = 0x03;
            public const byte MESSAGE_TYPE_SEND = 0x04;
            public const byte MESSAGE_TYPE_RECV = 0x05;
            public const byte MESSAGE_NOTIFY_RECV = 0x06;
            public const byte MESSAGE_NOTIFY_SEND = 0x07;
            public const byte MESSAGE_KEEPALIVE_SEND = 0x0A;

            public const byte MESSAGE_SNODE = 0;
            public const byte MESSAGE_CNODE = 1;
            public const byte MESSAGE_NODE_DELETE = 0;

            public const byte SENSOR_MIN_SELECT = 1;
            public const byte SENSOR_MAX_SELECT = 2;
            public const byte CONTROL_SELECT = 3;
            public const byte CONTROL_SELECT_RANGE = 4;

            public const int NODE_AREA_NUM = 35;

            public const byte ALARM_NARMAL = 1;
            public const byte ALARM_MIN_1 = 11;
            public const byte ALARM_MIN_2 = 12;
            public const byte ALARM_MIN_3 = 13;
            public const byte ALARM_MIN_4 = 14;
            public const byte ALARM_MIN_NARMAL = 15;

            public const byte ALARM_MAX_1 = 21;
            public const byte ALARM_MAX_2 = 22;
            public const byte ALARM_MAX_3 = 23;
            public const byte ALARM_MAX_4 = 24;
            public const byte ALARM_MAX_NARMAL = 25;

            public const byte DB_SERCH_MONTH = 1;
            public const byte DB_SERCH_DAY = 2;
            public const byte DB_SERCH_HOUR12 = 3;
            public const byte DB_SERCH_HOUR8 = 4;
            public const byte DB_SERCH_HOUR6 = 5;
            public const byte DB_SERCH_HOUR4 = 6;
            public const byte DB_SERCH_HOUR3 = 7;
            public const byte DB_SERCH_HOUR2 = 8;
            public const byte DB_SERCH_HOUR1 = 9;
            public const byte DB_SERCH_MINUTE10 = 10;
            public const byte DB_SERCH_MINUTE15 = 11;
            public const byte DB_SERCH_MINUTE20 = 12;
            public const byte DB_SERCH_MINUTE30 = 13;

            public const byte DATA_TYPE_SENSOR = 1;
            public const byte DATA_TYPE_WEATHER = 2;
        }
    }
}
