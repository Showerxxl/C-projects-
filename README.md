# C# / .NET projects

Курсовые проекты по дисциплине «Конструирование программного обеспечения» (ВШЭ, ФКН).

## FinancialAccounting
Консольный модуль учёта личных финансов на C# / .NET 9. Счета, категории, операции, аналитика доходов/расходов. Реализованы принципы SOLID и GRASP, паттерны GoF: Command, Decorator, Visitor (экспорт в JSON / CSV / YAML), Proxy (кэширующий репозиторий), Facade, DI-контейнер.

## FileStorageAnalysis
Микросервисная система хранения и анализа файлов: три ASP.NET Core сервиса (FileStoringService, FileAnalysisService, ApiGateway) поверх PostgreSQL, развёрнутые через Docker Compose. Поддерживает загрузку/скачивание файлов, анализ и сравнение содержимого, генерацию облака слов. Миграции EF Core применяются автоматически при старте.

```
docker-compose up --build
```

## Marketplace
Распределённая система оформления и оплаты заказов: OrdersService + PaymentsService + ApiGateway на ASP.NET Core. У каждого сервиса своя PostgreSQL-БД и миграции EF Core. Асинхронное межсервисное взаимодействие через брокер сообщений с реализацией паттерна Outbox для гарантированной доставки. Полностью контейнеризован.
