namespace EngagementCitoyen.Web.Admin.Services;

public class SessionAdminService
{
    public bool EstConnecte { get; private set; }

    public string Courriel { get; private set; } = string.Empty;

    public void OuvrirSession(string courriel)
    {
        EstConnecte = true;
        Courriel = courriel;
    }

    public void FermerSession()
    {
        EstConnecte = false;
        Courriel = string.Empty;
    }
}
