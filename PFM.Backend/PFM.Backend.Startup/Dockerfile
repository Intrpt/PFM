# Build context: the PFM.Backend folder (see compose.yaml at the repository root).
#   docker build -f PFM.Backend.Startup/Dockerfile -t pfm-backend PFM.Backend

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Project files first, so the restore layer is cached until a dependency changes.
# global.json pins SDK 10.0.100 with rollForward latestMajor, so any newer SDK in the image satisfies it.
COPY ["global.json", "./"]
COPY ["PFM.Backend.Startup/PFM.Backend.Startup.csproj", "PFM.Backend.Startup/"]
COPY ["PFM.Backend.Api/PFM.Backend.Api.csproj", "PFM.Backend.Api/"]
COPY ["PFM.Backend.Business/PFM.Backend.Business.csproj", "PFM.Backend.Business/"]
COPY ["PFM.Backend.DataAccess/PFM.Backend.DataAccess.csproj", "PFM.Backend.DataAccess/"]
COPY ["PFM.Backend.Data/PFM.Backend.Data.csproj", "PFM.Backend.Data/"]
RUN dotnet restore "PFM.Backend.Startup/PFM.Backend.Startup.csproj"

COPY . .
RUN dotnet publish "PFM.Backend.Startup/PFM.Backend.Startup.csproj" \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# The SQLite database lives in /app/data (mount a volume there to keep data across container rebuilds).
# The directory must be writable by the non-root "app" user the image runs as.
RUN mkdir -p /app/data && chown "$APP_UID" /app/data

COPY --from=build /app/publish .

ENV ConnectionStrings__Default="Data Source=/app/data/pfm.db"
# The aspnet image already listens on ASPNETCORE_HTTP_PORTS=8080 (HTTP only).
EXPOSE 8080

USER $APP_UID
ENTRYPOINT ["dotnet", "PFM.Backend.Startup.dll"]
