#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Claims.UtilitiesAPI/Claims.UtilitiesAPI.csproj", "Claims.UtilitiesAPI/"]
RUN dotnet restore "Claims.UtilitiesAPI/Claims.UtilitiesAPI.csproj"
COPY . .
WORKDIR "/src/Claims.UtilitiesAPI"
RUN dotnet build "Claims.UtilitiesAPI.csproj" -c Debug -o /app/build

FROM build AS publish
RUN dotnet publish "Claims.UtilitiesAPI.csproj" -c Debug -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Claims.UtilitiesAPI.dll"]