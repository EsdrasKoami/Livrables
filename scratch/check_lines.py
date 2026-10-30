with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'r', encoding='utf-8') as f:
    lines = f.readlines()

for i, line in enumerate(lines[300:340], 301):
    print(f"{i}: {repr(line)}")

