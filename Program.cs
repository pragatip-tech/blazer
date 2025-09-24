using ConcertAI.MedicalViewer;
using ConcertAI.MedicalViewer.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<MedicalViewerStateService>();

builder.Services.AddSingleton(sp => new CompositeWebSocketService(
    url: "ws://localhost:8080", // Your Node.js WebSocket server URL
    studyId: "study_12345", 
    userId: "user_67890", 
    useBinaryTransfer: true,
    maxReconnectAttempts: 5,
    reconnectDelay: 3000,
    loadInitialImagesFromWebSocket: true,
    sp.GetRequiredService<IOptions<JsonSerializerOptions>>()
));

builder.Services.Configure<JsonSerializerOptions>(options =>
{
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.PropertyNameCaseInsensitive = true;
    options.Converters.Add(new JsonStringEnumConverter());
});

await builder.Build().RunAsync();

//var app = builder.Build(); 

//var webSocketService = app.Services.GetRequiredService<CompositeWebSocketService>();

//webSocketService.OnError += (errorMessage) =>
//{
//    Console.Error.WriteLine($"[Program.cs] Initial WebSocket Connection Error: {errorMessage}");
//};

//await app.RunAsync();
