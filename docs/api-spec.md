# Спецификация API - АС «Цветочный магазин»

## 1. Общие сведения об API

| Параметр | Значение |
|---|---|
| Наименование системы | АС «Цветочный магазин» |
| Базовый URL / Формат | `/api`; `application/json` (ошибка - `application/problem+json`) |
| Схема авторизации | JWT Bearer (заголовок `Authorization: Bearer <token>`) |
| Роли пользователей | Admin, Manager, Florist, Courier |
| Обоснование исключений | Журнал действий (`action_history`) - только GET, т.к. журнал не изменяется и не удаляется. Для `bouquet` и `order` CRUD полный. Для `order_item` отдельные операции не выделяются, позиции создаются вместе с заказом. |

## 2. Реестр эндпоинтов API

| No | Группа | Метод | URL | Назначение | Роль | Коды |
|---|---|---|---|---|---|---|
| 1 | Auth | POST | `/api/auth/register` | Регистрация сотрудника | Все | 201, 400, 409 |
| 2 | Auth | POST | `/api/auth/login` | Вход и выдача JWT | Все | 200, 401, 403 |
| 3 | CRUD | GET | `/api/orders` | Список заказов | Manager, Admin | 200, 401 |
| 4 | CRUD | GET | `/api/orders/{id}` | Заказ по ID | Manager, Admin | 200, 404 |
| 5 | CRUD | POST | `/api/orders` | Создание заказа | Manager, Admin | 201, 400, 409 |
| 6 | CRUD | PUT | `/api/orders/{id}` | Обновление заказа | Manager, Admin | 200, 400, 404 |
| 7 | CRUD | DELETE | `/api/orders/{id}` | Удаление заказа | Admin | 204, 404, 409 |
| 8 | Бизнес | POST | `/api/orders/{id}/check-stock` | Проверка наличия цветов | Manager | 200, 400, 409 |
| 9 | Бизнес | POST | `/api/orders/{id}/assign-florist` | Передача заказа флористу | Manager | 200, 404, 409 |
| 10 | Бизнес | POST | `/api/orders/{id}/assemble` | Сборка букета | Florist | 200, 404, 409 |
| 11 | Бизнес | POST | `/api/orders/{id}/assign-courier` | Передача заказа курьеру | Florist | 200, 404, 409 |
| 12 | Бизнес | POST | `/api/orders/{id}/complete` | Заказ доставлен, статус «Выполнен» | Courier | 200, 404, 409 |
| 13 | CRUD | GET | `/api/products` | Список товаров (search, page, pageSize, category) | Manager, Admin | 200, 401 |
| 14 | CRUD | GET | `/api/products/{id}` | Товар по ID | Manager, Admin | 200, 404 |
| 15 | CRUD | POST | `/api/products` | Создание товара | Admin | 201, 400, 409 |
| 16 | CRUD | PUT | `/api/products/{id}` | Обновление товара | Admin | 200, 400, 404 |
| 17 | CRUD | DELETE | `/api/products/{id}` | Удаление товара | Admin | 204, 404, 409 |
| 18 | CRUD | GET | `/api/bouquets` | Список букетов (search, page, pageSize) | Manager, Admin | 200, 401 |
| 19 | CRUD | GET | `/api/bouquets/{id}` | Букет по ID (с composition) | Manager, Admin | 200, 404 |
| 20 | CRUD | POST | `/api/bouquets` | Создание букета | Admin | 201, 400, 409 |
| 21 | CRUD | PUT | `/api/bouquets/{id}` | Обновление букета | Admin | 200, 400, 404 |
| 22 | CRUD | DELETE | `/api/bouquets/{id}` | Удаление букета | Admin | 204, 404, 409 |
| 23 | CRUD | GET | `/api/clients` | Список клиентов (search по ФИО/телефону, page, pageSize) | Manager, Admin | 200, 401 |
| 24 | CRUD | GET | `/api/clients/{id}` | Клиент по ID | Manager, Admin | 200, 404 |
| 25 | CRUD | POST | `/api/clients` | Создание клиента | Manager, Admin | 201, 400, 409 |
| 26 | CRUD | PUT | `/api/clients/{id}` | Обновление клиента | Manager, Admin | 200, 400, 404 |
| 27 | CRUD | DELETE | `/api/clients/{id}` | Удаление клиента | Admin | 204, 404, 409 |
| 28 | CRUD | GET | `/api/employees` | Список сотрудников (search, page, pageSize, role) | Admin | 200, 401 |
| 29 | CRUD | GET | `/api/employees/{id}` | Сотрудник по ID | Admin | 200, 404 |
| 30 | CRUD | POST | `/api/employees` | Создание сотрудника | Admin | 201, 400, 409 |
| 31 | CRUD | PUT | `/api/employees/{id}` | Обновление сотрудника | Admin | 200, 400, 404 |
| 32 | CRUD | DELETE | `/api/employees/{id}` | Удаление сотрудника | Admin | 204, 404, 409 |
| 33 | Журнал | GET | `/api/action-logs` | Просмотр журнала действий (только чтение) | Admin | 200, 403 |
| 34 | Отчёт | GET | `/api/reports/sales` | Продажи за период | Admin, Manager | 200, 400 |
| 35 | Отчёт | GET | `/api/reports/stock` | Остатки | Admin, Manager | 200, 400 |
| 36 | Отчёт | GET | `/api/reports/popular-products` | Топ товаров/букетов по COUNT продаж | Admin | 200, 400 |

