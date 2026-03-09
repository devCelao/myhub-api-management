ARG DOTNET_VERSION=9.0
ARG BUILD_CONFIGURATION=Release

######## RUNTIME ########
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

######## BUILD ########
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar .csproj dos Componentes (repo myhub-api-all-components)
COPY myhub-api-all-components/DomainCore/DomainObjects.csproj                         myhub-api-all-components/DomainCore/
COPY myhub-api-all-components/DataTransferObjects/DataTransferObjects.csproj          myhub-api-all-components/DataTransferObjects/
COPY myhub-api-all-components/MessageBus/MessageBus.csproj                            myhub-api-all-components/MessageBus/
COPY myhub-api-all-components/SecurityCore/SecurityCore.csproj                        myhub-api-all-components/SecurityCore/
COPY myhub-api-all-components/MicroserviceCore/MicroserviceCore.csproj                myhub-api-all-components/MicroserviceCore/
COPY myhub-api-all-components/IntegrationHandlers/IntegrationHandlers.csproj          myhub-api-all-components/IntegrationHandlers/

# Copiar .csproj do serviço Management (repo myhub-api-management)
COPY myhub-api-management/ManagementAPI/ManagementAPI.csproj                     myhub-api-management/ManagementAPI/
COPY myhub-api-management/ManagementApplication/ManagementApplication.csproj    myhub-api-management/ManagementApplication/
COPY myhub-api-management/ManagementDomain/ManagementDomain.csproj              myhub-api-management/ManagementDomain/
COPY myhub-api-management/ManagementInfrastructure/ManagementInfrastructure.csproj myhub-api-management/ManagementInfrastructure/

# Restore
RUN dotnet restore myhub-api-management/ManagementAPI/ManagementAPI.csproj

# Copiar todo o código-fonte
COPY myhub-api-all-components/ ./myhub-api-all-components/
COPY myhub-api-management/ ./myhub-api-management/

# Build
WORKDIR /src/myhub-api-management/ManagementAPI
RUN dotnet publish -c ${BUILD_CONFIGURATION} -o /app/publish /p:UseAppHost=false

######## FINAL ########
FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ManagementAPI.dll"]
