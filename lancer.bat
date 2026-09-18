@echo off
chcp 65001 > nul
title Portail Engagement Citoyen - Ville de Trois-Rivières

echo =========================================================================
echo   🏛️  PORTAIL D'ENGAGEMENT CITOYEN - VILLE DE TROIS-RIVIERES
echo =========================================================================
echo   Simulation Agile - Cegep de Trois-Rivieres ^& Ville de Trois-Rivieres
echo.
echo   [Architecture Backend ^& DB]      : ESDRAS AMEDJIKO
echo   [Frontend Blazor ^& Reactive]     : KEREN LILIA BOMBO
echo   [Design UI/UX ^& WCAG 2.1 AA]     : EMILE RAPHAEL NTEFACK
echo   [Module Admin, QA ^& Tests]       : JEREMY BEAUSOLEIL
echo =========================================================================
echo.
echo [1/2] Preparation du navigateur...
start "" cmd /c "timeout /t 3 /nobreak > nul & start http://localhost:5229"

echo [2/2] Demarrage du serveur ASP.NET Core et du portail Blazor...
echo.
dotnet run --project src/03_FRONTEND_CITOYEN/EngagementCitoyen.web/EngagementCitoyen.web

pause
