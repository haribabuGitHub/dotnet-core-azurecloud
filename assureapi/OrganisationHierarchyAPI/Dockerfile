#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["OrganisationHierarchyAPI/Claims.OrganisationHierarchyAPI.csproj", "OrganisationHierarchyAPI/"]
COPY ["Claims.Common/Claims.Common.csproj", "Claims.Common/"]
COPY ["Claims.ExceptionTypes/Claims.ExceptionTypes.csproj", "Claims.ExceptionTypes/"]
COPY ["Claims.Db/Claims.Db.csproj", "Claims.Db/"]
COPY ["Claims.Security.Encryption/Claims.Security.Encryption.csproj", "Claims.Security.Encryption/"]
COPY ["Claims.Common.RMConfigurator/Claims.Common.RMConfigurator.csproj", "Claims.Common.RMConfigurator/"]
COPY ["Claims.Cache/Claims.Cache.csproj", "Claims.Cache/"]
COPY ["Claims.Model/Claims.Model.csproj", "Claims.Model/"]
COPY ["Claims.Common.Globalization/Claims.Common.Globalization.csproj", "Claims.Common.Globalization/"]
COPY ["Claims.Common.TempStorageSolution/Claims.Common.TempStorageSolution.csproj", "Claims.Common.TempStorageSolution/"]
COPY ["Claims.Models/Claims.Models.csproj", "Claims.Models/"]
COPY ["Claims.JwtAuthenticator/Claims.JwtAuthenticator.csproj", "Claims.JwtAuthenticator/"]
COPY ["Claims.Security/Claims.Security.csproj", "Claims.Security/"]
COPY ["Claims.Common.Cache/Claims.Common.Cache.csproj", "Claims.Common.Cache/"]
COPY ["Claims.Settings/Claims.Settings.csproj", "Claims.Settings/"]
RUN dotnet restore "OrganisationHierarchyAPI/Claims.OrganisationHierarchyAPI.csproj"
COPY . .
WORKDIR "/src/OrganisationHierarchyAPI"
RUN dotnet build "Claims.OrganisationHierarchyAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Claims.OrganisationHierarchyAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Claims.OrganisationHierarchyAPI.dll"]