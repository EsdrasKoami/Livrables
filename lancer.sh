#!/usr/bin/env bash
# =========================================================================
#   🏛️  PORTAIL D'ENGAGEMENT CITOYEN - VILLE DE TROIS-RIVIÈRES
#   Script de démarrage multiplateforme (Linux, macOS, Git Bash)
# =========================================================================

echo "========================================================================="
echo "  🏛️  PORTAIL D'ENGAGEMENT CITOYEN - VILLE DE TROIS-RIVIÈRES"
echo "========================================================================="
echo "  [Architecture Backend & DB]      : ESDRAS AMEDJIKO"
echo "  [Frontend Blazor & Réactif]      : KEREN LILIA BOMBO"
echo "  [Design UI/UX & WCAG 2.1 AA]     : EMILE RAPHAEL NTEFACK"
echo "  [Module Admin, QA & Tests]       : JEREMY BEAUSOLEIL"
echo "========================================================================="
echo ""
echo "Démarrage de l'application ASP.NET Core Blazor..."
echo "Portail accessible sur : http://localhost:5229"
echo "Documentation Swagger  : http://localhost:5229/swagger"
echo ""

# Ouverture automatique du navigateur selon l'OS (en arrière-plan après 3 secondes)
(
  sleep 3
  if which xdg-open > /dev/null; then
    xdg-open "http://localhost:5229"
  elif which open > /dev/null; then
    open "http://localhost:5229"
  fi
) &

dotnet run --project src/03_FRONTEND_CITOYEN/EngagementCitoyen.web/EngagementCitoyen.web