## 3. Контракты эндпоинтов DTO

### POST /api/auth/register - Регистрация сотрудника (Роль: все)
- Поля запроса:
  * last_name (string, обязательно, 1-100) - фамилия;
  * first_name (string, обязательно, 1-100) - имя;
  * middle_name (string, опционально) - отчество;
  * phone (string, обязательно, до 15) - телефон;
  * role (string, обязательно) - `admin` | `manager` | `florist` | `courier`;
  * login (string, обязательно, 3-45, уникальный);
  * password (string, обязательно, мин. 8).
- Пример Request JSON: `{ "last_name": "Иванов", "first_name": "Иван", "middle_name": "Иванович", "phone": "89120000000", "role": "florist", "login": "ivanov67", "password": "bebebe123" }`
- Пример Response 201: `{ "id": 11, "login": "ivanov67", "role": "florist" }`
- Ошибки: 400 (валидация), 409 (логин или телефон уже занят).

### POST /api/auth/login - Вход и выдача JWT (Роль: Все)
- Поля запроса: login (string, обязательно), password (string, обязательно).
- Пример Request JSON: `{ "login": "manager", "password": "secret" }`
- Пример Response 200: `{ "token": "eyJ...", "role": "manager" }`
- Ошибки: 400 (валидация), 401 (неверный логин/пароль), 403 (пользователь заблокирован).

### GET /api/orders - Список заказов (Роль: manager, admin)
- Query: page (int, опц., 1), pageSize (int, опц., 20), search (string, опц. - по клиенту/адресу), status (string, опц.), from (date, опц.), to (date, опц.).
- Пример Response 200: `[ { "id": 101, "clientId": 12, "employeeId": 2, "status": "new", "totalAmount": 2140.00, "createdAt": "2026-12-15T10:00:00" } ]`
- Ошибки: 400, 401, 403.

### GET /api/orders/{id} - Заказ по ID (Роль: Manager, Admin)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "id": 101, "clientId": 12, "employeeId": 2, "orderType": "delivery", "status": "new", "deliveryAddress": "г. Москва, ул. Какая-нибудь, д. 1, кв. 2", "totalAmount": 2140.00, "items": [ { "bouquetId": 5, "quantity": 1, "unitPrice": 1500.00 }, { "productId": 8, "quantity": 2, "unitPrice": 320.00 } ] }`
- Ошибки: 401, 403, 404.

