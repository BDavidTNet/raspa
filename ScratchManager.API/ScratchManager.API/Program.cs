using Microsoft.EntityFrameworkCore;
using ScratchManager.API.Middlewares;
using ScratchManager.Application;
using ScratchManager.Domain;
using ScratchManager.Infrastructure.Contracts;
using ScratchManager.Infrastructure.Models;
using ScratchManager.Utility;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Registrar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});

// Inyección de Dependencias con Base de Datos
//builder.Services.AddDbContext<DBContext>(options =>
//{
//    options.UseNpgsql(builder.Configuration.GetConnectionString("ScratchManagerConnection"));
//});
// Inyección de Dependencias con Base de Datos
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<DBContext>(options =>
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("ScratchManagerConnection"));
    });
}




// Inyección de Dependias de Servicios de Util
builder.Services.AddSingleton(new Encryption(builder.Configuration["Encryption:AesKey"]!));

// Inyección de Dependencias Contratos
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IPrinterRepository, PrinterRepository>();

// Inyección de Dependencias Servicios de Aplicacion
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<PrinterService>();

var app = builder.Build();

// Inyección de Dependencia de Middlewares
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
