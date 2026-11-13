with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'r', encoding='utf-8') as f:
    c = f.read()

target = '@using EngagementCitoyen.Backend.Enums\n@using Microsoft.JSInterop'
replacement = '@using EngagementCitoyen.Backend.Enums\n@using EngagementCitoyen.Backend.Services\n@using Microsoft.JSInterop'

c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Added EngagementCitoyen.Backend.Services to AdminDashboard.razor")

