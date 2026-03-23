using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WeatherApp.Services;

namespace WeatherApp.Controllers.Api
{
    /// <summary>
    /// API endpoints consumed by the frontend via jQuery AJAX.
    /// </summary>
    [RoutePrefix("api/weather")]
    public class WeatherApiController : ApiController
    {
        private readonly IWeatherService _weatherService;

        public WeatherApiController()
        {
            _weatherService = new WeatherService();
        }

        /// <summary>
        /// GET api/weather/current
        /// Returns current weather for Moscow.
        /// </summary>
        [HttpGet]
        [Route("current")]
        public async Task<IHttpActionResult> GetCurrent()
        {
            try
            {
                var result = await _weatherService.GetCurrentWeatherAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError,
                    new { error = "Failed to fetch current weather.", details = ex.Message });
            }
        }

        /// <summary>
        /// GET api/weather/forecast
        /// Returns 3-day forecast with hourly data.
        /// </summary>
        [HttpGet]
        [Route("forecast")]
        public async Task<IHttpActionResult> GetForecast()
        {
            try
            {
                var result = await _weatherService.GetForecastAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError,
                    new { error = "Failed to fetch forecast.", details = ex.Message });
            }
        }
    }
}
