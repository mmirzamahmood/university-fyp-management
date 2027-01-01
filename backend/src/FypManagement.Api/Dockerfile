FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src

# Copy solution and project files first to leverage Docker layer caching.
COPY Directory.Build.props .editorconfig FypManagement.sln ./
COPY src/FypManagement.Domain/FypManagement.Domain.csproj src/FypManagement.Domain/
COPY src/FypManagement.Application/FypManagement.Application.csproj src/FypManagement.Application/
COPY src/FypManagement.Infrastructure/FypManagement.Infrastructure.csproj src/FypManagement.Infrastructure/
COPY src/FypManagement.Api/FypManagement.Api.csproj src/FypManagement.Api/
COPY tests/FypManagement.UnitTests/FypManagement.UnitTests.csproj tests/FypManagement.UnitTests/
COPY tests/FypManagement.IntegrationTests/FypManagement.IntegrationTests.csproj tests/FypManagement.IntegrationTests/

RUN dotnet restore src/FypManagement.Api/FypManagement.Api.csproj

COPY src/ src/
RUN dotnet publish src/FypManagement.Api/FypManagement.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

# Install curl for container health checks and ensure non-root writable private upload directory.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /app/private-uploads \
    && chown -R app:app /app/private-uploads

COPY --from=build /app/publish .
USER app

EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=5s --start-period=10s --retries=3 \
  CMD curl -fsS http://127.0.0.1:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "FypManagement.Api.dll"]
