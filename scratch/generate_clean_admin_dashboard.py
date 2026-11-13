admin_dashboard_content = """@page "/admin"
@rendermode InteractiveServer

@using EngagementCitoyen.Web.Admin.Services
@using EngagementCitoyen.Web.Admin.Models
@using EngagementCitoyen.Web.Models
@using EngagementCitoyen.Backend.Enums
@using EngagementCitoyen.Backend.Services
@using Microsoft.JSInterop
@using Microsoft.AspNetCore.Components.Forms

@inject SessionAdminService SessionAdminService
@inject ServiceAdminActivites ServiceAdminActivites
@inject ICsvService CsvService
@inject NavigationManager Navigation
@inject IJSRuntime JS

@implements IAsyncDisposable

<PageTitle>Administration - Ville de Trois-Rivières</PageTitle>

@if (SessionAdminService.EstConnecte)
{
    <div class="admin-shell">
        <!-- Barre de navigation supérieure Administrateur -->
        <header class="admin-navbar">
            <div class="admin-navbar-brand">
                <a href="/" title="Retour au portail citoyen">
                    <img src="/images/logo-v3r.svg" alt="Ville de Trois-Rivières" class="admin-nav-logo" />
                </a>
                <div class="admin-brand-info">
                    <span class="admin-brand-title">Espace Gestionnaire</span>
                    <span class="admin-brand-badge">Ville de Trois-Rivières</span>
                </div>
            </div>

            <div class="admin-navbar-user">
                <span class="admin-user-pill" title="Gestionnaire connecté">
                    <span class="user-icon">
                        <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path>
                            <circle cx="12" cy="7" r="4"></circle>
                        </svg>
                    </span>
                    <span class="user-email">@SessionAdminService.Courriel</span>
                </span>
                <a href="/" class="btn-vue-citoyenne" title="Consulter la vue citoyenne">
                    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 6px;">
                        <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path>
                        <circle cx="12" cy="12" r="3"></circle>
                    </svg>
                    <span>Vue Citoyen</span>
                </a>
                <button type="button" class="btn-deconnexion" @onclick="SeDeconnecter" title="Se déconnecter de l'administration">
                    <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 6px;">
                        <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path>
                        <polyline points="16 17 21 12 16 7"></polyline>
                        <line x1="21" y1="12" x2="9" y2="12"></line>
                    </svg>
                    <span>Déconnexion</span>
                </button>
            </div>
        </header>

        <main class="admin-main-container">
            <!-- Bannière de bienvenue & Statistiques KPIs clés -->
            <div class="admin-welcome-section">
                <div>
                    <h1 class="admin-page-title">Tableau de bord de participation citoyenne</h1>
                    <p class="admin-page-subtitle">Suivi en direct des quotas, des réservations et gestion du catalogue municipal.</p>
                </div>
            </div>

            @if (!string.IsNullOrEmpty(notificationMessage))
            {
                <div class="admin-toast-alert @notificationType" role="alert">
                    <span>@notificationMessage</span>
                    <button type="button" class="btn-micro-action" style="margin-left: auto;" @onclick="() => notificationMessage = null">✕</button>
                </div>
            }

            <!-- GRILLE DE KPIS PRINCIPAUX -->
            <section class="admin-kpis-grid" aria-label="Statistiques clés de participation">
                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(0, 118, 213, 0.1); color: #0076D5;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"></path>
                            <rect x="8" y="2" width="8" height="4" rx="1" ry="1"></rect>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@activites.Count</span>
                        <span class="kpi-label">Activités répertoriées</span>
                    </div>
                </div>

                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(104, 181, 69, 0.1); color: #2e7d32;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                            <circle cx="9" cy="7" r="4"></circle>
                            <path d="M23 21v-2a4 4 0 0 0-3-3.87"></path>
                            <path d="M16 3.13a4 4 0 0 1 0 7.75"></path>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@TotalInscriptions</span>
                        <span class="kpi-label">Inscriptions confirmées</span>
                    </div>
                </div>

                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(147, 51, 234, 0.1); color: #9333ea;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                            <circle cx="9" cy="7" r="4"></circle>
                            <rect x="2" y="3" width="20" height="14" rx="2"></rect>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@TotalCapacite</span>
                        <span class="kpi-label">Capacité citoyenne totale</span>
                    </div>
                </div>

                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(14, 165, 233, 0.1); color: #0284c7;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <circle cx="12" cy="12" r="10"></circle>
                            <polyline points="12 6 12 12 14 14"></polyline>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@PlacesRestantesGlobales</span>
                        <span class="kpi-label">Places disponibles</span>
                    </div>
                </div>

                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(13, 148, 136, 0.1); color: #0f766e;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <line x1="18" y1="20" x2="18" y2="10"></line>
                            <line x1="12" y1="20" x2="12" y2="4"></line>
                            <line x1="6" y1="20" x2="6" y2="14"></line>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@TauxRemplissageGlobal%</span>
                        <span class="kpi-label">Taux d'occupation global</span>
                    </div>
                </div>

                <div class="admin-kpi-card">
                    <div class="kpi-icon" style="background: rgba(217, 155, 38, 0.1); color: #b45309;">
                        <svg viewBox="0 0 24 24" width="22" height="22" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                            <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>
                        </svg>
                    </div>
                    <div class="kpi-content">
                        <span class="kpi-value">@ActivitesCompletesCount</span>
                        <span class="kpi-label">Activités complètes</span>
                    </div>
                </div>
            </section>

            <!-- SECTION STATISTIQUES SIMPLES SUR LES INSCRIPTIONS (BONUS ÉVALUATION) -->
            <section class="admin-stats-overview" aria-label="Statistiques détaillées des inscriptions citoyennes">
                <!-- 1. Jauge Globale de Remplissage -->
                <div class="admin-gauge-card">
                    <div class="gauge-header">
                        <div>
                            <h2 class="gauge-title">Taux global de participation citoyenne</h2>
                            <p class="gauge-subtitle">Occupation générale des capacités d'accueil municipales : <strong>@TotalInscriptions</strong> réservations confirmées sur <strong>@TotalCapacite</strong> places offertes.</p>
                        </div>
                        <div class="gauge-badge">
                            <span class="gauge-pct">@TauxRemplissageGlobal%</span>
                            <span class="gauge-pct-sub">remplissage</span>
                        </div>
                    </div>
                    <div class="gauge-progress-track" role="progressbar" aria-valuenow="@((int)TauxRemplissageGlobal)" aria-valuemin="0" aria-valuemax="100" aria-label="Taux de remplissage global">
                        <div class="gauge-progress-bar" style="width: @(Math.Min(100, Math.Max(3, TauxRemplissageGlobal)))%;"></div>
                    </div>
                </div>

                <div class="admin-stats-two-col">
                    <!-- 2. Top 5 des Activités les plus demandées -->
                    <div class="admin-stats-box">
                        <div class="stats-box-header">
                            <h3 class="stats-box-title">
                                <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <polyline points="23 6 13.5 15.5 8.5 10.5 1 18"></polyline>
                                    <polyline points="17 6 23 6 23 12"></polyline>
                                </svg>
                                Activités les plus populaires
                            </h3>
                            <span class="stats-box-meta">Top 5 par taux d'occupation</span>
                        </div>
                        <div class="stats-popular-list">
                            @foreach (var act in TopActivitesPopulaires)
                            {
                                var pct = act.CapaciteMax > 0 ? (int)Math.Round((double)act.InscriptionsCount / act.CapaciteMax * 100) : 0;
                                <div class="popular-item">
                                    <div class="popular-info">
                                        <div class="popular-title-row">
                                            <span class="popular-title">@act.Titre</span>
                                            <span class="popular-count @(act.EstComplete ? "popular-full" : "")">
                                                @act.InscriptionsCount / @act.CapaciteMax (@pct%)
                                            </span>
                                        </div>
                                        <div class="popular-bar-track">
                                            <div class="popular-bar-fill @(act.EstComplete ? "bar-full" : pct >= 75 ? "bar-high" : "bar-normal")"
                                                 style="width: @(Math.Min(100, Math.Max(3, pct)))%;"></div>
                                        </div>
                                    </div>
                                    <button type="button" class="btn-micro-action" @onclick="() => AfficherParticipants(act.Id, act.Titre)" title="Voir la liste des participants">
                                        Participants
                                    </button>
                                </div>
                            }
                        </div>
                    </div>

                    <!-- 3. Répartition par Thématique / Secteur -->
                    <div class="admin-stats-box">
                        <div class="stats-box-header">
                            <h3 class="stats-box-title">
                                <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                    <path d="M21.21 15.89A10 10 0 1 1 8 2.83"></path>
                                    <path d="M22 12A10 10 0 0 0 12 2v10z"></path>
                                </svg>
                                Inscriptions par thématique
                            </h3>
                            <span class="stats-box-meta">Répartition sectorielle</span>
                        </div>
                        <div class="stats-categories-list">
                            @foreach (var cat in StatistiquesCategories)
                            {
                                <div class="category-stat-item">
                                    <div class="category-stat-header">
                                        <span class="category-name">@cat.Nom</span>
                                        <span class="category-figures"><strong>@cat.Inscriptions</strong> inscrits (@cat.NombreActivites @(cat.NombreActivites > 1 ? "activités" : "activité"))</span>
                                    </div>
                                    <div class="category-bar-track">
                                        <div class="category-bar-fill" style="width: @(Math.Min(100, Math.Max(4, cat.TauxRemplissage)))%;"></div>
                                    </div>
                                    <div class="category-stat-footer">
                                        <span>Taux d'occupation</span>
                                        <span class="category-pct">@cat.TauxRemplissage%</span>
                                    </div>
                                </div>
                            }
                        </div>
                    </div>
                </div>
            </section>

            <!-- CATALOGUE DES ACTIVITÉS & CRUD -->
            <section class="admin-section-card" aria-label="Gestion des activités">
                <div class="admin-section-header">
                    <div>
                        <h2 class="admin-section-title">Catalogue des activités</h2>
                        <span class="admin-section-desc">Gérez la programmation municipale (création, modification, annulation) et les présences citoyennes.</span>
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
                </div>

                @if (ActivitesFiltrees.Count == 0)
                {
                    <div class="admin-empty-state">
                        <span class="empty-emoji">
                            <svg viewBox="0 0 24 24" width="36" height="36" fill="none" stroke="#94a3b8" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <circle cx="11" cy="11" r="8"></circle>
                                <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                            </svg>
                        </span>
                        <p>Aucune activité trouvée correspondant à vos critères.</p>
                    </div>
                }
                else
                {
                    <div class="table-responsive">
                        <table class="table-admin">
                            <caption class="sr-only">Tableau de bord des activités et gestion des participants</caption>
                            <thead>
                                <tr>
                                    <th scope="col">Activité</th>
                                    <th scope="col">Date & Heure</th>
                                    <th scope="col">Statut</th>
                                    <th scope="col">Capacité</th>
                                    <th scope="col">Inscrits</th>
                                    <th scope="col" style="text-align: right;">Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach (var activite in ActivitesFiltrees)
                                {
                                    <tr>
                                        <td class="td-titre">
                                            <strong>@activite.Titre</strong>
                                        </td>
                                        <td>@activite.Date.ToString("yyyy-MM-dd HH:mm")</td>
                                        <td>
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
                                        </td>
                                    </tr>
                                }
                            </tbody>
                        </table>
                    </div>
                }
            </section>
        </main>

        <!-- Modale des participants (Accessible au clavier et mobile) -->
        <dialog @ref="modalParticipants" class="modal-participants" aria-labelledby="titre-modal-participants" aria-modal="true" tabindex="-1">
            <div class="modal-entete">
                <div>
                    <h3 id="titre-modal-participants">Participants — @titreActiviteSelectionnee</h3>
                    <small style="color: #64748b;">Feuille de présence et traçabilité officielle (Loi 25)</small>
                </div>
                <button type="button" class="btn-fermer-modal" aria-label="Fermer la fenêtre des participants" @onclick="FermerParticipants">×</button>
            </div>

            <div class="modal-contenu">
                @if (chargementParticipants)
                {
                    <div class="modal-loading-box">
                        <span class="spinner-sm"></span>
                        <p>Chargement des participants...</p>
                    </div>
                }
                else if (erreurParticipants is not null)
                {
                    <div class="admin-alert-error" role="alert">
                        <div style="display: flex; align-items: center; gap: 8px;">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"></path>
                                <line x1="12" y1="9" x2="12" y2="13"></line>
                                <line x1="12" y1="17" x2="12.01" y2="17"></line>
                            </svg>
                            <span>@erreurParticipants</span>
                        </div>
                    </div>
                }
                else
                {
                    <div class="modal-participants-action-bar">
                        <span class="inscriptions-compte-badge">
                            <strong>@participants.Count</strong> inscription(s) confirmée(s)
                        </span>
                        @if (participants.Count > 0)
                        {
                            <button type="button" class="btn-export-csv" @onclick="ExporterCsvParticipants" title="Télécharger la feuille de présence (Prénom, Nom conforme Loi 25)">
                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 6px;">
                                    <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path>
                                    <polyline points="7 10 12 15 17 10"></polyline>
                                    <line x1="12" y1="15" x2="12" y2="3"></line>
                                </svg>
                                <span>Exporter en format CSV</span>
                            </button>
                        }
                    </div>

                    <div class="table-responsive">
                        <ParticipantTable Participants="@participants" />
                    </div>
                }
            </div>

            <div class="modal-pied">
                @if (participants.Count > 0 && !chargementParticipants)
                {
                    <button type="button" class="btn-export-csv" @onclick="ExporterCsvParticipants">
                        <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="margin-right: 6px;">
                            <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path>
                            <polyline points="7 10 12 15 17 10"></polyline>
                            <line x1="12" y1="15" x2="12" y2="3"></line>
                        </svg>
                        <span>Télécharger le CSV</span>
                    </button>
                }
                <button type="button" class="btn-secondaire" @onclick="FermerParticipants">
                    Fermer
                </button>
            </div>
        </dialog>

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
        </dialog>
    </div>
}
else
{
    <div class="admin-auth-shell" style="min-height: 80vh;">
        <div class="admin-auth-card" style="text-align: center; margin: auto;">
            <div class="admin-logo-wrapper" style="margin-bottom: 16px;">
                <img src="/images/logo-v3r.svg" alt="Ville de Trois-Rivières" class="admin-auth-logo" />
            </div>
            <h1 class="admin-auth-title">Espace Gestionnaire</h1>
            <p class="admin-auth-subtitle">Accès réservé aux administrateurs municipaux.</p>
            <div style="margin-top: 24px;">
                <a href="/admin/connexion" class="admin-btn-submit" style="text-decoration: none; display: inline-flex; align-items: center; justify-content: center; width: 100%;">
                    Se connecter à l'espace gestionnaire
                </a>
            </div>
            <div style="margin-top: 16px;">
                <a href="/" class="admin-back-link" style="display: inline-block;">
                    ← Retourner au portail citoyen
                </a>
            </div>
        </div>
    </div>
}

@code {
    private List<ActiviteAffichage> activites = new();
    private List<ParticipantAdmin> participants = new();
    private string titreActiviteSelectionnee = string.Empty;
    private int idActiviteSelectionnee = 0;
    private string rechercheTexte = string.Empty;

    // Notifications et Toast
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

    private int TotalInscriptions => activites.Sum(a => a.InscriptionsCount);
    private int TotalCapacite => activites.Sum(a => a.CapaciteMax);
    private int PlacesRestantesGlobales => activites.Sum(a => a.PlacesRestantes);

    private double TauxRemplissageGlobal => TotalCapacite > 0
        ? Math.Round((double)TotalInscriptions / TotalCapacite * 100.0, 1)
        : 0;

    private int ActivitesCompletesCount => activites.Count(a => a.EstComplete);

    private List<ActiviteAffichage> TopActivitesPopulaires => activites
        .OrderByDescending(a => a.CapaciteMax > 0 ? (double)a.InscriptionsCount / a.CapaciteMax : 0)
        .ThenByDescending(a => a.InscriptionsCount)
        .Take(5)
        .ToList();

    public record CategorieStat(string Nom, int NombreActivites, int Inscriptions, int Capacite, double TauxRemplissage);

    private List<CategorieStat> StatistiquesCategories
    {
        get
        {
            var stats = new Dictionary<string, (int activites, int inscrits, int capacite)>(StringComparer.OrdinalIgnoreCase);

            foreach (var act in activites)
            {
                var tags = act.Tags.Count > 0 ? act.Tags : new List<string> { "Général" };
                foreach (var tag in tags)
                {
                    var key = string.IsNullOrWhiteSpace(tag) ? "Général" : tag.Trim();
                    if (!stats.ContainsKey(key))
                        stats[key] = (0, 0, 0);

                    var current = stats[key];
                    stats[key] = (current.activites + 1, current.inscrits + act.InscriptionsCount, current.capacite + act.CapaciteMax);
                }
            }

            return stats.Select(kvp => new CategorieStat(
                kvp.Key,
                kvp.Value.activites,
                kvp.Value.inscrits,
                kvp.Value.capacite,
                kvp.Value.capacite > 0 ? Math.Round((double)kvp.Value.inscrits / kvp.Value.capacite * 100.0, 1) : 0
            ))
            .OrderByDescending(c => c.Inscriptions)
            .Take(6)
            .ToList();
        }
    }

    private List<ActiviteAffichage> ActivitesFiltrees =>
        string.IsNullOrWhiteSpace(rechercheTexte)
            ? activites
            : activites.Where(a => a.Titre.Contains(rechercheTexte, StringComparison.OrdinalIgnoreCase)).ToList();

    private bool chargementParticipants = false;
    private string? erreurParticipants;

    protected override async Task OnInitializedAsync()
    {
        if (SessionAdminService.EstConnecte)
        {
            activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !SessionAdminService.EstConnecte)
        {
            try
            {
                var saved = await JS.InvokeAsync<string?>("sessionStorage.getItem", "v3r_admin_session");
                if (!string.IsNullOrEmpty(saved))
                {
                    SessionAdminService.OuvrirSession(saved);
                    activites = await ServiceAdminActivites.ObtenirToutesLesActivitesAsync();
                    StateHasChanged();
                    return;
                }
            }
            catch { }

            Navigation.NavigateTo("/admin/connexion");
        }
    }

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
            var res = await ServiceAdminActivites.EnregistrerActiviteAsync(modeleEdition, SessionAdminService.Courriel);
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
            var res = await ServiceAdminActivites.AnnulerActiviteAsync(idActiviteSuppression, SessionAdminService.Courriel);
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
            var res = await ServiceAdminActivites.SupprimerActiviteAsync(idActiviteSuppression, SessionAdminService.Courriel);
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

    private async Task AfficherParticipants(int activiteId, string titre)
    {
        if (!SessionAdminService.EstConnecte)
            return;

        idActiviteSelectionnee = activiteId;
        titreActiviteSelectionnee = titre;
        participants = new();
        erreurParticipants = null;
        chargementParticipants = true;

        moduleModal ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/admin-modal.js");
        await moduleModal.InvokeVoidAsync("ouvrirModal", modalParticipants);

        try
        {
            participants = await ServiceAdminActivites.ObtenirParticipantsAsync(activiteId);
        }
        catch (Exception)
        {
            erreurParticipants = "Impossible de charger les participants.";
        }
        finally
        {
            chargementParticipants = false;
        }
    }

    private async Task ExporterCsvParticipants()
    {
        if (participants.Count == 0) return;

        try
        {
            var csvContenu = CsvService.GenererCsv(participants);
            var titrePropre = string.Join("_", titreActiviteSelectionnee.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
            var nomFichier = $"participants_{titrePropre}.csv";

            await JS.InvokeVoidAsync("window.telechargerFichierCsv", nomFichier, csvContenu);
        }
        catch (Exception ex)
        {
            erreurParticipants = $"Erreur lors de l'export CSV : {ex.Message}";
        }
    }

    private async Task FermerParticipants()
    {
        if (moduleModal is not null)
        {
            await moduleModal.InvokeVoidAsync("fermerModal", modalParticipants);
        }
    }

    private async Task SeDeconnecter()
    {
        try
        {
            await JS.InvokeVoidAsync("sessionStorage.removeItem", "v3r_admin_session");
        }
        catch { }

        SessionAdminService.FermerSession();
        Navigation.NavigateTo("/admin/connexion");
    }

    public async ValueTask DisposeAsync()
    {
        if (moduleModal is not null)
        {
            try
            {
                await moduleModal.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
        }
    }
}
"""

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8', newline='\r\n') as f:
    f.write(admin_dashboard_content)

print("AdminDashboard.razor generated cleanly with full CRUD and UTF-8 encoding!")
