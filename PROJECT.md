# PROJECT.md — FridgeGen / CookGen

FridgeGen (в интерфейсе и письмах используется название CookGen) — это полнофункциональное веб‑приложение для публикации и поиска рецептов с социальной составляющей. Пользователи могут регистрироваться по e‑mail с подтверждением, создавать рецепты (с фото и пошаговыми инструкциями), добавлять рецепты в избранное, лайкать, комментировать и подписываться на авторов. Для администраторов предусмотрена скрытая админ‑панель с модерацией рецептов и управлением справочниками (категории, продукты/ингредиенты, баннеры, уведомления, настройки сайта). Проект ориентирован на сценарий «от холодильника к рецепту»: пользователь выбирает, что есть дома, создаёт рецепт или ищет подходящий, а система помогает структурировать ингредиенты, калорийность и отображение.

Проект реализован как монорепозиторий с серверной частью на .NET 8 и клиентской частью на React + TypeScript. Развёртывание и локальный запуск выполняются через Docker Compose: отдельные контейнеры для API, фронтенда (nginx + статическая сборка), PostgreSQL и Redis.

## Цель проекта

Цель FridgeGen — предоставить удобный сервис для хранения и обмена рецептами, где контент создаётся пользователями и поддерживается модерацией. Пользователь может быстро найти рецепты, оценить их по популярности, сохранить понравившиеся, подписаться на интересных авторов и взаимодействовать через комментарии. Администратор контролирует качество контента, управляет справочниками ингредиентов и внешним видом сайта.

## Как приложение работает в целом

Фронтенд отправляет запросы на API по префиксу `/api`. В Docker‑схеме запросы проксируются nginx‑контейнером `frontend` в контейнер `api`. API реализует REST‑эндпоинты для пользователей и отдельный набор эндпоинтов под админ‑панель (`/api/admin/*`). Данные хранятся в PostgreSQL. Redis используется как вспомогательный сервис (кэш/лимиты) — например, для хранения и ограничения попыток отправки кодов подтверждения e‑mail.

Приложение использует JWT‑аутентификацию. Для обычных пользователей JWT хранится на фронтенде (localStorage) и передаётся в `Authorization: Bearer <token>`. Для админ‑панели есть отдельный вход и отдельный admin JWT (также хранится в localStorage), который проверяется через middleware на запросах к `/api/admin/*`.

Серверная архитектура организована по слоям:

Доменный слой хранит сущности и базовые правила данных. Прикладной слой реализует бизнес‑операции и сценарии в стиле CQRS через MediatR (команды/запросы и их обработчики). Инфраструктурный слой содержит реализацию доступа к данным (EF Core + миграции), сервисы отправки e‑mail, генерацию JWT и файловое хранилище. API слой предоставляет контроллеры, middleware и wiring.

## Основные пользовательские возможности

Регистрация выполняется по e‑mail с подтверждением. Пользователь запрашивает код подтверждения, получает письмо через SMTP, вводит код и завершает регистрацию. После входа пользователь может изменять настройки профиля, загружать аватар и редактировать биографию.

Создание рецепта поддерживает загрузку изображений, пошаговые инструкции и список ингредиентов. Ингредиенты выбираются из справочника продуктов. Если нужного продукта нет, пользователь может предложить новый ингредиент: он сохраняется как предложенный и попадает в модерацию. После одобрения администратор может автоматически создать продукт в справочнике на основании предложенных ингредиентов.

В карточках и деталях рецепта отображается количество порций и опциональная калорийность на порцию. Рецепты можно лайкать и добавлять в избранное. Реализованы комментарии и ответы (треды), лайки на комментарии и сортировка комментариев. В поле ввода комментариев/ответов есть выбор эмодзи, вставка идёт в позицию курсора.

Социальная часть включает подписки на авторов и отдельную страницу «Подписки», где отображается список подписок и лента рецептов от тех, на кого пользователь подписан. На странице профиля доступны модальные окна со списком подписчиков/подписок и поиском по ним.

## Админ‑панель и модерация

Админ‑панель доступна по скрытому маршруту фронтенда и использует отдельную авторизацию. В админке реализованы:

Модерация рецептов: просмотр списка по статусам (ожидает модерации/опубликован/отклонён), просмотр деталей, одобрение/отклонение с причиной, редактирование и удаление. При одобрении рецепта система обрабатывает предложенные ингредиенты: создаёт новые продукты в справочнике или связывает с существующими.

