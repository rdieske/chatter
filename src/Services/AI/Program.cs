using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Chatter.Service.AI.Plugins;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient(); // Required for WeatherPlugin

// Configuration
var openAiKey = builder.Configuration["OpenAI:ApiKey"];
var modelParams = builder.Configuration["OpenAI:ModelId"];

// Semantic Kernel Setup
builder.Services.AddKernel();

// If we had a real key, we would do:
// builder.Services.AddOpenAIChatCompletion("gpt-4", openAiKey);
// For the MVP without keys, we might need a Fake/Mock IChatCompletionService or just rely on the plugin for specific keywords.
// For this demo, let's assume we use the Plugin logic directly if triggered, or a specialized Mock Service.

// Register the Plugin
builder.Services.AddTransient<WeatherPlugin>();

var app = builder.Build();

app.MapPost("/generate", async (HttpContext context, Kernel kernel, WeatherPlugin weatherPlugin) => 
{
    using var reader = new StreamReader(context.Request.Body);
    var prompt = await reader.ReadToEndAsync();
    
    if (!kernel.Plugins.Contains("Weather"))
    {
        kernel.Plugins.AddFromObject(weatherPlugin, "Weather");
    }

    try 
    {
        // Simple Agent Logic
        if (prompt.Contains("weather", StringComparison.OrdinalIgnoreCase) || prompt.Contains("forecast", StringComparison.OrdinalIgnoreCase))
        {
            var weatherData = await kernel.InvokeAsync("Weather", "GetWeather");
            await context.Response.WriteAsync($"[Agent]: I checked the forecast for you. \n {weatherData}");
        }
        else
        {
            // Logic for other chats (Echo / Mock)
            await context.Response.WriteAsync($"[Agent]: You said '{prompt}'. I am a simple endpoint until you provide an OpenAI Key :D");
        }
    }
    catch (Exception ex)
    {
        // List available functions for debuggiung
        var debugInfo = "Plugins found: ";
        foreach(var p in kernel.Plugins)
        {
            debugInfo += $"[{p.Name}: ";
            foreach(var f in p)
            {
                debugInfo += $"{f.Name}, ";
            }
            debugInfo += "] ";
        }

        // User readably error
        await context.Response.WriteAsync($"[Agent]: Internal Error. {ex.Message} | Debug: {debugInfo}");
    }
});

app.Run();
