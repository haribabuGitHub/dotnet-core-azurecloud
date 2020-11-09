#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Claims.CommonAPI/Claims.CommonAPI.csproj", "Claims.CommonAPI/"]
COPY ["Claims.UtilitiesAPI/Claims.UtilitiesAPI.csproj", "Claims.UtilitiesAPI/"]
COPY ["Claims.Common/Claims.Common.csproj", "Claims.Common/"]
COPY ["Claims.ExceptionTypes/Claims.ExceptionTypes.csproj", "Claims.ExceptionTypes/"]
COPY ["Claims.Db/Claims.Db.csproj", "Claims.Db/"]
COPY ["Claims.Security.Encryption/Claims.Security.Encryption.csproj", "Claims.Security.Encryption/"]
COPY ["Claims.Common.RMConfigurator/Claims.Common.RMConfigurator.csproj", "Claims.Common.RMConfigurator/"]
COPY ["Claims.Cache/Claims.Cache.csproj", "Claims.Cache/"]
COPY ["Claims.Models/Claims.Models.csproj", "Claims.Models/"]
COPY ["Claims.Common.Globalization/Claims.Common.Globalization.csproj", "Claims.Common.Globalization/"]
COPY ["Claims.Common.TempStorageSolution/Claims.Common.TempStorageSolution.csproj", "Claims.Common.TempStorageSolution/"]
COPY ["BusinessAdaptorLayer/Claims.BusinessAdaptor.RMUtilities/Claims.BusinessAdaptor.RMUtilities.csproj", "BusinessAdaptorLayer/Claims.BusinessAdaptor.RMUtilities/"]
COPY ["ApplicationLayer/RMUtilities/Claims.Application.RMUtilities.csproj", "ApplicationLayer/RMUtilities/"]
COPY ["Claims.Common.Financials/Claims.Common.Financials.csproj", "Claims.Common.Financials/"]
COPY ["Claims.Common.Cache/Claims.Common.Cache.csproj", "Claims.Common.Cache/"]
COPY ["Claims.Settings/Claims.Settings.csproj", "Claims.Settings/"]
COPY ["ApplicationLayer/Claims.Application.AdminTracking/Claims.Application.AdminTracking.csproj", "ApplicationLayer/Claims.Application.AdminTracking/"]
COPY ["Claims.Security/Claims.Security.csproj", "Claims.Security/"]
COPY ["ApplicationLayer/Claims.Application.FileStorage/Claims.Application.FileStorage.csproj", "ApplicationLayer/Claims.Application.FileStorage/"]
COPY ["ApplicationLayer/PolicySystemInterface/Claims.Application.PolicySystemInterface.csproj", "ApplicationLayer/PolicySystemInterface/"]
COPY ["ApplicationLayer/Claims.Application.SecurityManagement/Claims.Application.SecurityManagement.csproj", "ApplicationLayer/Claims.Application.SecurityManagement/"]
COPY ["BusinessAdaptorLayer/Claims.BusinessAdaptor.Common/Claims.BusinessAdaptor.Common.csproj", "BusinessAdaptorLayer/Claims.BusinessAdaptor.Common/"]
COPY ["Claims.JwtAuthenticator/Claims.JwtAuthenticator.csproj", "Claims.JwtAuthenticator/"]
COPY ["Claims.CodesAPI/Claims.CodesAPI.csproj", "Claims.CodesAPI/"]
COPY ["Claims.Application.CodeList/Claims.Application.CodeList.csproj", "Claims.Application.CodeList/"]
COPY ["Claims.ResourceAPI/Claims.ResourceAPI.csproj", "Claims.ResourceAPI/"]
COPY ["organisationhierarchyapi/Claims.OrganisationHierarchyAPI.csproj", "organisationhierarchyapi/"]
RUN dotnet restore "Claims.CommonAPI/Claims.CommonAPI.csproj"
COPY . .
WORKDIR "/src/Claims.CommonAPI"
RUN dotnet build "Claims.CommonAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Claims.CommonAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Claims.CommonAPI.dll"]