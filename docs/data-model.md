# Модель данных — ЛР2

## Словарь проекта

| Термин курса | Термин проекта | C# | PostgreSQL |
|---|---|---|---|
| Ticket | Заявка на техосмотр | `Ticket` | `tickets` |
| Site | Вид осмотра | `InspectionType` | `inspection_types` |
| User | Учётная запись принимающего или технического эксперта | `User` | `users` |

Связь с видом осмотра называется `inspectionTypeId` в JSON, `InspectionTypeId` в C# и `inspection_type_id` в SQL.

Коды ролей и статусов служат первичными ключами справочников `roles` и `statuses`. Поля `users.role` и `tickets.status` ссылаются на эти коды. Названия хранятся в поле `name` каждого справочника.

## ER-диаграмма

```mermaid
erDiagram
    INSPECTION_TYPES ||--o{ TICKETS : "определяет вид осмотра"
    USERS ||--o{ TICKETS : "создаёт"
    USERS |o--o{ TICKETS : "назначен исполнителем"

    ROLES ||--o{ USERS : "role"
    ROLES {
        string code PK
        string name
    }

    STATUSES ||--o{ TICKETS : "status"
    STATUSES {
        string code PK
        string name
    }

    INSPECTION_TYPES {
        int id PK
        string name
    }

    USERS {
        int id PK
        string login UK
        string role FK
        string password_hash "NULL до настройки входа"
    }

    TICKETS {
        int id PK
        string number UK
        string title
        string description
        string status FK
        int inspection_type_id FK
        int created_by_user_id FK
        int assignee_user_id FK "NULL до назначения"
        datetime created_at
    }
```

- Один вид осмотра может использоваться в нескольких заявках. Каждая заявка ссылается на один вид.
- Один пользователь может создать несколько заявок. У каждой заявки один создатель.
- Один технический эксперт может быть назначен на несколько заявок. У каждой заявки ноль или один назначенный эксперт. Сразу после создания исполнитель отсутствует.

## Поля заявки

| PostgreSQL | C# | JSON | Тип и ограничения |
|---|---|---|---|
| `id` | `Id` | `id` | `integer`, PK. Назначается при создании, используется в пути API. |
| `number` | `Number` | `number` | `varchar(32)`, обязательный и уникальный. Номер для отображения и поиска, формируется сервером. |
| `title` | `Title` | `title` | `varchar(80)`, обязательный. 5–80 символов после удаления крайних пробелов. |
| `description` | `Description` | `description` | `varchar(500)`, обязательный. 10–500 символов. |
| `status` | `Status` | `status` | `varchar(32)`, обязательный. Ограничение на `New`, `InProgress`, `Closed`, `Cancelled`. Начальное значение — `New`. |
| `inspection_type_id` | `InspectionTypeId` | `inspectionTypeId` | `integer`, обязательный FK на `inspection_types.id`. Положительный идентификатор существующего вида. |
| `created_by_user_id` | `CreatedByUserId` | `createdByUserId` | `integer`, обязательный FK на `users.id`. Создателя определяет сервер. |
| `assignee_user_id` | `AssigneeUserId` | `assigneeUserId` | `integer`, допускает `NULL`, FK на `users.id`. При назначении сервер проверяет роль эксперта. |
| `created_at` | `CreatedAt` | `createdAt` | `timestamptz`, обязательный. Сервер фиксирует время создания заявки. |

## Поля справочника и пользователя

| Таблица | Поле | Тип и ограничения |
|---|---|---|
| `inspection_types` | `id` | `integer`, PK. |
| `inspection_types` | `name` | `varchar(128)`, обязательное название вида осмотра. |
| `users` | `id` | `integer`, PK. |
| `users` | `login` | `varchar(128)`, обязательный и уникальный логин. |
| `users` | `role` | `varchar(32)`, обязательный код роли: `Receiver` — принимающий, `Expert` — технический эксперт. |
| `users` | `password_hash` | `text`, допускает `NULL` до настройки входа. Хэш создаёт ASP.NET Identity. |

Гость определяется отсутствием аутентификации. Миграция ЛР11 [`AddPasswordHash`](../backend/Migrations/20261213092607_AddPasswordHash.cs) добавила `users.password_hash` с сохранением существующих учётных записей. Вход доступен после настройки хэша учётной записи. Хэш не входит в ответы API.

## Проверка 3НФ

Название вида осмотра хранится один раз в `inspection_types.name`. В `tickets` хранится внешний ключ `inspection_type_id`. При переименовании вида меняется одна строка справочника. Логин и роль сотрудника зависят от ключа `users.id` и хранятся только в `users`. Если интерфейсу нужны название вида и логин эксперта, API получает их при чтении связанных строк. Остальные поля заявки описывают саму заявку и зависят от её ключа.

Модель фиксирует четыре допустимых значения статуса. В проверяемом сценарии отдельно задаётся переход `New` → `InProgress`. Порядок закрытия и отмены остаётся открытым согласно [ЛР1](lab-01-requirements.md#роли).
