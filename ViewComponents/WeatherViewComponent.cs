using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Models;

namespace WeatherApp_DI.ViewComponents
{
    [ViewComponent]
    public class WeatherViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(CityWeather city)
        {
            ViewData["TemperatureFahrenheit"] = GetTemperatureColor(city.TemperatureFahrenheit);

            return View(city);
        }
        public string GetTemperatureColor(int? Temperature)
        {
            string color = "";
            if (Temperature < 44) color = "blue-back";
            else if (Temperature >= 44 && Temperature < 74) color = "green-back";
            else color = "orange-back";
            return color;
        }
    }
}
