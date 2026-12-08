FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Copiar solo el csproj (para cache de restore)
COPY InventoryManagement.Api/03_InventoryManagement.Api.csproj InventoryManagement.Api/

# 2. Restore explícito
RUN dotnet restore InventoryManagement.Api/03_InventoryManagement.Api.csproj

# 3. Copiar todo el código
COPY . .

# 4. Publicar SIN depender de --no-restore
RUN dotnet publish InventoryManagement.Api/03_InventoryManagement.Api.csproj \
    -c Release \
    -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "03_InventoryManagement.Api.dll"]