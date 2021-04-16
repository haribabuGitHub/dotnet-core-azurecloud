#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
ARG ACUserName
ARG ACPassword
WORKDIR /src
COPY ["Services/OrganisationHierarchy/OrganisationHierarchy.API.csproj", "Services/OrganisationHierarchy/"]
COPY nuget.config .
RUN dotnet restore "Services/OrganisationHierarchy/OrganisationHierarchy.API.csproj"
COPY . .
WORKDIR "/src/Services/OrganisationHierarchy"
RUN dotnet build "OrganisationHierarchy.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrganisationHierarchy.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrganisationHierarchy.API.dll"]