using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RohdeSchwarz.RsInstrument;

namespace NetworkPro
{
    class GlobalClass
    {
        public static bool g_bLoginCheck = false;
        public static bool g_TracechangeCheck = false;
        public static bool g_Standard_Data_Check = false;
        public static bool g_ZNB_driver = false;
        public static RsInstrument instrument;

        public static int g_nTrace = 0;
        public static int g_nDataMode = 1;
        public static int g_nOKMarking = 0;
        public static int g_nDelayTime = 0;
        public static int g_nAgingTime = 0;
        public static int g_nTraceChangeCnt = 0;

        public static double g_nMargin = 0.0;

        public static string g_nChnnel = "";
        public static string g_sIPAddress = "";
        public static string g_sFilepath = "";
        public static string g_sSerialPort = "";
        public static string g_sPassword = "";
        public static string g_sFileNames = System.Windows.Forms.Application.StartupPath + "\\Setting\\UserSet.txt";
        public static string g_sFileTrcae = System.Windows.Forms.Application.StartupPath + "\\Setting\\Trace_Marker.txt";
        public static string g_sNowStatusCount = System.Windows.Forms.Application.StartupPath + "\\Setting\\Status.txt";
        public static string g_sStandardData = System.Windows.Forms.Application.StartupPath + "\\Setting\\StandarData.csv";
        public static bool g_bSettingComplete = false;
        public static SET_DATA_VALUE[] g_sGetRS_Data = new SET_DATA_VALUE[30];
        public static SET_DATA_SPEC[] g_sSpecRS_Data = new SET_DATA_SPEC[30];

        public static SET_STANDARD_DATA[] g_Standard_Val = new SET_STANDARD_DATA[30];

        public struct SET_DATA_VALUE
        {
            public string TraceName;
            public double MK1_X;
            public double MK1_Y;
            public bool MK1_Result;
            public double MK2_X;
            public double MK2_Y;
            public bool MK2_Result;
            public double MK3_X;
            public double MK3_Y;
            public bool MK3_Result;
            public double MK4_X;
            public double MK4_Y;
            public bool MK4_Result;
            public double MK5_X;
            public double MK5_Y;
            public bool MK5_Result;
        };

        public struct SET_DATA_SPEC
        {
            public string TraceName;
            public int MK_Count;
            public double MK1_Y_MIN;
            public double MK1_Y_MAX;
            public double MK2_Y_MIN;
            public double MK2_Y_MAX;
            public double MK3_Y_MIN;
            public double MK3_Y_MAX;
            public double MK4_Y_MIN;
            public double MK4_Y_MAX;
            public double MK5_Y_MIN;
            public double MK5_Y_MAX;
        };

        public struct SET_STANDARD_DATA
        {
            public string TraceName;
            public int Point_Count;
            public double[] Value;
        };
    }
}
