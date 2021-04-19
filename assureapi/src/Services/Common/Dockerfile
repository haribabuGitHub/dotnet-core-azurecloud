#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
ARG ACUserName
ARG ACPassword
WORKDIR /src
COPY ["Services/Common/Common.API.csproj", "Services/Common/"]
COPY ["Services/Codes/Codes.API.csproj", "Services/Codes/"]
COPY ["Services/Identity/Identity.API.csproj", "Services/Identity/"]
COPY ["Services/Utilities/Utilities.API/Utilities.API.csproj", "Services/Utilities/Utilities.API/"]
COPY ["Services/Utilities/Utilities.Infrastructure/Utilities.Infrastructure.csproj", "Services/Utilities/Utilities.Infrastructure/"]
COPY ["Services/Utilities/Utilities.Application/Utilities.Application.csproj", "Services/Utilities/Utilities.Application/"]
COPY ["Services/Settings/Settings.API.csproj", "Services/Settings/"]
COPY ["Services/Resource/Resource.API.csproj", "Services/Resource/"]
COPY ["Services/OrganisationHierarchy/OrganisationHierarchy.API.csproj", "Services/OrganisationHierarchy/"]
COPY nuget.config .
RUN dotnet restore "Services/Common/Common.API.csproj"
COPY . .
WORKDIR "/src/Services/Common"
RUN dotnet build "Common.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Common.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Common.API.dll"]