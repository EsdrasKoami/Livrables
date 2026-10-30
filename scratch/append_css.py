css_to_add = """

/* ==========================================================================
   MODULE CALENDRIER MULTI-PLATEFORME (Outlook, Google Agenda, Apple / .ICS)
   ========================================================================== */

.calendar-picker-wrapper {
    position: relative;
    display: inline-block;
}

.calendar-dropdown-menu {
    position: absolute;
    bottom: calc(100% + 6px);
    right: 0;
    background: #ffffff;
    border: 1px solid #cbd5e1;
    border-radius: 8px;
    box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.15), 0 8px 10px -6px rgba(0, 0, 0, 0.1);
    z-index: 100;
    min-width: 180px;
    padding: 6px;
    display: flex;
    flex-direction: column;
    gap: 4px;
}

.calendar-dropdown-item {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 8px 12px;
    color: #1e293b;
    text-decoration: none;
    font-size: 0.85rem;
    font-weight: 500;
    border-radius: 6px;
    transition: background-color 0.15s ease, color 0.15s ease;
}

.calendar-dropdown-item:hover,
.calendar-dropdown-item:focus-visible {
    background-color: #f1f5f9;
    color: #0076D5;
}

.agenda-btns-wrap {
    display: flex;
    gap: 8px;
    flex-wrap: wrap;
    align-items: center;
}

.btn-agenda-item {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 6px;
    padding: 8px 14px;
    font-size: 0.85rem;
    font-weight: 600;
    text-decoration: none;
    border-radius: 6px;
    min-height: 38px;
    cursor: pointer;
    transition: transform 0.15s ease, box-shadow 0.15s ease, background-color 0.15s ease;
}

.btn-agenda-item:hover {
    transform: translateY(-1px);
    box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
}

.btn-agenda-google {
    background: #ffffff;
    color: #1e293b !important;
    border: 1px solid #cbd5e1;
}

.btn-agenda-google:hover,
.btn-agenda-google:focus-visible {
    background: #f8fafc;
    border-color: #0076D5;
    color: #0076D5 !important;
}

.btn-agenda-outlook {
    background: #0078d4;
    color: #ffffff !important;
    border: 1px solid #0078d4;
}

.btn-agenda-outlook:hover,
.btn-agenda-outlook:focus-visible {
    background: #005a9e;
    border-color: #005a9e;
}

.btn-agenda-apple {
    background: #0f172a;
    color: #ffffff !important;
    border: 1px solid #0f172a;
}

.btn-agenda-apple:hover,
.btn-agenda-apple:focus-visible {
    background: #334155;
    border-color: #334155;
}

/* Thème Sombre - Calendrier */
.dark-theme .calendar-dropdown-menu,
body.dark-mode .calendar-dropdown-menu {
    background: #1e293b;
    border-color: #334155;
    box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.5);
}

.dark-theme .calendar-dropdown-item,
body.dark-mode .calendar-dropdown-item {
    color: #f1f5f9;
}

.dark-theme .calendar-dropdown-item:hover,
body.dark-mode .calendar-dropdown-item:hover,
.dark-theme .calendar-dropdown-item:focus-visible,
body.dark-mode .calendar-dropdown-item:focus-visible {
    background-color: #334155;
    color: #38bdf8;
}

.dark-theme .btn-agenda-google,
body.dark-mode .btn-agenda-google {
    background: #1e293b;
    color: #f1f5f9 !important;
    border-color: #475569;
}

.dark-theme .btn-agenda-google:hover,
body.dark-mode .btn-agenda-google:hover {
    background: #334155;
    border-color: #38bdf8;
    color: #38bdf8 !important;
}

.dark-theme .btn-agenda-apple,
body.dark-mode .btn-agenda-apple {
    background: #334155;
    border-color: #475569;
}

/* Contraste Élevé - Calendrier */
.high-contrast-theme .btn-agenda-item,
body.high-contrast .btn-agenda-item {
    background: #000000 !important;
    color: #ffffff !important;
    border: 2px solid #ffffff !important;
}

.high-contrast-theme .btn-agenda-item:hover,
body.high-contrast .btn-agenda-item:hover {
    background: #ffcc00 !important;
    color: #000000 !important;
    border-color: #ffcc00 !important;
}

.high-contrast-theme .calendar-dropdown-menu,
body.high-contrast .calendar-dropdown-menu {
    background: #000000 !important;
    border: 2px solid #ffffff !important;
}

.high-contrast-theme .calendar-dropdown-item,
body.high-contrast .calendar-dropdown-item {
    color: #ffffff !important;
}

.high-contrast-theme .calendar-dropdown-item:hover,
body.high-contrast .calendar-dropdown-item:hover {
    background: #ffcc00 !important;
    color: #000000 !important;
}


/* ==========================================================================
   MODULE STATISTIQUES ADMINISTRATEUR (Bonus Simple Stats sur les inscriptions)
   ========================================================================== */

.admin-stats-overview {
    display: flex;
    flex-direction: column;
    gap: 16px;
    margin-top: 16px;
    margin-bottom: 24px;
}

.admin-gauge-card {
    background: #ffffff;
    border: 1px solid #e2e8f0;
    border-radius: 12px;
    padding: 20px 24px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
}

.gauge-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 16px;
    margin-bottom: 14px;
    flex-wrap: wrap;
}

.gauge-title {
    font-size: 1.15rem;
    font-weight: 700;
    color: #0f172a;
    margin: 0 0 4px 0;
}

.gauge-subtitle {
    font-size: 0.9rem;
    color: #64748b;
    margin: 0;
}

.gauge-badge {
    display: flex;
    flex-direction: column;
    align-items: flex-end;
    background: #f0fdf4;
    border: 1px solid #bbf7d0;
    padding: 6px 14px;
    border-radius: 8px;
}

.gauge-pct {
    font-size: 1.4rem;
    font-weight: 800;
    color: #16a34a;
    line-height: 1.1;
}

.gauge-pct-sub {
    font-size: 0.72rem;
    font-weight: 600;
    color: #15803d;
    text-transform: uppercase;
    letter-spacing: 0.05em;
}

.gauge-progress-track {
    width: 100%;
    height: 14px;
    background: #e2e8f0;
    border-radius: 10px;
    overflow: hidden;
}

.gauge-progress-bar {
    height: 100%;
    background: linear-gradient(90deg, #0076D5 0%, #16a34a 100%);
    border-radius: 10px;
    transition: width 0.6s cubic-bezier(0.4, 0, 0.2, 1);
}

.admin-stats-two-col {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 16px;
}

@media (max-width: 900px) {
    .admin-stats-two-col {
        grid-template-columns: 1fr;
    }
}

.admin-stats-box {
    background: #ffffff;
    border: 1px solid #e2e8f0;
    border-radius: 12px;
    padding: 20px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
    display: flex;
    flex-direction: column;
}

.stats-box-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;
    padding-bottom: 10px;
    border-bottom: 1px solid #f1f5f9;
}

.stats-box-title {
    font-size: 1rem;
    font-weight: 700;
    color: #0f172a;
    margin: 0;
    display: flex;
    align-items: center;
    gap: 8px;
}

.stats-box-meta {
    font-size: 0.78rem;
    color: #64748b;
    font-weight: 500;
}

.stats-popular-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.popular-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 10px 12px;
    background: #f8fafc;
    border: 1px solid #f1f5f9;
    border-radius: 8px;
}

.popular-info {
    flex: 1;
    min-width: 0;
}

.popular-title-row {
    display: flex;
    justify-content: space-between;
    align-items: baseline;
    gap: 8px;
    margin-bottom: 6px;
}

.popular-title {
    font-size: 0.88rem;
    font-weight: 600;
    color: #1e293b;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.popular-count {
    font-size: 0.8rem;
    font-weight: 700;
    color: #0076D5;
    flex-shrink: 0;
}

.popular-full {
    color: #b45309;
}

.popular-bar-track {
    width: 100%;
    height: 7px;
    background: #e2e8f0;
    border-radius: 4px;
    overflow: hidden;
}

.popular-bar-fill {
    height: 100%;
    border-radius: 4px;
    transition: width 0.4s ease;
}

.bar-normal {
    background: #0076D5;
}

.bar-high {
    background: #f59e0b;
}

.bar-full {
    background: #ea580c;
}

.btn-micro-action {
    background: #ffffff;
    border: 1px solid #cbd5e1;
    color: #0f172a;
    font-size: 0.75rem;
    font-weight: 600;
    padding: 5px 9px;
    border-radius: 6px;
    cursor: pointer;
    flex-shrink: 0;
    transition: background-color 0.15s ease, border-color 0.15s ease;
}

.btn-micro-action:hover,
.btn-micro-action:focus-visible {
    background: #0076D5;
    border-color: #0076D5;
    color: #ffffff;
}

.stats-categories-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
}

.category-stat-item {
    padding: 10px 12px;
    background: #f8fafc;
    border: 1px solid #f1f5f9;
    border-radius: 8px;
}

.category-stat-header {
    display: flex;
    justify-content: space-between;
    align-items: baseline;
    gap: 8px;
    margin-bottom: 6px;
}

.category-name {
    font-size: 0.88rem;
    font-weight: 700;
    color: #1e293b;
}

.category-figures {
    font-size: 0.78rem;
    color: #64748b;
}

.category-bar-track {
    width: 100%;
    height: 7px;
    background: #e2e8f0;
    border-radius: 4px;
    overflow: hidden;
    margin-bottom: 4px;
}

.category-bar-fill {
    height: 100%;
    background: #0d9488;
    border-radius: 4px;
    transition: width 0.4s ease;
}

.category-stat-footer {
    display: flex;
    justify-content: space-between;
    font-size: 0.74rem;
    color: #64748b;
}

.category-pct {
    font-weight: 700;
    color: #0d9488;
}

/* Thème Sombre - Statistiques Admin */
.dark-theme .admin-gauge-card,
body.dark-mode .admin-gauge-card,
.dark-theme .admin-stats-box,
body.dark-mode .admin-stats-box {
    background: #1e293b;
    border-color: #334155;
}

.dark-theme .gauge-title,
body.dark-mode .gauge-title,
.dark-theme .stats-box-title,
body.dark-mode .stats-box-title {
    color: #f1f5f9;
}

.dark-theme .gauge-subtitle,
body.dark-mode .gauge-subtitle,
.dark-theme .stats-box-meta,
body.dark-mode .stats-box-meta,
.dark-theme .category-stat-footer,
body.dark-mode .category-stat-footer,
.dark-theme .category-figures,
body.dark-mode .category-figures {
    color: #94a3b8;
}

.dark-theme .gauge-badge,
body.dark-mode .gauge-badge {
    background: rgba(34, 197, 94, 0.15);
    border-color: rgba(34, 197, 94, 0.3);
}

.dark-theme .gauge-progress-track,
body.dark-mode .gauge-progress-track,
.dark-theme .popular-bar-track,
body.dark-mode .popular-bar-track,
.dark-theme .category-bar-track,
body.dark-mode .category-bar-track {
    background: #334155;
}

.dark-theme .popular-item,
body.dark-mode .popular-item,
.dark-theme .category-stat-item,
body.dark-mode .category-stat-item {
    background: #0f172a;
    border-color: #334155;
}

.dark-theme .popular-title,
body.dark-mode .popular-title,
.dark-theme .category-name,
body.dark-mode .category-name {
    color: #f1f5f9;
}

.dark-theme .btn-micro-action,
body.dark-mode .btn-micro-action {
    background: #334155;
    border-color: #475569;
    color: #f1f5f9;
}

.dark-theme .btn-micro-action:hover,
body.dark-mode .btn-micro-action:hover {
    background: #0076D5;
    border-color: #0076D5;
}

/* Thème Contraste Élevé - Statistiques Admin */
.high-contrast-theme .admin-gauge-card,
body.high-contrast .admin-gauge-card,
.high-contrast-theme .admin-stats-box,
body.high-contrast .admin-stats-box {
    background: #000000 !important;
    border: 2px solid #ffffff !important;
}

.high-contrast-theme .gauge-title,
body.high-contrast .gauge-title,
.high-contrast-theme .gauge-subtitle,
body.high-contrast .gauge-subtitle,
.high-contrast-theme .stats-box-title,
body.high-contrast .stats-box-title,
.high-contrast-theme .stats-box-meta,
body.high-contrast .stats-box-meta,
.high-contrast-theme .popular-title,
body.high-contrast .popular-title,
.high-contrast-theme .category-name,
body.high-contrast .category-name,
.high-contrast-theme .category-figures,
body.high-contrast .category-figures,
.high-contrast-theme .category-stat-footer,
body.high-contrast .category-stat-footer {
    color: #ffffff !important;
}

.high-contrast-theme .gauge-badge,
body.high-contrast .gauge-badge {
    background: #000000 !important;
    border: 2px solid #ffcc00 !important;
}

.high-contrast-theme .gauge-pct,
body.high-contrast .gauge-pct {
    color: #ffcc00 !important;
}

.high-contrast-theme .popular-item,
body.high-contrast .popular-item,
.high-contrast-theme .category-stat-item,
body.high-contrast .category-stat-item {
    background: #000000 !important;
    border: 1px solid #ffffff !important;
}

.high-contrast-theme .btn-micro-action,
body.high-contrast .btn-micro-action {
    background: #000000 !important;
    border: 2px solid #ffffff !important;
    color: #ffffff !important;
}

.high-contrast-theme .btn-micro-action:hover,
body.high-contrast .btn-micro-action:hover {
    background: #ffcc00 !important;
    color: #000000 !important;
    border-color: #ffcc00 !important;
}
"""

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/wwwroot/app.css', 'a', encoding='utf-8') as f:
    f.write(css_to_add)

print("Appended CSS successfully to app.css")

