# План тестирования — АС «Цветочный магазин»

## Таблица тест-кейсов

| ID | Тип | Сущность / Эндпоинт | Сценарий | Входные данные | Ожидаемый результат | Статус |
|---|---|---|---|---|---|---|
| T-01 | Unit | BonusCalculator | расчёт бонуса 5% от суммы | 1500.00 | 75.00 | Pass |
| T-02 | Unit | BonusCalculator | нулевая сумма | 0 | 0 | Pass |
| T-03 | Unit | OrdersController.Create | недостаточно товара на складе | quantity > StockQty | 409 Conflict | Pass |
| T-04 | Unit | OrdersController.Create | нулевое количество | quantity = 0 | 400 Bad Request | Pass |
| T-05 | Unit | OrdersController.Delete | удаление заказа в статусе done | status = "done" | 409 Conflict | Pass |
| T-06 | Unit | ClientsController.Create | дубликат телефона | phone уже есть | 409 Conflict | Pass |
| T-07 | Unit | EmployeesController.Create | дубликат логина | login уже есть | 409 Conflict | Pass |
| T-08 | API | POST /api/products | создание товара (Admin) | Валидный JSON + JWT Admin | 201 Created | Pass |
| T-09 | API | POST /api/products | ошибка валидации (price < 0) | price = -1 | 400 Bad Request | Pass |
| T-10 | API | GET /api/products/9999 | несуществующий товар | id = 9999 | 404 Not Found | Pass |
| T-11 | API | GET /api/orders | без токена | Без заголовка Authorization | 401 Unauthorized | Pass |
| T-12 | API | DELETE /api/products/1 | чужая роль (Manager) | JWT Manager | 403 Forbidden | Pass |
| T-13 | API | GET /api/reports/stock | статистика остатков | JWT Admin | 200 OK | Pass |