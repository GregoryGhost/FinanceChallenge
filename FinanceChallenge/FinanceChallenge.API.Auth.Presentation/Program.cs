using FinanceChallenge.API.Auth.Application;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure;
using FinanceChallenge.API.Auth.Infrastructure.Configurations;
using FinanceChallenge.API.Auth.Presentation;
using FinanceChallenge.API.Auth.Presentation.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services
       .AddApplication()
       .AddPresentation()
       .AddInfrastructure(builder.Configuration);

builder.Host.UseDefaultServiceProvider(
       (context, options) =>
       {
              options.ValidateOnBuild = true;
              options.ValidateScopes = true;
       });

var app = builder.Build();

app.MapGrpcService<AuthenticationService>();

app.Run();


// REMARK: Required for functional and integration tests to work.
namespace FinanceChallenge.API.Auth.Presentation
{
       public partial class Program;
}