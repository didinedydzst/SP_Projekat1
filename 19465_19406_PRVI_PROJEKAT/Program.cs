using System;

namespace projekat1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting weather web server on http://localhost:8080/");
            SimpleWebServer server = new SimpleWebServer(8080);
            server.Start();
        }
    }
}
