using ChaosCompass.Application.Services;
using ChaosCompass.Infrastructure;
using ChaosCompass.Infrastructure.Persistence;
using ChaosCompass.Web.Components;

// Composition Root: Hier (und nur hier) werden die Schichten verbunden (ADR-01).
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<StrategyService>();
builder.Services.AddScoped<ItemGroupService>();
builder.Services.AddScoped<RankingService>();
builder.Services.AddScoped<HistoryService>();
builder.Services.AddScoped<MarketDataService>();
builder.Services.AddScoped<ManualPriceService>();

var app = builder.Build();

// Datenbank beim Start anlegen (ADR-03) und bei Bedarf mit Startdaten füllen.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SchemaUpdater.AddMissingTables(db);
    DemoDataSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
