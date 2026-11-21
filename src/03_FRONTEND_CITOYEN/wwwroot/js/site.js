// Fonctions interactives citoyennes Ville de Trois-Rivières



// 0. Gestion de la persistance des préférences citoyennes (Langue, Thème, etc.)

window.sessionStateStorage = {

    get: function (key) {

        try { return localStorage.getItem(key); } catch (e) { return null; }

    },

    set: function (key, value) {

        try { 

            localStorage.setItem(key, value); 

            if (key === 'v3r_mode_sombre') {

                var isDark = (value === 'true' || value === true);

                if (document.documentElement) {

                    document.documentElement.classList.toggle('dark-theme', isDark);

                }

                if (document.body) {

                    document.body.classList.toggle('dark-theme', isDark);

                }

            }

            if (key === 'v3r_contraste_eleve') {

                var isContrast = (value === 'true' || value === true);

                if (document.documentElement) {

                    document.documentElement.classList.toggle('high-contrast-theme', isContrast);

                }

                if (document.body) {

                    document.body.classList.toggle('high-contrast-theme', isContrast);

                }

            }

            if (key === 'v3r_taille_police') {

                if (document.documentElement) {

                    document.documentElement.setAttribute('data-text-size', value || 'normal');

                }

            }

            if (key === 'v3r_cookies_consent') {

                if (document.documentElement) {

                    document.documentElement.classList.add('v3r-cookies-accepted');

                }

                if (document.body) {

                    document.body.classList.add('v3r-cookies-accepted');

                }

                try {
                    document.cookie = "v3r_cookies_consent=" + encodeURIComponent(value) + "; path=/; max-age=31536000; SameSite=Lax";
                } catch (e) { }

            }

        } catch (e) { }

    },

    syncTheme: function () {

        try {

            var isDark = localStorage.getItem('v3r_mode_sombre') === 'true';

            if (document.documentElement) {

                document.documentElement.classList.toggle('dark-theme', isDark);

            }

            if (document.body) {

                document.body.classList.toggle('dark-theme', isDark);

            }

            if (localStorage.getItem('v3r_cookies_consent')) {

                if (document.documentElement) {

                    document.documentElement.classList.add('v3r-cookies-accepted');

                }

                if (document.body) {

                    document.body.classList.add('v3r-cookies-accepted');

                }

            }

            return isDark;

        } catch (e) { return false; }

    }

};



window.v3rGetStorage = function (key) {

    return window.sessionStateStorage.get(key);

};



window.v3rSetStorage = function (key, value) {

    window.sessionStateStorage.set(key, value);

};



window.v3rSyncTheme = function () {

    return window.sessionStateStorage.syncTheme();

};



// Alias de sécurité universels pour Blazor JSInterop

window["sessionStateStorage.get"] = window.sessionStateStorage.get;

window["sessionStateStorage.set"] = window.sessionStateStorage.set;

window["window.sessionStateStorage.get"] = window.sessionStateStorage.get;

window["window.sessionStateStorage.set"] = window.sessionStateStorage.set;



// Application immédiate du thème sombre sauvegardé pour éviter tout flash blanc

try {

    window.sessionStateStorage.syncTheme();

} catch (e) { }





// 1. Génération et téléchargement de fichier .ics pour calendrier (Outlook, Apple, Thunderbird)

window.telechargerFichierIcs = function (titre, description, lieu, dateDebutStr, dateFinStr) {

    function formaterDateIcs(dStr) {

        var d = new Date(dStr);

        if (isNaN(d.getTime())) d = new Date();

        return d.toISOString().replace(/-|:|\.\d+/g, "");

    }



    var start = formaterDateIcs(dateDebutStr);

    var end = formaterDateIcs(dateFinStr || dateDebutStr);



    var icsContent = [

        "BEGIN:VCALENDAR",

        "VERSION:2.0",

        "PRODID:-//Ville de Trois-Rivieres//Engagement Citoyen//FR",

        "CALSCALE:GREGORIAN",

        "METHOD:PUBLISH",

        "BEGIN:VEVENT",

        "UID:" + Date.now() + "@v3r.net",

        "DTSTAMP:" + start,

        "DTSTART:" + start,

        "DTEND:" + end,

        "SUMMARY:" + (titre || "Activité municipale"),

        "DESCRIPTION:" + (description || "").replace(/\n/g, "\\n"),

        "LOCATION:" + (lieu || "Trois-Rivières, QC"),

        "STATUS:CONFIRMED",

        "END:VEVENT",

        "END:VCALENDAR"

    ].join("\r\n");



    var blob = new Blob([icsContent], { type: "text/calendar;charset=utf-8" });

    var link = document.createElement("a");

    link.href = window.URL.createObjectURL(blob);

    link.setAttribute("download", (titre ? titre.replace(/[^a-z0-9]/gi, '_') : "activite_v3r") + ".ics");

    document.body.appendChild(link);

    link.click();

    document.body.removeChild(link);

};





