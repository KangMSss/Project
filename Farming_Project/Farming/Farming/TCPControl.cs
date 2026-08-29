using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Threading;

namespace Farming
{
    class TCPControl
    {
        public class AsyncObject
        {
            public Byte[] Buffer;
            public Socket WorkingSocket;
            public AsyncObject(Int32 bufferSize)
            {
                this.Buffer = new Byte[bufferSize];
            }
        }

        public static Boolean Network_Connect = false;
        public static Boolean Network_COnnect_OK = false;

        static private Boolean g_Connected;
        static private AsyncCallback m_fnReceiveHandler_S;
        static private AsyncCallback m_fnSendHandler_S;

        //**********************Network 연결*********************************************
        public static void TcpConnect_S()
        {
            m_fnReceiveHandler_S = new AsyncCallback(handleDataReceive_S);
            m_fnSendHandler_S = new AsyncCallback(handleDataSend_S);
            GCLASS.gClientSocket_S = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);

            Boolean isConnected = false;
            try
            {
                // 연결 시도
                GCLASS.gClientSocket_S.Connect(GCLASS.SNODE_HOST_IP, GCLASS.HOST_PORT);

                // 연결 성공
                isConnected = true;
                GCLASS.gConnectNetwork_S = true;
            }
            catch
            {
                // 연결 실패 (연결 도중 오류가 발생함)
                isConnected = false;
                return;
            }
            g_Connected = isConnected;

            if (isConnected)
            {
                // 4096 바이트의 크기를 갖는 바이트 배열을 가진 AsyncObject 클래스 생성
                AsyncObject ao = new AsyncObject(4096);

                // 작업 중인 소켓을 저장하기 위해 sockClient 할당
                ao.WorkingSocket = GCLASS.gClientSocket_S;

                // 비동기적으로 들어오는 자료를 수신하기 위해 BeginReceive 메서드 사용!
                GCLASS.gClientSocket_S.BeginReceive(ao.Buffer, 0, ao.Buffer.Length, SocketFlags.None, m_fnReceiveHandler_S, ao);
            }
        }

