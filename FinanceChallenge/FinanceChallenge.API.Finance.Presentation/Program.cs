using FinanceChallenge.API.Finance.Application;
using FinanceChallenge.API.Finance.Infrastructure;
using FinanceChallenge.API.Finance.Presentation;
using FinanceChallenge.API.Finance.Presentation.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services
       .AddApplication()
       .AddPresentation()
       .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapGrpcService<CurrencyService>();

app.Run();


// REMARK: Required for functional and integration tests to work.
namespace FinanceChallenge.API.Finance.Presentation
{
       public partial class Program;
}