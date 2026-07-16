using DeliveryApp.Api.Data;
using DeliveryApp.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Необязательный локальный конфиг для секретов (не попадает в git) — сюда кладется ключ DaData
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=delivery.db"));

// С ключом DaData города и адреса проверяются на реальное существование и работают
// подсказки при вводе; без ключа остаются только форматные проверки
var daDataApiKey = builder.Configuration["DaData:ApiKey"];
if (!string.IsNullOrWhiteSpace(daDataApiKey))
{
    builder.Services.AddHttpClient<IAddressService, DaDataAddressService>(client =>
    {
        client.BaseAddress = new Uri("https://suggestions.dadata.ru/");
        client.DefaultRequestHeaders.Authorization = new("Token", daDataApiKey);
        client.Timeout = TimeSpan.FromSeconds(5);
    });
}
else
{
    builder.Services.AddSingleton<IAddressService, OfflineAddressService>();
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Создаем базу данных при первом запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
app.MapControllers();

app.Run();
