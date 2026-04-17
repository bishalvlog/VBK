using VBK.Models;

namespace VBK.Services;

public interface IWeatherService
{
    Task<WeatherForecast[]> GetForecastAsync(int days = 5);
}
