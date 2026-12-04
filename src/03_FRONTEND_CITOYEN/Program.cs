using EngagementCitoyen.Backend.Services;
using EngagementCitoyen.Admin.Services;
using EngagementCitoyen.Web.Components;
using EngagementCitoyen.Web.Services;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Seed;
using EngagementCitoyen.Backend.BackgroundJobs;
using EngagementCitoyen.Web.Admin.Services;

using EngagementCitoyen.Frontend.Services;
using Microsoft.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Étape 2 : Configuration du CORS pour autoriser les clients Blazor et externes
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configuration de la base de données SQLite avec EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Enregistrement des services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ActiviteService>();
builder.Services.AddScoped<SessionStateService>();
builder.Services.AddScoped<SessionCitoyenService>();
builder.Services.AddScoped<ServiceAuthentificationCitoyen>();
builder.Services.AddScoped<ServiceAuthentificationAdmin>();
builder.Services.AddScoped<SessionAdminService>();
builder.Services.AddScoped<ServiceAdminActivites>();
builder.Services.AddScoped<ServiceParametresFonctionnalites>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<ICsvService, CsvService>();

// Étape 3 & 4 : Enregistrement du Client API avec BaseAddress dynamique
builder.Services.AddScoped(sp =>
{
    var nav = sp.GetService<NavigationManager>();
    var baseUri = nav?.BaseUri ?? "http://localhost:5229/";
    return new HttpClient { BaseAddress = new Uri(baseUri) };
});
builder.Services.AddScoped<ActiviteApiClient>();

// Tâches de fond : Nettoyage automatique des réservations et Conformité Loi 25
builder.Services.AddHostedService<TacheNettoyageReservations>();
builder.Services.AddHostedService<TacheRetentionLoi25>();


var app = builder.Build();

// Démarrage automatique transparent du tunnel sécurisé pour mobile (si présent)
try
{
    var cfPath = Path.Combine(Directory.GetCurrentDirectory(), "cloudflared.exe");
    if (!File.Exists(cfPath))
    {
        var pPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "cloudflared.exe");
        if (File.Exists(pPath)) cfPath = Path.GetFullPath(pPath);
    }

    if (File.Exists(cfPath) && System.Diagnostics.Process.GetProcessesByName("cloudflared").Length == 0)
    {
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = cfPath,
            Arguments = "tunnel --url http://localhost:5229 --metrics 127.0.0.1:20241",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        System.Diagnostics.Process.Start(psi);
    }
}
catch { }

// Initialisation de la base de données et des données de seed
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    InitialiseurDb.Initialiser(context);
}

// Swagger en mode Développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient");

app.UseStaticFiles();
app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();