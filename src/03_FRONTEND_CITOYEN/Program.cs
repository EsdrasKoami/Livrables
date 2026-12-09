using EngagementCitoyen.Backend.Services;
using EngagementCitoyen.Admin.Services;
using EngagementCitoyen.Web.Components;
using EngagementCitoyen.Web.Services;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Seed;
using EngagementCitoyen.Backend.BackgroundJobs;
using EngagementCitoyen.Web.Admin.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;

using EngagementCitoyen.Frontend.Services;
using Microsoft.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "V3R.Admin.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

        options.LoginPath = "/admin/connexion";
        options.AccessDeniedPath = "/admin/acces-refuse";

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;


        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };

    });

builder.Services.AddAuthorization(options =>
{
    // Consultation administrative.
    options.AddPolicy("ConsultationAdmin", policy =>
        policy.RequireRole(
            "Admin",
            "Gestionnaire",
            "Moderateur",
            "ResponsableActivite"));

    // Gestion des activités.
    options.AddPolicy("GestionActivites", policy =>
        policy.RequireRole("Admin", "Gestionnaire"));

    // Administration complète.
    options.AddPolicy("AdministrationComplete", policy =>
        policy.RequireRole("Admin"));
});

builder.Services.AddCascadingAuthenticationState();


// Étape 2 : Configuration du CORS pour autoriser uniquement les origines locales et tunnels autorisés
var originesConfigurees = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
        {
            if (originesConfigurees.Contains(origin, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
            {
                return false;
            }

            return uri.IsLoopback
                || uri.Host.EndsWith(".trycloudflare.com", StringComparison.OrdinalIgnoreCase);
        })
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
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

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});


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
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Impossible de démarrer cloudflared.exe automatiquement.");
}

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

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();


app.MapGet("/admin/auth/csrf",
    (HttpContext context, IAntiforgery antiforgery) =>
    {
        context.Response.Headers.CacheControl = "no-store";

        var tokens = antiforgery.GetAndStoreTokens(context);

        return Results.Ok(new
        {
            token = tokens.RequestToken
        });
    })
    .AllowAnonymous();

app.MapPost("/admin/auth/deconnexion",
    async (HttpContext context, IAntiforgery antiforgery) =>
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest(
                "Jeton de sécurité invalide.");
        }

        await context.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Results.Ok();
    })
    .AllowAnonymous();


app.MapPost("/admin/auth/connexion",
    async (
        HttpContext httpContext,
        IAntiforgery antiforgery,
        ServiceAuthentificationAdmin authentification,
        RequeteConnexionAdmin requete) =>
    {
        if (!await antiforgery.IsRequestValidAsync(httpContext))
        {
            return Results.BadRequest("Jeton de sécurité invalide.");
        }

        var resultat = await authentification.AuthentifierAsync(
            requete.Courriel,
            requete.MotDePasse);

        if (!resultat.Valide)
        {
            return Results.Unauthorized();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, resultat.Identifiant),
            new Claim(ClaimTypes.Name, resultat.Identifiant),
            new Claim(ClaimTypes.Role, resultat.Role)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var utilisateur = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            utilisateur,
            new AuthenticationProperties
            {
                IsPersistent = false
            });

        return Results.Ok(new
        {
            Courriel = resultat.Identifiant,
            Role = resultat.Role
        });
    })
    .AllowAnonymous();


app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public record RequeteConnexionAdmin(
    string Courriel,
    string MotDePasse);