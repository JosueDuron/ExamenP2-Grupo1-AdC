#  Dockerfile - API

# ---------- ETAPA 1: Compilacion ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Se copia primero solo el .csproj para aprovechar la cache de Docker
COPY MonitorApi.csproj .
RUN dotnet restore

# Ahora el resto del codigo fuente y se publica en modo Release
COPY . .
RUN dotnet publish -c Release -o /app/publish

# ---------- ETAPA 2: Ejecucion ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# La API escuchara en el puerto 5000
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "MonitorApi.dll"]
