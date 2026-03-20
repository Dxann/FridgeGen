# FridgeGen — умный каталог рецептов

Современный веб-сайт: каталог рецептов по выбранным ингредиентам с регистрацией, профилями, подписками и модерацией.

## Стек

- **Backend:** C#, .NET 8, ASP.NET Core Web API, Clean Architecture
- **База данных:** PostgreSQL
- **Кэш:** Redis
- **Frontend:** React 18, TypeScript, Vite
- **Контейнеризация:** Docker, docker-compose

## Запуск через Docker

```bash
# Запуск всех сервисов (PostgreSQL, Redis, API, Frontend)
docker-compose up -d

# API: http://localhost:5000
# Frontend: http://localhost:5173
# Swagger: http://localhost:5000/swagger
```

Учётные данные PostgreSQL по умолчанию: `postgres` / `postgres`.

## Локальная разработка

### Backend

1. Убедитесь, что запущены PostgreSQL и Redis (или поднимите только их через `docker-compose up -d postgres redis`).
2. Переменные окружения (или `appsettings.Development.json`):
   - `ConnectionStrings__DefaultConnection` = `Host=localhost;Database=fridgegen;Username=postgres;Password=postgres`
   - `Redis__ConnectionString` = `localhost:6379`
3. Применение миграций выполняется при старте API.
4. Запуск API:
   ```bash
   cd FridgeGen.API
   dotnet run
   ```
   API по умолчанию: http://localhost:5000 (или порт из launchSettings.json).

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Фронтенд: http://localhost:5173. Прокси на API настроен в `vite.config.ts`.

### Админ-панель

- URL: **/hide/admin**

(Полноценная админ-панель и эндпоинты админки в коде помечены TODO и дорабатываются отдельно.)

## Структура решения

- **FridgeGen.Domain** — сущности и перечисления
- **FridgeGen.Application** — интерфейсы, DTO, CQRS (MediatR), валидация
- **FridgeGen.Infrastructure** — EF Core (PostgreSQL), Redis, Identity, файловое хранилище, сиды
- **FridgeGen.API** — контроллеры, JWT, CORS, middleware
- **frontend** — SPA на React (Vite)

## Иконки

Все иконки и пути к ним описаны в файле **icons.md** в корне репозитория.

## Конфигурация

Основные настройки вынесены в переменные окружения и `appsettings.json`; админские параметры сайта (в т.ч. ссылка на пользовательское соглашение) планируется выносить в админ-панель.
"# FridgeGen" 

## Скриншоты проекта

![Логин](screenshots/login.png)
![Регистрация с кодом на почту](screenshots/register-code.png)
![Главная](screenshots/main.png)
![Настройки](screenshots/settings.png)
![Подписки](screenshots/podpiski.png)
![Добавить рецепт](screenshots/add_receipt1.png)
![Добавить рецепт 2](screenshots/add_receipt2.png)
![Просмотр рецепта](screenshots/receipt1.png)
![Просмотр рецепта 2](screenshots/receipt2.png)
![admin](screenshots/admin1.png)
![admin](screenshots/admin2.png)
![admin](screenshots/admin3.png)
![admin](screenshots/admin4.png)
![admin](screenshots/admin5.png)
![admin](screenshots/admin6.png)
![admin](screenshots/admin6-1.png)
