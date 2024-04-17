#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG NPM_USER
ARG NPM_PASSWORD

WORKDIR /AssureClaimsDev
COPY ["assureapi/src/Services/DataAnalytics/DataAnalytics.API/DataAnalytics.API.csproj", "assureapi/src/Services/DataAnalytics/DataAnalytics.API/"]
COPY ["common-libs/Claims.Cache/Claims.Cache.csproj", "common-libs/Claims.Cache/"]
COPY ["common-libs/Claims.Common/Claims.Common.csproj", "common-libs/Claims.Common/"]
COPY ["common-libs/Claims.Core/Claims.Core.csproj", "common-libs/Claims.Core/"]
COPY ["common-libs/Claims.CoreLib/Claims.CoreLib.csproj", "common-libs/Claims.CoreLib/"]
COPY ["common-libs/Claims.Models/Claims.Models.csproj", "common-libs/Claims.Models/"]
COPY ["common-libs/Claims.Security/Claims.Security.csproj", "common-libs/Claims.Security/"]
COPY ["assureapi/src/nuget.config", "assureapi/src/"]

COPY . .
RUN dotnet restore "assureapi/src/Services/DataAnalytics/DataAnalytics.API/DataAnalytics.API.csproj"

WORKDIR "./assureapi/src/Services/DataAnalytics/DataAnalytics.API"
RUN dotnet build "DataAnalytics.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DataAnalytics.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["assureapi/src/riskmaster", "riskmaster/"]
ENTRYPOINT ["dotnet", "DataAnalytics.API.dll"]
