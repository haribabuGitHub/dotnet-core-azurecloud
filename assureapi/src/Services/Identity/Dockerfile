#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Services/Identity/Identity.API.csproj", "Services/Identity/"]
COPY ["Core/Claims.Security.Encryption/Claims.Security.Encryption.csproj", "Core/Claims.Security.Encryption/"]
COPY ["Core/Claims.Db/Claims.Db.csproj", "Core/Claims.Db/"]
COPY ["Core/Claims.ExceptionTypes/Claims.ExceptionTypes.csproj", "Core/Claims.ExceptionTypes/"]
COPY ["Core/Claims.Security/Claims.Security.csproj", "Core/Claims.Security/"]
COPY ["Core/Claims.Common/Claims.Common.csproj", "Core/Claims.Common/"]
COPY ["Core/Claims.Common.RMConfigurator/Claims.Common.RMConfigurator.csproj", "Core/Claims.Common.RMConfigurator/"]
COPY ["Core/Claims.Cache/Claims.Cache.csproj", "Core/Claims.Cache/"]
COPY ["Core/Claims.Models/Claims.Models.csproj", "Core/Claims.Models/"]
COPY ["Core/Claims.Common.Globalization/Claims.Common.Globalization.csproj", "Core/Claims.Common.Globalization/"]
COPY ["Core/Claims.Common.TempStorageSolution/Claims.Common.TempStorageSolution.csproj", "Core/Claims.Common.TempStorageSolution/"]
COPY ["Core/Claims.Common.Cache/Claims.Common.Cache.csproj", "Core/Claims.Common.Cache/"]
COPY ["Core/Claims.Security.Authentication/Claims.Security.Authentication.csproj", "Core/Claims.Security.Authentication/"]
COPY ["Core/Claims.Security.RMApp/Claims.Security.RMApp.csproj", "Core/Claims.Security.RMApp/"]
COPY ["Core/Claims.JwtAuthenticator/Claims.JwtAuthenticator.csproj", "Core/Claims.JwtAuthenticator/"]
RUN dotnet restore "Services/Identity/Identity.API.csproj"
COPY . .
WORKDIR "/src/Services/Identity"
RUN dotnet build "Identity.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Identity.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Identity.API.dll"]