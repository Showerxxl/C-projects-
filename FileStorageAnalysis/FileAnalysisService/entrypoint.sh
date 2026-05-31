#!/bin/bash

# Ждем, пока база данных будет готова
until PGPASSWORD=postgres psql -h db -U postgres -d fileanalysis -c '\q'; do
  echo "Postgres is unavailable - sleeping"
  sleep 1
done

echo "Postgres is up - executing command"

# Запускаем приложение
dotnet FileAnalysisService.dll 