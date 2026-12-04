import base64
import json
import os
import shutil
import sqlite3
import subprocess
import time
import urllib.request
import websocket

BASE_URL = "http://localhost:5229"
OUT_ROOT = r"C:\Lab\Projet-V3R_Livrables\Dossier_Captures_V3R"
USER_DATA_BASE = r"C:\Lab\Projet-V3R_Livrables\scratch\edge_cdp_cat"
DB_PATH = r"C:\Lab\Projet-V3R_Livrables\src\03_FRONTEND_CITOYEN\EngagementCitoyen.db"


def find_edge():
    for p in (
        r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
        r"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
    ):
        if os.path.exists(p):
            return p
    raise FileNotFoundError("Microsoft Edge introuvable")


class CDPClient:
    def __init__(self, ws_url):
        self.ws = websocket.create_connection(ws_url, timeout=60)
        self.msg_id = 0

    def call(self, method, params=None):
        self.msg_id += 1
        cid = self.msg_id
        payload = {"id": cid, "method": method}
        if params:
            payload["params"] = params
        self.ws.send(json.dumps(payload))
        while True:
            raw = self.ws.recv()
            data = json.loads(raw)
            if data.get("id") == cid:
                if "error" in data:
                    raise RuntimeError(f"CDP error {method}: {data['error']}")
                return data.get("result", {})

    def eval(self, expr):
        res = self.call(
            "Runtime.evaluate",
            {
                "expression": expr,
                "returnByValue": True,
                "awaitPromise": True,
            },
        )
        if "exceptionDetails" in res:
            raise RuntimeError(f"JS Exception: {res['exceptionDetails']}")
        return res.get("result", {}).get("value")

    def set_viewport(self, width=1440, height=900, mobile=False, scale=1):
        self.call(
            "Emulation.setDeviceMetricsOverride",
            {
                "width": width,
                "height": height,
                "deviceScaleFactor": scale,
                "mobile": mobile,
            },
        )

    def navigate(self, url, wait_sec=2.5):
        self.call("Page.navigate", {"url": url})
        t0 = time.time()
        while time.time() - t0 < 15:
            state = self.eval("document.readyState")
            if state == "complete":
                break
            time.sleep(0.2)
        time.sleep(wait_sec)

    def wait_for(self, js_predicate, timeout=10.0, poll=0.25):
        t0 = time.time()
        while time.time() - t0 < timeout:
            if self.eval(js_predicate):
                return True
            time.sleep(poll)
        return False

    def reset_citoyen_prefs(self):
        self.eval(
            """
            localStorage.setItem('v3r_cookies_consent', 'necessaires');
            localStorage.setItem('v3r_mode_sombre', 'false');
            localStorage.setItem('v3r_contraste_eleve', 'false');
            localStorage.setItem('v3r_taille_police', 'normal');
            localStorage.setItem('v3r_langue', 'fr');
            """
        )

    def click_by_text(self, selector, text_sub):
        ok = self.eval(
            f"""
            (() => {{
                const els = Array.from(document.querySelectorAll({json.dumps(selector)}));
                const el = els.find(e => (e.innerText || e.textContent || '').includes({json.dumps(text_sub)}) && e.offsetParent !== null);
                if (!el) return false;
                el.scrollIntoView({{block: 'center'}});
                el.click();
                return true;
            }})()
            """
        )
        time.sleep(0.6)
        return ok

    def click_selector(self, selector):
        ok = self.eval(
            f"""
            (() => {{
                const el = document.querySelector({json.dumps(selector)});
                if (!el) return false;
                el.scrollIntoView({{block: 'center'}});
                el.click();
                return true;
            }})()
            """
        )
        time.sleep(0.6)
        return ok

    def type_input(self, selector, value):
        ok = self.eval(
            f"""
            (() => {{
                const el = document.querySelector({json.dumps(selector)});
                if (!el) return false;
                el.focus();
                el.value = {json.dumps(value)};
                el.dispatchEvent(new Event('input', {{ bubbles: true }}));
                el.dispatchEvent(new Event('change', {{ bubbles: true }}));
                return true;
            }})()
            """
        )
        time.sleep(0.35)
        return ok

    def select_option(self, selector, value):
        ok = self.eval(
            f"""
            (() => {{
                const el = document.querySelector({json.dumps(selector)});
                if (!el) return false;
                el.value = {json.dumps(value)};
                el.dispatchEvent(new Event('change', {{ bubbles: true }}));
                return true;
            }})()
            """
        )
        time.sleep(0.6)
        return ok

    def scroll_to(self, selector):
        self.eval(
            f"""
            (() => {{
                const el = document.querySelector({json.dumps(selector)});
                if (el) el.scrollIntoView({{block: 'start', behavior: 'instant'}});
            }})()
            """
        )
        time.sleep(0.5)

    def screenshot(self, rel_path, full_page=False):
        full_out = os.path.join(OUT_ROOT, rel_path)
        os.makedirs(os.path.dirname(full_out), exist_ok=True)
        params = {"format": "png", "optimizeForSpeed": True}
        if full_page:
            metrics = self.call("Page.getLayoutMetrics")
            cs = metrics.get("contentSize", {})
            w = max(int(cs.get("width", 1440)), 1440)
            h = min(max(int(cs.get("height", 900)), 900), 6500)
            params["clip"] = {"x": 0, "y": 0, "width": w, "height": h, "scale": 1}
            params["captureBeyondViewport"] = True
        res = self.call("Page.captureScreenshot", params)
        data = base64.b64decode(res["data"])
        with open(full_out, "wb") as f:
            f.write(data)
        print(f"[OK] {rel_path} ({len(data):,} octets)", flush=True)
        return len(data)

    def close(self):
        self.ws.close()


