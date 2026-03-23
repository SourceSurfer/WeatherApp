# WeatherApp

Погодное веб-приложение на ASP.NET MVC 5 (.NET Framework 4.8).

## Стек технологий

- **Backend:** ASP.NET MVC 5 + Web API 2 (.NET Framework 4.8)
- **Frontend:** jQuery 3.7.1, Bootstrap 3.4.1
- **Сериализация:** Newtonsoft.Json 13.0
- **Внешний API:** [WeatherAPI.com](https://www.weatherapi.com/)

## Архитектура

```
WeatherApp/
├── App_Start/           — конфигурация маршрутов (MVC + Web API)
├── Controllers/
│   ├── HomeController   — отдаёт главную страницу
│   └── Api/
│       └── WeatherApiController — REST-эндпоинты для фронтенда
├── Models/              — модели десериализации WeatherAPI.com
├── Services/
│   ├── IWeatherService  — интерфейс сервиса погоды
│   └── WeatherService   — реализация (HttpClient + Newtonsoft.Json)
├── Views/               — Razor-шаблоны
├── Scripts/weather.js   — клиентская логика (jQuery AJAX)
└── Content/site.css     — стили
```

## Функциональность

- **Текущая погода:** температура, ощущается как, влажность, ветер, давление (мм рт. ст.)
- **Почасовой прогноз:** оставшиеся часы текущего дня + все часы следующего дня
- **Прогноз на 3 дня:** макс/мин температура, осадки, ветер, влажность
- **Обработка ошибок:** индикатор загрузки, блок ошибки с кнопкой «Повторить запрос»
- **Геолокация:** зафиксирована на Москву (55.7558, 37.6173)

## API-эндпоинты (Backend → Frontend)

| Метод | URL | Описание |
|-------|-----|----------|
| GET | `/api/weather/current` | Текущая погода |
| GET | `/api/weather/forecast` | Прогноз на 3 дня с почасовыми данными |

## Запуск

### Требования
- Visual Studio 2022+ с компонентом «ASP.NET and web development»
- .NET Framework 4.8 (targeting pack)

### Шаги
1. Открыть `WeatherApp.sln` в Visual Studio
2. Выполнить Restore NuGet Packages (автоматически при открытии)
3. Нажать F5 (запуск с IIS Express)
4. Браузер откроется с погодной страницей

### Альтернативный запуск (MSBuild)
```
msbuild WeatherApp.sln /t:Restore
msbuild WeatherApp.sln /t:Build /p:Configuration=Debug
```

## Конфигурация

Настройки вынесены в `Web.config` → `<appSettings>`:

| Ключ | Описание | Значение по умолчанию |
|------|----------|----------------------|
| `WeatherApiKey` | API-ключ WeatherAPI.com | (указан) |
| `WeatherApiBaseUrl` | Базовый URL API | `http://api.weatherapi.com/v1` |
| `DefaultLatitude` | Широта | `55.7558` |
| `DefaultLongitude` | Долгота | `37.6173` |

## Ключевые решения

- **Статический `HttpClient`** — единственный экземпляр, как рекомендует Microsoft, для избежания утечки сокетов
- **Сервисный слой с интерфейсом** (`IWeatherService`) — инверсия зависимостей, возможность подмены для тестов
- **Параллельные AJAX-запросы** (`$.when`) — current и forecast загружаются одновременно
- **Давление в мм рт. ст.** — конвертация из hPa, привычная для российского пользователя
- **CDN для jQuery/Bootstrap** — упрощает развёртывание, снижает размер репозитория
