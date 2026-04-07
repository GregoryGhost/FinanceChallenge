using FinanceChallenge.API.Auth.Application;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure;
using FinanceChallenge.API.Auth.Infrastructure.Configurations;
using FinanceChallenge.API.Auth.Presentation;
using FinanceChallenge.API.Auth.Presentation.Services;
using FinanceChallenge.Auth.Protos;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// builder.Host.UseSerilog((context, configuration) =>
// {
//     configuration.ReadFrom.Configuration(context.Configuration)
//                  .Enrich.FromLogContext()
//                  .WriteTo.Console();
// });

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Logging.AddFilter("Grpc", LogLevel.Debug);
builder.Services
       .AddApplication()
       .AddPresentation()
       .AddInfrastructure(builder.Configuration, typeof(Program).Assembly);

builder.Services.AddCors(o => o.AddPolicy("AllowAll", builder =>
{
    builder.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader()
           .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
}));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
// app.UseSerilogRequestLogging();
app.UseCors("AllowAll");

app.MapGrpcService<AuthenticationService>();

app.MapHealthChecks("/health");

app.Run();


// REMARK: Required for functional and integration tests to work.
namespace FinanceChallenge.API.Auth.Presentation
{
       public partial class Program;
}
