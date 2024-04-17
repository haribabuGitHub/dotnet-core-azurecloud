FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG NPM_USER
ARG NPM_PASSWORD

WORKDIR /AssureClaimsDev

COPY . .
RUN dotnet restore "scheduler/src/claims.jobs/Claims.Scheduler.csproj"

WORKDIR "./scheduler/src/claims.jobs"
RUN dotnet build "Claims.Scheduler.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Claims.Scheduler.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["assureapi/src/riskmaster", "riskmaster/"]
COPY ["data-exchange-libs/Claims.ImportTool/ImportResources", "ImportResources/"]
COPY ["data-exchange-libs/Claims.ExtractTool/ExtractResources", "ExtractResources/"]
ENTRYPOINT ["dotnet", "Claims.Scheduler.dll"]
