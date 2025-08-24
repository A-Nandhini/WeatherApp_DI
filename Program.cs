using ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

//builder.Services.Add(new ServiceDescriptor(
//    typeof(IWeatherService),
//    typeof(WeatherService),
//    ServiceLifetime.Transient
//    ));
//other way of registering service with IOC container
builder.Services.AddTransient<IWeatherService, WeatherService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
