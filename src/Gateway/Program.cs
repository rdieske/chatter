using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

// Config
var aiUrl = builder.Configuration["AI_SERVICE_URL"] ?? "http://ai-service:8080";
var sensorUrl = builder.Configuration["SENSOR_SERVICE_URL"] ?? "http://sensor-service:8080";

var app = builder.Build();

// Static Files for Client
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/version", () => new { Version = "v0.1.0-mvp", Runtime = ".NET 10 (Preview)" });

// 1. Chat SSE Endpoint
app.MapPost("/api/chat", async (HttpContext context, IHttpClientFactory clientFactory) =>
{
    // Read user prompt
    using var reader = new StreamReader(context.Request.Body);
    var prompt = await reader.ReadToEndAsync();

    // Prepare response for SSE
    context.Response.Headers.Add("Content-Type", "text/event-stream");
    context.Response.Headers.Add("Cache-Control", "no-cache");
    context.Response.Headers.Add("Connection", "keep-alive");

    var client = clientFactory.CreateClient();
    
    // Call AI Service
    // We assume AI service returns a single string for now, but we simulate streaming chunks here 
    // OR if AI service streams, we pass it through.
    // For MVP, AI service returns just text, we chunk it to look cool.
    
    try 
    {
        var aiResponse = await client.PostAsync($"{aiUrl}/generate", new StringContent(prompt));
        var content = await aiResponse.Content.ReadAsStringAsync();

        // SIMULATION: "Reasoning/Thinking" Phase
        var rnd = new Random();
        var totalDuration = rnd.Next(4000, 6000);
        var updateInterval = 1500;
        var elapsed = 0;
        
        string[] thinkingPhrases = [ "Analyzing context...", "Consulting weather plugin...", "Formulating response...", "Checking validation rules..." ];

        while (elapsed < totalDuration)
        {
            var phrase = thinkingPhrases[rnd.Next(thinkingPhrases.Length)];
            var thinkJson = JsonSerializer.Serialize(new { type = "thinking", text = phrase });
            await context.Response.WriteAsync($"data: {thinkJson}\n\n");
            await context.Response.Body.FlushAsync();
            
            await Task.Delay(updateInterval);
            elapsed += updateInterval;
        }

        // Final Response Streaming
        var chunks = content.Split(' ');
        foreach (var chunk in chunks)
        {
            var tokenJson = JsonSerializer.Serialize(new { type = "token", text = chunk });
            await context.Response.WriteAsync($"data: {tokenJson}\n\n");
            await context.Response.Body.FlushAsync();
            await Task.Delay(50); 
        }
        
        await context.Response.WriteAsync("data: [DONE]\n\n");
    }
    catch (Exception ex)
    {
         var errJson = JsonSerializer.Serialize(new { type = "error", text = ex.Message });
         await context.Response.WriteAsync($"data: {errJson}\n\n");
    }
});

// 2. Sensor Proxy
app.MapPost("/api/sensor/{type}", async (string type, HttpContext context, IHttpClientFactory clientFactory) =>
{
    // Capture Body
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    
    var client = clientFactory.CreateClient();
    var response = await client.PostAsync($"{sensorUrl}/sensor/{type}", new StringContent(body, Encoding.UTF8, "application/json"));
    
    context.Response.StatusCode = (int)response.StatusCode;
    await response.Content.CopyToAsync(context.Response.Body);
});

app.Run();
