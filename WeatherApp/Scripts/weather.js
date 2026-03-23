/**
 * WeatherApp — Frontend logic (jQuery + Bootstrap 3)
 * Fetches weather data from internal API and renders it on the page.
 */
(function ($) {
    'use strict';

    // ============================================================
    // Russian day-of-week and month names
    // ============================================================
    var DAYS_SHORT = ['Вс', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'];
    var MONTHS = [
        'января', 'февраля', 'марта', 'апреля', 'мая', 'июня',
        'июля', 'августа', 'сентября', 'октября', 'ноября', 'декабря'
    ];

    // ============================================================
    // UI State helpers
    // ============================================================
    function showLoading() {
        $('#loading').show();
        $('#error-block').hide();
        $('#weather-content').hide();
    }

    function showError(message) {
        $('#loading').hide();
        $('#error-message').text(message || 'Не удалось загрузить данные.');
        $('#error-block').show();
        $('#weather-content').hide();
    }

    function showContent() {
        $('#loading').hide();
        $('#error-block').hide();
        $('#weather-content').show();
    }

    // ============================================================
    // Formatting helpers
    // ============================================================
    function formatTemp(val) {
        var sign = val > 0 ? '+' : '';
        return sign + Math.round(val) + '°C';
    }

    function iconUrl(path) {
        if (path && path.indexOf('//') === 0) {
            return 'https:' + path;
        }
        return path;
    }

    function formatDate(dateStr) {
        var d = new Date(dateStr + 'T00:00:00');
        return DAYS_SHORT[d.getDay()] + ', ' + d.getDate() + ' ' + MONTHS[d.getMonth()];
    }

    function formatHour(timeStr) {
        // timeStr like "2025-03-23 14:00"
        return timeStr.split(' ')[1] || timeStr;
    }

    /** Convert hPa to mmHg (standard for Russia) */
    function hpaToMmhg(mb) {
        return Math.round(mb * 0.750062);
    }

    // ============================================================
    // Render: Current Weather
    // Note: Property names match [JsonProperty] attributes in C# models
    // ============================================================
    function renderCurrent(data) {
        var c = data.current;
        $('#city-name').text(data.location.name);
        $('#current-icon').attr('src', iconUrl(c.condition.icon));
        $('#current-temp').text(formatTemp(c.temp_c));
        $('#current-feels').text(formatTemp(c.feelslike_c));
        $('#current-condition').text(c.condition.text);
        $('#current-humidity').text(c.humidity + '%');
        $('#current-wind').text(c.wind_kph + ' км/ч, ' + c.wind_dir);
        $('#current-pressure').text(hpaToMmhg(c.pressure_mb) + ' мм рт. ст.');
    }

    // ============================================================
    // Render: Hourly Forecast
    // Shows remaining hours of today + all hours of tomorrow
    // ============================================================
    function renderHourly(forecast) {
        var container = $('#hourly-container').empty();
        var days = forecast.forecast.forecastday;
        if (!days || days.length < 2) return;

        // Current local time from API to filter past hours
        var localTime = forecast.location.localtime; // "2025-03-23 14:30"
        var nowDate = localTime.split(' ')[0];
        var nowHour = parseInt((localTime.split(' ')[1] || '0').split(':')[0], 10);

        // Today's remaining hours
        var today = days[0];
        $.each(today.hour, function (_, h) {
            var hHour = parseInt(h.time.split(' ')[1].split(':')[0], 10);
            if (today.date === nowDate && hHour <= nowHour) return true; // skip past
            appendHourCard(container, h);
        });

        // All hours of tomorrow
        var tomorrow = days[1];
        $.each(tomorrow.hour, function (_, h) {
            appendHourCard(container, h);
        });
    }

    function appendHourCard(container, h) {
        var html =
            '<div class="hour-card">' +
                '<div class="hour-time">' + formatHour(h.time) + '</div>' +
                '<img src="' + iconUrl(h.condition.icon) + '" alt="" />' +
                '<div class="hour-temp">' + formatTemp(h.temp_c) + '</div>' +
                '<div>' + h.humidity + '%</div>' +
            '</div>';
        container.append(html);
    }

    // ============================================================
    // Render: 3-Day Forecast
    // ============================================================
    function renderForecast(forecast) {
        var container = $('#forecast-container').empty();
        var days = forecast.forecast.forecastday;

        $.each(days, function (_, day) {
            var d = day.day;
            var html =
                '<div class="col-sm-4">' +
                    '<div class="forecast-day-card">' +
                        '<div class="day-date">' + formatDate(day.date) + '</div>' +
                        '<img src="' + iconUrl(d.condition.icon) + '" alt="" />' +
                        '<div class="day-temp">' +
                            formatTemp(d.maxtemp_c) + ' / ' + formatTemp(d.mintemp_c) +
                        '</div>' +
                        '<div class="day-details">' +
                            d.condition.text + '<br/>' +
                            'Влажность: ' + d.avghumidity + '%<br/>' +
                            'Ветер до ' + d.maxwind_kph + ' км/ч<br/>' +
                            'Дождь: ' + d.daily_chance_of_rain + '%' +
                        '</div>' +
                    '</div>' +
                '</div>';
            container.append(html);
        });
    }

    // ============================================================
    // Data Loading — parallel requests via $.when
    // ============================================================
    function loadWeather() {
        showLoading();

        var currentReq = $.ajax({ url: '/api/weather/current', dataType: 'json' });
        var forecastReq = $.ajax({ url: '/api/weather/forecast', dataType: 'json' });

        $.when(currentReq, forecastReq)
            .done(function (currentRes, forecastRes) {
                // $.when passes [data, statusText, jqXHR]
                var currentData = currentRes[0];
                var forecastData = forecastRes[0];

                renderCurrent(currentData);
                renderHourly(forecastData);
                renderForecast(forecastData);
                showContent();
            })
            .fail(function (jqXHR) {
                var msg = 'Ошибка загрузки данных.';
                if (jqXHR.responseJSON && jqXHR.responseJSON.error) {
                    msg = jqXHR.responseJSON.error;
                } else if (jqXHR.status === 0) {
                    msg = 'Нет соединения с сервером.';
                }
                showError(msg);
            });
    }

    // ============================================================
    // Init
    // ============================================================
    $(function () {
        loadWeather();

        $('#btn-retry').on('click', function () {
            loadWeather();
        });
    });

})(jQuery);
