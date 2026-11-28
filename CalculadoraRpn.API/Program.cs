using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();


builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

// Servicios de cálculo RPN y persistencia con SQLite
builder.Services.AddScoped<IRpnService, RpnService>();

builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));

builder.Services.AddScoped<IOperacionService, OperacionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();