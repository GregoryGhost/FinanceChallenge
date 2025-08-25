using GrpcService1.Services;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Grpc.JsonTranscoding;
using Microsoft.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add gRPC services
builder.Services.AddGrpc().AddJsonTranscoding();
builder.Services.AddGrpcReflection();

// Swagger/OpenAPI
// TODO: это тут не нужно, сваггер не нужен в самом сервисе, он уже есть в отдельном сервисе и может обращаться к этому напрямую.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My gRPC API", Version = "v1" });
});

var app = builder.Build();

app.MapGrpcService<GreeterService>();

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
//     app.MapGrpcReflectionService();
// } 

app.UseSwagger();
app.UseSwaggerUI();
app.MapGrpcReflectionService();

app.MapGet("/", () => "gRPC server is running");

app.Run();
