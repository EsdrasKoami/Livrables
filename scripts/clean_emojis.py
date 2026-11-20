import os
import re

files_to_check = [
    'src/03_FRONTEND_CITOYEN/Components/Pages/ConnexionAdmin.razor',
    'src/03_FRONTEND_CITOYEN/Components/Pages/DesinscriptionPage.razor',
    'src/03_FRONTEND_CITOYEN/Components/Pages/ValidationCourrielPage.razor',
    'src/03_FRONTEND_CITOYEN/Components/Pages/DetailsActivite.razor',
    'src/03_FRONTEND_CITOYEN/Components/Pages/InscriptionPage.razor',
    'src/03_FRONTEND_CITOYEN/Components/Pages/Home.razor',
    'src/04_ADMIN_ET_INTEGRATIONS/Services/ConsoleEmailService.cs',
    'src/04_ADMIN_ET_INTEGRATIONS/Services/SmtpEmailService.cs'
]

replacements = {
    '🛡️': '<i class="bi bi-shield-lock"></i>',
    '🛡': '<i class="bi bi-shield-lock"></i>',
    '👑': '<i class="bi bi-person-badge"></i>',
    '📋': '<i class="bi bi-clipboard-check"></i>',
    '👥': '<i class="bi bi-people"></i>',
    '📍': '<i class="bi bi-geo-alt"></i>',
    '📅': '<i class="bi bi-calendar-event"></i>',
    '👤': '<i class="bi bi-person"></i>',
    '🌱': '<i class="bi bi-flower1"></i>',
    '🎫': '<i class="bi bi-ticket-perforated"></i>',
    '⚠️': '<i class="bi bi-exclamation-triangle"></i>',
    '⚠': '<i class="bi bi-exclamation-triangle"></i>',
    '🎉': '',
    '✉️': '',
    '✉': '',
    '📧': '',
    '✅': '[CONFIRMÉ]'
}

for path in files_to_check:
    if os.path.exists(path):
        with open(path, 'r', encoding='utf-8') as f:
            text = f.read()
        for k, v in replacements.items():
            text = text.replace(k, v)
        text = re.sub(r'[\U00010000-\U0010ffff]', '', text)
        with open(path, 'w', encoding='utf-8') as f:
            f.write(text)
        print('Cleaned:', path)