class BrowserSession:
    def __init__(self, port):
        self.port = port
        self.user_dir = f"{USER_DATA_BASE}_{port}"
        if os.path.exists(self.user_dir):
            shutil.rmtree(self.user_dir, ignore_errors=True)
        edge_exe = find_edge()
        self.proc = subprocess.Popen(
            [
                edge_exe,
                "--headless=new",
                "--disable-gpu",
                "--disable-features=msEdgeSidebarV2",
                f"--remote-debugging-port={port}",
                f"--user-data-dir={self.user_dir}",
                "--no-first-run",
                "--no-default-browser-check",
                "--window-size=1440,900",
                "about:blank",
            ],
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )
        time.sleep(2.0)
        targets = json.loads(urllib.request.urlopen(f"http://127.0.0.1:{port}/json/list").read())
        page_target = next(
            (t for t in targets if t.get("type") == "page" and "about:blank" in t.get("url", "")),
            next(t for t in targets if t.get("type") == "page"),
        )
        self.cdp = CDPClient(page_target["webSocketDebuggerUrl"])
        self.cdp.call("Page.enable")
        self.cdp.call("Runtime.enable")
        self.cdp.set_viewport(1440, 900, mobile=False)

    def __enter__(self):
        return self.cdp

    def __exit__(self, exc_type, exc_val, exc_tb):
        try:
            self.cdp.close()
        except Exception:
            pass
        self.proc.terminate()
        try:
            self.proc.wait(timeout=4)
        except Exception:
            self.proc.kill()
        shutil.rmtree(self.user_dir, ignore_errors=True)


