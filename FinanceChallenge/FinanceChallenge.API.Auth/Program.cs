using FinanceChallenge.API.Auth;
using FinanceChallenge.API.Auth.Application;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure;
using FinanceChallenge.API.Auth.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services
       .AddApplication()
       .AddPresentation()
       .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapGrpcService<AuthenticationService>();

app.Run();