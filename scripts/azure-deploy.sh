#!/bin/bash
# ============================================================
# Streamer - Deploy no Azure App Service
# Execute: chmod +x scripts/azure-deploy.sh && ./scripts/azure-deploy.sh
# Pre-requisito: az login + ter rodado azure-provision.sh
# ============================================================

set -euo pipefail

# ---------- VARIAVEIS (ajuste para os nomes gerados pelo provision) ----------
RESOURCE_GROUP="rg-streamer"

# Substitua pelos nomes reais gerados no provisionamento:
WEBAPP_API_NAME="${WEBAPP_API_NAME:-streamer-api-XXXXXXXX}"
WEBAPP_WEB_NAME="${WEBAPP_WEB_NAME:-streamer-web-XXXXXXXX}"

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_ROOT="$(dirname "$SCRIPT_DIR")"

echo "============================================"
echo "  Streamer - Deploy Azure App Service"
echo "============================================"

# ---------- 1. Build de producao ----------
echo "[1/4] Build de producao - API..."
dotnet publish "$PROJECT_ROOT/src/Streamer.Api/Streamer.Api.csproj" \
  -c Release \
  -o "$PROJECT_ROOT/publish/api" \
  --no-restore 2>/dev/null || \
dotnet publish "$PROJECT_ROOT/src/Streamer.Api/Streamer.Api.csproj" \
  -c Release \
  -o "$PROJECT_ROOT/publish/api"

echo "[2/4] Build de producao - Web..."
dotnet publish "$PROJECT_ROOT/src/Streamer.Web/Streamer.Web.csproj" \
  -c Release \
  -o "$PROJECT_ROOT/publish/web" \
  --no-restore 2>/dev/null || \
dotnet publish "$PROJECT_ROOT/src/Streamer.Web/Streamer.Web.csproj" \
  -c Release \
  -o "$PROJECT_ROOT/publish/web"

# ---------- 2. Criar ZIPs ----------
echo "[3/4] Empacotando..."
cd "$PROJECT_ROOT/publish/api" && zip -r "$PROJECT_ROOT/publish/api.zip" . -q
cd "$PROJECT_ROOT/publish/web" && zip -r "$PROJECT_ROOT/publish/web.zip" . -q

# ---------- 3. Deploy ----------
echo "[4/4] Publicando no Azure App Service..."
az webapp deploy \
  --resource-group "$RESOURCE_GROUP" \
  --name "$WEBAPP_API_NAME" \
  --src-path "$PROJECT_ROOT/publish/api.zip" \
  --type zip

az webapp deploy \
  --resource-group "$RESOURCE_GROUP" \
  --name "$WEBAPP_WEB_NAME" \
  --src-path "$PROJECT_ROOT/publish/web.zip" \
  --type zip

echo ""
echo "============================================"
echo "  Deploy concluido!"
echo "============================================"
echo ""
echo "  API:  https://${WEBAPP_API_NAME}.azurewebsites.net/swagger"
echo "  Web:  https://${WEBAPP_WEB_NAME}.azurewebsites.net"
echo ""
echo "As migrations serao aplicadas automaticamente no primeiro acesso."
echo ""
