using FinanceChallenge.API.Finance.Shared;

using Microsoft.EntityFrameworkCore;

using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTickerQ();

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
    throw new ApplicationException("You should provide connection string to database.");
builder.Services.AddDbContext<AppDbContext>(
    optionsBuilder => optionsBuilder.UseNpgsql(
        connectionString));

var app = builder.Build();

app.UseTickerQ();

app.MapGet("/", () => "Hello World!");

app.Run();