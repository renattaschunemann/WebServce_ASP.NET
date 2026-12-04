# ==============================================================================
# ESTÁGIO 1: Build e Testes da Solução ASP.NET Core 8 (SDK 8.0)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia os arquivos de projeto e solução para restaurar dependências em cache
COPY ["global.json", "./"]
COPY ["EcoTrack.Esg.sln", "./"]
COPY ["EcoTrack.Esg.Api/EcoTrack.Esg.Api.csproj", "EcoTrack.Esg.Api/"]
COPY ["EcoTrack.Esg.Tests/EcoTrack.Esg.Tests.csproj", "EcoTrack.Esg.Tests/"]
RUN dotnet restore "EcoTrack.Esg.sln"

# Copia o código-fonte completo e compila em modo Release
COPY . .
WORKDIR "/src/EcoTrack.Esg.Api"
RUN dotnet publish "EcoTrack.Esg.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ==============================================================================
# ESTÁGIO 2: Imagem final leve de produção com ASP.NET Core Runtime 8.0
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Development \
    DatabaseProvider=Oracle

EXPOSE 8080

ENTRYPOINT ["dotnet", "EcoTrack.Esg.Api.dll"]

