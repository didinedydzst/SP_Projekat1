using System;
using System.Net;
using System.Web;

namespace projekat1
{
    public static class WeatherService
    {
        private static readonly string apiKey = "4009fd6638ce582b9c7bc4799fa36343";

        public static string ProcessRequest(string url)
        {
            string city = GetCityFromQuery(url);
            if (string.IsNullOrEmpty(city))
                return "Invalid query. Use ?city=CityName";

            string cached = CacheManager.Get(city);
            if (cached != null)
            {
                Logger.Log($"Cache hit for {city}");
                return cached;
            }

            try
            {
                Logger.Log($"Fetching API data for {city}");

                string geoUrl = $"http://api.openweathermap.org/geo/1.0/direct?q={city}&limit=1&appid={apiKey}";
                string geoJson = new WebClient().DownloadString(geoUrl);

                if (!geoJson.Contains("lat"))
                    return "City not found";

                string lat = Extract(geoJson, "\"lat\":", ",");
                string lon = Extract(geoJson, "\"lon\":", ",");

                string weatherUrl = $"https://api.openweathermap.org/data/2.5/forecast?lat={lat}&lon={lon}&appid={apiKey}&units=metric";
                string forecast = new WebClient().DownloadString(weatherUrl);

                CacheManager.Put(city, forecast, 600);
                return forecast;
            }
            catch (Exception ex)
            {
                Logger.Log($"API error: {ex.Message}");
                return "Error retrieving weather data.";
            }
        }

        private static string GetCityFromQuery(string url)
        {
            var uri = new Uri("http://localhost" + url);
            var query = HttpUtility.ParseQueryString(uri.Query);
            return query["city"];
        }

        private static string Extract(string source, string start, string end)
        {
            int i1 = source.IndexOf(start) + start.Length;
            int i2 = source.IndexOf(end, i1);
            return source.Substring(i1, i2 - i1).Trim();
        }
    }
}