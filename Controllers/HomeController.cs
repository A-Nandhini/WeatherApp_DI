using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using Services;
using Models;

namespace WeatherApp_DI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWeatherService _weatherService;
        public HomeController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<CityWeather> cityWeathers = _weatherService.GetWeatherDetails();
            return View(cityWeathers);
        }

        [Route("weather/{cityCode}")]
        public IActionResult City(string? cityCode)
        {
            if (string.IsNullOrEmpty(cityCode))
            {
                return BadRequest("City code is null");
            }
            CityWeather? cityWeather = _weatherService.GetWeatherByCityCode(cityCode);
            return View(cityWeather);
        }
    }
}