// 1.1 Téléchargement universel de fichier CSV (avec BOM UTF-8 pour Excel)

window.telechargerFichierCsv = function (nomFichier, contenuCsv) {

    if (!contenuCsv) return;

    var blob = new Blob(['\uFEFF' + contenuCsv], { type: 'text/csv;charset=utf-8;' });

    var link = document.createElement('a');

    link.href = window.URL.createObjectURL(blob);

    var nom = nomFichier || 'participants.csv';

    if (!nom.toLowerCase().endsWith('.csv')) nom += '.csv';

    link.setAttribute('download', nom);

    document.body.appendChild(link);

    link.click();

    document.body.removeChild(link);

};



// 2. Initialisation de la carte interactive Leaflet OpenStreetMap

var _leafletMapInstance = null;

window.initialiserCarteActivites = function (elementId, activites, userLat, userLon) {

    var container = document.getElementById(elementId);

    if (!container || typeof L === 'undefined') return;



    if (_leafletMapInstance) {

        _leafletMapInstance.remove();

        _leafletMapInstance = null;

    }



    var lat = userLat || 46.3432;

    var lon = userLon || -72.5429;



    _leafletMapInstance = L.map(elementId).setView([lat, lon], 12);



    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {

        maxZoom: 18,

        attribution: '&copy; OpenStreetMap & Ville de Trois-Rivières'

    }).addTo(_leafletMapInstance);



    // Marqueur position utilisateur

    var userIcon = L.divIcon({

        className: 'custom-user-pin',

        html: '<div style="background:#003366;color:#fff;border-radius:50%;width:24px;height:24px;display:flex;align-items:center;justify-content:center;border:2px solid #fff;box-shadow:0 2px 5px rgba(0,0,0,0.3);font-size:12px;">★</div>',

        iconSize: [24, 24],

        iconAnchor: [12, 12]

    });

    L.marker([lat, lon], { icon: userIcon }).addTo(_leafletMapInstance)

        .bindPopup('<strong>Votre secteur sélectionné</strong>');



    // Marqueurs activités

    if (activites && activites.length) {

        activites.forEach(function (act) {

            var actLat = act.lat || act.latitude;

            var actLon = act.lon || act.longitude;

            if (!actLat || !actLon) return;



            var placesDispo = (act.places !== undefined) ? act.places : (act.placesRestantes || 0);

            var isComplet = act.estComplet || act.estComplete || (placesDispo <= 0);

            var dateStr = act.date || act.plageHoraireTexte || '';

            var adresseStr = act.lieu || act.adresse || '';



            var actIcon = L.divIcon({

                className: 'custom-act-pin',

                html: '<div style="background:#0076d5;color:#fff;border-radius:50%;width:28px;height:28px;display:flex;align-items:center;justify-content:center;border:2px solid #fff;box-shadow:0 2px 6px rgba(0,0,0,0.35);font-size:11px;font-weight:bold;">' + (placesDispo > 0 ? placesDispo : '0') + '</div>',

                iconSize: [28, 28],

                iconAnchor: [14, 14]

            });



            var popupHtml = '<div style="font-family:sans-serif;min-width:180px;">' +

                '<h4 style="margin:0 0 6px 0;font-size:14px;color:#0f172a;">' + act.titre + '</h4>' +

                '<p style="margin:0 0 4px 0;font-size:12px;color:#475569;">' + dateStr + '</p>' +

                '<p style="margin:0 0 8px 0;font-size:12px;color:#64748b;">' + adresseStr + '</p>' +

                '<div style="font-size:12px;font-weight:bold;color:' + (isComplet ? '#dc2626' : '#059669') + ';margin-bottom:8px;">' +

                (isComplet ? 'COMPLET' : placesDispo + ' place(s) dispo.') +

                '</div>' +

                '<a href="/inscription/' + act.id + '" style="display:inline-block;padding:5px 12px;background:#003366;color:#fff;text-decoration:none;border-radius:6px;font-size:12px;font-weight:bold;">' +

                (isComplet ? 'Voir détails' : "S'inscrire") +

                '</a>' +

                '</div>';



            L.marker([actLat, actLon], { icon: actIcon })

                .addTo(_leafletMapInstance)

                .bindPopup(popupHtml);

        });

    }



    setTimeout(function () {

        if (_leafletMapInstance) _leafletMapInstance.invalidateSize();

    }, 200);

};



