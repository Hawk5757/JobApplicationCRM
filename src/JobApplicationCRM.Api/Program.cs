using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 1. Aspire & Infrastructure
builder.AddServiceDefaults(); // Налаштування логів, метрик та діагностики
builder.Services.AddOpenApi(); // Підтримка Swagger/Scalar

// 2. Реєстрація модулів (сюди будеш додавати нові модулі)
// builder.Services.AddApplicationsModule(builder.Configuration);

var app = builder.Build();

// 3. Configure the HTTP request pipeline.
app.MapDefaultEndpoints(); // Важливо для Aspire (Health checks)

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Тут можна додати UI для Swagger/Scalar, якщо хочеш бачити його в браузері
}

app.UseHttpsRedirection();

// 4. Реєстрація ендпоінтів модулів
// app.MapApplicationEndpoints();

app.Run();