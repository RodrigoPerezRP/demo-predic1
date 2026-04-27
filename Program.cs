using WebApplication2.Models;
using WebApplication2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuración tipada de patrones
builder.Services.Configure<PatronConfig>(builder.Configuration.GetSection("PatronConfig"));

// Registrar el evaluador de patrones como Singleton (sin estado de BD, solo lógica)
builder.Services.AddSingleton<PatternEvaluator>();

// Registrar el worker de monitoreo como HostedService (BackgroundService)
builder.Services.AddHostedService<MonitoringWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