        static private void handleDataReceive_S(IAsyncResult ar)
        {
            // 넘겨진 추가 정보를 가져옵니다.
            // AsyncState 속성의 자료형은 Object 형식이기 때문에 형 변환이 필요합니다~!
            AsyncObject ao = (AsyncObject)ar.AsyncState;
            byte[] sendData = new byte[1024];
            int idx = 0;

            // 받은 바이트 수 저장할 변수 선언
            Int32 recvBytes;

            try
            {
                // 자료를 수신하고, 수신받은 바이트를 가져옵니다.
                recvBytes = ao.WorkingSocket.EndReceive(ar);
            }
            catch
            {
                // 예외가 발생하면 함수 종료!
                return;
            }

            // 수신받은 자료의 크기가 1 이상일 때에만 자료 처리
            if (recvBytes > 0)
            {
                // 공백 문자들이 많이 발생할 수 있으므로, 받은 바이트 수 만큼 배열을 선언하고 복사한다.
                //Byte[] msgByte = new Byte[recvBytes];
                Array.Copy(ao.Buffer, GCLASS.gRecvBuffer_S, recvBytes);
                GCLASS.gRecvLength_S = recvBytes;

                if (GCLASS.gRecvBuffer_S[0] == CONST.MSG.SYNC_NODE_STX && GCLASS.gRecvBuffer_S[1] == CONST.MSG.MESSAGE_TYPE_RECV)
                {
                    //네트워크 연결 응답 메시지
                    Network_COnnect_OK = true;
                    Parsing_Network_Message_S(GCLASS.gRecvBuffer_S, GCLASS.gRecvLength_S);
                    DBControl.SensorDataSet();
                    GCLASS.gShowSensorData = true;
                }
                else if (GCLASS.gRecvBuffer_S[0] == CONST.MSG.SYNC_NODE_STX && GCLASS.gRecvBuffer_S[1] == CONST.MSG.MESSAGE_NOTIFY_RECV)
                {
                    //Notify 메시지
                    Parsing_Notify_Message_S(GCLASS.gRecvBuffer_S, GCLASS.gRecvLength_S);
                    Send_Confirm_S(GCLASS.gSyncNodeS_ID);
                    DBControl.SensorDataSet();
                    GCLASS.gShowSensorData = true;
                }
                else if (GCLASS.gRecvBuffer_S[0] == CONST.MSG.SYNC_NODE_STX && GCLASS.gRecvBuffer_S[1] == CONST.MSG.MESSAGE_KEEPALIVE)
                {
                    //Keep alive 메시지
                    GCLASS.gKeepaliveCnt = 0;
                    Parsing_Keepalive_Message_S(GCLASS.gRecvBuffer_S, GCLASS.gRecvLength_S);
                    Send_KeepAlive_S(GCLASS.gSyncNodeS_ID);

                    if (Network_Connect == false)
                        Network_Connect = true;

                }
                else if (GCLASS.gRecvBuffer_S[0] == CONST.MSG.SYNC_NODE_STX && GCLASS.gRecvBuffer_S[1] == CONST.MSG.MESSAGE_DB_RECV)
                {
                    //센서노드,IO노드 추가 삭제 응답 메시지
                    Parsing_DBRecv_Message_S(GCLASS.gRecvBuffer_S, GCLASS.gRecvLength_S);
                }
            }

            try
            {
                // 자료 처리가 끝났으면~
                // 이제 다시 데이터를 수신받기 위해서 수신 대기를 해야 합니다.
                // Begin~~ 메서드를 이용해 비동기적으로 작업을 대기했다면
                // 반드시 대리자 함수에서 End~~ 메서드를 이용해 비동기 작업이 끝났다고 알려줘야 합니다!
                ao.WorkingSocket.BeginReceive(ao.Buffer, 0, ao.Buffer.Length, SocketFlags.None, m_fnReceiveHandler_S, ao);
            }
            catch (Exception ex)
            {
                // 예외가 발생하면 예외 정보 출력 후 함수를 종료한다.
                Console.WriteLine("자료 수신 대기 도중 오류 발생! 메세지: {0}", ex.Message);
                return;
            }
        }

        static private void handleDataSend_S(IAsyncResult ar)
        {
            // 넘겨진 추가 정보를 가져옵니다.
            AsyncObject ao = (AsyncObject)ar.AsyncState;

            // 보낸 바이트 수를 저장할 변수 선언
            Int32 sentBytes;

            try
            {
                // 자료를 전송하고, 전송한 바이트를 가져옵니다.
                sentBytes = ao.WorkingSocket.EndSend(ar);
            }
            catch (Exception ex)
            {
                // 예외가 발생하면 예외 정보 출력 후 함수를 종료한다.
                Console.WriteLine("자료 송신 도중 오류 발생! 메세지: {0}", ex.Message);
                return;
            }

            if (sentBytes > 0)
            {
                // 여기도 마찬가지로 보낸 바이트 수 만큼 배열 선언 후 복사한다.
                Byte[] msgByte = new Byte[sentBytes];
                Array.Copy(ao.Buffer, msgByte, sentBytes);
            }
        }