Управление справочниками: категории и продукты (ингредиенты). Продукты можно создавать, редактировать (включая инлайн‑редактирование в списке) и удалять. Если продукт используется в рецептах, удаление блокируется с понятным сообщением.

Управление баннерами/настройками сайта/уведомлениями — отдельные разделы админки, которые меняют внешний вид и контент на главной.

## Технологии и стек

Сервер:

Проект написан на C# (.NET 8) с ASP.NET Core Web API. Доступ к данным реализован через Entity Framework Core с миграциями. Для разделения бизнес‑логики используется MediatR (CQRS). Аутентификация и авторизация выполнены через JWT. Отправка писем реализована через MailKit (SMTP) с поддержкой разных режимов TLS (STARTTLS/SSL‑on‑connect) и fallback по порту.

Хранилище данных:

PostgreSQL используется как основная база данных. Redis используется как вспомогательное хранилище/кэш (например, для подтверждающих кодов и лимитов).

Фронтенд:

Клиент написан на React + TypeScript и собирается Vite. Стили — через CSS файлы и inline‑style в компонентах. Навигация — через react‑router. Взаимодействие с API выполняется через `fetch`, есть небольшой API‑клиент‑обёртка, который корректно обрабатывает non‑JSON ответы и `204 No Content`.

Инфраструктура и запуск:

Docker Compose запускает сервисы `frontend` (nginx со статикой), `api` (.NET приложение), `postgres` и `redis`. В `docker-compose.yml` настроены переменные окружения для строк подключения, CORS и SMTP.

## Хранение файлов и статики

Файлы (например, аватары и картинки рецептов) складываются в директорию uploads. В Docker‑режиме используется volume, примонтированный в контейнер API. API публикует файлы по `/uploads`, а фронтенд проксирует `/uploads` на API через nginx.

## Таблицы базы данных (PostgreSQL): колонки, типы, PK/FK

Схема ниже соответствует актуальному EF Core model snapshot (`FridgeGen.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`). Типы указаны в формате PostgreSQL.

### `Users`
Колонки:
- `Id` uuid
- `UserName` text
- `NormalizedUserName` text
- `Email` text
- `NormalizedEmail` text
- `PasswordHash` text
- `DisplayName` text NULL
- `AvatarUrl` text NULL
- `Bio` text NULL
- `CreatedAt` timestamp with time zone
- `LastLoginAt` timestamp with time zone NULL
- `IsBanned` boolean
- `IsDeleted` boolean

PK:
- `PK_Users (Id)`

FK:
- нет

### `AdminUsers`
Колонки:
- `Id` uuid
- `Login` text
- `PasswordHash` text
- `Permissions` integer
- `CreatedAt` timestamp with time zone

PK:
- `PK_AdminUsers (Id)`
FK:
- нет

### `Categories`
Колонки:
- `Id` uuid
- `Name` text
- `Description` text NULL
- `IconUrl` text NULL
- `DisplayOrder` integer
- `IsCalorieCalculator` boolean

PK:
- `PK_Categories (Id)`
FK:
- нет

### `ProductCategories`
Колонки:
- `Id` uuid
- `Name` text
- `IconUrl` text NULL
- `DisplayOrder` integer

PK:
- `PK_ProductCategories (Id)`
FK:
- нет

### `Products`
Колонки:
- `Id` uuid
- `Name` text
- `Unit` text
- `IconUrl` text NULL
- `ProductCategoryId` uuid NULL
- `DisplayOrder` integer

PK:
- `PK_Products (Id)`
FK:
- `FK_Products_ProductCategories (ProductCategoryId) -> ProductCategories(Id)` (NULL допустим)

### `Recipes`
Колонки:
- `Id` uuid
- `AuthorId` uuid
- `CategoryId` uuid
- `Title` text
- `Description` text
- `DescriptionType` text
- `TextDescription` text NULL
- `CookingTimeMinutes` integer
- `CaloriesPerServing` integer NULL
- `ServingsCount` integer
- `Status` integer
- `RejectionComment` text NULL
- `CreatedAt` timestamp with time zone
- `PublishedAt` timestamp with time zone NULL

PK:
- `PK_Recipes (Id)`
FK:
- `FK_Recipes_Users (AuthorId) -> Users(Id)`
- `FK_Recipes_Categories (CategoryId) -> Categories(Id)`

