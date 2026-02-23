using System;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace WeatherReport
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a city name: ");
            string city = Console.ReadLine();

            string apiKey = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY");

            string url = "https://api.openweathermap.org/data/2.5/weather?q="
                             + city
                             + "&appid="
                             + apiKey
                             + "&units=imperial";

            HttpClient client = new HttpClient();

            HttpResponseMessage response = client.GetAsync(url).Result;

            string json = response.Content.ReadAsStringAsync().Result;

            JObject weatherData = JObject.Parse(json);

            string cityName = weatherData["name"].ToString();
            double temperature = (double)weatherData["main"]["temp"];

            Console.WriteLine(cityName + " " + temperature + " Fahrenheit");
        }
    }
}