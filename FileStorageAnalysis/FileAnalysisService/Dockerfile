# Dockerfile для FileAnalysisService
# Использует .NET 9 (preview) для сборки и запуска
FROM mcr.microsoft.com/dotnet/sdk:9.0-preview AS base
WORKDIR /app
EXPOSE 5002
ENV ASPNETCORE_URLS=http://+:5002
# Устанавливаем postgresql-client для psql
RUN apt-get update && apt-get install -y postgresql-client
# Устанавливаем dotnet-ef для работы с миграциями
RUN dotnet tool install --global dotnet-ef

FROM base AS build
WORKDIR /src
COPY ["FileAnalysisService/FileAnalysisService.csproj", "FileAnalysisService/"]
RUN dotnet restore "FileAnalysisService/FileAnalysisService.csproj"
COPY . .
WORKDIR "/src/FileAnalysisService"
RUN dotnet build "FileAnalysisService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FileAnalysisService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY --from=build /src/FileAnalysisService/Migrations ./Migrations
COPY --from=build /src/FileAnalysisService/entrypoint.sh .
RUN chmod +x entrypoint.sh
ENTRYPOINT ["./entrypoint.sh"] 