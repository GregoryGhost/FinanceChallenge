FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinanceChallenge.Utility.OpenApiSpecFromProto/FinanceChallenge.Utility.OpenApiSpecFromProto.csproj", "FinanceChallenge.Utility.OpenApiSpecFromProto/"]
RUN dotnet restore "FinanceChallenge.Utility.OpenApiSpecFromProto/FinanceChallenge.Utility.OpenApiSpecFromProto.csproj"
COPY . .
WORKDIR "/src/FinanceChallenge.Utility.OpenApiSpecFromProto"
RUN dotnet build "FinanceChallenge.Utility.OpenApiSpecFromProto.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FinanceChallenge.Utility.OpenApiSpecFromProto.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinanceChallenge.Utility.OpenApiSpecFromProto.dll"]
