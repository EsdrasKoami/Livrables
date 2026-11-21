using System.Net;
using System.Net.Mail;
using EngagementCitoyen.Backend.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EngagementCitoyen.Admin.Services;

/// <summary>
/// Service d'envoi de courriels réel via SMTP (ex: Gmail, SendGrid, Brevo)
/// avec repli transparent sur la console si non configuré ou hors-ligne.
/// </summary>
public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public Task EnvoyerValidationCourrielAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string lienValidation,
        int minutesExpiration = 20) => EnvoyerValidationCourrielAsync(courriel, prenom, nom, nomActivite, lienValidation, minutesExpiration, 1);

    public async Task EnvoyerValidationCourrielAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string lienValidation,
        int minutesExpiration,
        int nombrePlaces)
    {
        // 1. Toujours afficher dans la console pour le suivi et les tests
        _logger.LogInformation("=================================================");
        _logger.LogInformation("✉️ [VÉRIFICATION COURRIEL - VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Réservation  : {Places} place(s) réservée(s) temporairement pendant {Minutes} minutes.", nombrePlaces, minutesExpiration);
        _logger.LogInformation("Lien validation : {LienValidation}", lienValidation);
        _logger.LogInformation("=================================================");

        // 2. Envoi réel si SMTP est configuré
        var lienFinal = ObtenirUrlPubliqueOuLocale(lienValidation);

        var placesTexte = nombrePlaces > 1 ? $"{nombrePlaces} places" : "1 place";
        var sujet = $"[Action requise] Confirmez votre place pour '{nomActivite}' - Ville de Trois-Rivières";
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px; }}
        .card {{ background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 12px; max-width: 600px; margin: 0 auto; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }}
        .header {{ background-color: #005596; color: #ffffff; padding: 24px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 20px; }}
        .content {{ padding: 28px; line-height: 1.6; font-size: 15px; }}
        .alert-box {{ background-color: #f0f9ff; border-left: 4px solid #0284c7; padding: 14px 18px; border-radius: 6px; margin: 20px 0; }}
        .btn {{ display: inline-block; background-color: #005596; color: #ffffff !important; text-decoration: none; font-weight: bold; padding: 14px 28px; border-radius: 8px; margin: 20px 0; font-size: 16px; text-align: center; }}
        .footer {{ background-color: #f1f5f9; padding: 16px; text-align: center; font-size: 12px; color: #64748b; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h1>Ville de Trois-Rivières</h1>
            <p style='margin: 4px 0 0 0; opacity: 0.9; font-size: 13px;'>Plateforme d'Engagement Citoyen</p>
        </div>
        <div class='content'>
            <p>Bonjour <strong>{prenom} {nom}</strong>,</p>
            <p>Nous avons bien reçu votre demande d'inscription pour <strong>{placesTexte}</strong> à l'activité municipale :</p>
            <p style='font-size: 17px; font-weight: bold; color: #005596;'>📍 {nomActivite}</p>
            
            <div class='alert-box'>
                ⏱️ <strong>Votre réservation ({placesTexte}) est temporairement gardée pendant {minutesExpiration} minutes.</strong><br>
                Pour confirmer définitivement votre place et générer votre billet d'accès officiel, veuillez valider votre adresse courriel en cliquant ci-dessous :
            </div>

            <div style='text-align: center; margin: 28px 0;'>
                <a href='{lienFinal}' class='btn'>Confirmer mon inscription</a>
            </div>

            <p style='font-size: 13px; color: #dc2626; margin-top: 18px;'><em>Passé le délai de {minutesExpiration} minutes, la réservation temporaire expirera automatiquement et la place sera remise à la disposition des autres citoyens.</em></p>
        </div>
        <div class='footer'>
            Ville de Trois-Rivières &bull; Direction des loisirs et de la culture &bull; Loi 25 conforme
        </div>
    </div>
</body>
</html>";

        await EnvoyerParSmtpAsync(courriel, sujet, html);
    }

    public Task EnvoyerConfirmationInscriptionAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation = null) => EnvoyerConfirmationInscriptionAsync(courriel, prenom, nom, nomActivite, lienAnnulation, 1);

    public async Task EnvoyerConfirmationInscriptionAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation,
        int nombrePlaces)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("📧 [CONFIRMATION INSCRIPTION VILLE DE TROIS-RIVIÈRES]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Places       : {NombrePlaces}", nombrePlaces);
        _logger.LogInformation("=================================================");

        var lienAnnulFinal = string.IsNullOrWhiteSpace(lienAnnulation) ? null : ObtenirUrlPubliqueOuLocale(lienAnnulation);
        var urlEspaceCitoyen = ObtenirUrlPubliqueOuLocale($"http://localhost:5229/mon-espace?courriel={WebUtility.UrlEncode(courriel)}");
        var passCode = "PASS-" + (lienAnnulation != null && lienAnnulation.Length >= 8 ? lienAnnulation.Substring(lienAnnulation.Length - 8).ToUpper() : "V3R-CONFIRME");
        var placesTexte = nombrePlaces > 1 ? $"{nombrePlaces} places" : "1 place";
        var sujet = $"Confirmation de votre inscription & Billet d'accès ({placesTexte}) - '{nomActivite}'";
        var sectionAnnulation = string.IsNullOrWhiteSpace(lienAnnulFinal)
            ? ""
            : $@"
            <div style='margin-top: 24px; padding: 16px; background-color: #fffbeb; border: 1px solid #fde68a; border-radius: 8px;'>
                <p style='margin: 0 0 8px 0; font-weight: bold; color: #92400e;'>Un empêchement ?</p>
                <p style='margin: 0 0 12px 0; font-size: 13px; color: #78350f;'>Si vous ne pouvez plus participer, merci de libérer votre place pour permettre à un autre citoyen d'en profiter :</p>
                <a href='{lienAnnulFinal}' style='color: #dc2626; font-weight: bold; text-decoration: underline;'>Annuler mon inscription</a>
            </div>";

        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px; }}
        .card {{ background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 12px; max-width: 600px; margin: 0 auto; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }}
        .header {{ background-color: #059669; color: #ffffff; padding: 24px; text-align: center; }}
        .content {{ padding: 28px; line-height: 1.6; font-size: 15px; }}
        .ticket-box {{ background-color: #f0fdf4; border: 2px dashed #16a34a; border-radius: 10px; padding: 20px; text-align: center; margin: 20px 0; }}
        .ticket-code {{ font-family: monospace; font-size: 20px; font-weight: bold; color: #15803d; letter-spacing: 2px; margin: 8px 0; }}
        .btn {{ display: inline-block; background-color: #005596; color: #ffffff !important; text-decoration: none; font-weight: bold; padding: 12px 24px; border-radius: 8px; margin: 16px 0; font-size: 15px; }}
        .footer {{ background-color: #f1f5f9; padding: 16px; text-align: center; font-size: 12px; color: #64748b; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 20px;'>Ville de Trois-Rivières</h1>
            <p style='margin: 4px 0 0 0; opacity: 0.9; font-size: 13px;'>Billet d'Accès Officiel • Inscription Confirmée</p>
        </div>
        <div class='content'>
            <p>Bonjour <strong>{prenom} {nom}</strong>,</p>
            <p>Félicitations ! Votre inscription pour l'activité suivante est officiellement <strong>confirmée</strong> :</p>
            <p style='font-size: 18px; font-weight: bold; color: #005596;'>📍 {nomActivite}</p>
            <p style='font-size: 15px; color: #1e293b;'><strong>Places réservées :</strong> {placesTexte} (Valide pour {nombrePlaces} participant{(nombrePlaces > 1 ? "s" : "")})</p>
            
            <div class='ticket-box'>
                <div style='font-size: 13px; font-weight: bold; color: #166534; text-transform: uppercase;'>Votre passe d'accès officiel ({placesTexte})</div>
                <div class='ticket-code'>{passCode}</div>
                <p style='margin: 6px 0 0 0; font-size: 13px; color: #475569;'>Présentez ce billet sur votre téléphone ou imprimé lors de votre arrivée sur place.</p>
                <div style='margin-top: 14px;'>
                    <a href='{urlEspaceCitoyen}' class='btn'>Accéder à mon billet numérique & télécharger</a>
                </div>
            </div>

            <p style='font-size: 13px; color: #64748b;'>Vous pouvez également retrouver tous vos billets et vos démarches à tout moment dans <a href='{urlEspaceCitoyen}' style='color: #005596; font-weight: bold;'>Mon Espace Citoyen</a>.</p>

            {sectionAnnulation}
        </div>
        <div class='footer'>
            Ville de Trois-Rivières &bull; Direction des loisirs et de la vie communautaire &bull; Loi 25 conforme
        </div>
    </div>
</body>
</html>";

        await EnvoyerParSmtpAsync(courriel, sujet, html);
    }

    public async Task EnvoyerNotificationPromotionListeAttenteAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("🎉 [PROMOTION DEPUIS LA LISTE D'ATTENTE - V3R]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("=================================================");

        var sujet = $"Une place s'est libérée ! Inscription confirmée - '{nomActivite}'";
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px; }}
        .card {{ background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 12px; max-width: 600px; margin: 0 auto; overflow: hidden; }}
        .header {{ background-color: #0284c7; color: #ffffff; padding: 24px; text-align: center; }}
        .content {{ padding: 28px; line-height: 1.6; font-size: 15px; }}
        .footer {{ background-color: #f1f5f9; padding: 16px; text-align: center; font-size: 12px; color: #64748b; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 20px;'>Ville de Trois-Rivières</h1>
            <p style='margin: 4px 0 0 0; opacity: 0.9; font-size: 13px;'>Liste d'attente : Place attribuée !</p>
        </div>
        <div class='content'>
            <p>Bonjour <strong>{prenom} {nom}</strong>,</p>
            <p>Bonne nouvelle ! Une place s'est libérée pour l'activité :</p>
            <p style='font-size: 18px; font-weight: bold; color: #0284c7;'>📍 {nomActivite}</p>
            <p>Étant le prochain sur la liste d'attente, votre inscription a été automatiquement confirmée.</p>
        </div>
        <div class='footer'>
            Ville de Trois-Rivières &bull; Service aux citoyens
        </div>
    </div>
</body>
</html>";

        await EnvoyerParSmtpAsync(courriel, sujet, html);
    }

    public async Task EnvoyerConfirmationListeAttenteAsync(
        string courriel,
        string prenom,
        string nom,
        string nomActivite,
        int position,
        string? lienAnnulation = null)
    {
        _logger.LogInformation("=================================================");
        _logger.LogInformation("⏳ [CONFIRMATION LISTE D'ATTENTE - V3R]");
        _logger.LogInformation("Destinataire : {Prenom} {Nom} <{Courriel}>", prenom, nom, courriel);
        _logger.LogInformation("Activité     : {NomActivite}", nomActivite);
        _logger.LogInformation("Position FIFO: Rang #{Position}", position);
        _logger.LogInformation("=================================================");

        var lienFinalAnnulation = !string.IsNullOrWhiteSpace(lienAnnulation)
            ? ObtenirUrlPubliqueOuLocale(lienAnnulation)
            : null;

        var sujet = $"[Liste d'attente - Rang #{position}] Inscription à '{nomActivite}' - Ville de Trois-Rivières";
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px; }}
        .card {{ background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 12px; max-width: 600px; margin: 0 auto; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }}
        .header {{ background-color: #d97706; color: #ffffff; padding: 24px; text-align: center; }}
        .content {{ padding: 28px; line-height: 1.6; font-size: 15px; }}
        .rank-box {{ background-color: #fffbeb; border: 2px solid #f59e0b; padding: 16px; border-radius: 8px; text-align: center; margin: 20px 0; }}
        .rank-number {{ font-size: 26px; font-weight: bold; color: #b45309; }}
        .footer {{ background-color: #f1f5f9; padding: 16px; text-align: center; font-size: 12px; color: #64748b; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 20px;'>Ville de Trois-Rivières</h1>
            <p style='margin: 4px 0 0 0; opacity: 0.9; font-size: 13px;'>Liste d'attente officielle</p>
        </div>
        <div class='content'>
            <p>Bonjour <strong>{prenom} {nom}</strong>,</p>
            <p>Votre inscription sur la liste d'attente pour l'activité municipale suivante a bien été enregistrée :</p>
            <p style='font-size: 17px; font-weight: bold; color: #b45309;'>{nomActivite}</p>
            
            <div class='rank-box'>
                <div style='font-size: 13px; text-transform: uppercase; color: #78350f; font-weight: bold;'>Votre rang officiel</div>
                <div class='rank-number'>Rang #{position}</div>
                <p style='margin: 6px 0 0 0; font-size: 13px; color: #78350f;'>Dès qu'une place se libère, vous serez automatiquement promu(e) selon l'ordre strict d'arrivée (FIFO) et recevrez un courriel de confirmation.</p>
            </div>

            {(lienFinalAnnulation != null ? $@"<p style='font-size: 13px; color: #64748b;'>Si vous n'êtes plus disponible, vous pouvez vous désister en un clic : <a href='{lienFinalAnnulation}' style='color: #dc2626;'>Se retirer de la liste d'attente</a>.</p>" : "")}
        </div>
        <div class='footer'>
            Ville de Trois-Rivières &bull; Direction des loisirs et de la culture &bull; Loi 25 conforme
        </div>
    </div>
</body>
</html>";

        await EnvoyerParSmtpAsync(courriel, sujet, html);
    }

    private async Task EnvoyerParSmtpAsync(string destinataire, string sujet, string contenuHtml)
    {
        try
        {
            var host = _config["Smtp:Host"];
            var portStr = _config["Smtp:Port"];
            var senderEmail = _config["Smtp:SenderEmail"]?.Trim();
            var senderPassword = _config["Smtp:SenderPassword"]?.Replace(" ", "").Trim();
            var senderName = _config["Smtp:SenderName"] ?? "Ville de Trois-Rivières";

            // Si aucune adresse ou mot de passe SMTP n'est configuré, on ne tente pas de connexion réseau
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword))
            {
                _logger.LogInformation("ℹ️ [SMTP NON CONFIGURÉ] Les identifiants SMTP ne sont pas renseignés dans appsettings.json. Courriel simulé en console.");
                return;
            }

            int port = int.TryParse(portStr, out var p) ? p : 587;
            bool enableSsl = bool.TryParse(_config["Smtp:EnableSsl"], out var ssl) ? ssl : true;

            using var message = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = sujet,
                Body = contenuHtml,
                IsBodyHtml = true
            };
            message.To.Add(new MailAddress(destinataire));

            using var client = new SmtpClient(host, port)
            {
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 10000 // 10 secondes max
            };

            await client.SendMailAsync(message);
            _logger.LogInformation("✅ [SMTP RÉUSSI] Vrai courriel envoyé avec succès à {Destinataire} via {Host}:{Port}", destinataire, host, port);
        }
        catch (Exception ex)
        {
            // Règle de résilience : une panne SMTP ne doit jamais faire planter l'application
            _logger.LogWarning("⚠️ [SMTP ERREUR] Échec de l'envoi du courriel réel à {Destinataire} : {Message}", destinataire, ex.Message);
        }
    }

    private static string? _cachedPublicHostname;
    private static DateTime _lastHostnameCheck = DateTime.MinValue;

    private static string ObtenirUrlPubliqueOuLocale(string urlOriginale)
    {
        // 1. Réutilisation du cache si valide (< 60 minutes)
        if (!string.IsNullOrWhiteSpace(_cachedPublicHostname) && (DateTime.UtcNow - _lastHostnameCheck).TotalMinutes < 60)
        {
            return urlOriginale
                .Replace("http://localhost:5229", $"https://{_cachedPublicHostname}")
                .Replace("http://0.0.0.0:5229", $"https://{_cachedPublicHostname}")
                .Replace("http://127.0.0.1:5229", $"https://{_cachedPublicHostname}");
        }

        // 2. Interrogation rapide de l'endpoint Cloudflare Quicktunnel (seulement si le processus est actif)
        try
        {
            if (System.Diagnostics.Process.GetProcessesByName("cloudflared").Length == 0)
            {
                return urlOriginale;
            }
        }
        catch
        {
            return urlOriginale;
        }

        for (int tentative = 0; tentative < 2; tentative++)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
                var json = http.GetStringAsync("http://127.0.0.1:20241/quicktunnel").GetAwaiter().GetResult();
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("hostname", out var prop))
                {
                    var hostname = prop.GetString();
                    if (!string.IsNullOrWhiteSpace(hostname))
                    {
                        _cachedPublicHostname = hostname;
                        _lastHostnameCheck = DateTime.UtcNow;
                        return urlOriginale
                            .Replace("http://localhost:5229", $"https://{hostname}")
                            .Replace("http://0.0.0.0:5229", $"https://{hostname}")
                            .Replace("http://127.0.0.1:5229", $"https://{hostname}");
                    }
                }
            }
            catch
            {
                if (tentative == 0) Thread.Sleep(300);
            }
        }

        return urlOriginale;
    }
}

