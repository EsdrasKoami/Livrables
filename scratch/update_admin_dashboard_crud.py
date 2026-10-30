with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'r', encoding='utf-8') as f:
    c = f.read()

# 1. Update the catalog section header to add "+ Nouvelle activité" and toast
old_catalog_header = '''            <!-- Liste des Activités avec Filtre de recherche -->

            <section class="admin-section-card" aria-label="Gestion des activités">

                <div class="admin-section-header">

                    <div>

                        <h2 class="admin-section-title">Catalogue des activités</h2>

                        <span class="admin-section-desc">Consultez les participants et générez les feuilles d'émargement terrain conformes Loi 25.</span>

                    </div>

                    <div class="admin-search-wrap">

                        <input type="text"

                                class="admin-search-input"

                                placeholder="Filtrer les activités..."

                                @bind="rechercheTexte"

                                @bind:event="oninput" />

                    </div>

                </div>'''

new_catalog_header = '''            @if (!string.IsNullOrEmpty(notificationMessage))
            {
                <div class="admin-toast-alert @notificationType" role="alert">
                    <span>@notificationMessage</span>
                    <button type="button" class="btn-micro-action" style="margin-left: auto;" @onclick="() => notificationMessage = null">✕</button>
                </div>
            }

            <!-- Liste des Activités avec Filtre de recherche & Ajout d'activité -->
            <section class="admin-section-card" aria-label="Gestion des activités">
                <div class="admin-section-header">
                    <div>
                        <h2 class="admin-section-title">Catalogue des activités</h2>
                        <span class="admin-section-desc">Gérez la programmation municipale (création, modification, annulation) et les participants.</span>
                    </div>
                    <div style="display: flex; gap: 10px; align-items: center; flex-wrap: wrap;">
                        <div class="admin-search-wrap">
                            <input type="text"
                                   class="admin-search-input"
                                   placeholder="Filtrer les activités..."
                                   @bind="rechercheTexte"
                                   @bind:event="oninput" />
                        </div>
                        <button type="button" class="btn-creer-activite" @onclick="OuvrirCreationActivite">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <line x1="12" y1="5" x2="12" y2="19"></line>
                                <line x1="5" y1="12" x2="19" y2="12"></line>
                            </svg>
                            <span>Nouvelle activité</span>
                        </button>
                    </div>
                </div>'''

# 2. Update status and actions column in the table
old_table_row = '''                                        <td>

                                            @if (activite.EstPassee)

                                            {

                                                <span class="badge-status badge-passee">Passée</span>

                                            }

                                            else if (activite.EstComplete)

                                            {

                                                <span class="badge-status badge-complete">Complète</span>

                                            }

                                            else

                                            {

                                                <span class="badge-status badge-ouverte">Ouverte</span>

                                            }

                                        </td>

                                        <td>@activite.CapaciteMax</td>

                                        <td>

                                            <span class="inscrits-pill @(activite.EstComplete ? "pill-full" : "")">

                                                @activite.InscriptionsCount / @activite.CapaciteMax

                                            </span>

                                        </td>

                                        <td style="text-align: right;">

                                            <button type="button"

                                                    class="btn-secondaire btn-action-admin"

                                                    @onclick="() => AfficherParticipants(activite.Id, activite.Titre)">

                                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 5px;">
                                                <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                                                <circle cx="9" cy="7" r="4"></circle>
                                                <path d="M23 21v-2a4 4 0 0 0-3-3.87"></path>
                                                <path d="M16 3.13a4 4 0 0 1 0 7.75"></path>
                                            </svg>
                                            <span>Voir les participants</span>

                                            </button>

                                        </td>'''

