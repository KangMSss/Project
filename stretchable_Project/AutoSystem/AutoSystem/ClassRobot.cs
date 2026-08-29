using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace AutoAling
{
    class ClassRobot
    {
		public static byte ConnectFAS(byte PortNo, int RobotNo)
		{   //로봇 Serial Port 연결
			byte rtn = PortNo;
			string n_sBoardRate = "115200";
			uint dwBaud;
			dwBaud = uint.Parse(n_sBoardRate);

			if (FASTECH.EziMOTIONPlusRLib.FAS_Connect(rtn, dwBaud) == 0)
			{
				//MessageBox.Show("Failed to connect");
				rtn = 0;
			}
			else
			{
				for (byte i = 0; i < FASTECH.EziMOTIONPlusRLib.MAX_SLAVE_NUMS; i++)
				{
					if (FASTECH.EziMOTIONPlusRLib.FAS_IsSlaveExist(rtn, i) != 0)
					{
						switch (RobotNo)
						{
							case 0:
								ClassCont.m_bConnected_X = true;
								break;
							case 1:
								ClassCont.m_bConnected_Y = true;
								break;
							case 2:
								ClassCont.m_bConnected_C = true;
								break;
							case 3:
								ClassCont.m_bConnected_Z = true;
								break;
							case 4:
								ClassCont.m_bConnected_UVW_X1 = true;
								break;
							case 5:
								ClassCont.m_bConnected_UVW_X2 = true;
								break;
							case 6:
								ClassCont.m_bConnected_UVW_Y = true;
								break;
						}
						break;
					}
				}
			}

			return rtn;
		}

		public static void ConnectRobot()
		{

            //로봇 통신 연결
			if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH) != 0)
			{   //X축 로봇 
				Thread.Sleep(100);
				ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_X_CH);
			}
			if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH) != 0)
			{   //Y축 로봇 
				Thread.Sleep(100);
				ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_Y_CH);
			}
			if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH) != 0)
			{   //C축 로봇 
				Thread.Sleep(100);
				ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_C_CH);
			}
            if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH) != 0)
            {   //Z축 로봇 
                Thread.Sleep(100);
                ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_Z_CH);
            }
            if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X1_CH) != 0)
            {   //UVW_X축 로봇 
                Thread.Sleep(100);
                ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X1_CH);
            }
            if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X2_CH) != 0)
            {   //UVW_Y축 로봇 
                Thread.Sleep(100);
                ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_X2_CH);
            }
            if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_Y_CH) != 0)
            {   //UVW_O축 로봇 
                Thread.Sleep(100);
                ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_UVW_Y_CH);
            }
			if (ConnectFAS(ClassCont.m_nPort_X, ClassCont.m_nPort_C_Z_CH) != 0)
			{   //UVW_O축 로봇 
				Thread.Sleep(100);
				ServoON(ClassCont.m_nPort_X, ClassCont.m_nPort_C_Z_CH);
			}

		}

        public static void ServoON(byte PortNo, byte PortNo_CH)
		{   //컨트롤러 ON
			int nRtn;

			nRtn = FASTECH.EziMOTIONPlusRLib.FAS_ServoEnable(PortNo, PortNo_CH, 1);
			if (nRtn != FASTECH.EziMOTIONPlusRLib.FMM_OK)
			{
				string strMsg;
				strMsg = "FAS_ServoEnable() \nReturned: " + nRtn.ToString();
				MessageBox.Show(strMsg, "Function Failed");
			}
		}

		public static void RobotSetOrigin(byte PortNo, byte PortNo_CH)
		{
			FASTECH.EziMOTIONPlusRLib.FAS_SetParameter(PortNo, PortNo_CH, 20, 1);
			Thread.Sleep(200);
			FASTECH.EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(PortNo, PortNo_CH);
			Thread.Sleep(200);
		}

		public static void RobotMoveJog(byte PortNo, byte PortNo_CH, bool Up_Down)
		{
			int nRtn;
			uint lVelocity;

			lVelocity = uint.Parse(ClassCont.m_nMove_Speed.ToString());

			if (Up_Down)
				nRtn = FASTECH.EziMOTIONPlusRLib.FAS_MoveVelocity(PortNo, PortNo_CH, lVelocity, 1);
			else
				nRtn = FASTECH.EziMOTIONPlusRLib.FAS_MoveVelocity(PortNo, PortNo_CH, lVelocity, 0);

			if (nRtn != FASTECH.EziMOTIONPlusRLib.FMM_OK)
			{
				string strMsg;
				strMsg = "FAS_MoveVelocity() \nReturned: " + nRtn.ToString();
				MessageBox.Show(strMsg, "Function Failed");
			}
		}

		public static void RobotMotorMove(byte PortNo, byte PortNo_CH, double Positions)
		{
			int nRtn;
			int lPosition;
			uint lVelocity;

            if(PortNo_CH == ClassCont.m_nPort_Z_CH)
                lPosition = Convert.ToInt32(Positions * 5000);
            else
                lPosition = Convert.ToInt32(Positions * 2000);

			lVelocity = uint.Parse(ClassCont.m_nMove_Speed.ToString());

			nRtn = FASTECH.EziMOTIONPlusRLib.FAS_MoveSingleAxisAbsPos(PortNo, PortNo_CH, lPosition, lVelocity);
			if (nRtn != FASTECH.EziMOTIONPlusRLib.FMM_OK)
			{
				string strMsg;
				strMsg = "FAS_MoveSingleAxisAbsPos() \nReturned: " + nRtn.ToString();
				MessageBox.Show(strMsg, "로봇이 이동중 입니다.");
			}
		}

		public static void RobotMoveStop(byte PortNo, byte PortNo_CH)
		{
			int nRtn;
			nRtn = FASTECH.EziMOTIONPlusRLib.FAS_MoveStop(PortNo, PortNo_CH);
			if (nRtn != FASTECH.EziMOTIONPlusRLib.FMM_OK)
			{
				string strMsg;
				strMsg = "FAS_MoveStop() \nReturned: " + nRtn.ToString();
				MessageBox.Show(strMsg, "Function Failed");
			}
		}

		public static double RobotPOS(byte PortNo, byte PortNo_CH)
		{
			double rtn = 0.0;
			int nums = 0;
			FASTECH.EziMOTIONPlusRLib.FAS_GetActualPos(PortNo, PortNo_CH, ref nums);

            if (PortNo_CH == ClassCont.m_nPort_Z_CH)
                rtn = nums * 0.0002;
            else if (PortNo_CH == ClassCont.m_nPort_UVW_X1_CH)
                rtn = nums * 0.0002;
            else if (PortNo_CH == ClassCont.m_nPort_UVW_X2_CH)
                rtn = nums * 0.0002;
            else if (PortNo_CH == ClassCont.m_nPort_UVW_Y_CH)
                rtn = nums * 0.0002;
            else
                rtn = nums * 0.0005;

            return rtn;
		}

		public static byte ServoAlram(byte PortNo, byte PortNo_CH)
        {
			byte rtn = 0;
			FASTECH.EziMOTIONPlusRLib.FAS_GetAlarmType(PortNo, PortNo_CH, ref rtn);

			return rtn;
        }

		public static void AllMotorStop(byte PortNo)
        {
            FASTECH.EziMOTIONPlusRLib.FAS_AllMoveStop(PortNo);
        }

        public static void AllMotorOcal(byte PortNo)
        {
            FASTECH.EziMOTIONPlusRLib.FAS_AllMoveOriginSingleAxis(PortNo);
        }

        public static void UVW_RobotMove(byte PortNo, double Pos_X1, double Pos_X2, double Pos_Y)
        {
            int nRtn;
            uint lVelocity = 3000;
            byte Control_No = 3;

            ClassCont.n_NOW_Pos_UVW[0] = Convert.ToInt32(Pos_X1 * 5000);
            ClassCont.n_NOW_Pos_UVW[1] = Convert.ToInt32(Pos_X2 * 5000);
            ClassCont.n_NOW_Pos_UVW[2] = Convert.ToInt32(Pos_Y * 5000);

            nRtn = FASTECH.EziMOTIONPlusRLib.FAS_MoveLinearAbsPos(PortNo, Control_No, ClassCont.m_nPort_UVW, ClassCont.n_NOW_Pos_UVW, lVelocity, 100);
            if (nRtn != FASTECH.EziMOTIONPlusRLib.FMM_OK)
            {
                string strMsg;
                strMsg = "FAS_MoveSingleAxisAbsPos() \nReturned: " + nRtn.ToString();
                MessageBox.Show(strMsg, "Function Failed");
            }
        }
	}
}
