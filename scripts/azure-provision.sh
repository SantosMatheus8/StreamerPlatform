#!/bin/bash
# ============================================================
# Streamer - Provisionamento de recursos no Microsoft Azure
# Execute: chmod +x scripts/azure-provision.sh && ./scripts/azure-provision.sh
# Pre-requisito: az login (autenticado na sua conta Azure)
# ============================================================

set -euo pipefail

# ---------- VARIAVEIS (ajuste conforme necessidade) ----------
RESOURCE_GROUP="rg-streamer"
LOCATION="eastus"
SQL_SERVER_NAME="streamer-sqlserver-$(openssl rand -hex 4)"
SQL_ADMIN_USER="streameradmin"
SQL_ADMIN_PASSWORD="Str3amer@Azure2026!"
SQL_DB_NAME="StreamerDb"
STORAGE_ACCOUNT_NAME="ststreamer$(openssl rand -hex 4)"
STORAGE_CONTAINER="media"
APP_SERVICE_PLAN="plan-streamer"
WEBAPP_API_NAME="streamer-api-$(openssl rand -hex 4)"
WEBAPP_WEB_NAME="streamer-web-$(openssl rand -hex 4)"

echo "============================================"
echo "  Streamer - Provisionamento Azure"
echo "============================================"
echo ""
echo "Resource Group:   $RESOURCE_GROUP"
echo "Location:         $LOCATION"
echo "SQL Server:       $SQL_SERVER_NAME"
echo "Storage Account:  $STORAGE_ACCOUNT_NAME"
echo "API Web App:      $WEBAPP_API_NAME"
echo "Web Web App:      $WEBAPP_WEB_NAME"
echo ""

# ---------- 1. Resource Group ----------
echo "[1/8] Criando Resource Group..."
az group create --name "$RESOURCE_GROUP" --location "$LOCATION"

# ---------- 2. Azure SQL Server + Database ----------
echo "[2/8] Criando Azure SQL Server..."
az sql server create \
  --name "$SQL_SERVER_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --location "$LOCATION" \
  --admin-user "$SQL_ADMIN_USER" \
  --admin-password "$SQL_ADMIN_PASSWORD"

echo "[3/8] Configurando firewall do SQL Server (acesso de servicos Azure)..."
az sql server firewall-rule create \
  --resource-group "$RESOURCE_GROUP" \
  --server "$SQL_SERVER_NAME" \
  --name "AllowAzureServices" \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

echo "[4/8] Criando banco de dados Azure SQL..."
az sql db create \
  --resource-group "$RESOURCE_GROUP" \
  --server "$SQL_SERVER_NAME" \
  --name "$SQL_DB_NAME" \
  --service-objective S0

# ---------- 3. Storage Account + Container ----------
echo "[5/8] Criando Storage Account..."
az storage account create \
  --name "$STORAGE_ACCOUNT_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --location "$LOCATION" \
  --sku Standard_LRS \
  --kind StorageV2 \
  --allow-blob-public-access true

STORAGE_CONNECTION_STRING=$(az storage account show-connection-string \
  --name "$STORAGE_ACCOUNT_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --output tsv)

echo "[6/8] Criando container de blob '$STORAGE_CONTAINER'..."
az storage container create \
  --name "$STORAGE_CONTAINER" \
  --account-name "$STORAGE_ACCOUNT_NAME" \
  --public-access blob

# ---------- 4. App Service Plan + Web Apps ----------
echo "[7/8] Criando App Service Plan (Linux, B1)..."
az appservice plan create \
  --name "$APP_SERVICE_PLAN" \
  --resource-group "$RESOURCE_GROUP" \
  --location "$LOCATION" \
  --sku B1 \
  --is-linux

echo "[8/8] Criando Web Apps..."
az webapp create \
  --name "$WEBAPP_API_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --plan "$APP_SERVICE_PLAN" \
  --runtime "DOTNETCORE:8.0"

az webapp create \
  --name "$WEBAPP_WEB_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --plan "$APP_SERVICE_PLAN" \
  --runtime "DOTNETCORE:8.0"

# ---------- 5. Configurar App Settings ----------
SQL_CONNECTION_STRING="Server=tcp:${SQL_SERVER_NAME}.database.windows.net,1433;Initial Catalog=${SQL_DB_NAME};Persist Security Info=False;User ID=${SQL_ADMIN_USER};Password=${SQL_ADMIN_PASSWORD};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

echo ""
echo "Configurando App Settings na API..."
az webapp config connection-string set \
  --name "$WEBAPP_API_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="$SQL_CONNECTION_STRING"

az webapp config appsettings set \
  --name "$WEBAPP_API_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --settings \
    AzureBlobStorage__ConnectionString="$STORAGE_CONNECTION_STRING" \
    AzureBlobStorage__ContainerName="$STORAGE_CONTAINER" \
    Jwt__Key="StreamerProductionSecretKey12345678901234567890!" \
    Jwt__Issuer="StreamerApi" \
    Jwt__Audience="StreamerApp"

echo "Configurando App Settings no Web..."
az webapp config connection-string set \
  --name "$WEBAPP_WEB_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="$SQL_CONNECTION_STRING"

az webapp config appsettings set \
  --name "$WEBAPP_WEB_NAME" \
  --resource-group "$RESOURCE_GROUP" \
  --settings \
    AzureBlobStorage__ConnectionString="$STORAGE_CONNECTION_STRING" \
    AzureBlobStorage__ContainerName="$STORAGE_CONTAINER" \
    Jwt__Key="StreamerProductionSecretKey12345678901234567890!" \
    Jwt__Issuer="StreamerApi" \
    Jwt__Audience="StreamerApp"

echo ""
echo "============================================"
echo "  Provisionamento concluido!"
echo "============================================"
echo ""
echo "Recursos criados:"
echo "  Resource Group:   $RESOURCE_GROUP"
echo "  SQL Server:       ${SQL_SERVER_NAME}.database.windows.net"
echo "  SQL Database:     $SQL_DB_NAME"
echo "  Storage Account:  $STORAGE_ACCOUNT_NAME"
echo "  API URL:          https://${WEBAPP_API_NAME}.azurewebsites.net"
echo "  Web URL:          https://${WEBAPP_WEB_NAME}.azurewebsites.net"
echo ""
echo "Connection String do Azure SQL:"
echo "  $SQL_CONNECTION_STRING"
echo ""
echo "Proximo passo: execute ./scripts/azure-deploy.sh para publicar a aplicacao."
echo ""