new_table_row = '''                                        <td>
                                            @if (activite.EstAnnulee)
                                            {
                                                <span class="badge-status badge-annulee">Annulée</span>
                                            }
                                            else if (activite.EstPassee)
                                            {
                                                <span class="badge-status badge-passee">Passée</span>
                                            }
                                            else if (activite.EstComplete)
                                            {
                                                <span class="badge-status badge-complete">Complète</span>
                                            }
                                            else
                                            {
                                                <span class="badge-status badge-ouverte">Ouverte</span>
                                            }
                                        </td>
                                        <td>@activite.CapaciteMax</td>
                                        <td>
                                            <span class="inscrits-pill @(activite.EstComplete ? "pill-full" : "")">
                                                @activite.InscriptionsCount / @activite.CapaciteMax
                                            </span>
                                        </td>
                                        <td style="text-align: right;">
                                            <div class="admin-row-actions">
                                                <button type="button"
                                                        class="btn-action-admin"
                                                        title="Consulter les participants"
                                                        @onclick="() => AfficherParticipants(activite.Id, activite.Titre)">
                                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                                        <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                                                        <circle cx="9" cy="7" r="4"></circle>
                                                        <path d="M23 21v-2a4 4 0 0 0-3-3.87"></path>
                                                        <path d="M16 3.13a4 4 0 0 1 0 7.75"></path>
                                                    </svg>
                                                    <span>Participants</span>
                                                </button>
                                                <button type="button"
                                                        class="btn-action-admin btn-action-edit"
                                                        title="Modifier cette activité"
                                                        @onclick="() => OuvrirModificationActivite(activite.Id)">
                                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                                        <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path>
                                                        <path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path>
                                                    </svg>
                                                    <span>Modifier</span>
                                                </button>
                                                <button type="button"
                                                        class="btn-action-admin btn-action-delete"
                                                        title="Gérer l'annulation ou suppression"
                                                        @onclick="() => OuvrirConfirmationSuppression(activite.Id, activite.Titre, activite.InscriptionsCount, activite.EstAnnulee)">
                                                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                                        <polyline points="3 6 5 6 21 6"></polyline>
                                                        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                                                    </svg>
                                                    <span>@(activite.EstAnnulee ? "Supprimer" : "Annuler")</span>
                                                </button>
                                            </div>
                                        </td>'''

# 3. Add modal dialogs for edition and deletion
old_dialog_end = '''        </dialog>'''

