using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherApp.Models
{
    // ============================================================
    // Models for deserializing WeatherAPI.com JSON responses
    // ============================================================

    #region API Response Models

    public class CurrentWeatherResponse
    {
        [JsonProperty("location")]
        public LocationInfo Location { get; set; }

        [JsonProperty("current")]
        public CurrentInfo Current { get; set; }
    }

    public class ForecastWeatherResponse
    {
        [JsonProperty("location")]
        public LocationInfo Location { get; set; }

        [JsonProperty("current")]
        public CurrentInfo Current { get; set; }

        [JsonProperty("forecast")]
        public ForecastInfo Forecast { get; set; }
    }

    #endregion

    #region Location

    public class LocationInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("localtime")]
        public string LocalTime { get; set; }
    }

    #endregion

    #region Current Weather

    public class CurrentInfo
    {
        [JsonProperty("temp_c")]
        public double TempC { get; set; }

        [JsonProperty("feelslike_c")]
        public double FeelsLikeC { get; set; }

        [JsonProperty("humidity")]
        public int Humidity { get; set; }

        [JsonProperty("wind_kph")]
        public double WindKph { get; set; }

        [JsonProperty("wind_dir")]
        public string WindDir { get; set; }

        [JsonProperty("pressure_mb")]
        public double PressureMb { get; set; }

        [JsonProperty("condition")]
        public ConditionInfo Condition { get; set; }

        [JsonProperty("is_day")]
        public int IsDay { get; set; }
    }

    public class ConditionInfo
    {
        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    #endregion

    #region Forecast

    public class ForecastInfo
    {
        [JsonProperty("forecastday")]
        public List<ForecastDay> ForecastDays { get; set; }
    }

    public class ForecastDay
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("day")]
        public DayInfo Day { get; set; }

        [JsonProperty("hour")]
        public List<HourInfo> Hours { get; set; }
    }

    public class DayInfo
    {
        [JsonProperty("maxtemp_c")]
        public double MaxTempC { get; set; }

        [JsonProperty("mintemp_c")]
        public double MinTempC { get; set; }

        [JsonProperty("avgtemp_c")]
        public double AvgTempC { get; set; }

        [JsonProperty("maxwind_kph")]
        public double MaxWindKph { get; set; }

        [JsonProperty("avghumidity")]
        public double AvgHumidity { get; set; }

        [JsonProperty("condition")]
        public ConditionInfo Condition { get; set; }

        [JsonProperty("daily_chance_of_rain")]
        public int ChanceOfRain { get; set; }
    }

    public class HourInfo
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("temp_c")]
        public double TempC { get; set; }

        [JsonProperty("feelslike_c")]
        public double FeelsLikeC { get; set; }

        [JsonProperty("humidity")]
        public int Humidity { get; set; }

        [JsonProperty("wind_kph")]
        public double WindKph { get; set; }

        [JsonProperty("wind_dir")]
        public string WindDir { get; set; }

        [JsonProperty("chance_of_rain")]
        public int ChanceOfRain { get; set; }

        [JsonProperty("condition")]
        public ConditionInfo Condition { get; set; }

        [JsonProperty("is_day")]
        public int IsDay { get; set; }
    }

    #endregion
}
