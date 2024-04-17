#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG NPM_USER
ARG NPM_PASSWORD

WORKDIR /AssureClaimsDev
COPY ["assureapi/src/Services/RiskmasterCoreAPI/ElasticSearchAPI.csproj", "assureapi/src/Services/RiskmasterCoreAPI/"]

COPY . .
RUN dotnet restore "assureapi/src/Services/RiskmasterCoreAPI/ElasticSearchAPI.csproj"

WORKDIR "./assureapi/src/Services/RiskmasterCoreAPI"
RUN dotnet build "ElasticSearchAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ElasticSearchAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["assureapi/src/riskmaster", "riskmaster/"]
ENTRYPOINT ["dotnet", "ElasticSearchAPI.dll"]