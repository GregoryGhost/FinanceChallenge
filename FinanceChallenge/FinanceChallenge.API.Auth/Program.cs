using FinanceChallenge.API.Auth.Services;
using FinanceChallenge.API.Auth.Shared.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<JwtSettings>(sp =>
    sp.GetRequiredService<IOptions<JwtSettings>>().Value);
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();


var app = builder.Build();

app.MapGrpcService<UserService>();
app.MapGet("/", () => "Hello World!");

app.Run();