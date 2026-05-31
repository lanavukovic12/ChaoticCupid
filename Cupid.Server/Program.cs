using Cupid.Server.Hubs;
using Cupid.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddSingleton<CupidStore>();
builder.Services.AddHostedService<CupidWorker>();

var app = builder.Build();

app.MapHub<CupidHub>("/cupidHub");

app.MapGet("/", () => "Chaotic Cupid server is running.");

app.Run();