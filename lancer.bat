@echo off
chcp 65001 > nul
setlocal EnableDelayedExpansion

title Portail d'Engagement Citoyen - Ville de Trois-Rivières

:: 1. Positionnement strict dans le répertoire du script
cd /d "%~dp0"

:: Si lancé depuis le dossier parent contenant Projet-V3R, on bascule dedans
if exist "Projet-V3R\src\03_FRONTEND_CITOYEN\EngagementCitoyen.Web.csproj" (
    cd /d "%~dp0Projet-V3R"
)

echo =========================================================================
echo   PORTAIL D'ENGAGEMENT CITOYEN - VILLE DE TROIS-RIVIERES
echo =========================================================================
echo   Simulation Agile - Cegep de Trois-Rivieres ^& Ville de Trois-Rivieres
echo.
echo   [Architecture Backend ^& DB]      : ESDRAS AMEDJIKO
echo   [Frontend Blazor ^& Reactive]     : KEREN LILIA BOMBO
echo   [Design UI/UX ^& WCAG 2.1 AA]     : EMILE RAPHAEL NTEFACK
echo   [Module Admin, QA ^& Tests]       : JEREMY BEAUSOLEIL
echo =========================================================================
echo.

:: 2. Vérification de la présence du SDK .NET
where dotnet >nul 2>&1
if %ERRORLEVEL% neq 0 (
    echo [ERREUR CRITIQUE] Le SDK .NET n'est pas installe ou n'est pas dans le PATH.
    echo Veuillez installer .NET 8 SDK depuis https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

for /f "tokens=*" %%v in ('dotnet --version') do set DOTNET_VER=%%v
echo [INFO] SDK .NET detecte : version !DOTNET_VER!

:: 3. Localisation du projet Web
set "PROJET_WEB=src\03_FRONTEND_CITOYEN\EngagementCitoyen.Web.csproj"
if not exist "%PROJET_WEB%" (
    echo [ERREUR] Impossible de localiser : %PROJET_WEB%
    echo Repertoire courant : %CD%
    echo.
    pause
    exit /b 1
)

:: 4. Libération des processus verrouillés (ex: instance précédente en arrière-plan ou port 5229 occupé)
echo [1/3] Verification des processus existants...
taskkill /F /IM EngagementCitoyen.Web.exe >nul 2>&1
taskkill /F /IM cloudflared.exe >nul 2>&1
for /f "tokens=5" %%a in ('netstat -aon 2^>nul ^| findstr ":5229 " ^| findstr "LISTENING"') do (
    taskkill /F /PID %%a >nul 2>&1
)

:: 5. Compilation préalable robuste (Architecture universelle AnyCPU)
echo [2/3] Verification et compilation du projet...
dotnet build "%PROJET_WEB%" --configuration Debug -v q --nologo
if %ERRORLEVEL% neq 0 (
    echo.
    echo [ATTENTION] La premiere compilation a echoue. Nettoyage des caches bin et obj et re-tentative...
    
    rem Nettoyage automatique des caches obsoletes d'autres architectures
    if exist "src\03_FRONTEND_CITOYEN\bin" rd /s /q "src\03_FRONTEND_CITOYEN\bin"
    if exist "src\03_FRONTEND_CITOYEN\obj" rd /s /q "src\03_FRONTEND_CITOYEN\obj"
    
    dotnet restore "%PROJET_WEB%" --nologo
    dotnet build "%PROJET_WEB%" --configuration Debug --nologo
    
    if !ERRORLEVEL! neq 0 (
        echo.
        echo [ERREUR] La compilation a echoue malgre le nettoyage.
        echo Veuillez verifier les erreurs ci-dessus.
        echo.
        pause
        exit /b 1
    )
    echo [OK] Compilation reussie apres nettoyage des caches !
) else (
    echo [OK] Compilation valide sans erreur !
)

:: 6. Préparation du navigateur par défaut
echo [3/3] Demarrage du serveur et ouverture du navigateur...
echo.
echo -------------------------------------------------------------------------
echo   Portail Citoyen      : http://localhost:5229
echo   Espace Gestionnaire  : http://localhost:5229/admin
echo   Documentation API    : http://localhost:5229/swagger
echo -------------------------------------------------------------------------
echo.
echo Appuyez sur [Ctrl+C] dans cette fenetre pour arreter le serveur.
echo.

start "" cmd /c "timeout /t 3 /nobreak > nul & start http://localhost:5229"

:: Lancement automatique du tunnel sécurisé (permet l'accès depuis n'importe quel téléphone)
if exist "cloudflared.exe" (
    echo [INFO] Demarrage du tunnel securise pour mobile / acces externe...
    start "" /B cloudflared.exe tunnel --url http://localhost:5229 --metrics 127.0.0.1:20241 >nul 2>&1
)

:: 7. Lancement du serveur Web ASP.NET Core sur le port 5229
dotnet run --project "%PROJET_WEB%" --no-build --urls "http://localhost:5229"

if %ERRORLEVEL% neq 0 (
    echo.
    echo Le serveur s'est arrete avec une erreur (Code: %ERRORLEVEL%).
    pause
)