### `RecipeImages`
Колонки:
- `Id` uuid
- `RecipeId` uuid
- `Url` text
- `OrderIndex` integer

PK:
- `PK_RecipeImages (Id)`
FK:
- `FK_RecipeImages_Recipes (RecipeId) -> Recipes(Id)`

### `RecipeSteps`
Колонки:
- `Id` uuid
- `RecipeId` uuid
- `OrderIndex` integer
- `Description` text
- `ImageUrl` text NULL

PK:
- `PK_RecipeSteps (Id)`
FK:
- `FK_RecipeSteps_Recipes (RecipeId) -> Recipes(Id)`

### `RecipeIngredients`
Колонки:
- `Id` uuid
- `RecipeId` uuid
- `ProductId` uuid NULL
- `Amount` text
- `OrderIndex` integer
- `ProposedName` text NULL
- `ProposedUnit` text NULL

PK:
- `PK_RecipeIngredients (Id)`
FK:
- `FK_RecipeIngredients_Recipes (RecipeId) -> Recipes(Id)`
- `FK_RecipeIngredients_Products (ProductId) -> Products(Id)` (NULL допустим для предложенных ингредиентов)

### `RecipeProducts`
Колонки:
- `RecipeId` uuid
- `ProductId` uuid

PK:
- `PK_RecipeProducts (RecipeId, ProductId)`
FK:
- `FK_RecipeProducts_Recipes (RecipeId) -> Recipes(Id)`
- `FK_RecipeProducts_Products (ProductId) -> Products(Id)`

### `RecipeLikes`
Колонки:
- `RecipeId` uuid
- `UserId` uuid

PK:
- `PK_RecipeLikes (RecipeId, UserId)`
FK:
- `FK_RecipeLikes_Recipes (RecipeId) -> Recipes(Id)`
- `FK_RecipeLikes_Users (UserId) -> Users(Id)`

### `FavoriteRecipes`
Колонки:
- `RecipeId` uuid
- `UserId` uuid
- `AddedAt` timestamp with time zone

PK:
- `PK_FavoriteRecipes (RecipeId, UserId)`
FK:
- `FK_FavoriteRecipes_Recipes (RecipeId) -> Recipes(Id)`
- `FK_FavoriteRecipes_Users (UserId) -> Users(Id)`

### `RecipeViews`
Колонки:
- `Id` uuid
- `RecipeId` uuid
- `UserId` uuid NULL
- `ViewedAt` timestamp with time zone

PK:
- `PK_RecipeViews (Id)`
FK:
- `FK_RecipeViews_Recipes (RecipeId) -> Recipes(Id)`

### `RecipeComments`
Колонки:
- `Id` uuid
- `RecipeId` uuid
- `UserId` uuid
- `ParentCommentId` uuid NULL
- `Text` character varying(1500)
- `CreatedAt` timestamp with time zone

PK:
- `PK_RecipeComments (Id)`
FK:
- `FK_RecipeComments_Recipes (RecipeId) -> Recipes(Id)`
- `FK_RecipeComments_Users (UserId) -> Users(Id)`
- `FK_RecipeComments_RecipeComments (ParentCommentId) -> RecipeComments(Id)` (NULL допустим)

### `RecipeCommentLikes`
Колонки:
- `CommentId` uuid
- `UserId` uuid
- `CreatedAt` timestamp with time zone

PK:
- `PK_RecipeCommentLikes (CommentId, UserId)`
FK:
- `FK_RecipeCommentLikes_RecipeComments (CommentId) -> RecipeComments(Id)`
- `FK_RecipeCommentLikes_Users (UserId) -> Users(Id)`

### `Subscriptions`
Колонки:
- `SubscriberId` uuid
- `FollowingId` uuid
- `SubscribedAt` timestamp with time zone

PK:
- `PK_Subscriptions (SubscriberId, FollowingId)`
FK:
- `FK_Subscriptions_Users (SubscriberId) -> Users(Id)`
- `FK_Subscriptions_Users (FollowingId) -> Users(Id)`

### `Notifications`
Колонки:
- `Id` uuid
- `UserId` uuid
- `Type` integer
- `Title` text
- `Message` text NULL
- `RelatedRecipeId` uuid NULL
- `RelatedUserId` uuid NULL
- `IsRead` boolean
- `CreatedAt` timestamp with time zone

