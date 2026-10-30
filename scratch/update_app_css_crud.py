with open('Projet-V3R/src/03_FRONTEND_CITOYEN/wwwroot/app.css', 'r', encoding='utf-8') as f:
    c = f.read()

# Fix gauge contrast in dark mode
old_gauge_dark = '''.dark-theme .gauge-badge,
body.dark-mode .gauge-badge {
    background: rgba(34, 197, 94, 0.15);
    border-color: rgba(34, 197, 94, 0.3);
}'''

new_gauge_dark = '''.dark-theme .gauge-badge,
body.dark-mode .gauge-badge {
    background: rgba(34, 197, 94, 0.2) !important;
    border: 1px solid rgba(74, 222, 128, 0.4) !important;
}

.dark-theme .gauge-pct,
body.dark-mode .gauge-pct {
    color: #4ade80 !important;
    text-shadow: 0 0 10px rgba(74, 222, 128, 0.3);
}

.dark-theme .gauge-pct-sub,
body.dark-mode .gauge-pct-sub {
    color: #86efac !important;
}'''

c_norm = c.replace('\r\n', '\n')
old_gauge_dark_norm = old_gauge_dark.replace('\r\n', '\n')
new_gauge_dark_norm = new_gauge_dark.replace('\r\n', '\n')

assert old_gauge_dark_norm in c_norm, "old_gauge_dark not found in app.css"
c_norm = c_norm.replace(old_gauge_dark_norm, new_gauge_dark_norm)

