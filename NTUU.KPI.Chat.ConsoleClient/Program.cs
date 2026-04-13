using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NTUU.KPI.Chat.ConsoleClient;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

builder.Services.AddSingleton<ChatClient>();

var host = builder.Build();
var chatClient = host.Services.GetRequiredService<ChatClient>();

var serverUrl = builder.Configuration["SignalR:ServerUrl"] ?? "http://localhost:5000";
await chatClient.RunAsync(serverUrl);