PK:
- `PK_Notifications (Id)`
FK:
- `FK_Notifications_Users (UserId) -> Users(Id)`

### `Banners`
Колонки:
- `Id` uuid
- `Title` text
- `ImageUrl` text
- `RedirectUrl` text
- `DisplayOrder` integer
- `IsActive` boolean
- `StartDate` timestamp with time zone NULL
- `EndDate` timestamp with time zone NULL
- `CreatedAt` timestamp with time zone
- `UpdatedAt` timestamp with time zone

PK:
- `PK_Banners (Id)`
FK:
- нет

### `SiteSettings`
Колонки:
- `Key` text
- `Value` text
- `UpdatedAt` timestamp with time zone

PK:
- `PK_SiteSettings (Key)`
FK:
- нет

## Структура репозитория

Ниже описана структура проекта (без служебных директорий IDE и временных каталогов).

### Корень репозитория

- `FridgeGen.sln` — solution файл.
- `docker-compose.yml` — запуск всех сервисов (API, frontend, postgres, redis) и переменные окружения.
- `README.md` — базовая документация.
- `add_ingredients.sql` — вспомогательный SQL‑скрипт.
- `icons.md` — заметки/артефакты по иконкам.
- `test-logo.svg` — тестовый файл.

### Backend (.NET)

#### `FridgeGen.Domain/`

Содержит доменные сущности и перечисления.

- `Entities/`
  - `User.cs` — пользователь (профиль, аватар и т.п.).
  - `AdminUser.cs` — модель админ‑пользователя и enum `AdminPermission`.
  - `Recipe.cs` — рецепт (в т.ч. `CaloriesPerServing`, `ServingsCount`).
  - `RecipeIngredient.cs` — ингредиенты рецепта, включая поддержку предложенных ингредиентов.
  - `RecipeStep.cs`, `RecipeImage.cs` — шаги и изображения.
  - `RecipeComment.cs`, `RecipeCommentLike.cs` — комментарии и лайки.
  - `RecipeLike.cs`, `FavoriteRecipe.cs`, `RecipeView.cs` — лайки, избранное, просмотры.
  - `Product.cs`, `Category.cs`, `ProductCategory.cs` — справочники.
  - `Subscription.cs` — подписки.
  - `Notification.cs` — уведомления.
  - `Banner.cs` — баннеры.
  - `SiteSetting.cs` — настройки сайта.

#### `FridgeGen.Application/`

Прикладной слой. Здесь сосредоточены команды и запросы (CQRS) и DTO.

- `DependencyInjection.cs` — регистрация Application‑слоя.
- `Common/` — общие типы, Result‑модели и интерфейсы.
- `DTOs/` — DTO для выдачи рецептов/профилей/карточек.
- `Auth/` — сценарии пользовательской аутентификации.
- `Profiles/` — запросы профиля и «мои рецепты».
- `Recipes/`
  - `Commands/CreateRecipe/` — создание рецепта (включая предложенные ингредиенты).
  - `Queries/GetRecipeById/` — детали рецепта.
- `Products/` — команды/запросы по продуктам (создание/обновление/удаление).
- `Categories/`, `Banners/`, `SiteSettings/`, `Notifications/` — прочие домены.
- `Admin/` — админские сценарии (авторизация админа, модерация рецептов, управление справочниками).

#### `FridgeGen.Infrastructure/`

Инфраструктурные реализации.

- `DependencyInjection.cs` — регистрация инфраструктуры.
- `Data/` — контекст БД, конфигурации, сиды при необходимости.
- `Migrations/` — EF Core миграции.
- `Identity/` — JWT сервис, identity‑логика.
- `Services/`
  - `EmailService.cs` — отправка писем (MailKit), поддержка SMTP режимов и fallback портов.
  - `ConfirmationCodeService.cs` — генерация/кэширование кодов подтверждения.
- `FileStorage/` — хранение файлов (аватары/изображения).
- `Caching/` — кэш (Redis/Memory).

#### `FridgeGen.API/`

Веб‑API слой: контроллеры, middleware, авторизация, wiring.

