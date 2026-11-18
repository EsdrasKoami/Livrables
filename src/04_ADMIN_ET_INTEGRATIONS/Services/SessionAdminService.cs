namespace EngagementCitoyen.Web.Admin.Services;

public class SessionAdminService
{
    public bool EstConnecte { get; private set; }

    public string Courriel { get; private set; } = string.Empty;

    public string Role { get; private set; } = "Gestionnaire";

    public bool EstAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public bool EstGestionnaire => string.Equals(Role, "Gestionnaire", StringComparison.OrdinalIgnoreCase) || EstAdmin;

    public bool EstModerateur => string.Equals(Role, "Moderateur", StringComparison.OrdinalIgnoreCase);

    public bool PeutSupprimer => EstAdmin;

    public bool PeutModifier => EstAdmin || string.Equals(Role, "Gestionnaire", StringComparison.OrdinalIgnoreCase);

    public bool PeutExporter => EstAdmin || string.Equals(Role, "Gestionnaire", StringComparison.OrdinalIgnoreCase);

    public string RoleAffichage => Role switch
    {
        "Admin" => "Administrateur",
        "Moderateur" => "Modérateur",
        _ => "Gestionnaire"
    };

    public void OuvrirSession(string courriel, string? role = null)
    {
        EstConnecte = true;
        Courriel = courriel;
        if (!string.IsNullOrWhiteSpace(role))
        {
            Role = role;
        }
        else if (courriel.Contains("admin", StringComparison.OrdinalIgnoreCase))
        {
            Role = "Admin";
        }
        else if (courriel.Contains("moderateur", StringComparison.OrdinalIgnoreCase))
        {
            Role = "Moderateur";
        }
        else
        {
            Role = "Gestionnaire";
        }
    }

    public void FermerSession()
    {
        EstConnecte = false;
        Courriel = string.Empty;
        Role = "Gestionnaire";
    }
}
