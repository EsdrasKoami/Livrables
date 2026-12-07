using System.Security.Claims;

namespace EngagementCitoyen.Web.Admin.Services;

public class SessionAdminService
{
    public bool EstConnecte { get; private set; }

    public string Courriel { get; private set; } = string.Empty;

    public string Role { get; private set; } = "Gestionnaire";

    public bool EstAdmin =>
        EstConnecte &&
        string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public bool EstGestionnaire =>
        EstConnecte &&
        (string.Equals(Role, "Gestionnaire", StringComparison.OrdinalIgnoreCase)
         || EstAdmin);

    public bool EstModerateur =>
        EstConnecte &&
        (string.Equals(Role, "Moderateur", StringComparison.OrdinalIgnoreCase)
         || string.Equals(Role, "ResponsableActivite", StringComparison.OrdinalIgnoreCase));

    public bool PeutSupprimer => EstAdmin;

    public bool PeutModifier => EstAdmin || EstGestionnaire;

    public bool PeutExporter => EstConnecte;


    public string RoleAffichage => Role switch
    {
        "Admin" => "Administrateur",
        "Moderateur" => "Modérateur",
        _ => "Gestionnaire"
    };


    public void ChargerDepuisIdentite(ClaimsPrincipal utilisateur)
    {
        FermerSession();

        if (utilisateur.Identity?.IsAuthenticated != true)
            return;

        var courriel = utilisateur
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(courriel))
            return;

        string role;

        if (utilisateur.IsInRole("Admin"))
            role = "Admin";
        else if (utilisateur.IsInRole("Gestionnaire"))
            role = "Gestionnaire";
        else if (utilisateur.IsInRole("Moderateur"))
            role = "Moderateur";
        else if (utilisateur.IsInRole("ResponsableActivite"))
            role = "ResponsableActivite";
        else
            return;

        Courriel = courriel;
        Role = role;
        EstConnecte = true;
    }


    public void FermerSession()
    {
        EstConnecte = false;
        Courriel = string.Empty;
        Role = "Gestionnaire";
    }
}
