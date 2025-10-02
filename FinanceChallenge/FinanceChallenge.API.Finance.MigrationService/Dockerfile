FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinanceChallenge.API.Finance.MigrationService/FinanceChallenge.API.Finance.MigrationService.csproj", "FinanceChallenge.API.Finance.MigrationService/"]
RUN dotnet restore "FinanceChallenge.API.Finance.MigrationService/FinanceChallenge.API.Finance.MigrationService.csproj"
COPY . .
WORKDIR "/src/FinanceChallenge.API.Finance.MigrationService"
RUN dotnet build "FinanceChallenge.API.Finance.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FinanceChallenge.API.Finance.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinanceChallenge.API.Finance.MigrationService.dll"]
