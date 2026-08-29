using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Diagnostics;

namespace Farming
{
    class TCPServer
    {
        public static Socket server1;
        public static Socket clientSock1;

        public static Socket server2;
        public static Socket clientSock2;

        public static ThreadStart th1 = new ThreadStart(OpenServer1);
        public static Thread ServerTh1 = new Thread(th1);

        public static ThreadStart th2 = new ThreadStart(OpenServer2);
        public static Thread ServerTh2 = new Thread(th2);

        public static byte[] data = new byte[1024];
        public static int size = 1024;

        public static void OpenServer1()
        {
            server1 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ipp = new IPEndPoint(IPAddress.Any, 9090);
            server1.Bind(ipp);
            server1.Listen(10);
            //server.BeginAccept(new AsyncCallback(AcceptConn), server);

            MessageBox.Show("클라이언트 연결을 대기합니다");
            clientSock1 = server1.Accept();

            string Data = "";
            byte[] buf = new byte[1024];
            while (true)
            {
                clientSock1.Receive(buf);
                Data = buf[1].ToString();
            }
        }

        public static void OpenServer2()
        {
            server2 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ipp = new IPEndPoint(IPAddress.Any, 8080);
            server2.Bind(ipp);
            server2.Listen(10);
            //server.BeginAccept(new AsyncCallback(AcceptConn), server);

            MessageBox.Show("클라이언트 연결을 대기합니다");
            clientSock2 = server2.Accept();

            string Data = "";
            byte[] buf = new byte[1024];
            while (true)
            {
                clientSock2.Receive(buf);
                Data = buf[1].ToString();
            }
        }
    }
}
