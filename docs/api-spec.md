# Спецификация API — АС «Цветочный магазин»

## 1. Общие сведения об API

| Параметр | Значение |
|---|---|
| Наименование системы | АС «Цветочный магазин» |
| Базовый URL / Формат | `/api`; `application/json` (ошибка — `application/problem+json`) |
| Схема авторизации | JWT Bearer (заголовок `Authorization: Bearer <token>`) |
| Роли пользователей | Admin, Manager, Florist, Courier, Client |
| Обоснование исключений | Журналы и история заказов — только GET; DELETE/PUT не предусмотрены, т.к. история не изменяется и не удаляется |

## 2. Реестр эндпоинтов API

| No | Группа | Метод | URL | Назначение | Роль | Коды |
|---|---|---|---|---|---|---|
| 1 | Auth | POST | `/api/auth/login` | Вход и выдача JWT | Все | 200, 401 |
| 2 | CRUD | GET | `/api/orders` | Список заказов (фильтры, пагинация) | Manager, Admin | 200, 401 |
| 3 | CRUD | GET | `/api/orders/{id}` | Заказ по ID | Manager, Admin | 200, 404 |
| 4 | CRUD | POST | `/api/orders` | Создание заказа | Manager, Client | 201, 400, 409 |
| 5 | CRUD | PUT | `/api/orders/{id}` | Обновление заказа | Manager, Admin | 200, 400, 404 |
| 6 | CRUD | DELETE | `/api/orders/{id}` | Удаление заказа | Admin | 204, 404, 409 |
| 7 | Бизнес | POST | `/api/orders/{id}/check-stock` | Проверка наличия цветов | Manager | 200, 400, 409 |
| 8 | Бизнес | POST | `/api/orders/{id}/assign-florist` | Передача заказа флористу | Manager | 200, 404, 409 |
| 9 | Бизнес | POST | `/api/orders/{id}/assemble` | Сборка букета | Florist | 200, 404, 409 |
| 10 | Бизнес | POST | `/api/orders/{id}/assign-courier` | Передача заказа курьеру | Florist | 200, 404, 409 |
| 11 | Бизнес | POST | `/api/orders/{id}/complete` | Заказ доставлен, статус «Выполнен» | Courier | 200, 404, 409 |
| 12 | CRUD | GET | `/api/products` | Список товаров (фильтры, пагинация) | Manager, Admin | 200, 401 |
| 13 | CRUD | GET | `/api/products/{id}` | Товар по ID | Manager, Admin | 200, 404 |
| 14 | CRUD | POST | `/api/products` | Создание товара | Admin | 201, 400, 409 |
| 15 | CRUD | PUT | `/api/products/{id}` | Обновление товара | Admin | 200, 400, 404 |
| 16 | CRUD | DELETE | `/api/products/{id}` | Удаление товара | Admin | 204, 404, 409 |
| 17 | CRUD | GET | `/api/clients` | Список клиентов (поиск по телефону/имени) | Manager, Admin | 200, 401 |
| 18 | CRUD | GET | `/api/clients/{id}` | Клиент по ID | Manager, Admin | 200, 404 |
| 19 | CRUD | POST | `/api/clients` | Создание клиента | Manager, Admin | 201, 400, 409 |
| 20 | CRUD | PUT | `/api/clients/{id}` | Обновление клиента | Manager, Admin | 200, 400, 404 |
| 21 | CRUD | DELETE | `/api/clients/{id}` | Удаление клиента | Admin | 204, 404, 409 |
| 22 | CRUD | GET | `/api/deliveries` | Список доставок | Manager, Courier, Admin | 200, 401 |
| 23 | CRUD | GET | `/api/deliveries/{id}` | Доставка по ID | Manager, Courier, Admin | 200, 404 |
| 24 | CRUD | POST | `/api/deliveries` | Создание доставки | Manager | 201, 400, 409 |
| 25 | CRUD | PUT | `/api/deliveries/{id}` | Обновление доставки | Manager, Courier | 200, 400, 404 |
| 26 | CRUD | GET | `/api/stock` | Остатки на складе | Manager, Admin | 200, 401 |
| 27 | Журнал | GET | `/api/action-logs` | Просмотр журнала действий (только чтение) | Admin | 200, 403 |
| 28 | Отчёт | GET | `/api/reports/sales` | Продажи за период (COUNT, SUM) | Admin, Manager | 200, 400 |
| 29 | Отчёт | GET | `/api/reports/stock` | Остатки (SUM, MIN) | Admin, Manager | 200, 400 |
| 30 | Отчёт | GET | `/api/reports/popular-products` | Топ товаров по COUNT продаж | Admin | 200, 400 |
| 31 | Отчёт | GET | `/api/reports/profit` | Прибыль (SUM) | Admin | 200, 400 |

