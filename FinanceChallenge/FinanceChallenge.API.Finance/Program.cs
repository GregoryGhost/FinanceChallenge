using FinanceChallenge.API.Finance.Domain;
using FinanceChallenge.Core;

using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTickerQ();

builder.AddDbContextWithEnvDbConnectionString<AppDbContext>();

var app = builder.Build();

app.UseTickerQ();

app.MapGet("/", () => "Hello World!");

app.Run();