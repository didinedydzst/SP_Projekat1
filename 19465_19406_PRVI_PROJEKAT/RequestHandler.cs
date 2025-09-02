using System;
using System.IO;
using System.Net.Sockets;

namespace projekat1
{
    public static class RequestHandler
    {
        public static void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;

            try
            {
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream))
                using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
                {
                    string requestLine = reader.ReadLine();
                    Logger.Log($"Request: {requestLine}");

                    if (requestLine != null && requestLine.StartsWith("GET"))
                    {
                        string[] parts = requestLine.Split(' ');
                        string url = parts[1];
                        string response = WeatherService.ProcessRequest(url);
                        SendHttpResponse(writer, response);
                    }
                    else
                    {
                        SendHttpResponse(writer, "Invalid request", 400);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Error: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        private static void SendHttpResponse(StreamWriter writer, string content, int status = 200)
        {
            writer.WriteLine($"HTTP/1.1 {status} OK");
            writer.WriteLine("Content-Type: application/json");
            writer.WriteLine("Access-Control-Allow-Origin: *");
            writer.WriteLine($"Content-Length: {content.Length}");
            writer.WriteLine();
            writer.WriteLine(content);
        }
    }
}