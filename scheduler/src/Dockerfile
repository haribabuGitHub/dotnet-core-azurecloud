FROM mcr.microsoft.com/dotnet/runtime:7.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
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
COPY ["data-exchange-1ibs/Claims.ImportTool/ImportResources", "data-exchange-libs/Claims.ImportTool/"]
COPY ["data-exchange-1ibs/Claims.ExtractTool/ExtractResources", "data-exchange-1ibs/Claims.ExtractTool/"]
ENTRYPOINT ["dotnet", "Claims.Scheduler.dll"]