### POST /api/orders - Создание заказа (Роль: Manager, Admin)
- Поля запроса:
  * clientId (int, обязательно, > 0);
  * orderType (string, обязательно) - `delivery` | `pickup`;
  * deliveryAddress (string, опц., обязателен при `delivery`);
  * items (array, обязательно) - каждая позиция содержит ровно один из `bouquetId`, `productId` и `quantity`.
- `employee_id` берётся из JWT, в теле не передаётся.
- Пример Request JSON: `{ "clientId": 12, "orderType": "delivery", "deliveryAddress": "г. Москва, ул. Какая-нибудь, д. 1, кв. 2", "items": [ { "bouquetId": 5, "quantity": 1 }, { "productId": 8, "quantity": 2 } ] }`
- Пример Response 201: `{ "id": 101, "clientId": 12, "employeeId": 2, "status": "new", "totalAmount": 2140.00 }`
- Ошибки: 400, 401, 403, 404, 409.

### PUT /api/orders/{id} - Обновление заказа (Роль: Manager, Admin)
- Параметры: path: `{id: int}`.
- Поля запроса: orderType, status, deliveryAddress, items.
- Пример Response 200: `{ "id": 101, "status": "confirmed", "totalAmount": 2140.00 }`
- Ошибки: 400, 401, 403, 404, 409.

### DELETE /api/orders/{id} - Удаление заказа (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 204: без тела.
- Ошибки: 401, 403, 404, 409 (нельзя удалить заказ в статусе done/delivering).

### POST /api/orders/{id}/check-stock - Проверка наличия цветов (Роль: Manager)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "orderId": 101, "available": true, "missing": [] }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/assign-florist - Передача заказа флористу (Роль: Manager)
- Параметры: path: `{id: int}`. Поля запроса: floristId (int, обязательно, > 0, роль florist).
- Пример Request JSON: `{ "floristId": 5 }`
- Пример Response 200: `{ "orderId": 101, "status": "assembling", "floristId": 5 }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/assemble - Сборка букета (Роль: Florist)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "orderId": 101, "status": "ready" }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/assign-courier - Передача заказа курьеру (Роль: Florist)
- Параметры: path: `{id: int}`. Поля запроса: courierId (int, обязательно, > 0, роль courier).
- Пример Request JSON: `{ "courierId": 8 }`
- Пример Response 200: `{ "orderId": 101, "status": "delivering", "courierId": 8 }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/complete - Заказ доставлен (Роль: Courier)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "orderId": 101, "status": "done", "completedAt": "2026-12-15T14:00:00" }`
- Ошибки: 400, 401, 403, 404, 409.

### GET /api/products - Список товаров (Роль: Manager, Admin)
- Query: page, pageSize, search, category.
- Пример Response 200: `[ { "id": 5, "name": "Гвоздика", "category": "flower", "price": 40.00, "stockQty": 44, "minStock": 5 } ]`
- Ошибки: 400, 401, 403.

### GET /api/products/{id} - Товар по ID (Роль: Manager, Admin)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "id": 5, "name": "Гвоздика", "category": "flower", "price": 40.00, "stockQty": 44, "minStock": 5, "expiryDate": "2027-01-25" }`
- Ошибки: 401, 403, 404.

### POST /api/products - Создание товара (Роль: Admin)
- Поля запроса: name (string, обяз., 2-150), category (string, обяз.: flower|packaging|other), price (decimal, обяз., > 0), stockQty (int, обяз., >= 0), minStock (int, опц.), expiryDate (date, опц.).
- Пример Request JSON: `{ "name": "Роза", "category": "flower", "price": 150.00, "stockQty": 100, "minStock": 10, "expiryDate": "2027-02-01" }`
- Пример Response 201: `{ "id": 11, "name": "Роза", "price": 150.00, "stockQty": 100 }`
- Ошибки: 400, 401, 403, 409.

### PUT /api/products/{id} - Обновление товара (Роль: Admin)
- Параметры: path: `{id: int}`. Поля запроса: те же, что в POST.
- Пример Response 200: `{ "id": 11, "name": "Роза", "price": 160.00, "stockQty": 95 }`
- Ошибки: 400, 401, 403, 404.

