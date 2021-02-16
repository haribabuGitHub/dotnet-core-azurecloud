#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Claims.CommonAPI/Claims.CommonAPI.csproj", "Claims.CommonAPI/"]
COPY ["Claims.SettingsAPI/Claims.SettingsAPI.csproj", "Claims.SettingsAPI/"]
COPY ["Claims.ResourceAPI/Claims.ResourceAPI.csproj", "Claims.ResourceAPI/"]
COPY ["Claims.UtilitiesAPI/Claims.UtilitiesAPI.csproj", "Claims.UtilitiesAPI/"]
COPY ["Claims.CodesAPI/Claims.CodesAPI.csproj", "Claims.CodesAPI/"]
COPY ["Claims.OrganisationHierarchyAPI/Claims.OrganisationHierarchyAPI.csproj", "Claims.OrganisationHierarchyAPI/"]
RUN dotnet restore "Claims.CommonAPI/Claims.CommonAPI.csproj"
COPY . .
WORKDIR "/src/Claims.CommonAPI"
RUN dotnet build "Claims.CommonAPI.csproj" -c Debug -o /app/build

FROM build AS publish
RUN dotnet publish "Claims.CommonAPI.csproj" -c Debug -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Claims.CommonAPI.dll"]