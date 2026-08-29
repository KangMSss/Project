using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoAling
{
    class ClassCont
    {
		public static byte m_nPort_X = 10;

		public static byte m_nPort_X_CH = 0;
		public static byte m_nPort_Y_CH = 1;
		public static byte m_nPort_C_CH = 2;
		public static byte m_nPort_Z_CH = 3;
		public static byte m_nPort_UVW_X1_CH = 4;
		public static byte m_nPort_UVW_X2_CH = 5;
		public static byte m_nPort_UVW_Y_CH = 6;
		public static byte m_nPort_C_Z_CH = 9;

		public static byte[] m_nPort_UVW = {4,5,6 };

        public static bool m_bConnected_X = false;
		public static bool m_bConnected_Y = false;
		public static bool m_bConnected_C = false;
		public static bool m_bConnected_Z = false;
		public static bool m_bConnected_UVW_X1 = false;
		public static bool m_bConnected_UVW_X2 = false;
		public static bool m_bConnected_UVW_Y = false;
        
        //public static bool m_bMoving_X = false;
        //public static bool m_bMoving_Y = false;
        //public static bool m_bMoving_C = false;
        //public static bool m_bMoving_Z = false;
        //public static bool m_bMoving_UVW = false;


        public static double n_NOW_Pos_X = 0.0;
		public static double n_NOW_Pos_Y = 0.0;
		public static double n_NOW_Pos_C = 0.0;
		public static double n_NOW_Pos_C_Z = 0.0;
		public static double n_NOW_Pos_Z = 0.0;
		public static double n_NOW_Pos_UVW_X1 = 0.0;
		public static double n_NOW_Pos_UVW_X2 = 0.0;
		public static double n_NOW_Pos_UVW_Y = 0.0;

        public static double n_Moving_Pos_X = 0.0;
        public static double n_Moving_Pos_Y = 0.0;
        public static double n_Moving_Pos_C = 0.0;
		public static double n_Moving_Pos_C_Z = 0.0;
		public static double n_Moving_Pos_Z = 0.0;
        public static double n_Moving_Pos_UVW_X1 = 0.0;
        public static double n_Moving_Pos_UVW_X2 = 0.0;
        public static double n_Moving_Pos_UVW_Y = 0.0;

        public static double n_NOW_AutoPos_X = 0.0;
		public static double n_NOW_AutoPos_Y = 0.0;
		public static double n_NOW_AutoPos_C = 0.0;
		public static double n_NOW_AutoPos_Z = 0.0;
		public static double n_NOW_AutoPos_UVW_X1 = 0.0;
		public static double n_NOW_AutoPos_UVW_X2 = 0.0;
		public static double n_NOW_AutoPos_UVW_Y = 0.0;

		public static int[] n_NOW_Pos_UVW = {0, 0, 0};


        public static int m_nMove_Speed = 3000;
	}
}
