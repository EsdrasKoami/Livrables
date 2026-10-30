with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'r', encoding='utf-8') as f:
    c = f.read()

# 1. Update the KPIs Grid and add the Stats Section
old_kpis = '''            <section class="admin-kpis-grid" aria-label="Statistiques clés de participation">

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

            </section>'''

new_kpis_and_stats = '''            <!-- GRILLE DE KPIS PRINCIPAUX -->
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
            </section>'''

# 2. Update code properties
old_props = '''    private int TotalInscriptions => activites.Sum(a => a.InscriptionsCount);

    private int ActivitesCompletesCount => activites.Count(a => a.EstComplete);'''

new_props = '''    private int TotalInscriptions => activites.Sum(a => a.InscriptionsCount);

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
    }'''

c_norm = c.replace('\r\n', '\n')
old_kpis_norm = old_kpis.replace('\r\n', '\n')
new_kpis_and_stats_norm = new_kpis_and_stats.replace('\r\n', '\n')
old_props_norm = old_props.replace('\r\n', '\n')
new_props_norm = new_props.replace('\r\n', '\n')

assert old_kpis_norm in c_norm, "old_kpis not found in AdminDashboard.razor"
c_norm = c_norm.replace(old_kpis_norm, new_kpis_and_stats_norm)

assert old_props_norm in c_norm, "old_props not found in AdminDashboard.razor"
c_norm = c_norm.replace(old_props_norm, new_props_norm)

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/Components/Pages/AdminDashboard.razor', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated AdminDashboard.razor successfully")

