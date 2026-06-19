using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeatherReport.Repositories;
using WeatherReport.Providers;

var builder = WebApplication.CreateBuilder(args);

// Register DI - replace with your concrete implementations
builder.Services.AddScoped<IWeatherRepository, WeatherRepository>(); // implement this class in Repositories
builder.Services.AddScoped<IWeatherProvider, WeatherProvider>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();