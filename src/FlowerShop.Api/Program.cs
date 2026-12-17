using DotNetEnv;
using FlowerShop.Api.Data;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().Load();

var cs = $"Server={Environment.GetEnvironmentVariable("DB_HOST")};"
    + $"Port={Environment.GetEnvironmentVariable("DB_PORT")};"
    + $"Database={Environment.GetEnvironmentVariable("DB_NAME")};"
    + $"User={Environment.GetEnvironmentVariable("DB_USER")};"
    + $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")};";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(cs, ServerVersion.AutoDetect(cs)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();