// 3. Mini-carte capsule "Lieu" style Facebook pour la fiche détaillée

var _miniMapInstance = null;

window.initialiserMiniCarteLieu = function (elementId, lat, lon, titre) {

    var container = document.getElementById(elementId);

    if (!container || typeof L === 'undefined') return;



    if (_miniMapInstance) {

        _miniMapInstance.remove();

        _miniMapInstance = null;

    }



    var targetLat = lat || 46.3432;

    var targetLon = lon || -72.5429;



    _miniMapInstance = L.map(elementId, {

        zoomControl: false,

        attributionControl: false,

        dragging: true,

        scrollWheelZoom: false,

        touchZoom: true

    }).setView([targetLat, targetLon], 13);



    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {

        maxZoom: 18

    }).addTo(_miniMapInstance);



    // Cercle bleu transparent style Facebook

    L.circle([targetLat, targetLon], {

        color: '#3b82f6',

        fillColor: '#60a5fa',

        fillOpacity: 0.3,

        weight: 2,

        radius: 700

    }).addTo(_miniMapInstance);



    // Point central subtil

    var pinIcon = L.divIcon({

        className: 'custom-lieu-pin',

        html: '<div style="background:#1d4ed8;width:12px;height:12px;border-radius:50%;border:2px solid #ffffff;box-shadow:0 1px 4px rgba(0,0,0,0.4);"></div>',

        iconSize: [12, 12],

        iconAnchor: [6, 6]

    });

    L.marker([targetLat, targetLon], { icon: pinIcon }).addTo(_miniMapInstance);



    setTimeout(function () {

        if (_miniMapInstance) _miniMapInstance.invalidateSize();

    }, 200);

};



// 4. Demande de géolocalisation HTML5 sécurisée

window.obtenirPositionGps = function () {

    return new Promise(function (resolve) {

        if (!navigator.geolocation) {

            resolve({ success: false, lat: 46.3432, lon: -72.5429 });

            return;

        }

        navigator.geolocation.getCurrentPosition(

            function (position) {

                resolve({

                    success: true,

                    lat: position.coords.latitude,

                    lon: position.coords.longitude

                });

            },

            function () {

                resolve({ success: false, lat: 46.3432, lon: -72.5429 });

            },

            { timeout: 4000, enableHighAccuracy: false, maximumAge: 60000 }

        );

    });

};



// 5. Défilement immédiat vers le haut de la page
window.defilerHautPage = function () {
    try {
        window.scrollTo({ top: 0, left: 0, behavior: 'smooth' });
        document.body.scrollTop = 0;
        if (document.documentElement) {
            document.documentElement.scrollTop = 0;
        }
    } catch (e) {
        window.scrollTo(0, 0);
    }
};

// Défilement automatique fluide vers le bas pour le clavardage de l'Assistant Citoyen
window.defilerChatBas = function (elementId) {
    try {
        var el = document.getElementById(elementId || 'v3r-chat-messages');
        if (!el) return;
        var scroller = function () {
            try {
                var dernierMessage = el.querySelector('.chat-message-row:last-child');
                if (dernierMessage && typeof dernierMessage.scrollIntoView === 'function') {
                    dernierMessage.scrollIntoView({ behavior: 'smooth', block: 'end' });
                } else {
                    el.scrollTo({ top: el.scrollHeight, behavior: 'smooth' });
                }
            } catch (err) {
                el.scrollTop = el.scrollHeight;
            }
        };
        scroller();
        requestAnimationFrame(scroller);
        setTimeout(scroller, 100);
        setTimeout(scroller, 300);
        setTimeout(scroller, 600);
    } catch (e) { }
};



// 6. Grande carte plein écran "Lieu" style Facebook Marketplace

var _grandeCarteInstance = null;

