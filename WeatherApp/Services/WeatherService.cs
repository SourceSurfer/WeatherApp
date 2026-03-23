using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    /// <summary>
    /// Fetches weather data from WeatherAPI.com.
    /// Uses a single static HttpClient as recommended by Microsoft.
    /// </summary>
    public class WeatherService : IWeatherService
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly string _coordinates;

        public WeatherService()
        {
            _apiKey = ConfigurationManager.AppSettings["WeatherApiKey"]
                      ?? throw new ConfigurationErrorsException("WeatherApiKey is not configured.");
            _baseUrl = ConfigurationManager.AppSettings["WeatherApiBaseUrl"]
                       ?? "http://api.weatherapi.com/v1";

            var lat = ConfigurationManager.AppSettings["DefaultLatitude"] ?? "55.7558";
            var lon = ConfigurationManager.AppSettings["DefaultLongitude"] ?? "37.6173";
            _coordinates = $"{lat},{lon}";
        }

        public async Task<CurrentWeatherResponse> GetCurrentWeatherAsync()
        {
            var url = $"{_baseUrl}/current.json?key={_apiKey}&q={_coordinates}&lang=ru";
            return await FetchAsync<CurrentWeatherResponse>(url);
        }

        public async Task<ForecastWeatherResponse> GetForecastAsync()
        {
            var url = $"{_baseUrl}/forecast.json?key={_apiKey}&q={_coordinates}&days=3&lang=ru";
            return await FetchAsync<ForecastWeatherResponse>(url);
        }

        /// <summary>
        /// Generic HTTP GET with deserialization and error handling.
        /// </summary>
        private async Task<T> FetchAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"WeatherAPI returned {(int)response.StatusCode}: {body}");
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
