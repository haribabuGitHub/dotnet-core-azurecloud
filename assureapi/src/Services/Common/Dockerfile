#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
ARG NPM_USER
ARG NPM_PASSWORD 
WORKDIR /src
COPY ["src/Services/Common/Common.API.csproj", "Services/Common/"]
COPY ["src/Services/Codes/Codes.API.csproj", "Services/Codes/"]
COPY ["src/Services/Identity/Identity.API.csproj", "Services/Identity/"]
COPY ["src/Services/Utilities/Utilities.API/Utilities.API.csproj", "Services/Utilities/Utilities.API/"]
COPY ["src/Services/Utilities/Utilities.Infrastructure/Utilities.Infrastructure.csproj", "Services/Utilities/Utilities.Infrastructure/"]
COPY ["src/Services/Utilities/Utilities.Application/Utilities.Application.csproj", "Services/Utilities/Utilities.Application/"]
COPY ["src/Services/Search/Search.API.csproj", "Services/Search/"]
COPY ["src/Services/Settings/Settings.API.csproj", "Services/Settings/"]
COPY ["src/Services/Resource/Resource.API.csproj", "Services/Resource/"]
COPY ["src/Services/OrganisationHierarchy/OrganisationHierarchy.API.csproj", "Services/OrganisationHierarchy/"]
COPY ["src/CommonLibs/Claims.Cache/Claims.Cache.csproj", "CommonLibs/Claims.Cache/"]
COPY ["src/CommonLibs/Claims.Common/Claims.Common.csproj", "CommonLibs/Claims.Common/"]
COPY ["src/CommonLibs/Claims.Core/Claims.Core.csproj", "CommonLibs/Claims.Core/"]
COPY ["src/CommonLibs/Claims.CoreLib/Claims.CoreLib.csproj", "CommonLibs/Claims.CoreLib/"]
COPY ["src/CommonLibs/Claims.Models/Claims.Models.csproj", "CommonLibs/Claims.Models/"]
COPY ["src/CommonLibs/Claims.Security/Claims.Security.csproj", "CommonLibs/Claims.Security/"]
COPY src/nuget.config .
RUN dotnet restore "Services/Common/Common.API.csproj"
COPY . ../
WORKDIR "./Services/Common"
RUN dotnet build "Common.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Common.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Common.API.dll"]