        //**********************Network 연결 메시지 파싱*********************************************
        public static void Parsing_Network_Message_S(byte[] buf, int len)
        {
            SYNC_NODE_NETWORK_t Network_Recv;
            int i, j, num = 2;
            string inserts = "";

            Network_Recv.SyncNode_ID = buf[num++];
            Network_Recv.SyncNode_Ver = buf[num++];
            Network_Recv.S_NODE_NO = buf[num++];
            Network_Recv.I_NODE_NO = buf[num++];

            inserts = "insert into tb_sink_node_alarm(SINK_NODE_ID, ALARM_CONTENT, REG_DT) VALUE(" + Network_Recv.SyncNode_ID + ", 1, NOW());";
            //DBControl.insertDB(inserts, true);
            //DBControl.insertDB(inserts, false);

            inserts = "update tb_sink_node set SINK_NODE_STATE = 1 where SINK_NODE_ID=" + Network_Recv.SyncNode_ID + ";";
            //DBControl.insertDB(inserts, true);
            //DBControl.insertDB(inserts, false);

            Network_Recv.SnsrNode_ID = new byte[Network_Recv.S_NODE_NO];
            Network_Recv.SnsrNode_State = new byte[Network_Recv.S_NODE_NO];
            Network_Recv.SnsrNode_No = new byte[Network_Recv.S_NODE_NO];

            //*******************센서노드*******************
            for (i = 0; i < Network_Recv.S_NODE_NO; i++)
            {
                Network_Recv.SnsrNode_ID[i] = buf[num++];
                Network_Recv.SnsrNode_State[i] = buf[num++];
                Network_Recv.SnsrNode_No[i] = buf[num++];

                inserts = "insert into tb_snsr_node_alarm(SINK_NODE_ID,SNSR_NODE_ID ,ALARM_CONTENT, REG_DT) VALUE(" + Network_Recv.SyncNode_ID + "," + Network_Recv.SnsrNode_ID[i] + ", " + Network_Recv.SnsrNode_State[i] + ", NOW());";
                //DBControl.insertDB(inserts, true);
                //DBControl.insertDB(inserts, false);

                inserts = "update tb_snsr_node set SNSR_NODE_STATE = " + Network_Recv.SnsrNode_State[i]  + " where SINK_NODE_ID=" + Network_Recv.SyncNode_ID + " AND SNSR_NODE_ID=" + Network_Recv.SnsrNode_ID[i] + ";";
                DBControl.insertDB(inserts, true);
                DBControl.insertDB(inserts, false);

                Network_Recv.Snsr_ID = new byte[Network_Recv.SnsrNode_No[i]];
                Network_Recv.Snsr_Type = new byte[Network_Recv.SnsrNode_No[i]];
                Network_Recv.Snsr_State = new byte[Network_Recv.SnsrNode_No[i]];

                for (j = 0; j < Network_Recv.SnsrNode_No[i]; j++)
                {
                    Network_Recv.Snsr_ID[j] = buf[num++];
                    Network_Recv.Snsr_Type[j] = buf[num++];
                    Network_Recv.Snsr_State[j] = buf[num++];
                    /*
                    inserts = "update tb_snsr set SNSR_NODE_STATE = 1 where SINK_NODE_ID=" + Network_Recv.SyncNode_ID + " AND SNSR_NODE_ID="
                        + Network_Recv.SnsrNode_ID[i] + " AND SNSR_ID=" + Network_Recv.Snsr_ID[j] + ";";
                     */
                }
            }

            Network_Recv.IONode_ID = new byte[Network_Recv.I_NODE_NO];
            Network_Recv.IONode_State = new byte[Network_Recv.I_NODE_NO];
            Network_Recv.IONode_NO = new byte[Network_Recv.I_NODE_NO];

            //*******************IO노드*******************
            for (i = 0; i < Network_Recv.I_NODE_NO; i++)
            {
                Network_Recv.IONode_ID[i] = buf[num++];
                Network_Recv.IONode_State[i] = buf[num++];
                Network_Recv.IONode_NO[i] = buf[num++];

                Network_Recv.Act_ID = new byte[Network_Recv.SnsrNode_No[i]];
                Network_Recv.ACT_TYPE = new byte[Network_Recv.SnsrNode_No[i]];
                Network_Recv.ACT_State = new byte[Network_Recv.SnsrNode_No[i]];
                Network_Recv.ACT_Value = new byte[Network_Recv.SnsrNode_No[i]];

                for (j = 0; j < Network_Recv.SnsrNode_No[i]; j++)
                {
                    Network_Recv.Act_ID[j] = buf[num++];
                    Network_Recv.ACT_TYPE[j] = buf[num++];
                    Network_Recv.ACT_State[j] = buf[num++];
                    Network_Recv.ACT_Value[j] = buf[num++];
                }
            }
        }