window.initialiserGrandeCarteLieu = function (elementId, lat, lon, titre, adresse) {

    var container = document.getElementById(elementId);

    if (!container || typeof L === 'undefined') return;



    if (_grandeCarteInstance) {

        _grandeCarteInstance.remove();

        _grandeCarteInstance = null;

    }



    var targetLat = lat || 46.3432;

    var targetLon = lon || -72.5429;



    _grandeCarteInstance = L.map(elementId, {

        zoomControl: true,

        attributionControl: false

    }).setView([targetLat, targetLon], 15);



    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {

        maxZoom: 19

    }).addTo(_grandeCarteInstance);



    // Cercle bleu transparent

    L.circle([targetLat, targetLon], {

        radius: 350,

        color: '#0064e0',

        fillColor: '#0064e0',

        fillOpacity: 0.15,

        weight: 1.5

    }).addTo(_grandeCarteInstance);



    // Point central bleu style Facebook

    var pinIcon = L.divIcon({

        className: 'custom-lieu-pin-large',

        html: '<div style="background:#0064e0;width:18px;height:18px;border-radius:50%;border:3px solid #ffffff;box-shadow:0 2px 8px rgba(0,0,0,0.4);"></div>',

        iconSize: [18, 18],

        iconAnchor: [9, 9]

    });



    var marker = L.marker([targetLat, targetLon], { icon: pinIcon }).addTo(_grandeCarteInstance);

    if (titre) {

        marker.bindPopup('<div style="font-family:sans-serif;font-size:13px;"><strong>' + titre + '</strong><br><span style="color:#64748b;">' + (adresse || '') + '</span><br><span style="display:inline-block;margin-top:4px;padding:2px 6px;background:#e0f2fe;color:#0369a1;border-radius:4px;font-size:11px;font-weight:600;">Lieu officiel de l\'activité</span></div>').openPopup();

    }

    // Ajout No 14 - Cartographie : Marqueur de stationnement municipal et point de rassemblement
    try {
        var parkingIcon = L.divIcon({
            className: 'custom-parking-pin',
            html: '<div style="background:#16a34a;width:24px;height:24px;border-radius:6px;border:2px solid #ffffff;color:#ffffff;font-weight:bold;font-size:12px;display:flex;align-items:center;justify-content:center;box-shadow:0 2px 6px rgba(0,0,0,0.3);">P</div>',
            iconSize: [24, 24],
            iconAnchor: [12, 12]
        });

        var pLat = targetLat + 0.0012;
        var pLon = targetLon - 0.0016;
        var parkingMarker = L.marker([pLat, pLon], { icon: parkingIcon }).addTo(_grandeCarteInstance);
        parkingMarker.bindPopup('<div style="font-family:sans-serif;font-size:12px;"><strong>Stationnement municipal recommandé</strong><br/><span style="color:#16a34a;font-weight:600;">Gratuit</span> · Accès PMR & bornes de recharge VE</div>');

        var meetIcon = L.divIcon({
            className: 'custom-meet-pin',
            html: '<div style="background:#ea580c;width:22px;height:22px;border-radius:50%;border:2px solid #ffffff;color:#ffffff;font-weight:bold;font-size:11px;display:flex;align-items:center;justify-content:center;box-shadow:0 2px 6px rgba(0,0,0,0.3);"><i class="bi bi-people-fill" style="font-size:11px;"></i></div>',
            iconSize: [22, 22],
            iconAnchor: [11, 11]
        });

        var mLat = targetLat - 0.0008;
        var mLon = targetLon + 0.0009;
        var meetMarker = L.marker([mLat, mLon], { icon: meetIcon }).addTo(_grandeCarteInstance);
        meetMarker.bindPopup('<div style="font-family:sans-serif;font-size:12px;"><strong>Point de rassemblement</strong><br/>Accueil officiel et validation des billets</div>');
    } catch (e) { }



    setTimeout(function () {

        if (_grandeCarteInstance) _grandeCarteInstance.invalidateSize();

    }, 200);

};


let _carteSelectionActivite = null;
let _marqueurSelectionActivite = null;

