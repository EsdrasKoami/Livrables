 # -*- coding: utf-8 -*-
import os
import re

ROOT = r"C:\Lab\ProjetV3R\Projet-V3R"

def update_admin_dashboard():
    path = os.path.join(ROOT, "src", "03_FRONTEND_CITOYEN", "Components", "Pages", "AdminDashboard.razor")
    with open(path, "r", encoding="utf-8") as f:
        content = f.read()

    # 1. Update closing of @if (SessionAdminService.EstConnecte) with else block
    old_end_if = """        </dialog>

    </div>

}"""

    new_end_if = """        </dialog>

    </div>

}
else
{
    <div class="admin-auth-shell" style="min-height: 80vh;">
        <div class="admin-auth-card" style="text-align: center; margin: auto;">
            <div class="admin-logo-wrapper" style="margin-bottom: 16px;">
                <img src="/images/logo-v3r.svg" alt="Ville de Trois-Rivières" class="admin-auth-logo" />
            </div>
            <h1 class="admin-auth-title">Espace Gestionnaire</h1>
            <p class="admin-auth-subtitle">Accès réservé aux administrateurs municipaux.</p>
            <div style="margin-top: 24px;">
                <a href="/admin/connexion" class="admin-btn-submit" style="text-decoration: none; display: inline-flex; align-items: center; justify-content: center; width: 100%;">
                    Se connecter à l'espace gestionnaire
                </a>
            </div>
            <div style="margin-top: 16px;">
                <a href="/" class="admin-back-link" style="display: inline-block;">
                    ← Retourner au portail citoyen
                </a>
            </div>
        </div>
    </div>
}"""

    if old_end_if in content:
        content = content.replace(old_end_if, new_end_if)
        print("AdminDashboard.razor else block added.")
    else:
        print("Could not find old_end_if in AdminDashboard.razor")

    # 2. Update OnInitializedAsync redirection
    old_init = """    protected override async Task OnInitializedAsync()

    {

        if (!SessionAdminService.EstConnecte)

            return;



        activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();

    }"""

    new_init = """    protected override async Task OnInitializedAsync()

    {

        if (!SessionAdminService.EstConnecte)
        {
            Navigation.NavigateTo("/admin/connexion");
            return;
        }

        activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();

    }"""

    if old_init in content:
        content = content.replace(old_init, new_init)
        print("AdminDashboard.razor OnInitializedAsync updated with redirect.")
    else:
        print("Could not find old_init in AdminDashboard.razor")

    with open(path, "w", encoding="utf-8") as f:
        f.write(content)

def update_home_footer():
    path = os.path.join(ROOT, "src", "03_FRONTEND_CITOYEN", "Components", "Pages", "Home.razor")
    with open(path, "r", encoding="utf-8") as f:
        content = f.read()

    old_footer_center = """        <div class="footer-col-center">
            <a href="https://www.v3r.net/a-propos-de-la-ville/communications" target="_blank" rel="noopener noreferrer">› Communications</a>
            <a href="https://www.v3r.net/faq" target="_blank" rel="noopener noreferrer">› FAQ</a>
            <button type="button" class="footer-cookie-link-btn" @onclick="SessionState.OuvrirGestionnaireCookies">
                › @(SessionState.EstAnglais ? "Cookie Management (Law 25)" : "Gestion des témoins (Loi 25)")
            </button>
        </div>"""

    new_footer_center = """        <div class="footer-col-center">
            <a href="https://www.v3r.net/a-propos-de-la-ville/communications" target="_blank" rel="noopener noreferrer">› Communications</a>
            <a href="https://www.v3r.net/faq" target="_blank" rel="noopener noreferrer">› FAQ</a>
            <a href="/admin" class="footer-admin-link">› @(SessionState.EstAnglais ? "Management Portal (Admin)" : "Espace Gestionnaire (Admin)")</a>
            <button type="button" class="footer-cookie-link-btn" @onclick="SessionState.OuvrirGestionnaireCookies">
                › @(SessionState.EstAnglais ? "Cookie Management (Law 25)" : "Gestion des témoins (Loi 25)")
            </button>
        </div>"""

    if old_footer_center in content:
        content = content.replace(old_footer_center, new_footer_center)
        print("Home.razor footer admin link added.")
    else:
        print("Could not find old_footer_center in Home.razor")

    with open(path, "w", encoding="utf-8") as f:
        f.write(content)

def update_css():
    path = os.path.join(ROOT, "src", "03_FRONTEND_CITOYEN", "wwwroot", "app.css")
    with open(path, "r", encoding="utf-8") as f:
        css = f.read()

    rule = """
.footer-admin-link {
    color: #cbd5e1 !important;
    text-decoration: none !important;
    font-size: 0.88rem !important;
    transition: color 0.2s ease !important;
    display: inline-block !important;
}

.footer-admin-link:hover,
.footer-admin-link:focus-visible {
    color: #ffffff !important;
    text-decoration: underline !important;
}

.high-contrast-theme .footer-admin-link {
    color: #ffffff !important;
}

.high-contrast-theme .footer-admin-link:hover {
    color: #ffcc00 !important;
}
"""
    if ".footer-admin-link" not in css:
        css += rule
        with open(path, "w", encoding="utf-8") as f:
            f.write(css)
        print("app.css updated with .footer-admin-link.")

update_admin_dashboard()
update_home_footer()
update_css()
print("Admin UI updates completed.")

