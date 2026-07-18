# Multi-stage build for the Media Lookup API (deploys to the Linux VPS — §6).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first for better layer caching.
COPY global.json Directory.Build.props MediaLookup.sln ./
COPY src/MediaLookup.Domain/MediaLookup.Domain.csproj src/MediaLookup.Domain/
COPY src/MediaLookup.Infrastructure/MediaLookup.Infrastructure.csproj src/MediaLookup.Infrastructure/
COPY src/MediaLookup.Api/MediaLookup.Api.csproj src/MediaLookup.Api/
COPY tests/MediaLookup.Tests/MediaLookup.Tests.csproj tests/MediaLookup.Tests/
RUN dotnet restore src/MediaLookup.Api/MediaLookup.Api.csproj

# Copy the rest and publish.
COPY . .
RUN dotnet publish src/MediaLookup.Api/MediaLookup.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MediaLookup.Api.dll"]
