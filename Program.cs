var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<GameDBContext>();



var app = builder.Build();

app.CreateGameEndpoints();
app.Run();