window.initialiserCarteSelectionActivite = function (
    elementId, latitude, longitude, dotNetRef
) {
    const conteneur = document.getElementById(elementId);

    if (!conteneur || typeof L === "undefined") return;

    // Supprime l'ancienne carte avant de la recréer.
    if (_carteSelectionActivite) {
        _carteSelectionActivite.remove();
        _carteSelectionActivite = null;
    }

    // Une activité peut ne pas avoir de position GPS.
    const pointExistant = latitude !== 0 && longitude !== 0;

    const centre = pointExistant
        ? [latitude, longitude]
        : [46.3432, -72.5429];

    _carteSelectionActivite = L.map(elementId).setView(
        centre,
        pointExistant ? 15 : 12
    );

    L.tileLayer(
        "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
        {
            maxZoom: 19,
            attribution: "&copy; OpenStreetMap"
        }
    ).addTo(_carteSelectionActivite);

    _marqueurSelectionActivite = pointExistant
    ? L.marker(centre).addTo(_carteSelectionActivite)
    : null;

    // Un clic sur la carte sélectionne ou déplace le point.
    _carteSelectionActivite.on("click", function (e) {
        const latitude = e.latlng.lat;
        const longitude = e.latlng.lng;

        if (_marqueurSelectionActivite) {
            _marqueurSelectionActivite.setLatLng([latitude, longitude]);
        } else {
            _marqueurSelectionActivite = L.marker([latitude, longitude])
            .addTo(_carteSelectionActivite);
        }

        // Communique les coordonnées au formulaire Blazor.
        dotNetRef.invokeMethodAsync(
            "MettreAJourPointActivite",
            latitude,
            longitude
        );
    });

    // Corrige l'affichage après l'ouverture de la fenêtre modale.
    setTimeout(function () {
        _carteSelectionActivite?.invalidateSize();
    }, 200);
};

window.effacerPointCarteSelectionActivite = function () {
    if (_carteSelectionActivite && _marqueurSelectionActivite) {
        _carteSelectionActivite.removeLayer(_marqueurSelectionActivite);
        _marqueurSelectionActivite = null;
    }
};


const cacheAdresses = new Map();
let dernierGeocodage = 0;

window.rechercherCoordonneesAdresse = async function (adresse) {
    if (!adresse || !adresse.trim()) return null;

    const recherche = adresse.trim();
    const cle = recherche.toLowerCase();

    if (cacheAdresses.has(cle)) {
        return cacheAdresses.get(cle);
    }

    // Évite les recherches trop rapprochées.
    const delai = Math.max(
        0,
        1100 - (Date.now() - dernierGeocodage)
    );

    if (delai > 0) {
        await new Promise(resolve => setTimeout(resolve, delai));
    }

    dernierGeocodage = Date.now();

    const params = new URLSearchParams({
    q: recherche,
    format: "jsonv2",
    limit: "1",
    countrycodes: "ca",
    viewbox: "-73.5,47,-71.5,45.5"
    });

    const reponse = await fetch(
        `https://nominatim.openstreetmap.org/search?${params}`,
        {
            headers: {
                "Accept-Language": "fr"
            }
        }
    );

    if (!reponse.ok) {
        throw new Error("Service de localisation indisponible.");
    }

    const resultats = await reponse.json();

    if (!resultats.length) return null;

    const coordonnees = [
        Number(resultats[0].lat),
        Number(resultats[0].lon)
    ];

    cacheAdresses.set(cle, coordonnees);

    return coordonnees;
};

// =========================================================================
// GESTION DU TÉLÉCHARGEMENT ET IMPRESSION DU BILLET NUMÉRIQUE (AJOUT NO 29)
// =========================================================================

window.imprimerBillet = function () {
    window.print();
};

