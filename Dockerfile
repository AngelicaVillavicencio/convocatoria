# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiamos csproj para restaurar dependencias con cache
COPY DDDExample.API/DDDExample.API.csproj DDDExample.API/
COPY DDDExample.Application/DDDExample.Application.csproj DDDExample.Application/
COPY DDDExample.Domain/DDDExample.Domain.csproj DDDExample.Domain/
COPY DDDExample.Infrastructure/DDDExample.Infrastructure.csproj DDDExample.Infrastructure/

RUN dotnet restore DDDExample.API/DDDExample.API.csproj

# Copiamos todo el código
COPY . .

WORKDIR /src/DDDExample.API
RUN dotnet build DDDExample.API.csproj -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish DDDExample.API.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "DDDExample.API.dll"]
