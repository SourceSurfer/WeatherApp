using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    /// <summary>
    /// Provides weather data from an external API.
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Retrieves the current weather for Moscow.
        /// </summary>
        Task<CurrentWeatherResponse> GetCurrentWeatherAsync();

        /// <summary>
        /// Retrieves a 3-day forecast (including hourly data) for Moscow.
        /// </summary>
        Task<ForecastWeatherResponse> GetForecastAsync();
    }
}
