with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/InscriptionPage.razor', 'r', encoding='utf-8') as f:
    c = f.read()

target = '''                <div class="confirmation-actions" style="margin: 20px 0; display: flex; flex-direction: column; gap: 10px;">

                    <a href="/api/activites/@(ActiviteId)/calendrier.ics" download="activite-@(ActiviteId).ics" class="btn-primaire" style="text-decoration: none; text-align: center; display: flex; align-items: center; justify-content: center; gap: 8px; min-height: 44px; font-weight: 600;">

                        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
                            <line x1="16" y1="2" x2="16" y2="6"></line>
                            <line x1="8" y1="2" x2="8" y2="6"></line>
                            <line x1="3" y1="10" x2="21" y2="10"></line>
                        </svg>

                        <span>@(SessionState.EstAnglais ? "Add to Calendar (.ics)" : "Ajouter à mon agenda (.ics)")</span>

                    </a>

                    <button type="button" class="btn-secondaire" @onclick=\'() => Navigation.NavigateTo("/")\' style="min-height: 44px; display: flex; align-items: center; justify-content: center; gap: 6px;">

                        <span>←</span>

                        <span>@(SessionState.EstAnglais ? "Back to Activities List" : "Retour à la liste des activités")</span>

                    </button>

                </div>'''

replacement = '''                <div class="calendar-confirmation-box" style="margin: 16px 0; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 14px; text-align: left;">
                    <h4 style="margin: 0 0 10px 0; font-size: 0.95rem; color: #1e293b; display: flex; align-items: center; gap: 6px;">
                        <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
                            <line x1="16" y1="2" x2="16" y2="6"></line>
                            <line x1="8" y1="2" x2="8" y2="6"></line>
                            <line x1="3" y1="10" x2="21" y2="10"></line>
                        </svg>
                        @(SessionState.EstAnglais ? "Add this confirmed activity to your calendar:" : "Ajouter cette activité à votre agenda :")
                    </h4>
                    <div style="display: flex; gap: 8px; flex-wrap: wrap;">
                        @if (_activite != null)
                        {
                            <a href="@CalendrierHelper.GenererUrlGoogleCalendar(_activite, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-google" title="@(SessionState.EstAnglais ? "Add to Google Calendar" : "Ajouter à Google Agenda")">
                                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                Google Agenda
                            </a>
                            <a href="@CalendrierHelper.GenererUrlOutlook(_activite, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-outlook" title="@(SessionState.EstAnglais ? "Add to Outlook Calendar" : "Ajouter à Outlook")">
                                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                Outlook
                            </a>
                        }
                        <a href="@CalendrierHelper.GenererUrlIcs(ActiviteId)" download="activite-@(ActiviteId).ics" class="btn-agenda-item btn-agenda-apple" title="@(SessionState.EstAnglais ? "Apple Calendar / Universal .ics" : "Apple Calendrier / Fichier universel .ics")">
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
                            Apple / .ICS
                        </a>
                    </div>
                </div>

                <div class="confirmation-actions" style="margin: 15px 0; display: flex; flex-direction: column; gap: 10px;">
                    <button type="button" class="btn-secondaire" @onclick=\'() => Navigation.NavigateTo("/")\' style="min-height: 44px; display: flex; align-items: center; justify-content: center; gap: 6px;">
                        <span>←</span>
                        <span>@(SessionState.EstAnglais ? "Back to Activities List" : "Retour à la liste des activités")</span>
                    </button>
                </div>'''

c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found in InscriptionPage.razor"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/InscriptionPage.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated InscriptionPage.razor successfully")