- `Program.cs` — конфигурация приложения, middleware pipeline, CORS, JWT, статические файлы `/uploads`.
- `Controllers/` — REST API.
  - `AuthController.cs` — регистрация/логин пользователя.
  - `ConfirmationController.cs` — отправка/проверка кодов подтверждения e‑mail.
  - `ProfilesController.cs` — профили, подписки, аватар.
  - `RecipesController.cs` — рецепты (публичная часть).
  - `RecipeCommentsController.cs` — комментарии.
  - `SubscriptionsController.cs` — лента подписок.
  - `AdminAuthController.cs` — вход/выход админа.
  - `AdminRecipesController.cs` — модерация/удаление/редактирование рецептов.
  - `AdminProductsController.cs` — админ‑управление продуктами.
  - `AdminCategoriesController.cs`, `AdminBannersController.cs`, `AdminSettingsController.cs`, `AdminUsersController.cs`, `AdminDashboardController.cs`, `AdminNotificationsController.cs`.
- `Middleware/`
  - `AdminAuthMiddleware.cs` — извлечение admin claims из admin JWT.
  - `JwtUserIdMiddleware.cs` — извлечение userId из пользовательского JWT.
  - `MaintenanceModeMiddleware.cs` — режим обслуживания.
- `Attributes/`
  - `AdminAuthorizeAttribute.cs` — проверка прав админа.
- `Authorization/` — policy/requirement для админки.

### Frontend (React)

#### `frontend/`

- `package.json`, `package-lock.json` — зависимости.
- `vite.config.ts`, `tsconfig*.json` — сборка и конфигурация TypeScript.
- `Dockerfile` — сборка фронтенда.
- `nginx.conf` — nginx конфиг, прокси `/api` и `/uploads` на API.
- `public/` — публичные ассеты.
- `src/` — исходный код.
  - `main.tsx` — точка входа.
  - `App.tsx` — роутинг и основные layout.
  - `api/client.ts` — небольшой клиент для запросов.
  - `hooks/`
    - `useAuth.tsx` — пользовательская авторизация.
    - `useAdminAuth.ts` — авторизация админа.
    - `useSiteSettings.ts` — получение настроек сайта.
  - `components/`
    - `Header.tsx` — шапка сайта.
    - `Layout.tsx`, `AdminLayout.tsx` — каркасы страниц.
    - `RecipeGrid.tsx`, `RecipeCard3D.tsx`, `RecipeCard.tsx` — отображение рецептов.
    - `AddRecipeForm.tsx` — создание рецепта (ингредиенты, предложенные ингредиенты, калории/порции).
    - `ConfirmationCodeInput.tsx` — ввод кода подтверждения.
    - `FilterPanel.tsx` — фильтры/сортировка.
    - `BannerSlider.tsx`, `VerticalBannerSlider.tsx` — баннеры.
    - `SiteLogo.tsx`, `SiteSettingsProvider.tsx` — логотип/настройки.
  - `pages/`
    - `HomePage.tsx` — главная (лента, фильтры).
    - `RecipePage.tsx` — детали рецепта (лайки/избранное/комментарии/эмодзи).
    - `AddRecipePage.tsx` — страница создания.
    - `ProfilePage.tsx` — профиль (модалки подписчиков/подписок).
    - `SubscriptionsPage.tsx` — подписки и лента.
    - `FavoritesPage.tsx` — избранное.
    - `LoginPage.tsx`, `RegisterPage.tsx`, `RegistrationPage.tsx`, `PasswordResetPage.tsx` — аутентификация.
    - `SettingsPage.tsx` — настройки профиля (аватар).
    - Админ‑страницы: `AdminLoginPage.tsx`, `AdminDashboardPage.tsx`, `AdminRecipesPage.tsx`, `AdminRecipeDetailsPage.tsx`, `AdminRecipeEditPage.tsx`, `AdminProductsPage.tsx`, `AdminCategoriesPage.tsx`, `AdminBannersPage.tsx`, `AdminUsersPage.tsx`, `AdminSettingsPage.tsx`, `AdminNotificationsPage.tsx`.

## Примечания для передачи описания в другие модели

Проект представляет собой типичный full‑stack сервис с чётким разделением на API и SPA. Если нужно быстро понять «где что лежит»: бизнес‑логика и правила — в `FridgeGen.Application` и `FridgeGen.Domain`, инфраструктура БД/почты/токенов — в `FridgeGen.Infrastructure`, HTTP‑эндпоинты и middleware — в `FridgeGen.API`, клиентские экраны и компоненты — в `frontend/src/pages` и `frontend/src/components`. Запуск локально выполняется через `docker-compose.yml`.
