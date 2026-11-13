with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/DetailsActivite.razor', 'r', encoding='utf-8') as f:
    c = f.read()

target = '''                        <div style="display: flex; gap: 10px; flex-wrap: wrap;">
                            <button class="btn-primaire btn-submit-mobile btn-disabled-bientot" disabled>
                                @(SessionState.EstAnglais ? "Registration opening soon" : "Inscriptions à venir")
                            </button>
                            <a href="@ObtenirLienGoogleCalendar(activite)" target="_blank" rel="noopener noreferrer" class="btn-agenda-carte" style="padding: 12px 18px; font-size: 0.95rem; border-radius: 8px;">
                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 5px;">
                                    <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
                                    <line x1="16" y1="2" x2="16" y2="6"></line>
                                    <line x1="8" y1="2" x2="8" y2="6"></line>
                                    <line x1="3" y1="10" x2="21" y2="10"></line>
                                </svg>
                                <span>@(SessionState.EstAnglais ? "Add to Google Calendar" : "Ajouter à mon Google Agenda")</span>
                            </a>
                        </div>'''

replacement = '''                        <div style="display: flex; gap: 10px; flex-wrap: wrap; align-items: center;">
                            <button class="btn-primaire btn-submit-mobile btn-disabled-bientot" disabled>
                                @(SessionState.EstAnglais ? "Registration opening soon" : "Inscriptions à venir")
                            </button>
                            <a href="@CalendrierHelper.GenererUrlGoogleCalendar(activite, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-google" title="@(SessionState.EstAnglais ? "Add to Google Calendar" : "Ajouter à Google Agenda")">
                                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                Google Agenda
                            </a>
                            <a href="@CalendrierHelper.GenererUrlOutlook(activite, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-outlook" title="@(SessionState.EstAnglais ? "Add to Outlook Calendar" : "Ajouter à Outlook")">
                                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                Outlook
                            </a>
                            <a href="@CalendrierHelper.GenererUrlIcs(activite.Id)" download="activite-@(activite.Id).ics" class="btn-agenda-item btn-agenda-apple" title="@(SessionState.EstAnglais ? "Apple Calendar / Universal .ics file" : "Apple Calendrier / Fichier universel .ics")">
                                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
                                Apple / .ICS
                            </a>
                        </div>'''

c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found in DetailsActivite.razor"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/DetailsActivite.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated DetailsActivite.razor successfully")

