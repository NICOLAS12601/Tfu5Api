using System.Text.Json.Serialization;
using Tfu5Api;
using Tfu5Api.Factories;
using Tfu5Api.Middleware;
using Tfu5Api.Repositories;
using Tfu5Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string CorsFrontend = "CorsFrontend";

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        // Los enums viajan como string (ej: "PendienteDePago"), que es lo que espera el frontend.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
    options.AddPolicy(CorsFrontend, policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// Repositorios en memoria: Singleton para que los datos persistan mientras corre la app.
builder.Services.AddSingleton<IProductoRepository, ProductoRepositoryInMemory>();
builder.Services.AddSingleton<IPedidoRepository, PedidoRepositoryInMemory>();
builder.Services.AddSingleton<IPagoRepository, PagoRepositoryInMemory>();
builder.Services.AddSingleton<INotificacionRepository, NotificacionRepositoryInMemory>();

builder.Services.AddScoped<PedidoFactory>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<INotificacionService, NotificacionService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPagoService, PagoService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsFrontend);
app.MapControllers();

SeedData.Inicializar(app.Services);

app.Run();
