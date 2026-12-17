# ---------- Etapa 1: compilar ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia só os .csproj primeiro, para o restore ficar em cache
COPY PortalLDE.slnx ./
COPY src/PortalLDE.API/PortalLDE.API.csproj src/PortalLDE.API/
COPY src/PortalLDE.Domain/PortalLDE.Domain.csproj src/PortalLDE.Domain/
COPY src/PortalLDE.Infrastructure/PortalLDE.Infrastructure.csproj src/PortalLDE.Infrastructure/
RUN dotnet restore src/PortalLDE.API/PortalLDE.API.csproj

# Copia o resto do código e publica
COPY src/ src/
RUN dotnet publish src/PortalLDE.API/PortalLDE.API.csproj -c Release -o /app/publish --no-restore

# ---------- Etapa 2: rodar ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PortalLDE.API.dll"]