        //**********************Notify 메시지 파싱*********************************************
        public static void Parsing_Notify_Message_S(byte[] buf, int len)
        {
            SYNC_NODE_NOTIFY_t Notify_Recv;
            int i, num = 2, snsrNodeID = 0, snsrID = 0, snsrType = 0;
            string inserts = "";
            double SensorData = 0;
            Boolean flg = false;

            Notify_Recv.SyncNode_ID = buf[num++];
            Notify_Recv.SN_IO = buf[num++];
            Notify_Recv.NODE_ID = buf[num++];
            Notify_Recv.NODE_STATE = buf[num++];
            Notify_Recv.NODE_NO = buf[num++];

            for (i = 0; i < 5; i++)
            {
                if (GCLASS.gSensorNode_Data[i].NODE_ID == Notify_Recv.NODE_ID)
                {
                    if (Notify_Recv.NODE_STATE == 1)
                    {
                        inserts = "insert into tb_snsr_node_alarm(SINK_NODE_ID,SNSR_NODE_ID ,ALARM_CONTENT, REG_DT) VALUE(" + Notify_Recv.SyncNode_ID + "," + Notify_Recv.NODE_ID + ", " + Notify_Recv.NODE_STATE + ", NOW());";
                        DBControl.insertDB(inserts, true);
                        DBControl.insertDB(inserts, false);

                        inserts = "update tb_snsr_node set SNSR_NODE_STATE = " + Notify_Recv.NODE_STATE + " where SINK_NODE_ID=" + Notify_Recv.SyncNode_ID + " AND SNSR_NODE_ID=" + Notify_Recv.NODE_ID + ";";
                        DBControl.insertDB(inserts, true);
                        DBControl.insertDB(inserts, false);
                        GCLASS.gSensorNode_Data[i].DataRecive = true;
                        flg = true;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            if (!flg)
                return;

            Notify_Recv.SN_Act_ID = new byte[Notify_Recv.NODE_NO];
            Notify_Recv.SN_ACT_TYPE = new byte[Notify_Recv.NODE_NO];
            Notify_Recv.SN_ACT_State = new byte[Notify_Recv.NODE_NO];
            Notify_Recv.SN_ACT_Value1 = new byte[Notify_Recv.NODE_NO];
            Notify_Recv.SN_ACT_Value2 = new byte[Notify_Recv.NODE_NO];

            if (Notify_Recv.NODE_STATE != 2)
            {
                for (i = 0; i < Notify_Recv.NODE_NO; i++)
                {
                    Notify_Recv.SN_Act_ID[i] = buf[num++];
                    Notify_Recv.SN_ACT_TYPE[i] = buf[num++];
                    Notify_Recv.SN_ACT_State[i] = buf[num++];
                    Notify_Recv.SN_ACT_Value1[i] = buf[num++];
                    Notify_Recv.SN_ACT_Value2[i] = buf[num++];

                    if (Notify_Recv.SN_ACT_TYPE[i] == 1 || Notify_Recv.SN_ACT_TYPE[i] == 2)
                    {
                        if ((UInt16)(Notify_Recv.SN_ACT_Value2[i] >> 7 & 0x01) == 1)
                            SensorData = -(((UInt16)(Notify_Recv.SN_ACT_Value2[i] & 0x7F)) + ((UInt16)(Notify_Recv.SN_ACT_Value1[i] & 0xFF) / 10.0));
                        else
                            SensorData = (((UInt16)(Notify_Recv.SN_ACT_Value2[i] & 0x7F)) + ((UInt16)(Notify_Recv.SN_ACT_Value1[i] & 0xFF) / 10.0));
                    }
                    else if (Notify_Recv.SN_ACT_TYPE[i] == 3)
                    {
                        SensorData = (UInt16)((Notify_Recv.SN_ACT_Value1[i] & 0xFF) | (Notify_Recv.SN_ACT_Value2[i] << 8 & 0xFF00));
                    }

                    snsrNodeID = Notify_Recv.NODE_ID;
                    snsrID = Notify_Recv.SN_Act_ID[i];
                    snsrType = Notify_Recv.SN_ACT_TYPE[i];

                    if (Notify_Recv.SN_ACT_State[i] == 1)
                    {
                        /*
                        inserts = "INSERT INTO tb_snsr_rcd(SINK_NODE_ID,SNSR_NODE_ID,SNSR_ID ,SNSR_TYPE, SNSR_DATA , REG_DT) VALUE("
                             + Notify_Recv.SyncNode_ID + "," + snsrNodeID + "," + snsrID + "," + snsrType + "," + SensorData + ", NOW());";
                        DBControl.insertDB(inserts, true);      //서버에 데이터 저장
                        DBControl.insertDB(inserts, false);     //로컬 DB에 데이터 저장
                        */

                        inserts = "update tb_snsr set SNSR_VAL=" + SensorData + " where SINK_NODE_ID=" + Notify_Recv.SyncNode_ID + " AND SNSR_NODE_ID=" + snsrNodeID +
                              " AND SNSR_ID=" + snsrID + ";";
                        DBControl.insertDB(inserts, true);      //서버에 데이터 저장
                        DBControl.insertDB(inserts, false);     //로컬 DB에 데이터 저장
                    }
                }
                GCLASS.gInsertDBData = true;
            }
        }

        //**********************Keepalive 메시지 파싱*********************************************
        public static void Parsing_Keepalive_Message_S(byte[] buf, int len)
        {
            int num = 2;

            string SyncNode_ID = "" + buf[num++];
            string SyncNode_Ver = "" + buf[num++];
        }

        //**********************Keepalive 메시지 파싱*********************************************
        public static void Parsing_DBRecv_Message_S(byte[] buf, int len)
        {
            int num = 2;

            string SyncNode_ID = "" + buf[num++];
            string SyncNode_Ver = "" + buf[num++];
            string REG_STATE = "" + buf[num++];
        }

        //**********************Notify 응답 Confirm 메시지 전송*********************************************
        public static void Send_Confirm_S(int SyncNode_ID)
        {
            try
            {
                byte[] sendData = new byte[1024];
                int idx = 0;

                GCLASS.mProcessTrxFlag = CONST.MSG.MSG_UPDATE;
                byte[] buff = new byte[6];
                sendData[idx++] = CONST.MSG.SYNC_NODE_STX;
                sendData[idx++] = CONST.MSG.MESSAGE_NOTIFY_SEND;
                sendData[idx++] = (byte)(SyncNode_ID & 0xFF);
                sendData[idx++] = CONST.MSG.SYNC_NODE_ETX;
                BeginSendByte_S(sendData, idx, "SEND MID PACKET START ==>");
            }
            catch
            {
                //MessageBox.Show("DB Update message Send Fail !!");
            }
        }

        //**********************Keepalive 응답 메시지 전송*********************************************
        public static void Send_KeepAlive_S(int SyncNode_ID)
        {
            try
            {
                byte[] sendData = new byte[1024];
                int idx = 0;

                GCLASS.mProcessTrxFlag = CONST.MSG.MSG_UPDATE;

                sendData[idx++] = CONST.MSG.SYNC_NODE_STX;
                sendData[idx++] = CONST.MSG.MESSAGE_KEEPALIVE_SEND;
                sendData[idx++] = (byte)(SyncNode_ID & 0xFF);
                sendData[idx++] = CONST.MSG.SYNC_NODE_ETX;
                BeginSendByte_S(sendData, idx, "SEND MID PACKET START ==>");
            }
            catch
            {
                //MessageBox.Show("DB Update message Send Fail !!");
            }
        }

        //**********************네트워크 연결 요청 메시지 전송*********************************************
        public static void Send_Network_Request_S(int SyncNode_ID)
        {
            try
            {
                byte[] sendData = new byte[1024];
                int idx = 0;

                GCLASS.mProcessTrxFlag = CONST.MSG.MSG_UPDATE;
                byte[] buff = new byte[6];
                sendData[idx++] = CONST.MSG.SYNC_NODE_STX;
                sendData[idx++] = CONST.MSG.MESSAGE_TYPE_SEND;
                sendData[idx++] = (byte)(SyncNode_ID & 0xFF);
                sendData[idx++] = CONST.MSG.SYNC_NODE_ETX;
                BeginSendByte_S(sendData, idx, "SEND MID PACKET START ==>");
            }
            catch
            {
                //MessageBox.Show("DB Update message Send Fail !!");
            }
        }

        public static void Send_Insert_Request_S(int SyncNode_ID, int posNum)
        {
            try
            {
                byte[] sendData = new byte[1024];
                int idx = 0;

                GCLASS.mProcessTrxFlag = CONST.MSG.MSG_UPDATE;
                byte[] buff = new byte[6];
                sendData[idx++] = CONST.MSG.SYNC_NODE_STX;
                sendData[idx++] = CONST.MSG.MESSAGE_DB_SEND;
                sendData[idx++] = (byte)(SyncNode_ID & 0xFF);
                sendData[idx++] = CONST.MSG.MESSAGE_SNODE;
                sendData[idx++] = (byte)(GCLASS.gSensorNode_Data[posNum].NODE_ID & 0xFF);
                sendData[idx++] = (byte)(GCLASS.gSensorNode_Data[posNum].NODE_NUM & 0xFF);
                for (int i = 0; i < GCLASS.gSensorNode_Data[posNum].NODE_NUM; i++)
                {
                    sendData[idx++] = (byte)(GCLASS.gSensorNode_Data[posNum].Sensor_ID[i] & 0xFF);
                    sendData[idx++] = (byte)(GCLASS.gSensorNode_Data[posNum].Sensor_Type[i] & 0xFF);
                }
                sendData[idx++] = CONST.MSG.SYNC_NODE_ETX;
                BeginSendByte_S(sendData, idx, "SEND MID PACKET START ==>");
            }
            catch
            {
                //MessageBox.Show("DB Update message Send Fail !!");
            }
        }

        public static void Send_Delete_Request_S(int SyncNode_ID, int NodeId)
        {
            try
            {
                byte[] sendData = new byte[1024];
                int idx = 0;

                GCLASS.mProcessTrxFlag = CONST.MSG.MSG_UPDATE;
                byte[] buff = new byte[6];
                sendData[idx++] = CONST.MSG.SYNC_NODE_STX;
                sendData[idx++] = CONST.MSG.MESSAGE_DB_SEND;
                sendData[idx++] = (byte)(SyncNode_ID & 0xFF);
                sendData[idx++] = CONST.MSG.MESSAGE_SNODE;
                sendData[idx++] = (byte)(NodeId & 0xFF);
                sendData[idx++] = CONST.MSG.MESSAGE_NODE_DELETE;
                sendData[idx++] = CONST.MSG.SYNC_NODE_ETX;
                BeginSendByte_S(sendData, idx, "SEND MID PACKET START ==>");
            }
            catch
            {
                //MessageBox.Show("DB Update message Send Fail !!");
            }
        }

        public static void usb_Timer_Network()
        {
            if (Network_Connect == true)
            {
                Send_Network_Request_S(GCLASS.gSyncNodeS_ID);
            }
        }

        public static void BeginSendByte_S(byte[] data, int len, string msg)
        {
            try
            {
                if (GCLASS.gClientSocket_S.Connected)
                {
                    GCLASS.gClientSocket_S.BeginSend(data, 0, len, SocketFlags.None,
                        new AsyncCallback(SendCallBack_S), msg);
                }
            }
            catch (SocketException ex)
            {
                MessageBox.Show("\r\n데이터 전송실패 : " + ex.ToString());
            }
        }

        private static void SendCallBack_S(IAsyncResult IAR)
        {
            string message = (string)IAR.AsyncState;
            //this.textBox_debug.Text += "\r\n 전송 완료 Callback : " + message;
        }
    }
}
