@echo off
chcp 65001 > nul
cls
echo ======================================================================
echo    GESTIONNAIRE DE BASE DE DONNÉES - PROJET ENGAGEMENT CITOYEN (V3R)
echo ======================================================================
echo.
echo Veuillez choisir la base de données à activer pour l'application :
echo.
echo  [1] Activer la BASE VIDE (Schéma propre + comptes d'accès)
echo  [2] Activer la BASE AVEC DONNÉES RÉALISTES (Activités de Trois-Rivières)
echo  [3] Quitter
echo.
set /p choix="Votre choix (1, 2 ou 3) : "

set TARGET_DIR=..\..\src\03_FRONTEND_CITOYEN
set TARGET_FILE=%TARGET_DIR%\EngagementCitoyen.db

if "%choix%"=="1" (
    echo.
    echo [*] Copie de EngagementCitoyen_vide.db vers %TARGET_FILE%...
    copy /Y "EngagementCitoyen_vide.db" "%TARGET_FILE%" > nul
    echo [SUCCÈS] La BASE VIDE est maintenant active !
    pause
    exit /b 0
)

if "%choix%"=="2" (
    echo.
    echo [*] Copie de EngagementCitoyen_donnees_realistes.db vers %TARGET_FILE%...
    copy /Y "EngagementCitoyen_donnees_realistes.db" "%TARGET_FILE%" > nul
    echo [SUCCÈS] La BASE AVEC DONNÉES RÉALISTES est maintenant active !
    pause
    exit /b 0
)

echo Au revoir !
exit /b 0