### DELETE /api/products/{id} - Удаление товара (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 204: без тела.
- Ошибки: 401, 403, 404, 409 (товар входит в букет/заказ).

### GET /api/bouquets - Список букетов (Роль: Manager, Admin)
- Query: page, pageSize, search.
- Пример Response 200: `[ { "id": 1, "name": "Весеннее настроение", "price": 1500.00, "composition": [ { "product_id": 1, "quantity": 5 } ] } ]`
- Ошибки: 400, 401, 403.

### GET /api/bouquets/{id} - Букет по ID (Роль: Manager, Admin)
- Параметры: path: `{id: int}`.
- Пример Response 200: `{ "id": 1, "name": "Весеннее настроение", "price": 1500.00, "description": "Астильба и верба с зеленью", "composition": [ { "product_id": 1, "quantity": 5 } ] }`
- Ошибки: 401, 403, 404.

### POST /api/bouquets - Создание букета (Роль: Admin)
- Поля запроса: name (string, обяз., 2-150), price (decimal, обяз., > 0), description (string, опц.), composition (array, обяз. - JSON-массив `{product_id, quantity}`).
- Пример Request JSON: `{ "name": "Новый букет", "price": 2000.00, "description": "Описание", "composition": [ { "product_id": 1, "quantity": 6 } ] }`
- Пример Response 201: `{ "id": 11, "name": "Новый букет", "price": 2000.00 }`
- Ошибки: 400, 401, 403, 409.

### PUT /api/bouquets/{id} - Обновление букета (Роль: Admin)
- Параметры: path: `{id: int}`. Поля запроса: те же, что в POST.
- Пример Response 200: `{ "id": 11, "name": "Новый букет", "price": 2200.00 }`
- Ошибки: 400, 401, 403, 404.

### DELETE /api/bouquets/{id} - Удаление букета (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 204: без тела.
- Ошибки: 401, 403, 404, 409.

### GET /api/clients - Список клиентов (Роль: Manager, Admin)
- Query: page, pageSize, search (по ФИО/телефону).
- Пример Response 200: `[ { "id": 1, "lastName": "Чернышева", "firstName": "Варвара", "middleName": "Ярославовна", "phone": "89228566478", "city": "г. Москва", "street": "ул. Адмирала Ушакова", "house": "д. 1", "apartment": "кв. 10", "bonusBalance": 150.00 } ]`
- Ошибки: 400, 401, 403.

### GET /api/clients/{id} - Клиент по ID (Роль: Manager, Admin)
- Параметры: path: `{id: int}`.
- Пример Response 200: аналогично элементу списка.
- Ошибки: 401, 403, 404.

### POST /api/clients - Создание клиента (Роль: Manager, Admin)
- Поля запроса: lastName (string, обяз.), firstName (string, обяз.), middleName (string, опц.), phone (string, обяз., уникальный), city (string, обяз.), street (string, обяз.), house (string, обяз.), apartment (string, опц.), bonusBalance (decimal, опц., по умолч. 0), employeeId (int, опц. - если не передан, берётся из JWT).
- Пример Request JSON: `{ "lastName": "Иванова", "firstName": "Анна", "middleName": null, "phone": "89001112233", "city": "г. Москва", "street": "ул. Пример", "house": "д. 1", "apartment": "кв. 2", "bonusBalance": 100.00 }`
- Пример Response 201: `{ "id": 11, "lastName": "Иванова", "firstName": "Анна", "phone": "89001112233" }`
- Ошибки: 400, 401, 403, 409 (телефон уже занят).

### PUT /api/clients/{id} - Обновление клиента (Роль: Manager, Admin)
- Параметры: path: `{id: int}`. Поля запроса: те же, что в POST (без employeeId).
- Пример Response 200: `{ "id": 11, "lastName": "Иванова", "firstName": "Анна", "phone": "89001112233", "bonusBalance": 150.00 }`
- Ошибки: 400, 401, 403, 404, 409.

