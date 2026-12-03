using PagerDutySample.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<PagerDutyService>();

builder.Services.AddSingleton<HealthService>();

var app = builder.Build();

app.MapControllers();

app.Run();