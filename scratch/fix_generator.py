with open('Projet-V3R/scratch/generate_clean_admin_dashboard.py', 'r', encoding='utf-8') as f:
    code = f.read()

# Replace: add using EngagementCitoyen.Backend.Services
code = code.replace('@using EngagementCitoyen.Backend.Enums', '@using EngagementCitoyen.Backend.Enums\n@using EngagementCitoyen.Backend.Services')

# Fix line endings write
code = code.replace("with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8') as f:\n    f.write(admin_dashboard_content.replace('\\n', '\\r\\n'))",
                    "with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8', newline='\\r\\n') as f:\n    f.write(admin_dashboard_content)")

with open('Projet-V3R/scratch/generate_clean_admin_dashboard.py', 'w', encoding='utf-8') as f:
    f.write(code)

print("Updated generator script")

