# syntax=docker/dockerfile:1

# ---------------------------------------------------------------------
# Stage 1: build the Vue 3 frontend into static files.
# ---------------------------------------------------------------------
FROM node:22-alpine AS frontend-build
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
# VITE_API_BASE_URL is intentionally left unset here: the frontend calls
# the API via a same-origin relative path in production (see src/api.js),
# since both are served from this one container.
RUN npm run build

# ---------------------------------------------------------------------
# Stage 2: restore + publish the ASP.NET Core 8 Web API.
# ---------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS backend-build
WORKDIR /src/backend
COPY backend/AiotDashboard.Api/*.csproj ./AiotDashboard.Api/
RUN dotnet restore ./AiotDashboard.Api/AiotDashboard.Api.csproj
COPY backend/ ./
RUN dotnet publish ./AiotDashboard.Api/AiotDashboard.Api.csproj -c Release -o /app/publish --no-restore

# ---------------------------------------------------------------------
# Stage 3: runtime image — the published API plus the built Vue assets
# copied into wwwroot, so this is a single deployable container.
# ---------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=backend-build /app/publish ./
COPY --from=frontend-build /src/frontend/dist ./wwwroot

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AiotDashboard.Api.dll"]
