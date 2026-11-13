# -*- coding: utf-8 -*-
path = r"C:\Lab\ProjetV3R\Projet-V3R\src\03_FRONTEND_CITOYEN\Components\Pages\AdminDashboard.razor"
with open(path, "r", encoding="utf-8") as f:
    c = f.read()

import re
pattern = re.compile(r"private void SeDeconnecter\(\)\s*\{\s*SessionAdminService\.FermerSession\(\);\s*Navigation\.NavigateTo\(\"/admin/connexion\"\);\s*\}", re.MULTILINE)

replacement = """private async Task SeDeconnecter()
    {
        try
        {
            await JS.InvokeVoidAsync("sessionStorage.removeItem", "v3r_admin_session");
        }
        catch { }

        SessionAdminService.FermerSession();
        Navigation.NavigateTo("/admin/connexion");
    }"""

c, n = pattern.subn(replacement, c)
print(f"Replacements: {n}")

with open(path, "w", encoding="utf-8") as f:
    f.write(c)