def main():
    if os.path.exists(OUT_ROOT):
        shutil.rmtree(OUT_ROOT)
    os.makedirs(OUT_ROOT, exist_ok=True)

    conn = sqlite3.connect(DB_PATH)
    cur = conn.cursor()
    row_ins1 = cur.execute(
        "SELECT ReservationToken, JetonAnnulation FROM Inscriptions WHERE Id = 1"
    ).fetchone()
    token_validation = row_ins1[0] if row_ins1 else ""
    jeton_annulation = row_ins1[1] if row_ins1 else ""
    conn.close()

    manifest = []

    def record(cdp, rel_path, category, title, detail, full_page=False):
        size = cdp.screenshot(rel_path, full_page=full_page)
        manifest.append((category, rel_path, title, detail, size))

    # =========================================================================
    # SESSION 1 : COOKIES + PORTAIL ACCUEIL & CATALOGUE
    # =========================================================================
    with BrowserSession(9241) as cdp:
        cdp.navigate(BASE_URL + "/", 2.4)
        cdp.eval("localStorage.clear();")
        cdp.navigate(BASE_URL + "/", 2.6)
        cdp.wait_for("!!document.querySelector('.cookie-consent-overlay')", 6.0)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/01_banniere_cookies_gestionnaire_compact.png",
            "Accessibilité & Confidentialité",
            "Bannière des témoins (cookies) — Vue initiale",
            "Consentement granulaire (Tout accepter, Strictement nécessaires uniquement, Détails des témoins).",
        )
        cdp.click_selector(".btn-cookie-details")
        cdp.wait_for("!!document.querySelector('.cookie-details-table')", 4.0)
        time.sleep(0.4)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/02_banniere_cookies_tableau_detaille.png",
            "Accessibilité & Confidentialité",
            "Tableau détaillé des témoins municipaux",
            "Inventaire transparent des 5 clés de stockage local (contraste, taille de police, langue, mode sombre, consentement).",
        )
        cdp.click_selector(".btn-cookie-necessaires")
        time.sleep(0.5)

        cdp.reset_citoyen_prefs()
        cdp.navigate(BASE_URL + "/", 2.6)
        cdp.wait_for("document.querySelectorAll('.activite-card').length > 0", 8.0)

        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/01_accueil_vue_haut_et_catalogue.png",
            "Portail d'accueil citoyen",
            "Page d'accueil principale — En-tête, Hero et Catalogue",
            "Navigation V3R, outils d'accessibilité, barre de recherche en direct, filtres par dates et grille des activités.",
        )
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/02_accueil_page_complete.png",
            "Portail d'accueil citoyen",
            "Page d'accueil complète (défilement intégral)",
            "Vue intégrale de haut en bas incluant le catalogue complet, la section d'avis anonymes et le pied de page officiel.",
            full_page=True,
        )

        # Période personnalisée
        cdp.click_by_text(".date-pill", "Période personnalisée")
        cdp.wait_for("!!document.querySelector('.filtre-periode-box')", 4.0)
        cdp.scroll_to(".search-section")
        time.sleep(0.4)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/03_accueil_filtres_periode_personnalisee.png",
            "Portail d'accueil citoyen",
            "Filtre de dates avec plage personnalisée (Du / Au)",
            "Panneau de sélection d'intervalle de dates personnalisé et pastilles rapides.",
        )

        # Recherche dynamique
        cdp.click_by_text(".date-pill", "Toutes les dates")
        cdp.type_input("input.search-input, input[type='search']", "lecture")
        time.sleep(0.7)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/04_accueil_recherche_dynamique.png",
            "Portail d'accueil citoyen",
            "Recherche dynamique instantanée",
            "Filtrage en direct sur le mot-clé « lecture » affichant les activités correspondantes.",
        )
        cdp.type_input("input.search-input, input[type='search']", "")
        time.sleep(0.5)

        # Onglet Populaires
        cdp.click_by_text(".nav-btn", "Populaires")
        time.sleep(0.8)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/05_accueil_activites_populaires.png",
            "Portail d'accueil citoyen",
            "Filtre des activités les plus populaires",
            "Classement des événements citoyens les plus sollicités.",
        )
        cdp.click_by_text(".nav-btn", "Événements à venir")
        time.sleep(0.6)

        # Modal géolocalisation + Carte interactive Leaflet sur l'accueil
        cdp.click_selector(".vue-toggle-pin-btn")
        cdp.wait_for("!!document.querySelector('.geo-modal-backdrop')", 4.0)
        time.sleep(0.5)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/07_accueil_modal_geolocalisation.png",
            "Portail d'accueil citoyen",
            "Modale de géolocalisation et proximité",
            "Demande de partage de position respectueuse de la vie privée avant l'affichage cartographique.",
        )
        # Fermer le modal en cliquant "Plus tard" -> affiche la carte Leaflet !
        cdp.click_by_text(".geo-modal-actions button", "Plus tard")
        time.sleep(3.5)
        cdp.scroll_to(".search-section")
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/06_accueil_carte_interactive_leaflet.png",
            "Portail d'accueil citoyen",
            "Carte interactive OpenStreetMap (Leaflet)",
            "Visualisation géographique des activités à Trois-Rivières avec marqueurs cliquables.",
        )
        cdp.click_by_text(".vue-toggle-btn", "Liste")
        time.sleep(0.6)

        # Section Avis citoyens anonymes
        cdp.scroll_to(".home-avis-section")
        time.sleep(0.6)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/08_accueil_avis_citoyens_anonymes.png",
            "Portail d'accueil citoyen",
            "Section des avis citoyens vérifiés et anonymisés",
            "Grille adaptative avec badge de note moyenne, critères d'appréciation, citation encadrée et pied de carte anonyme sans identité exposée.",
        )

        # Pied de page officiel
        cdp.scroll_to(".v3r-footer")
        time.sleep(0.4)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/09_accueil_pied_de_page_officiel.png",
            "Portail d'accueil citoyen",
            "Pied de page officiel Ville de Trois-Rivières",
            "Coordonnées 311, accès rapide Espace Gestionnaire, gestion des témoins et liens institutionnels.",
        )

        # Aide et soutien
        cdp.eval("window.scrollTo(0, 0);")
        cdp.click_by_text(".nav-btn", "Aide et soutien")
        time.sleep(0.8)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/10_accueil_centre_aide_contextuelle.png",
            "Portail d'accueil citoyen",
            "Centre d'aide contextuelle citoyen",
            "6 rubriques détaillées (liste d'attente FIFO, délai de 20 min, billets sécurisés, groupe, .ics, annulation) et ligne 311.",
        )

        # Nous contacter
        cdp.click_by_text(".nav-btn", "Nous contacter")
        time.sleep(0.6)
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/11_accueil_nous_contacter.png",
            "Portail d'accueil citoyen",
            "Page de contact municipal",
            "Coordonnées complètes de l'Hôtel de Ville, téléphones 311 et courriel officiel.",
        )

        # Version anglaise (EN)
        cdp.click_by_text(".nav-btn", "Événements à venir")
        time.sleep(0.5)
        cdp.click_selector(".lang-toggle-btn")
        time.sleep(1.0)
        cdp.eval("window.scrollTo(0, 0);")
        record(
            cdp,
            "01_Portail_Accueil_Et_Catalogue/12_accueil_version_anglaise_bilingue.png",
            "Portail d'accueil citoyen",
            "Interface entièrement bilingue (Anglais — EN)",
            "Traduction dynamique de l'interface, des libellés d'accessibilité, du catalogue et des filtres en anglais.",
        )

    # =========================================================================
    # SESSION 2 : ASSISTANT, MODE SOMBRE, CONTRASTE, RESPONSIVE MOBILE
    # =========================================================================
    with BrowserSession(9242) as cdp:
        cdp.navigate(BASE_URL + "/", 2.0)
        cdp.reset_citoyen_prefs()
        cdp.navigate(BASE_URL + "/?assistant=true", 2.8)
        cdp.wait_for("!!document.querySelector('.assistant-chat-panel')", 6.0)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/03_assistant_virtuel_accueil.png",
            "Accessibilité & Outils",
            "Assistant Virtuel Citoyen V3R — Accueil et suggestions",
            "Fenêtre de clavardage contextuelle avec indicateur En ligne et suggestions rapides en 1 clic.",
        )
        cdp.click_selector(".btn-chat-suggestion")
        cdp.wait_for("document.querySelectorAll('.chat-carte-activite').length > 0", 6.0)
        time.sleep(0.5)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/04_assistant_virtuel_recherche_activites.png",
            "Accessibilité & Outils",
            "Assistant Virtuel V3R — Résultats et fiches cliquables",
            "Réponse du moteur vectoriel affichant des cartes d'activités cliquables directement dans le fil de discussion.",
        )
        cdp.click_selector(".btn-fermer-chat")
        time.sleep(0.4)

        # Mode Sombre Portail Citoyen
        cdp.click_selector(".theme-toggle-btn")
        cdp.wait_for("!!document.querySelector('.app-shell.dark-theme')", 5.0)
        time.sleep(0.5)
        cdp.eval("window.scrollTo(0, 0);")
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/05_mode_sombre_portail_haut.png",
            "Accessibilité & Outils",
            "Mode Sombre (Dark Theme) — Portail citoyen",
            "Thème sombre persistant réduisant la fatigue visuelle sur l'ensemble du catalogue.",
        )
        cdp.scroll_to(".home-avis-section")
        time.sleep(0.5)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/06_mode_sombre_avis_citoyens.png",
            "Accessibilité & Outils",
            "Mode Sombre — Cartes d'avis citoyens",
            "Contraste et lisibilité des cartes d'avis citoyens en mode sombre.",
        )
        cdp.click_selector(".theme-toggle-btn")
        time.sleep(0.5)

        # Contraste élevé + A+
        cdp.click_selector(".a11y-toggle-btn")
        cdp.wait_for("!!document.querySelector('.app-shell.high-contrast-theme')", 5.0)
        cdp.click_by_text(".font-size-btn, .a11y-font-btn, button", "A+")
        time.sleep(0.6)
        cdp.eval("window.scrollTo(0, 0);")
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/07_accessibilite_contraste_eleve_wcag_aaa.png",
            "Accessibilité & Outils",
            "Accessibilité WCAG AAA — Contraste élevé et grande police",
            "Mode contraste élevé et agrandissement typographique destinés aux citoyens malvoyants et aînés.",
        )
        cdp.reset_citoyen_prefs()

        # Mobile 390x844
        cdp.set_viewport(390, 844, mobile=True, scale=2)
        cdp.navigate(BASE_URL + "/", 2.5)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/08_responsive_mobile_390px.png",
            "Accessibilité & Outils",
            "Affichage Mobile (390×844) — Adaptativité complète",
            "Interface optimisée mobile-first avec contrôles compacts et menu hamburger.",
        )
        cdp.click_selector(".btn-burger")
        time.sleep(0.6)
        record(
            cdp,
            "04_Accessibilite_Outils_Et_Responsive/09_responsive_mobile_menu_ouvert.png",
            "Accessibilité & Outils",
            "Affichage Mobile — Tiroir de navigation ouvert",
            "Menu tiroir mobile facilitant l'accès tactile à toutes les sections.",
        )

    # =========================================================================
    # SESSION 3 : FICHES ACTIVITES, CARTES, INSCRIPTIONS & ESPACE CITOYEN
    # =========================================================================
    with BrowserSession(9243) as cdp:
        cdp.navigate(BASE_URL + "/", 2.0)
        cdp.reset_citoyen_prefs()

        # Fiche activité #4 (ouverte)
        cdp.navigate(BASE_URL + "/activites/4", 3.5)
        cdp.wait_for("!!document.querySelector('.detail-titre-activite')", 6.0)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/01_fiche_activite_details_haut.png",
            "Fiches & Inscriptions",
            "Fiche détaillée d'une activité ouverte (/activites/4)",
            "Photo, titre, places disponibles, matériel requis, points de rassemblement, stationnement et transport collectif STTR.",
        )
        cdp.scroll_to(".detail-section-lieu")
        time.sleep(1.5)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/02_fiche_activite_minicarte_et_consignes.png",
            "Fiches & Inscriptions",
            "Mini-carte Leaflet, point de rassemblement et stationnement",
            "Carte GPS intégrée, itinéraire Google Maps, consignes d'accueil sur place, stationnement PMR et réseau STTR.",
        )
        cdp.click_selector(".detail-mini-map-capsule")
        cdp.wait_for("!!document.querySelector('.grande-carte-modal')", 5.0)
        time.sleep(2.5)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/03_fiche_activite_grande_carte_plein_ecran.png",
            "Fiches & Inscriptions",
            "Carte interactive plein écran du lieu de l'activité",
            "Vue géographique élargie avec marqueur du site, adresse complète et retour en un clic.",
        )
        cdp.click_selector(".grande-carte-btn-retour")
        time.sleep(0.5)

        # Fiche #16 (> 60 jours + Google/Outlook)
        cdp.navigate(BASE_URL + "/activites/16", 3.0)
        cdp.scroll_to(".banner-bientot")
        time.sleep(0.6)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/04_fiche_activite_ouverture_60_jours_et_agenda.png",
            "Fiches & Inscriptions",
            "Événement annuel (> 60 jours) et exportation d'agenda",
            "Bandeau d'ouverture des inscriptions 60 jours avant l'événement et boutons Google Agenda / Outlook.",
        )

        # Fiche #1 (avis participants)
        cdp.navigate(BASE_URL + "/activites/1", 2.8)
        cdp.scroll_to(".avis-citoyens-section")
        time.sleep(0.6)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/05_fiche_activite_avis_participants.png",
            "Fiches & Inscriptions",
            "Avis anonymisés liés à une activité spécifique",
            "Retours d'expérience des participants vérifiés sur place.",
        )

        # Formulaire inscription (/inscription/4) non connecté + "4 personnes et plus"
        cdp.navigate(BASE_URL + "/inscription/4", 3.0)
        cdp.wait_for("!!document.querySelector('#places-input')", 8.0)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/06_formulaire_inscription_individuelle.png",
            "Fiches & Inscriptions",
            "Formulaire d'inscription citoyenne (/inscription/4)",
            "Champs Prénom, Nom, Courriel, sélecteur de places, consentement Loi 25 et protection anti-robot.",
            full_page=True,
        )
        cdp.select_option("#places-input", "4")
        time.sleep(0.8)
        cdp.scroll_to("#places-input")
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/07_formulaire_inscription_4_personnes_et_plus.png",
            "Fiches & Inscriptions",
            "Inscription de groupe — Option « 4 personnes et plus »",
            "Sélection « 4 personnes et plus » générant dynamiquement les champs d'accompagnateurs (#2, #3, #4) et besoins particuliers.",
        )

        # Validation courriel + Désinscription autonome
        if token_validation:
            cdp.navigate(BASE_URL + f"/validation/{token_validation}", 2.8)
            record(
                cdp,
                "02_Fiches_Activites_Cartes_Et_Inscriptions/08_page_validation_courriel_et_billet.png",
                "Fiches & Inscriptions",
                "Page de confirmation après validation du courriel",
                "Affichage immédiat du billet officiel avec QR code SVG, code PASS, téléchargement PNG/PDF et boutons d'agenda.",
                full_page=True,
            )
        if jeton_annulation:
            cdp.navigate(BASE_URL + f"/desinscription/{jeton_annulation}", 2.8)
            record(
                cdp,
                "02_Fiches_Activites_Cartes_Et_Inscriptions/09_page_desinscription_autonome.png",
                "Fiches & Inscriptions",
                "Page de désinscription autonome en 1 clic",
                "Récapitulatif de l'inscription, avertissement de réattribution FIFO et bouton de confirmation.",
            )

        # Espace Citoyen : connexion + Catherine Lavoie (active + billet + pré-remplissage) + Esdras (historique + sondage)
        cdp.navigate(BASE_URL + "/mes-inscriptions", 2.8)
        record(
            cdp,
            "03_Espace_Citoyen_Billets_Et_Evaluations/01_espace_citoyen_connexion_mot_de_passe.png",
            "Espace Citoyen",
            "Connexion sécurisée par mot de passe",
            "Authentification requise (courriel + mot de passe masquable) avant d'accéder aux billets et renseignements personnels.",
        )
        cdp.type_input("input[type='email']", "catherine.lavoie@v3r.net")
        cdp.type_input("input[type='password']", "Citoyen123!")
        cdp.click_by_text("button", "Se connecter à mon Espace Citoyen")
        cdp.wait_for("!!document.querySelector('.portal-profile-bar')", 8.0)
        cdp.wait_for("!!document.querySelector('.btn-ticket')", 6.0)
        time.sleep(0.8)
        record(
            cdp,
            "03_Espace_Citoyen_Billets_Et_Evaluations/02_espace_citoyen_connecte_inscriptions_actives.png",
            "Espace Citoyen",
            "Mon Espace Citoyen connecté — Inscriptions actives",
            "Barre de profil authentifié (Catherine Lavoie) avec réservation confirmée active et actions Billet / Agenda / Rappel / Annuler.",
        )

        # Formulaire pré-rempli automatiquement
        cdp.navigate(BASE_URL + "/inscription/4", 2.8)
        cdp.wait_for("!!document.querySelector('#prenom-input')", 8.0)
        record(
            cdp,
            "02_Fiches_Activites_Cartes_Et_Inscriptions/10_formulaire_inscription_citoyen_connecte_prerempli.png",
            "Fiches & Inscriptions",
            "Formulaire d'inscription pré-rempli automatiquement",
            "Une fois connecté dans l'Espace Citoyen, les champs Prénom, Nom et Courriel sont automatiquement pré-remplis.",
            full_page=True,
        )

        # Retour Billet QR
        cdp.navigate(BASE_URL + "/mes-inscriptions", 2.8)
        cdp.wait_for("!!document.querySelector('.btn-ticket')", 8.0)
        cdp.click_selector(".btn-ticket")
        cdp.wait_for("!!document.querySelector('#billet-modal-card')", 6.0)
        time.sleep(0.6)
        record(
            cdp,
            "03_Espace_Citoyen_Billets_Et_Evaluations/03_espace_citoyen_billet_numerique_qr.png",
            "Espace Citoyen",
            "Billet numérique officiel et Code QR SVG sécurisé",
            "Modale présentant le logo V3R, code QR vectoriel SVG, identifiant PASS, places réservées et export PNG / Impression PDF.",
        )
        cdp.click_selector(".portal-modal-close")
        time.sleep(0.4)

        # Déconnexion et Esdras (Historique + Sondage)
        cdp.click_by_text("button", "Déconnexion")
        cdp.wait_for("!!document.querySelector(\"input[type='password']\")", 6.0)
        cdp.type_input("input[type='email']", "esdras.amedjiko@gmail.com")
        cdp.type_input("input[type='password']", "Citoyen123!")
        cdp.click_by_text("button", "Se connecter à mon Espace Citoyen")
        cdp.wait_for("!!document.querySelector('.portal-profile-bar')", 8.0)
        time.sleep(0.8)
        cdp.scroll_to("#titre-historique-activites")
        time.sleep(0.5)
        record(
            cdp,
            "03_Espace_Citoyen_Billets_Et_Evaluations/04_espace_citoyen_historique_et_evaluations.png",
            "Espace Citoyen",
            "Historique des participations et statut des avis",
            "Tableau historique montrant les présences validées, les avis déjà transmis et le bouton Donner mon avis.",
        )
        cdp.click_by_text("button", "Donner mon avis")
        cdp.wait_for("!!document.querySelector('.header-warning')", 6.0)
        time.sleep(0.5)
        record(
            cdp,
            "03_Espace_Citoyen_Billets_Et_Evaluations/05_espace_citoyen_sondage_evaluation.png",
            "Espace Citoyen",
            "Modale d'évaluation citoyenne postactivité",
            "Notation de 1 à 5 étoiles, sélection rapide de critères d'appréciation et commentaire anonyme.",
        )
        cdp.click_selector(".portal-modal-close")

    # =========================================================================
    # SESSION 4 : ADMINISTRATION & GESTION MUNICIPALE
    # =========================================================================
    with BrowserSession(9244) as cdp:
        cdp.navigate(BASE_URL + "/admin", 2.5)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/01_admin_acces_restreint.png",
            "Administration Municipale",
            "Protection d'accès à l'espace gestionnaire",
            "Redirection sécurisée invitant les gestionnaires non authentifiés à se connecter.",
        )

        cdp.navigate(BASE_URL + "/admin/connexion", 2.5)
        cdp.click_by_text(".btn-role-quick", "Administrateur")
        time.sleep(0.4)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/02_admin_connexion_multi_roles.png",
            "Administration Municipale",
            "Connexion administrative multi-rôles",
            "Sélecteur de rôles (Administrateur, Gestionnaire, Modérateur) avec hachage sécurisé PBKDF2.",
        )

        # Dashboard Mode Clair
        cdp.eval("localStorage.setItem('v3r_mode_sombre', 'false');")
        cdp.navigate(BASE_URL + "/admin?tab=dashboard&dark=false&autoauth=true", 3.0)
        cdp.wait_for("!!document.querySelector('.admin-stats-box')", 8.0)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/03_admin_dashboard_clair_kpi.png",
            "Administration Municipale",
            "Tableau de bord décisionnel — Mode Clair",
            "8 indicateurs KPI temps réel, jauge globale d'occupation, Top 5 des activités et répartition sectorielle.",
            full_page=True,
        )

        # Dashboard Mode Sombre
        cdp.navigate(BASE_URL + "/admin?tab=dashboard&dark=true&autoauth=true", 3.0)
        cdp.wait_for("!!document.querySelector('.dark-theme')", 6.0)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/04_admin_dashboard_mode_sombre.png",
            "Administration Municipale",
            "Tableau de bord décisionnel — Mode Sombre persistant",
            "Palette ardoise sombre certifiée WCAG sur l'ensemble des graphiques, tableaux et KPI.",
            full_page=True,
        )

        # Revenir en mode clair pour les onglets suivants
        cdp.eval("localStorage.setItem('v3r_mode_sombre', 'false');")
        cdp.navigate(BASE_URL + "/admin?tab=scanner&dark=false&autoauth=true", 2.8)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/05_admin_guichet_scanner_emargement.png",
            "Administration Municipale",
            "Guichet terrain d'accueil et émargement",
            "Recherche instantanée par nom, courriel ou code PASS, filtres d'assiduité et boutons 1-clic Présent / Retard / Absent.",
        )

        cdp.navigate(BASE_URL + "/admin?tab=scanner&search=esdras&dark=false&autoauth=true", 2.8)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/06_admin_guichet_recherche_participant.png",
            "Administration Municipale",
            "Guichet terrain — Résultat de recherche ciblée",
            "Filtrage instantané d'un citoyen avec affichage de ses billets, places réservées, besoins spéciaux et statut d'émargement.",
        )

        cdp.navigate(BASE_URL + "/admin?tab=attente&dark=false&autoauth=true", 2.8)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/07_admin_onglet_listes_attente.png",
            "Administration Municipale",
            "Suivi consolidé des listes d'attente FIFO",
            "Vue dédiée du suivi des files d'attente et accès rapide au guichet d'émargement.",
        )

        cdp.navigate(BASE_URL + "/admin?tab=sondages&dark=false&autoauth=true", 2.8)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/08_admin_onglet_sondages_satisfaction.png",
            "Administration Municipale",
            "Analyse des sondages et satisfaction citoyenne — Mode Clair",
            "Note moyenne globale sur 5, distribution détaillée par étoiles et registre complet des avis anonymisés.",
        )

        # Sondages en Mode Sombre
        cdp.eval("localStorage.setItem('v3r_mode_sombre', 'true');")
        cdp.navigate(BASE_URL + "/admin?tab=sondages&dark=true&autoauth=true", 2.8)
        cdp.wait_for("!!document.querySelector('.dark-theme')", 6.0)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/14_admin_sondages_mode_sombre.png",
            "Administration Municipale",
            "Onglet Sondages & Retours — Mode Sombre",
            "Cohérence visuelle complète des indicateurs de satisfaction et retours citoyens en thème sombre.",
        )
        cdp.eval("localStorage.setItem('v3r_mode_sombre', 'false');")

        # Catalogue Gestion des Activités (/admin/activites)
        cdp.navigate(BASE_URL + "/admin/activites?autoauth=true", 3.0)
        cdp.wait_for("!!document.querySelector('.table-admin')", 8.0)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/09_admin_gestion_activites_catalogue.png",
            "Administration Municipale",
            "Gestionnaire du catalogue des activités municipales",
            "Tableau complet avec dates, capacités, jauges de remplissage, statuts et boutons d'action.",
        )

        # Modale Création / Édition
        cdp.click_by_text("button", "Créer une activité")
        if not cdp.eval("document.querySelector('dialog[open]') !== null"):
            cdp.click_by_text("button", "Nouvelle activité")
        cdp.wait_for("document.querySelector('dialog[open]') !== null", 5.0)
        time.sleep(0.6)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/10_admin_modal_creation_activite_recurrence.png",
            "Administration Municipale",
            "Modale de création / édition d'activité et récurrence",
            "Formulaire complet (FR/EN, dates, coordonnées GPS, capacité, matériel, récurrences hebdomadaires et ressources).",
        )
        cdp.click_selector("dialog[open] .btn-fermer-modal")
        time.sleep(0.5)

        # Modale Participants (Atelier de poterie mauricienne)
        cdp.eval(
            """
            const rows = Array.from(document.querySelectorAll('.table-admin tbody tr'));
            const row = rows.find(r => r.innerText.includes('Atelier de poterie mauricienne')) || rows[0];
            if (row) {
                const btn = Array.from(row.querySelectorAll('button')).find(b => b.innerText.includes('Participants'));
                if (btn) btn.click();
            }
            """
        )
        cdp.wait_for("document.querySelector('dialog[open]') !== null", 6.0)
        time.sleep(1.0)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/11_admin_modal_participants_et_export_csv.png",
            "Administration Municipale",
            "Feuille de présence et participants d'une activité",
            "Onglets Inscriptions confirmées (12) / Liste d'attente (1), pointage individuel 1-clic et bouton Export CSV conforme Loi 25.",
        )
        cdp.click_by_text("dialog[open] button", "Liste d'attente")
        time.sleep(0.7)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/12_admin_modal_participants_file_attente.png",
            "Administration Municipale",
            "Onglet Liste d'attente dans la fiche d'une activité",
            "Liste détaillée des citoyens en file d'attente FIFO pour l'activité sélectionnée.",
        )
        cdp.click_selector("dialog[open] .btn-fermer-modal")
        time.sleep(0.5)

        # Modale Gestion du Statut
        cdp.click_selector(".table-admin .btn-action-delete")
        cdp.wait_for("document.querySelector('dialog[open]') !== null", 5.0)
        time.sleep(0.6)
        record(
            cdp,
            "05_Administration_Et_Gestion_Municipale/13_admin_modal_gestion_statut_annulation.png",
            "Administration Municipale",
            "Modale de gestion du statut (Annulation vs Suppression)",
            "Avertissement de gouvernance recommandant l'annulation afin de préserver la traçabilité d'audit.",
        )
        cdp.click_selector("dialog[open] .btn-fermer-modal")

    index_lines = [
        "# DOSSIER DE CAPTURES COMPLET — PORTAIL ENGAGEMENT CITOYEN V3R",
        "",
        "Ce dossier regroupe les captures détaillées de chaque interface, modale, état interactif, fonctionnalité métier et option d'accessibilité de l'application **Engagement Citoyen — Ville de Trois-Rivières**.",
        "",
        f"**Nombre total de captures générées :** {len(manifest)}",
        "",
        "| Catégorie | Fichier | Fonctionnalité / Détail | Description |",
        "| :--- | :--- | :--- | :--- |",
    ]
    for cat, rel, title, detail, size in manifest:
        index_lines.append(f"| {cat} | `{rel}` | **{title}** | {detail} |")

    with open(os.path.join(OUT_ROOT, "INDEX_CAPTURES.md"), "w", encoding="utf-8") as f:
        f.write("\n".join(index_lines) + "\n")

    print(f"\n=== TERMINE : {len(manifest)} captures enregistrees dans {OUT_ROOT} ===", flush=True)


if __name__ == "__main__":
    main()
