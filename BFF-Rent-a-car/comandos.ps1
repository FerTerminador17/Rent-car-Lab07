# ===================================================================
#                   MEUS COMANDOS DE DEPLOY - AZURE
# ===================================================================

# 1. CONECTAR MINHA CONTA AZURE NO TERMINAL:
az login

# -------------------------------------------------------------------
# 2. CONECTAR O DOCKER LOCAL AO REPOSITÓRIO AZURE (ACR):
az acr login --name acrlab007frosado

# -------------------------------------------------------------------
# 3. LIBERAR PERMISSÃO DE ADMIN NO REPOSITÓRIO (RODAR APENAS UMA VEZ):
az acr update --name acrlab007frosado --admin-enabled true

# -------------------------------------------------------------------
# 4. COLOCAR A ETIQUETA DA AZURE NA MINHA IMAGEM DO DOCKER:
docker tag bff-rent-car-local acrlab007frosado.azurecr.io/bff-rent-car:v1

# -------------------------------------------------------------------
# 5. ENVIAR A IMAGEM DO MEU PC PARA A NUVEM (UPLOAD):
docker push acrlab007frosado.azurecr.io/bff-rent-car:v1

# -------------------------------------------------------------------
# 6. DEPLOY DEFINITIVO - CRIAR O CONTAINER APP NA AZURE (EM UMA LINHA SÓ):
az containerapp create --name bff-rent-car-local --resource-group LAB007 --environment managedEnvironment-LAB007-b5e0 --image acrlab007frosado.azurecr.io/bff-rent-car:v1 --target-port 3001 --ingress external --registry-server acrlab007frosado.azurecr.io