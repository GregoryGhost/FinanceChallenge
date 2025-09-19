using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.API.Auth.Services;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc().AddJsonTranscoding();
builder.Services.AddGrpcReflection();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<JwtSettings>(sp =>
    sp.GetRequiredService<IOptions<JwtSettings>>().Value);
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<JwkService>();
builder.AddDbContextWithEnvDbConnectionString<AppDbContext>();

var app = builder.Build();

app.MapGrpcService<AuthenticationService>();

app.Run();