crud_css = """

/* ==========================================================================
   MODULE CRUD ACTIVITÉS GESTIONNAIRE (Création, Modification, Annulation, Suppression)
   ========================================================================== */

.btn-creer-activite {
    display: inline-flex;
    align-items: center;
    gap: 8px;
    background: #0076D5;
    color: #ffffff !important;
    padding: 8px 16px;
    font-size: 0.88rem;
    font-weight: 600;
    border-radius: 8px;
    border: none;
    cursor: pointer;
    white-space: nowrap;
    transition: background-color 0.2s ease, transform 0.15s ease;
}

.btn-creer-activite:hover,
.btn-creer-activite:focus-visible {
    background: #005bb5;
    transform: translateY(-1px);
}

.admin-row-actions {
    display: flex;
    justify-content: flex-end;
    gap: 6px;
    flex-wrap: wrap;
}

.btn-action-admin {
    display: inline-flex;
    align-items: center;
    gap: 5px;
    font-size: 0.8rem;
    font-weight: 600;
    padding: 6px 10px;
    border-radius: 6px;
    cursor: pointer;
    background: #ffffff;
    border: 1px solid #cbd5e1;
    color: #1e293b;
    transition: all 0.15s ease;
}

.btn-action-admin:hover {
    background: #f1f5f9;
    color: #0076D5;
    border-color: #0076D5;
}

.btn-action-edit:hover {
    background: #eff6ff;
    color: #0284c7;
    border-color: #38bdf8;
}

.btn-action-delete:hover {
    background: #fef2f2;
    color: #dc2626;
    border-color: #f87171;
}

.badge-annulee {
    background: #fee2e2;
    color: #991b1b;
    border: 1px solid #fecaca;
    text-decoration: line-through;
}

/* Modale d'édition / création d'activité */
.modal-admin-dialog {
    border: 1px solid #cbd5e1;
    border-radius: 14px;
    padding: 0;
    width: 92%;
    max-width: 680px;
    background: #ffffff;
    box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
}

.modal-admin-dialog::backdrop {
    background: rgba(15, 23, 42, 0.65);
    backdrop-filter: blur(4px);
}

.modal-form-body {
    padding: 20px 24px;
    max-height: 75vh;
    overflow-y: auto;
    display: flex;
    flex-direction: column;
    gap: 16px;
}

.admin-form-group {
    display: flex;
    flex-direction: column;
    gap: 6px;
}

.admin-form-label {
    font-size: 0.86rem;
    font-weight: 700;
    color: #1e293b;
}

.admin-form-label small {
    font-weight: 400;
    color: #64748b;
}

.admin-form-input,
.admin-form-textarea,
.admin-form-select {
    width: 100%;
    padding: 10px 12px;
    font-size: 0.9rem;
    border: 1px solid #cbd5e1;
    border-radius: 8px;
    background: #ffffff;
    color: #0f172a;
    transition: border-color 0.15s ease, box-shadow 0.15s ease;
}

.admin-form-input:focus,
.admin-form-textarea:focus,
.admin-form-select:focus {
    border-color: #0076D5;
    outline: none;
    box-shadow: 0 0 0 3px rgba(0, 118, 213, 0.15);
}

.admin-form-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 14px;
}

@media (max-width: 600px) {
    .admin-form-row {
        grid-template-columns: 1fr;
    }
}

.modal-admin-footer {
    padding: 16px 24px;
    background: #f8fafc;
    border-top: 1px solid #e2e8f0;
    display: flex;
    justify-content: flex-end;
    gap: 12px;
    border-radius: 0 0 14px 14px;
}

/* Modale de confirmation de suppression */
.modal-confirm-body {
    padding: 24px;
    display: flex;
    flex-direction: column;
    gap: 16px;
}

.confirm-warning-box {
    background: #fffbeb;
    border: 1px solid #fde68a;
    border-radius: 8px;
    padding: 14px 16px;
    color: #92400e;
    font-size: 0.9rem;
    display: flex;
    gap: 12px;
    align-items: flex-start;
}

.btn-warning-action {
    background: #d97706;
    color: #ffffff !important;
    border: none;
    padding: 9px 16px;
    font-weight: 600;
    font-size: 0.88rem;
    border-radius: 8px;
    cursor: pointer;
    transition: background-color 0.2s ease;
}

.btn-warning-action:hover {
    background: #b45309;
}

.btn-danger-action {
    background: #dc2626;
    color: #ffffff !important;
    border: none;
    padding: 9px 16px;
    font-weight: 600;
    font-size: 0.88rem;
    border-radius: 8px;
    cursor: pointer;
    transition: background-color 0.2s ease;
}

.btn-danger-action:hover {
    background: #b91c1c;
}

/* Toast de notification CRUD */
.admin-toast-alert {
    padding: 14px 20px;
    border-radius: 8px;
    margin-bottom: 20px;
    font-size: 0.92rem;
    font-weight: 600;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    animation: fadeInToast 0.3s ease-out;
}

.toast-success {
    background: #ecfdf5;
    border: 1px solid #a7f3d0;
    color: #065f46;
}

.toast-error {
    background: #fef2f2;
    border: 1px solid #fecaca;
    color: #991b1b;
}

@keyframes fadeInToast {
    from { opacity: 0; transform: translateY(-8px); }
    to { opacity: 1; transform: translateY(0); }
}

/* Thème Sombre - CRUD */
.dark-theme .modal-admin-dialog,
body.dark-mode .modal-admin-dialog {
    background: #1e293b;
    border-color: #334155;
    color: #f1f5f9;
}

.dark-theme .modal-admin-footer,
body.dark-mode .modal-admin-footer {
    background: #0f172a;
    border-color: #334155;
}

.dark-theme .admin-form-label,
body.dark-mode .admin-form-label {
    color: #f1f5f9;
}

.dark-theme .admin-form-input,
body.dark-mode .admin-form-input,
.dark-theme .admin-form-textarea,
body.dark-mode .admin-form-textarea,
.dark-theme .admin-form-select,
body.dark-mode .admin-form-select {
    background: #0f172a;
    border-color: #334155;
    color: #f1f5f9;
}

.dark-theme .admin-form-input:focus,
body.dark-mode .admin-form-input:focus,
.dark-theme .admin-form-textarea:focus,
body.dark-mode .admin-form-textarea:focus {
    border-color: #38bdf8;
    box-shadow: 0 0 0 3px rgba(56, 189, 248, 0.2);
}

.dark-theme .btn-action-admin,
body.dark-mode .btn-action-admin {
    background: #334155;
    border-color: #475569;
    color: #f1f5f9;
}

.dark-theme .btn-action-admin:hover,
body.dark-mode .btn-action-admin:hover {
    background: #0076D5;
    border-color: #0076D5;
    color: #ffffff;
}

.dark-theme .confirm-warning-box,
body.dark-mode .confirm-warning-box {
    background: rgba(217, 119, 6, 0.15);
    border-color: rgba(217, 119, 6, 0.4);
    color: #fde68a;
}

/* Thème Contraste Élevé - CRUD */
.high-contrast-theme .modal-admin-dialog,
body.high-contrast .modal-admin-dialog {
    background: #000000 !important;
    border: 3px solid #ffffff !important;
    color: #ffffff !important;
}

.high-contrast-theme .modal-admin-footer,
body.high-contrast .modal-admin-footer {
    background: #000000 !important;
    border-color: #ffffff !important;
}

.high-contrast-theme .admin-form-label,
body.high-contrast .admin-form-label,
.high-contrast-theme .admin-form-label small,
body.high-contrast .admin-form-label small {
    color: #ffffff !important;
}

.high-contrast-theme .admin-form-input,
body.high-contrast .admin-form-input,
.high-contrast-theme .admin-form-textarea,
body.high-contrast .admin-form-textarea {
    background: #000000 !important;
    border: 2px solid #ffffff !important;
    color: #ffffff !important;
}

.high-contrast-theme .btn-action-admin,
body.high-contrast .btn-action-admin {
    background: #000000 !important;
    border: 2px solid #ffffff !important;
    color: #ffffff !important;
}

.high-contrast-theme .btn-action-admin:hover,
body.high-contrast .btn-action-admin:hover {
    background: #ffcc00 !important;
    color: #000000 !important;
    border-color: #ffcc00 !important;
}

.high-contrast-theme .btn-creer-activite,
body.high-contrast .btn-creer-activite {
    background: #000000 !important;
    border: 2px solid #ffcc00 !important;
    color: #ffcc00 !important;
}

.high-contrast-theme .btn-creer-activite:hover,
body.high-contrast .btn-creer-activite:hover {
    background: #ffcc00 !important;
    color: #000000 !important;
}
"""

c_norm += crud_css

with open('Projet-V3R/src/03_FRONTEND_CITOYEN/wwwroot/app.css', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated app.css with dark gauge contrast fix and CRUD styles")