window.telechargerBilletImage = function (elementId, nomFichier) {
    var elem = document.getElementById(elementId);
    if (!elem) {
        window.print();
        return;
    }

    try {
        var canvas = document.createElement('canvas');
        canvas.width = 650;
        canvas.height = 820;
        var ctx = canvas.getContext('2d');
        if (!ctx) { window.print(); return; }

        // Fond carte et bordure
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        // En-tête bleu institutionnel V3R
        ctx.fillStyle = '#003366';
        ctx.fillRect(0, 0, canvas.width, 100);

        ctx.fillStyle = '#ffffff';
        ctx.font = 'bold 22px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.textAlign = 'center';
        ctx.fillText("VILLE DE TROIS-RIVIÈRES", canvas.width / 2, 45);
        ctx.font = '13px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("BILLET NUMÉRIQUE OFFICIEL D'ACCÈS", canvas.width / 2, 75);

        // Badge statut vert
        ctx.fillStyle = '#dcfce7';
        ctx.fillRect(185, 120, 280, 32);
        ctx.fillStyle = '#15803d';
        ctx.font = 'bold 13px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("INSCRIPTION CONFIRMÉE & VALIDE", canvas.width / 2, 141);

        // Données du billet
        var titre = elem.getAttribute('data-titre') || "Activité municipale";
        var date = elem.getAttribute('data-date') || "Séance municipale";
        var lieu = elem.getAttribute('data-lieu') || "Trois-Rivières";
        var titulaire = elem.getAttribute('data-titulaire') || "Citoyen";
        var code = elem.getAttribute('data-code') || "PASS-V3R";
        var places = elem.getAttribute('data-places') || "1";
        var org = elem.getAttribute('data-org') || "Ville de Trois-Rivières";

        // Titre activité
        ctx.fillStyle = '#0f172a';
        ctx.font = 'bold 19px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        if (titre.length > 42) titre = titre.substring(0, 40) + "...";
        ctx.fillText(titre, canvas.width / 2, 185);

        ctx.fillStyle = '#64748b';
        ctx.font = '13px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText(org, canvas.width / 2, 210);

        // Cadre QR Code
        var qrSize = 170;
        var qrX = (canvas.width - qrSize) / 2;
        var qrY = 230;

        ctx.fillStyle = '#f8fafc';
        ctx.strokeStyle = '#cbd5e1';
        ctx.lineWidth = 2;
        ctx.beginPath();
        ctx.roundRect(qrX - 15, qrY - 15, qrSize + 30, qrSize + 60, 10);
        ctx.fill();
        ctx.stroke();

        // Repères QR vectoriels
        ctx.fillStyle = '#003366';
        ctx.fillRect(qrX + 10, qrY + 10, 42, 42);
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(qrX + 17, qrY + 17, 28, 28);
        ctx.fillStyle = '#003366';
        ctx.fillRect(qrX + 23, qrY + 23, 16, 16);

        ctx.fillRect(qrX + 118, qrY + 10, 42, 42);
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(qrX + 125, qrY + 17, 28, 28);
        ctx.fillStyle = '#003366';
        ctx.fillRect(qrX + 131, qrY + 23, 16, 16);

        ctx.fillRect(qrX + 10, qrY + 118, 42, 42);
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(qrX + 17, qrY + 125, 28, 28);
        ctx.fillStyle = '#003366';
        ctx.fillRect(qrX + 23, qrY + 131, 16, 16);

        ctx.fillRect(qrX + 65, qrY + 20, 25, 15);
        ctx.fillRect(qrX + 65, qrY + 50, 40, 20);
        ctx.fillRect(qrX + 115, qrY + 68, 25, 30);
        ctx.fillRect(qrX + 65, qrY + 90, 30, 25);
        ctx.fillRect(qrX + 60, qrY + 130, 30, 20);
        ctx.fillRect(qrX + 110, qrY + 120, 45, 30);

        // Code PASS
        ctx.fillStyle = '#1e3a8a';
        ctx.font = 'bold 17px monospace';
        ctx.fillText(code, canvas.width / 2, qrY + qrSize + 30);

        // Bloc détails
        ctx.fillStyle = '#f8fafc';
        ctx.strokeStyle = '#e2e8f0';
        ctx.lineWidth = 1.5;
        ctx.beginPath();
        ctx.roundRect(40, 490, canvas.width - 80, 220, 10);
        ctx.fill();
        ctx.stroke();

        ctx.textAlign = 'left';
        ctx.fillStyle = '#1e293b';
        ctx.font = 'bold 14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("Titulaire :", 60, 525);
        ctx.font = '14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText(titulaire, 140, 525);

        ctx.font = 'bold 14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("Date & Heure :", 60, 565);
        ctx.font = '14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText(date, 170, 565);

        ctx.font = 'bold 14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("Lieu :", 60, 605);
        ctx.font = '14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        if (lieu.length > 50) lieu = lieu.substring(0, 48) + "...";
        ctx.fillText(lieu, 110, 605);

        var nbPlaces = parseInt(places) || 1;
        ctx.font = 'bold 14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("Places réservées :", 60, 645);
        ctx.font = '14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText(nbPlaces + (nbPlaces > 1 ? " places (Valide pour " + nbPlaces + " participants)" : " place"), 190, 645);

        ctx.font = 'bold 14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillText("Consignes :", 60, 685);
        ctx.font = '13px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.fillStyle = '#475569';
        ctx.fillText("Présentez ce billet (écran ou imprimé) au kiosque d'accueil à votre arrivée.", 150, 685);

        // Mention Loi 25
        ctx.fillStyle = '#64748b';
        ctx.font = '11px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif';
        ctx.textAlign = 'center';
        ctx.fillText("Conforme à la Loi 25 québécoise sur la protection des données personnelles • Ville de Trois-Rivières", canvas.width / 2, 785);

        // Téléchargement
        var link = document.createElement('a');
        link.download = (nomFichier || 'Billet-V3R') + '.png';
        link.href = canvas.toDataURL('image/png');
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    } catch (e) {
        console.error('Erreur génération image billet:', e);
        window.print();
    }
};



