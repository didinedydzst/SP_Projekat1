using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace projekat1
{
    public class SimpleWebServer
    {
        private TcpListener listener;
        private int port;

        public SimpleWebServer(int port)
        {
            this.port = port;
            listener = new TcpListener(IPAddress.Any, port);
        }

        public void Start()
        {
            Console.WriteLine($"Listener started on port {port}...");
            listener.Start();
            //Console.WriteLine("Started listener...");
            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                ThreadPool.QueueUserWorkItem(RequestHandler.HandleClient, client);
            }
        }
    }
}