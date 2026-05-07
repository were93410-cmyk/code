# syntax=docker/dockerfile:1.6

# ---- build stage --------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution-wide files first to maximise layer caching on dependency restore.
COPY global.json nuget.config Directory.Build.props Directory.Packages.props WebApi.sln ./
COPY src/WebApi.Domain/WebApi.Domain.csproj                       src/WebApi.Domain/
COPY src/WebApi.Application/WebApi.Application.csproj             src/WebApi.Application/
COPY src/WebApi.Infrastructure/WebApi.Infrastructure.csproj       src/WebApi.Infrastructure/
COPY src/WebApi.Api/WebApi.Api.csproj                             src/WebApi.Api/
COPY tests/Directory.Build.props                                  tests/
COPY tests/WebApi.Domain.UnitTests/WebApi.Domain.UnitTests.csproj             tests/WebApi.Domain.UnitTests/
COPY tests/WebApi.Application.UnitTests/WebApi.Application.UnitTests.csproj   tests/WebApi.Application.UnitTests/
COPY tests/WebApi.Api.IntegrationTests/WebApi.Api.IntegrationTests.csproj     tests/WebApi.Api.IntegrationTests/

RUN dotnet restore WebApi.sln

# Copy the rest of the source and publish.
COPY . .
RUN dotnet publish src/WebApi.Api/WebApi.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ---- runtime stage ------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Run as the non-root user provided by the base image.
USER $APP_UID

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

COPY --from=build /app/publish ./

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -qO- http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "WebApi.Api.dll"]