### DELETE /api/clients/{id} - Удаление клиента (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 204: без тела.
- Ошибки: 401, 403, 404, 409 (есть заказы).

### GET /api/employees - Список сотрудников (Роль: Admin)
- Query: page, pageSize, search, role.
- Пример Response 200: `[ { "id": 5, "lastName": "Петрова", "firstName": "Юлия", "middleName": "Вадимовна", "phone": "89123857367", "role": "florist", "login": "july_1", "isBlocked": false } ]`
- Ошибки: 400, 401, 403.

### GET /api/employees/{id} - Сотрудник по ID (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 200: аналогично элементу списка.
- Ошибки: 401, 403, 404.

### POST /api/employees - Создание сотрудника (Роль: Admin)
- Поля запроса: lastName, firstName, middleName (опц.), phone, role (manager|florist|courier), login, password.
- Пример Request JSON: `{ "lastName": "Сидоров", "firstName": "Пётр", "phone": "89001234567", "role": "courier", "login": "sidorov", "password": "secret123" }`
- Пример Response 201: `{ "id": 11, "login": "sidorov", "role": "courier" }`
- Ошибки: 400, 401, 403, 409.

### PUT /api/employees/{id} - Обновление сотрудника (Роль: Admin)
- Параметры: path: `{id: int}`. Поля запроса: lastName, firstName, middleName, phone, role, isBlocked.
- Пример Response 200: `{ "id": 11, "lastName": "Сидоров", "role": "courier", "isBlocked": false }`
- Ошибки: 400, 401, 403, 404.

### DELETE /api/employees/{id} - Удаление сотрудника (Роль: Admin)
- Параметры: path: `{id: int}`.
- Пример Response 204: без тела.
- Ошибки: 401, 403, 404, 409 (есть заказы/журнал).

### GET /api/action-logs - Просмотр журнала действий (Роль: Admin)
- Query: page, pageSize, employeeId (опц.), tableName (опц.), from (date, опц.), to (date, опц.).
- Пример Response 200: `[ { "id": 10, "employeeId": 2, "actionType": "UPDATE", "tableName": "order", "recordId": 101, "details": "Статус: new -> confirmed", "actionTime": "2026-12-15T10:30:00" } ]`
- Ошибки: 400, 401, 403.

### GET /api/reports/sales - Продажи за период (Роль: Admin, Manager)
- Query: from (date, обяз.), to (date, обяз.), groupBy (string, опц.: day|month).
- Пример Response 200: `[ { "date": "2026-12-01", "ordersCount": 15, "totalSum": 45000.00 } ]`
- Ошибки: 400 (from > to или неверный формат), 401, 403.

### GET /api/reports/stock - Остатки (Роль: Admin, Manager)
- Query: category (string, опц.).
- Пример Response 200: `[ { "productId": 5, "name": "Гвоздика", "stockQty": 44, "minStock": 5 } ]`
- Ошибки: 400, 401, 403.

### GET /api/reports/popular-products - Популярные товары/букеты (Роль: Admin)
- Query: from (date, обяз.), to (date, обяз.), limit (int, опц., 10, 1..50).
- Пример Response 200: `[ { "id": 5, "name": "Гвоздика", "salesCount": 14 } ]`
- Ошибки: 400, 401, 403.

## 4. Авторизация и роли

- Эндпоинты: `POST /api/auth/register`, `POST /api/auth/login`
- Схема: JWT Bearer в заголовке `Authorization: Bearer <token>`
- Роли: **Admin, Manager, Florist, Courier** (соответствуют списку `employee.role`)
- Разграничение:
  - **Admin** — полный доступ, сотрудники, журнал, отчёты;
  - **Manager** — заказы, клиенты, товары, букеты, проверка остатков, передача флористу, отчёты sales/stock;
  - **Florist** — сборка букета, передача курьеру;
  - **Courier** — завершение доставки.
- `employee_id` в запросах создания заказа и клиента берётся из JWT (как текущий авторизованный сотрудник), в теле не передаётся.