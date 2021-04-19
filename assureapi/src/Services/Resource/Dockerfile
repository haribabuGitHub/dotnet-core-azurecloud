#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
ARG ACUserName
ARG ACPassword
WORKDIR /src
COPY ["Services/Resource/Resource.API.csproj", "Services/Resource/"]
COPY nuget.config .
RUN dotnet restore "Services/Resource/Resource.API.csproj"
COPY . .
WORKDIR "/src/Services/Resource"
RUN dotnet build "Resource.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Resource.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Resource.API.dll"]