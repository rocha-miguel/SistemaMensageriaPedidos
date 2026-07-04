using Microsoft.EntityFrameworkCore;
using PedidosApp.API.Contexts;
using PedidosApp.API.Messages;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SistemaMensageria")
    )
);

builder.Services.AddScoped<RabbitMQMessage>();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.MapScalarApiReference(s => s.WithTheme(ScalarTheme.DeepSpace));

app.UseAuthorization();

app.MapControllers();

app.Run();