new_dialogs = '''        </dialog>

        <!-- Fenêtre modale de création / modification d'activité -->
        <dialog @ref="modalEdition" class="modal-admin-dialog" aria-labelledby="titre-modal-edition" aria-modal="true" tabindex="-1">
            <div class="modal-entete">
                <div>
                    <h3 id="titre-modal-edition">
                        @(estModeCreation ? "Créer une nouvelle activité citoyenne" : $"Modifier l'activité : {modeleEdition.Titre}")
                    </h3>
                    <small style="color: #64748b;">Formulaire administratif officiel de la Ville de Trois-Rivières</small>
                </div>
                <button type="button" class="btn-fermer-modal" aria-label="Fermer" @onclick="FermerEdition">×</button>
            </div>

            @if (!string.IsNullOrEmpty(erreurEdition))
            {
                <div class="admin-toast-alert toast-error" style="margin: 16px 24px 0 24px;" role="alert">
                    <span>@erreurEdition</span>
                </div>
            }

            <EditForm Model="@modeleEdition" OnValidSubmit="SauvegarderActivite">
                <DataAnnotationsValidator />
                <div class="modal-form-body">
                    <div class="admin-form-group">
                        <label class="admin-form-label" for="edit-titre">Titre de l'activité *</label>
                        <InputText id="edit-titre" class="admin-form-input" @bind-Value="modeleEdition.Titre" placeholder="Ex: Grande Corvée de Nettoyage des Berges" />
                        <ValidationMessage For="@(() => modeleEdition.Titre)" />
                    </div>

                    <div class="admin-form-row">
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-date-debut">Date et heure de début *</label>
                            <input id="edit-date-debut" type="datetime-local" class="admin-form-input" 
                                   value="@modeleEdition.DateDebut.ToString("yyyy-MM-ddTHH:mm")"
                                   @onchange="@((ChangeEventArgs e) => { if (DateTime.TryParse(e.Value?.ToString(), out var dt)) modeleEdition.DateDebut = dt; })" />
                        </div>
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-date-fin">Date et heure de fin *</label>
                            <input id="edit-date-fin" type="datetime-local" class="admin-form-input"
                                   value="@modeleEdition.DateFin.ToString("yyyy-MM-ddTHH:mm")"
                                   @onchange="@((ChangeEventArgs e) => { if (DateTime.TryParse(e.Value?.ToString(), out var dt)) modeleEdition.DateFin = dt; })" />
                        </div>
                    </div>

                    <div class="admin-form-row">
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-lieu">Lieu / Adresse *</label>
                            <InputText id="edit-lieu" class="admin-form-input" @bind-Value="modeleEdition.Lieu" placeholder="Ex: Parc Portuaire, Trois-Rivières" />
                            <ValidationMessage For="@(() => modeleEdition.Lieu)" />
                        </div>
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-capacite">Capacité maximale (places) *</label>
                            <InputNumber id="edit-capacite" class="admin-form-input" @bind-Value="modeleEdition.CapaciteMax" min="1" max="10000" />
                            <ValidationMessage For="@(() => modeleEdition.CapaciteMax)" />
                        </div>
                    </div>

                    <div class="admin-form-row">
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-tags">Thématiques / Tags <small>(séparés par virgule)</small></label>
                            <InputText id="edit-tags" class="admin-form-input" @bind-Value="modeleEdition.Tags" placeholder="Culture, Sport, Plein air, Gratuit" />
                        </div>
                        <div class="admin-form-group">
                            <label class="admin-form-label" for="edit-image">URL de l'image illustrative</label>
                            <InputText id="edit-image" class="admin-form-input" @bind-Value="modeleEdition.ImageRef" placeholder="/images/activites/culture-default.jpg" />
                        </div>
                    </div>

                    <div class="admin-form-group">
                        <label class="admin-form-label" for="edit-description">Description complète *</label>
                        <InputTextArea id="edit-description" class="admin-form-textarea" rows="3" @bind-Value="modeleEdition.Description" placeholder="Détails de l'événement municipal..." />
                        <ValidationMessage For="@(() => modeleEdition.Description)" />
                    </div>

                    <div class="admin-form-group">
                        <label class="admin-form-label" for="edit-materiel">Matériel requis <small>(optionnel)</small></label>
                        <InputText id="edit-materiel" class="admin-form-input" @bind-Value="modeleEdition.MaterielRequis" placeholder="Ex: Gants de travail, vêtements chauds, tapis de yoga..." />
                    </div>
                </div>

                <div class="modal-admin-footer">
                    <button type="button" class="btn-secondaire" @onclick="FermerEdition" disabled="@chargementAction">
                        Annuler
                    </button>
                    <button type="submit" class="btn-primaire" disabled="@chargementAction">
                        @(chargementAction ? "Enregistrement..." : (estModeCreation ? "Créer l'activité" : "Mettre à jour"))
                    </button>
                </div>
            </EditForm>
        </dialog>

        <!-- Fenêtre modale de confirmation d'annulation / suppression -->
        <dialog @ref="modalSuppression" class="modal-admin-dialog" aria-labelledby="titre-modal-suppression" aria-modal="true" tabindex="-1">
            <div class="modal-entete">
                <div>
                    <h3 id="titre-modal-suppression">Gérer le statut de l'activité</h3>
                    <small style="color: #64748b;">@titreActiviteSuppression</small>
                </div>
                <button type="button" class="btn-fermer-modal" aria-label="Fermer" @onclick="FermerSuppression">×</button>
            </div>

            <div class="modal-confirm-body">
                @if (inscritsActiviteSuppression > 0)
                {
                    <div class="confirm-warning-box">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="flex-shrink: 0;">
                            <path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"></path>
                            <line x1="12" y1="9" x2="12" y2="13"></line>
                            <line x1="12" y1="17" x2="12.01" y2="17"></line>
                        </svg>
                        <div>
                            <strong>Attention : @inscritsActiviteSuppression inscription(s) citoyenne(s) active(s) !</strong>
                            <p style="margin: 4px 0 0 0;">
                                Conformément à la politique municipale et à la Loi 25, il est fortement recommandé d'<strong>annuler</strong> l'activité plutôt que de la supprimer afin de conserver l'historique d'audit des participants.
                            </p>
                        </div>
                    </div>
                }
                else
                {
                    <p style="color: #475569; margin: 0;">
                        Cette activité ne compte aucune inscription citoyenne. Vous pouvez la supprimer définitivement ou simplement la marquer comme annulée.
                    </p>
                }
            </div>

            <div class="modal-admin-footer" style="flex-wrap: wrap;">
                <button type="button" class="btn-secondaire" @onclick="FermerSuppression" disabled="@chargementAction">
                    Fermer
                </button>
                @if (!activiteDejaAnnulee)
                {
                    <button type="button" class="btn-warning-action" @onclick="ConfirmerAnnulation" disabled="@chargementAction">
                        @(chargementAction ? "Traitement..." : "Annuler l'activité (Recommandé)")
                    </button>
                }
                <button type="button" class="btn-danger-action" @onclick="ConfirmerSuppressionDefinitive" disabled="@chargementAction">
                    @(chargementAction ? "Suppression..." : "Supprimer définitivement")
                </button>
            </div>
        </dialog>'''

# 4. Add C# state variables and methods for CRUD
old_code_start = '''    // Gestion du modal

    private ElementReference modalParticipants;

    private IJSObjectReference? moduleModal;'''

