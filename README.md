# Домашнее задание 4 по курсу "Конструирование ПО"

## О проекте
Разработана микросервисная архитектура согласно заданию. Выполнено на языке C# (версия .net - 9.0).

### Микросервисы:

#### API Gateway
Сервис-шлюз, принимающий все запросы от клиентов и маршрутизирующий их к соответствующим микросервисам (http://localhost:8000/)
- `POST /api/Gateway/account` - Создать новый аккаунт
- `GET /api/Gateway/account/{userId}` - Получить информацию об аккаунте
- `GET /api/Gateway/account/{userId}/balance` - Получить баланс аккаунта
- `POST /api/Gateway/account/deposit` - Пополнить баланс аккаунта
- `POST /api/Gateway/order` - Создать новый заказ
- `GET /api/Gateway/orders/{accountId}` - Получить все заказы аккаунта
- `GET /api/Gateway/order/{orderId}` - Получить статус заказа
- `GET /api/Gateway/health` - Health check

Health check: http://localhost:8000/health

#### Payment Service
Сервис управления платежами и балансами пользователей (http://localhost:8001/swagger)
- `POST /api/Account` - Создать новый аккаунт
- `GET /api/Account/{userId}` - Получить информацию об аккаунте
- `POST /api/Account/deposit` - Пополнить баланс аккаунта
- `GET /api/Account/{userId}/balance` - Получить баланс аккаунта
- `GET /api/Account/health` - Health check

Health check: http://localhost:8001/health

#### Orders Service
Сервис управления заказами (http://localhost:8002/swagger)
- `POST /api/Orders` - Создать новый заказ
- `GET /api/Orders/all/{accountId}` - Получить все заказы аккаунта
- `GET /api/Orders/{orderId}` - Получить статус заказа
- `GET /api/Orders/health` - Health check

Health check: http://localhost:8002/health

## Запуск

``` bash
git clone https://github.com/samstarkov/HSE-KPO-HW4.git
cd HSE-KPO-HW4
docker-compose up --build
```
