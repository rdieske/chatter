using System.ComponentModel;
using System.Text.Json;
using Chatter.Shared;
using Microsoft.SemanticKernel;

namespace Chatter.Service.AI.Plugins;

public class WeatherPlugin
{
    private readonly HttpClient _client;
    private readonly string _serviceUrl;

    public WeatherPlugin(IHttpClientFactory clientFactory, IConfiguration config)
    {
        _client = clientFactory.CreateClient();
        _serviceUrl = config["WEATHER_SERVICE_URL"] ?? "http://weather-service:8080";
    }

    [KernelFunction, Description("Gets the current weather forecast for the user's location.")]
    public async Task<string> GetWeatherAsync()
    {
        try 
        {
            var response = await _client.PostAsync($"{_serviceUrl}/weather", null);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        catch(Exception ex)
        {
            return $"Failed to get weather: {ex.Message}";
        }
    }
}