new_code_start = '''    // Notifications et Toast
    private string? notificationMessage;
    private string notificationType = "toast-success";

    // Gestion des modales
    private ElementReference modalParticipants;
    private ElementReference modalEdition;
    private ElementReference modalSuppression;
    private IJSObjectReference? moduleModal;

    // État du formulaire d'édition / création
    private ActiviteEditionModel modeleEdition = new();
    private bool estModeCreation = true;
    private string? erreurEdition;
    private bool chargementAction = false;

    // État de suppression / annulation
    private int idActiviteSuppression = 0;
    private string titreActiviteSuppression = string.Empty;
    private int inscritsActiviteSuppression = 0;
    private bool activiteDejaAnnulee = false;

    private async Task OuvrirCreationActivite()
    {
        modeleEdition = new ActiviteEditionModel();
        estModeCreation = true;
        erreurEdition = null;

        moduleModal ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/admin-modal.js");
        await moduleModal.InvokeVoidAsync("ouvrirModal", modalEdition);
    }

    private async Task OuvrirModificationActivite(int activiteId)
    {
        erreurEdition = null;
        var act = await ServiceAdminActivites.ObtenirActivitePourEditionAsync(activiteId);
        if (act != null)
        {
            modeleEdition = act;
            estModeCreation = false;
            moduleModal ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/admin-modal.js");
            await moduleModal.InvokeVoidAsync("ouvrirModal", modalEdition);
        }
    }

    private async Task FermerEdition()
    {
        if (moduleModal is not null)
        {
            await moduleModal.InvokeVoidAsync("fermerModal", modalEdition);
        }
    }

    private async Task SauvegarderActivite()
    {
        chargementAction = true;
        erreurEdition = null;

        try
        {
            var res = await ServiceAdminActivites.EnregistrerActiviteAsync(modeleEdition, SessionAdminService.NomUtilisateur);
            if (res.Succes)
            {
                notificationMessage = res.Message;
                notificationType = "toast-success";
                await FermerEdition();
                activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();
                StateHasChanged();
            }
            else
            {
                erreurEdition = res.Message;
            }
        }
        catch (Exception ex)
        {
            erreurEdition = $"Erreur : {ex.Message}";
        }
        finally
        {
            chargementAction = false;
        }
    }

    private async Task OuvrirConfirmationSuppression(int id, string titre, int inscrits, bool estAnnulee)
    {
        idActiviteSuppression = id;
        titreActiviteSuppression = titre;
        inscritsActiviteSuppression = inscrits;
        activiteDejaAnnulee = estAnnulee;

        moduleModal ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/admin-modal.js");
        await moduleModal.InvokeVoidAsync("ouvrirModal", modalSuppression);
    }

    private async Task FermerSuppression()
    {
        if (moduleModal is not null)
        {
            await moduleModal.InvokeVoidAsync("fermerModal", modalSuppression);
        }
    }

    private async Task ConfirmerAnnulation()
    {
        chargementAction = true;
        try
        {
            var res = await ServiceAdminActivites.AnnulerActiviteAsync(idActiviteSuppression, SessionAdminService.NomUtilisateur);
            if (res.Succes)
            {
                notificationMessage = res.Message;
                notificationType = "toast-success";
                await FermerSuppression();
                activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();
                StateHasChanged();
            }
        }
        finally
        {
            chargementAction = false;
        }
    }

    private async Task ConfirmerSuppressionDefinitive()
    {
        chargementAction = true;
        try
        {
            var res = await ServiceAdminActivites.SupprimerActiviteAsync(idActiviteSuppression, SessionAdminService.NomUtilisateur);
            if (res.Succes)
            {
                notificationMessage = res.Message;
                notificationType = "toast-success";
                await FermerSuppression();
                activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();
                StateHasChanged();
            }
        }
        finally
        {
            chargementAction = false;
        }
    }'''

c_norm = c.replace('\r\n', '\n')
old_catalog_header_norm = old_catalog_header.replace('\r\n', '\n')
new_catalog_header_norm = new_catalog_header.replace('\r\n', '\n')
old_table_row_norm = old_table_row.replace('\r\n', '\n')
new_table_row_norm = new_table_row.replace('\r\n', '\n')
old_code_start_norm = old_code_start.replace('\r\n', '\n')
new_code_start_norm = new_code_start.replace('\r\n', '\n')

assert old_catalog_header_norm in c_norm, "old_catalog_header not found in AdminDashboard.razor"
c_norm = c_norm.replace(old_catalog_header_norm, new_catalog_header_norm)

assert old_table_row_norm in c_norm, "old_table_row not found in AdminDashboard.razor"
c_norm = c_norm.replace(old_table_row_norm, new_table_row_norm)

assert old_code_start_norm in c_norm, "old_code_start not found in AdminDashboard.razor"
c_norm = c_norm.replace(old_code_start_norm, new_code_start_norm)

# Add the dialogs after modalParticipants
# Let's find the closing </dialog> of modalParticipants:
# It's right before </main>
dialog_idx = c_norm.find('</dialog>')
assert dialog_idx != -1, "closing dialog not found"
end_of_dialog = dialog_idx + len('</dialog>')

c_norm = c_norm[:end_of_dialog] + '\n' + new_dialogs[len('        </dialog>'):] + c_norm[end_of_dialog:]

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated AdminDashboard.razor successfully with full CRUD!")

