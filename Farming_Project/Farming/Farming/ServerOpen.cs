using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;

namespace Farming
{
    class ServerOpen
    {
        public static Socket server;
        public static Socket clientSock;
        public static ThreadStart th = new ThreadStart(OpenServer);

        public static void TcpServerThread()
        {

        }

        public static void OpenServer()
        {
            server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ipp = new IPEndPoint(IPAddress.Any, 9090);
            server.Bind(ipp);
            server.Listen(10);
            //server.BeginAccept(new AsyncCallback(AcceptConn), server);
        }
    }
}
