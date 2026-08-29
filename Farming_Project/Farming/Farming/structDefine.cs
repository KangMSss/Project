using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Farming
{
    public struct SENSOR_NODE_ACTIVE_PAYLOAD_t
    {
        public UInt16 activeType;
        public UInt16 timeValue;
    };

    public struct SENSOR_EVENT_INFO_t
    {
        public UInt16 sensorId;
        public byte sensorType;
        public byte eventType;
        public Int32 eventValue;
    };

    public struct SENSOR_NODE_EVENT_PAYLOAD_t
    {
        public UInt32 sensorNum;
    };

    public struct SENSOR_NODE_REQ_t
    {
        public byte frameCtrl;
        public byte messageType;
        public byte monitorMode;
        public byte rsvd;
        public UInt16 hostId;
        public UInt16 gatewayId;
        public UInt16 sensorNodeId;
        public UInt16 messageLength;
    };

    public struct CHANNEL_MANUAL_PAYLOAD_t
    {
        public UInt32 channelValue;
    };

    public struct CHANNEL_AUTO_PAYLOAD_t
    {
        public byte sHour;
        public byte sMin;
        public byte eHour;
        public byte eMin;
    };

    public struct CHANNEL_REQ_t
    {
        public byte frameCtrl;
        public byte messageType;
        public byte monitorMode;
        public byte rsvd;
        public UInt16 hostId;
        public UInt16 gatewayId;
        public UInt16 channelId;
        public UInt16 messageLength;
    };

    public struct SENSOR_DATA_INFO_t
    {
        public byte sensorId;
        public byte sensorType;
        public byte eventType;
        public byte eventValue;
        public byte eventYn;
    };

    public struct SAVE_SENSOR_DATA_INFO_t
    {
        public UInt16 sensorNodeId;
        public UInt16 sensorId;
        public UInt16 sensorType;
        public UInt16 eventType;
        public Int32 eventValue;
    };

    public struct SENSOR_NODE_INFO_t
    {
        public UInt16 sensorNodeId;
        public byte sensorNodeState;
        public byte swVer;
        public UInt16 cycle;
        public UInt16 sensorNum;
    } ;

    public struct SENSOR_RCD_t
    {
        public UInt16 nodeId;
        public UInt16 sensorId;
        public UInt16 sensorType;
        public UInt16 sensorState;
        public Int32 sensorVal;
        public byte[] rcdDate;
    } ;

    public struct SENSOR_ALARM_RCD_t
    {
        public UInt16 nodeId;
        public UInt16 sensorId;
        public UInt32 sensorType;
        public Int32 sensorValue;
        public byte[] rcdDate;
        public byte[] reason;
    } ;
    public struct SENSOR_NODE_RESPONSE_t
    {
        public byte frameCtrl;
        public byte messageType;
        public byte monitorMode;
        public byte rsvd;
        public UInt16 hostId;
        public UInt16 gatewayId;
        public UInt16 snodeNum;
        public UInt16 messageLength;
    };

    public struct CHANNEL_INFO_t
    {
        public UInt16 channelId;
        public byte channelType;
        public byte channelState;
        public UInt32 channelValue;
    };

    public struct CHANNEL_RCD_t
    {
        public UInt16 channelId;
        public UInt16 channelType;
        public UInt16 channelState;
        public Int16 channelValue;
        public byte[] rcdDate;
    } ;

    public struct CHANNEL_RESPONSE_t
    {
        public byte frameCtrl;
        public byte messageType;
        public byte monitorMode;
        public byte rsvd;
        public UInt16 hostId;
        public UInt16 gatewayId;
        public UInt16 chNum;
        public UInt16 messageLength;
    };


    public struct SYNC_NODE_NETWORK_t
    {
        public byte SyncNode_ID;
        public byte SyncNode_Ver;
        public byte S_NODE_NO;
        public byte I_NODE_NO;
        public byte[] SnsrNode_ID;
        public byte[] SnsrNode_State;
        public byte[] SnsrNode_No;
        public byte[] Snsr_ID;
        public byte[] Snsr_Type;
        public byte[] Snsr_State;
        public byte[] IONode_ID;
        public byte[] IONode_State;
        public byte[] IONode_NO;
        public byte[] Act_ID;
        public byte[] ACT_TYPE;
        public byte[] ACT_State;
        public byte[] ACT_Value;
    };


    public struct SYNC_NODE_NOTIFY_t
    {
        public byte SyncNode_ID;
        public byte SN_IO;
        public byte NODE_ID;
        public byte NODE_STATE;
        public byte NODE_NO;
        public byte[] SN_Act_ID;
        public byte[] SN_ACT_TYPE;
        public byte[] SN_ACT_State;
        public byte[] SN_ACT_Value1;
        public byte[] SN_ACT_Value2;
    };

    public struct NODE_DATA_t
    {
        public int SINK_NODE_ID;
        public int NODE_ID;
        public int NODE_NUM;
        public int NODE_STATE;
        public Boolean DataRecive;
        public int[] Sensor_ID;
        public int[] Sensor_Type;
        public string[] REG_Date;
        public string[] Alarm_Date;
        public double[] Sensor_Min;
        public double[] Sensor_Max;
        public int[] Sensor_Set_USE;
        public double[] Sensor_Value;
        public int[] Sensor_State;
    };

    public struct CONT_NODE_t
    {
        public int SINK_NODE_ID;
        public int NODE_ID;
        public int NODE_STATE;
        public int NODE_NUM;
        public int Control_ID;
        public int Control_Type;
        public int Control_Val;
        public string REG_DT;
    } ;

    public struct AUTO_CTRL_t
    {
        public int AUTO_CTRL_NO;
        public int SINK_NODE_ID;
        public int NODE_ID;
        public int Control_ID;
        public int Control_Type;
        public int Control_Start;
        public int Control_End;
        public string Start_Day;
        public string End_Day;
        public string Set_Week;
        public string Start_Time;
        public string End_Time;
    } ;

    public struct ALARM_DATA_t
    {
        public int NODE_ID;
        public int[] Sensor_ID;
        public int[] Alarm_Cnt;
        public int[] ResetAlarm_Cnt;
    };

    public struct WEATHER_RCD_t
    {
        public double Temp;
        public double TempMin;
        public double TempMax;
        public double Humi;
        public double Rain;
        public double Snow;
        public int Cloud;
        public double WS;
        public string WD;
        public string Date;
        public int Day;
        public int Month;
        public int hour;
    } ;

    class structDefine
    {
    }
}
