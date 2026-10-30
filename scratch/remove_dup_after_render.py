# -*- coding: utf-8 -*-
path = r"C:\Lab\ProjetV3R\Projet-V3R\src\03_FRONTEND_CITOYEN\Components\Pages\AdminDashboard.razor"
with open(path, "r", encoding="utf-8") as f:
    c = f.read()

import re
pattern = re.compile(r"protected override Task OnAfterRenderAsync\(bool firstRender\)\s*\{\s*if \(firstRender && !SessionAdminService\.EstConnecte\)\s*\{\s*Navigation\.NavigateTo\(\"/admin/connexion\"\);\s*\}\s*return Task\.CompletedTask;\s*\}", re.MULTILINE)

c, n = pattern.subn("", c)
print(f"Removed duplicates: {n}")

with open(path, "w", encoding="utf-8") as f:
    f.write(c)

