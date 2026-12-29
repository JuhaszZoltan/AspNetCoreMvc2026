# 1. Építés: itt van fordító, a kész image-be nem kerül bele.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Előbb csak a csomagok listája: amíg ez nem változik, a letöltés gyorsítótárból jön.
COPY global.json Directory.Build.props ./
COPY WorkshopWeb/WorkshopWeb.csproj WorkshopWeb/
RUN dotnet restore WorkshopWeb --use-current-runtime

COPY WorkshopWeb/ WorkshopWeb/

# 2. Közzététel, csak erre a rendszerre.
FROM build AS publish
RUN dotnet publish WorkshopWeb --use-current-runtime --no-restore -c Release -o /app

# 3. Az összes migráció egyetlen futtatható fájlban.
FROM build AS bundle
RUN dotnet tool install dotnet-ef --version 10.0.16 --tool-path /tools
RUN /tools/dotnet-ef migrations bundle --project WorkshopWeb --context ApplicationDbContext \
    --configuration Release --output /bundle/migrate

# 4. Egyszer lefut, aztán kilép.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrate
WORKDIR /app
COPY --from=bundle /bundle/migrate /src/WorkshopWeb/appsettings.json ./
# Enélkül fejlesztői környezetben futna, és a mintaadatokat is feltöltené.
ENV ASPNETCORE_ENVIRONMENT=Production
USER $APP_UID
ENTRYPOINT ["./migrate"]

# 5. Ami élesben fut.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS web
WORKDIR /app
COPY --from=publish /app ./
# A kötet innen örökli a gazdáját: enélkül a rendszergazdáé lenne.
RUN mkdir /data && chown $APP_UID /data
USER $APP_UID
ENTRYPOINT ["dotnet", "WorkshopWeb.dll"]
