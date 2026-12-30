using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

var DbContext = new GameDBContext();
builder.Services.AddSingleton(DbContext);


var app = builder.Build();
app.CreateGameEndpoints();

app.Run();
