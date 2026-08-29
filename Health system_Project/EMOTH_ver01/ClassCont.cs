using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMOTH_ver01
{
    class ClassCont
    {
        public static Boolean g_LoginCheck = false;     //로그인 상태 확인, 게스트 모드 일 경우 false
        public static int g_Screen_Num = 0;
        public static String g_User_ID;
        public static int g_Weight = 100;
        public static Boolean g_Weight_Set = false;

        public static int g_ExeMode = 0;

        public static int g_BodyCount = 0;

        public static int[] g_Add_List_Number = new int[20];
        public static int g_Add_List_Count = 0;

        public static int g_Exe_Trn_Pro_Type = 0;
        public static EXE_TRN_PR0_t[] g_Exe_Trn_Pro = new EXE_TRN_PR0_t[100];
        public static int g_Exe_Trn_Pro_Count = 0;

        public static EXE_TRN_PR0_DATA_t[] g_Exe_Trn_Pro_Data = new EXE_TRN_PR0_DATA_t[1024];
        public static int g_Exe_Trn_Pro_Data_Count = 0;

        public static String[] g_StrBodyText = new String[]{
            "",
            "Core fly",
            "Cross crawl",
            "Power fly",
            "Revolved shoulder pass",
            "Seated inner shoulder",
            "Standing inner shoulder",
            "Standing arm curl",
            "Standing outer shoulder",
            "Butter fly sweep",
            "Backhand extension",
            "Tricep press downs",
            "Bent row",
            "Seated oor row",
            "Pull down",
            "underhand sweep",
            "Crosscourt smash",
            "Lunge to push",
            "Catch to throw",
            "Mogul soar",
            "Quick turn",
            "Power cycle",
            "Knee lift",
            "Kneeling leg curl",
            "Knee curl",
            "Outer thigh",
            "Riverse leg lift",
            "Standing leg extension",
            "Core quad extension",
            "Heel lift"
        };

        public static int[] g_BodyNum = new int[]{
            0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
            10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
            20, 21, 22, 23, 24, 25, 26 ,27 ,28, 29
        };

        public static int[] g_BodyPart = new int[]{
            0,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,    //상체
            3, 3, 3, 3,                                     //하체
            2 ,2, 2, 2, 2, 2, 2, 2, 2, 2                    //상하체
        };

        public struct EXE_TRN_PR0_t
        {
            public int gTRN_ID;
            public int gTRN_Mode;
            public string gTRN_Name;
        };

        public struct EXE_TRN_PR0_DATA_t
        {
            public int gTRN_ID;
            public int gTRN__PRO_ID;
            public int gTRN_Num;
        };
    }
}
