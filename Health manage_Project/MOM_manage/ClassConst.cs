using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOM_manage
{
    public class UserData
    {
        public static Boolean LoginCheck;
        public static Boolean SerchCheck;
        public static int ID_Count;
        public static int DATE_Count;
        public static int EXE_Count;
        public static int EXE_INFO_Count;

        public static USER_DATA_t[] gUserData = new USER_DATA_t[4052];
        public static EXE_DATA_t[] gExeData = new EXE_DATA_t[4052];
        public static TRN_POS_NO_t[] gTrnPosNo = new TRN_POS_NO_t[4052];
        public static USER_EXE_DATE_t[] gUSerExeDate = new USER_EXE_DATE_t[4052];
        public static SERCH_DATA_t gSerchData;

        public static EXE_IMAGE_INFO_t[] gEXEinfo = new EXE_IMAGE_INFO_t[256];

        public static EXE_PR0_SET_t[] gEXEProSet = new EXE_PR0_SET_t[256];
        public static EXE_PR0_SET_NUM_t[] gEXEProSetNum = new EXE_PR0_SET_NUM_t[256];
    }

    public struct USER_DATA_t
    {
        public string gUserName;
        public string gUserID;
    } ;

    public struct TRN_POS_NO_t
    {
        public string gStratNo;
        public string gEndNo;
    } ;

    public struct EXE_DATA_t
    {
        public int gRepNo;
        public int gSetNo;
        public int gWeight;
        public double gSpeed;
        public int gPower;
        public int gMode;
        public string gDateTime;
        public string gNo;
    } ;

    public struct SERCH_DATA_t
    {
        public string serch_ID;
        public string serch_Name;
        public string serch_Gender;
        public string serch_Age;
        public string serch_Phone;
        public string serch_Weight;
        public string serch_Height;
        public string serch_BMI;
    } ;

    public struct USER_EXE_DATE_t
    {
        public string gUserDate;
    } ;

    public struct EXE_IMAGE_INFO_t
    {
        public int gEXE_No;
        public string gEXE_Name;
        public int gEXE_POS;
        public string gEXE_INFO;
    } ;

    public struct EXE_PR0_SET_t
    {
        public int gTRN_ID;
        public int gTRN_Mode;
        public string gTRN_Name;
    } ;

    public struct EXE_PR0_SET_NUM_t
    {
        public int gTRN_ID;
        public int gEXE_NUM;
    } ;
}
