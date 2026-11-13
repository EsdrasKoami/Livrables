with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/Home.razor', 'r', encoding='utf-8') as f:
    c = f.read()

target = '''                    @if (!_activiteDetail.InscriptionsNonOuvertes && !_activiteDetail.EstPassee)
                    {
                        <!-- BONUS : Ajouter au calendrier -->
                        <div class="agenda-box-section">
                            <h4>@(SessionState.EstAnglais ? "Add to your calendar:" : "Ajouter à votre agenda :")</h4>
                            <div class="agenda-btns-wrap">
                                <a href="@ObtenirLienGoogleCalendar(_activiteDetail)" target="_blank" rel="noopener noreferrer" class="btn-agenda-google">
                                    Google Agenda
                                </a>
                            </div>
                        </div>
                    }'''

replacement = '''                    @if (!_activiteDetail.InscriptionsNonOuvertes && !_activiteDetail.EstPassee)
                    {
                        <!-- BONUS : Ajouter au calendrier multi-plateforme -->
                        <div class="agenda-box-section">
                            <h4 class="agenda-box-title" style="font-size: 0.95rem; margin: 0 0 8px 0; color: #1e293b; display: flex; align-items: center; gap: 6px;">
                                <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>
                                    <line x1="16" y1="2" x2="16" y2="6"></line>
                                    <line x1="8" y1="2" x2="8" y2="6"></line>
                                    <line x1="3" y1="10" x2="21" y2="10"></line>
                                </svg>
                                @(SessionState.EstAnglais ? "Add to your personal calendar:" : "Ajouter à votre agenda :")
                            </h4>
                            <div class="agenda-btns-wrap">
                                <a href="@CalendrierHelper.GenererUrlGoogleCalendar(_activiteDetail, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-google" title="@(SessionState.EstAnglais ? "Add to Google Calendar" : "Ajouter à Google Agenda")">
                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                    Google Agenda
                                </a>
                                <a href="@CalendrierHelper.GenererUrlOutlook(_activiteDetail, SessionState.EstAnglais)" target="_blank" rel="noopener noreferrer" class="btn-agenda-item btn-agenda-outlook" title="@(SessionState.EstAnglais ? "Add to Outlook Calendar" : "Ajouter à Outlook")">
                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
                                    Outlook
                                </a>
                                <a href="@CalendrierHelper.GenererUrlIcs(_activiteDetail.Id)" download="activite-@(_activiteDetail.Id).ics" class="btn-agenda-item btn-agenda-apple" title="@(SessionState.EstAnglais ? "Apple Calendar / Universal .ics" : "Apple Calendrier / Fichier universel .ics")">
                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
                                    Apple / .ICS
                                </a>
                            </div>
                        </div>
                    }'''

c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found in Home.razor"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/Home.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated Home.razor successfully")

