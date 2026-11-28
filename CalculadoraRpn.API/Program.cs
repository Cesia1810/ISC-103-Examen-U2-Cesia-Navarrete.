using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

builder.Services.AddScoped<IRpnService, RpnService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();