using FinanceChallenge.API.Finance;
using FinanceChallenge.API.Finance.Application;
using FinanceChallenge.API.Finance.Infrastructure;

using TickerQ.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services
       .AddApplication()
       .AddPresentation()
       .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseTickerQ();

app.Run();