## 3. Контракты эндпоинтов

### POST /api/auth/login — Вход и выдача JWT (Роль: Все)
- Поля запроса:
  * username (string, обязательно) — логин;
  * password (string, обязательно) — пароль.
- Пример Request JSON: `{ "username": "manager", "password": "secret" }`
- Пример Response 200: `{ "token": "eyJ...", "role": "Manager" }`
- Возможные ошибки: 400 (валидация), 401 (неверный логин/пароль).

### POST /api/orders — Создание заказа (Роль: Manager, Client)
- Поля запроса:
  * clientId (int, обязательно, > 0) — ID клиента;
  * items (array, обязательно) — список позиций заказа;
  * deliveryType (string, обязательно) — "pickup" или "courier".
- Пример Request JSON:
  `{ "clientId": 12, "items": [{"productId": 5, "quantity": 3}], "deliveryType": "courier" }`
- Пример Response 201:
  `{ "id": 101, "clientId": 12, "status": "New", "total": 1500.00 }`
- Возможные ошибки: 400 (валидация), 401 (нет токена), 403 (чужая роль), 404 (клиент/товар не найден), 409 (конфликт).

### POST /api/orders/{id}/check-stock — Проверка наличия цветов (Роль: Manager)
- Параметры: path: `{id: int}`
- Пример Response 200: `{ "orderId": 101, "available": true, "missing": [] }`
- Ошибки: 400 (неверный ID), 401, 403, 404 (заказ не найден), 409 (конфликт статуса).

### POST /api/orders/{id}/assign-florist — Передача заказа флористу (Роль: Manager)
- Параметры: path: `{id: int}`
- Поля запроса: `* floristId (int, обязательно, > 0) — ID флориста`
- Пример Request JSON: `{ "floristId": 7 }`
- Пример Response 200: `{ "orderId": 101, "status": "AssignedToFlorist", "floristId": 7 }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/assemble — Сборка букета (Роль: Florist)
- Параметры: path: `{id: int}`
- Пример Response 200: `{ "orderId": 101, "status": "Assembled" }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/assign-courier — Передача заказа курьеру (Роль: Florist)
- Параметры: path: `{id: int}`
- Поля запроса: `* courierId (int, обязательно, > 0) — ID курьера`
- Пример Request JSON: `{ "courierId": 9 }`
- Пример Response 200: `{ "orderId": 101, "status": "AssignedToCourier", "courierId": 9 }`
- Ошибки: 400, 401, 403, 404, 409.

### POST /api/orders/{id}/complete — Заказ доставлен (Роль: Courier)
- Параметры: path: `{id: int}`
- Пример Response 200: `{ "orderId": 101, "status": "Completed" }`
- Ошибки: 400, 401, 403, 404, 409.

### GET /api/reports/sales — Продажи за период (Роль: Admin, Manager)
- Query: `from (date, обяз.)`, `to (date, обяз.)`
- Пример Response 200:
  `[ { "date": "2026-12-01", "ordersCount": 15, "totalSum": 45000.00 } ]`
- Ошибки: 400 (from > to или неверный формат даты), 401, 403.

### GET /api/reports/stock — Остатки (Роль: Admin, Manager)
- Query: `category (string, опц.)`
- Пример Response 200:
  `[ { "productId": 5, "name": "Роза красная", "quantity": 120, "minQuantity": 10 } ]`
- Ошибки: 400, 401, 403.

### GET /api/reports/popular-products — Популярные товары (Роль: Admin)
- Query: `from (date, обяз.)`, `to (date, обяз.)`, `limit (int, опц., 10, 1..50)`
- Пример Response 200:
  `[ { "productId": 5, "name": "Роза красная", "salesCount": 14 } ]`
- Ошибки: 400 (from > to или неверный формат даты), 401, 403.

### GET /api/reports/profit — Прибыль (Роль: Admin)
- Query: `from (date, обяз.)`, `to (date, обяз.)`
- Пример Response 200: `{ "from": "2026-12-01", "to": "2026-12-31", "profitSum": 32000.00 }`
- Ошибки: 400, 401, 403.

## 4. Авторизация и роли

- Эндпоинт входа: `POST /api/auth/login`
- Схема: JWT Bearer в заголовке `Authorization: Bearer <token>`
- Роли: Admin, Manager, Florist, Courier, Client
- Разграничение: Admin — полный доступ; Manager — заказы, клиенты, товары, отчёты; Florist — сборка заказов; Courier — доставка и завершение; Client — создание заказов.