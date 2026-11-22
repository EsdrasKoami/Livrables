import os
import subprocess
import time
import shutil

edge_exe = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
if not os.path.exists(edge_exe):
    edge_exe = r"C:\Program Files\Microsoft\Edge\Application\msedge.exe"

out_dir = r"C:\Lab\Projet-V3R_Livrables\captures_fonctionnalites"
os.makedirs(out_dir, exist_ok=True)

artifact_dir = r"C:\Users\Esdra\.gemini\antigravity\brain\19f2b33a-8275-4835-8daf-18e412e79959\captures"
os.makedirs(artifact_dir, exist_ok=True)

captures = [
    (
        "01_espace_citoyen_file_attente_fifo.png",
        "http://localhost:5229/mes-inscriptions?courriel=esdras.amedjiko@gmail.com",
        "Espace Citoyen : Inscriptions actives confirmées et position Rang #1 en file d'attente FIFO"
    ),
    (
        "02_billet_numerique_securise_qr.png",
        "http://localhost:5229/mes-inscriptions?courriel=esdras.amedjiko@gmail.com&billet=24",
        "Billet numérique officiel sécurisé : Code QR SVG dynamique, PASS alphanumérique et export calendrier iCal"
    ),
    (
        "03_cartographie_interactive_leaflet.png",
        "http://localhost:5229/activites/1",
        "Cartographie interactive Leaflet : Coordonnées GPS réelles, point de rassemblement, accès et itinéraire"
    ),
    (
        "04_sondage_evaluation_citoyenne.png",
        "http://localhost:5229/mes-inscriptions?courriel=esdras.amedjiko@gmail.com&sondage=24",
        "Sondage & évaluation citoyenne : Notation par étoiles (1 à 5), critères d'appréciation et remarques Loi 25"
    ),
    (
        "05_admin_dashboard_dark_theme.png",
        "http://localhost:5229/admin?tab=dashboard&dark=true&autoauth=true",
        "Tableau de bord administratif : 8 KPI temps réel, jauge d'occupation 92.5%, top 5 activités et Mode Sombre"
    ),
    (
        "06_admin_guichet_scanner_emargement.png",
        "http://localhost:5229/admin?tab=scanner&search=esdras&autoauth=true",
        "Guichet terrain d'émargement : Recherche directe par nom/PASS/courriel et pointage 1-clic de présence"
    ),
    (
        "07_admin_statistiques_sondages.png",
        "http://localhost:5229/admin?tab=sondages&autoauth=true",
        "Statistiques de satisfaction citoyenne : Note moyenne 4.9/5, répartition des notes et retours anonymisés"
    ),
    (
        "08_formulaire_inscription_familiale.png",
        "http://localhost:5229/inscription/1",
        "Formulaire d'inscription familiale : Sélecteur de places (1 à 6), besoins particuliers et consentement Loi 25"
    ),
    (
        "09_assistant_virtuel_citoyen_v3r.png",
        "http://localhost:5229/?assistant=true",
        "Assistant virtuel citoyen V3R : Clavardage intelligent contextuel, suggestions rapides et statut En ligne"
    ),
    (
        "10_admin_gestion_activites_recurrences.png",
        "http://localhost:5229/admin/activites?autoauth=true",
        "Gestionnaire des activités : Catalogue municipal, configuration des récurrences hebdomadaires et jauges"
    )
]

print(f"=== Capture haute fidélité des {len(captures)} fonctionnalités demandées ===")

resultats = []
for filename, url, desc in captures:
    filepath = os.path.join(out_dir, filename)
    cmd = [
        edge_exe,
        "--headless=new",
        "--disable-gpu",
        "--no-first-run",
        "--no-default-browser-check",
        "--hide-scrollbars",
        "--virtual-time-budget=5000",
        "--window-size=1440,900",
        f"--screenshot={filepath}",
        url
    ]
    subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    time.sleep(0.5)
    if os.path.exists(filepath) and os.path.getsize(filepath) > 10000:
        size = os.path.getsize(filepath)
        art_path = os.path.join(artifact_dir, filename)
        shutil.copy2(filepath, art_path)
        print(f"[REUSSI] {filename} ({size:,} octets)")
        resultats.append((filename, filepath, art_path, size, desc))
    else:
        print(f"[ECHEC] {filename} (URL: {url})")

print(f"\nTerminé avec succès : {len(resultats)}/{len(captures)} captures générées et vérifiées.")
