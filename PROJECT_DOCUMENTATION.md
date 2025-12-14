# Документация функциональности исходного проекта GymManagementAPI

## Обзор проекта

Проект представляет собой систему управления фитнес-залом с полным функционалом для управления членами, тренерами, тренировками и оборудованием.

## Технологии

- .NET 8.0
- ASP.NET Core Web API
- ASP.NET Core Razor Pages
- Swagger/OpenAPI
- JSON файлы для хранения данных
- xUnit для тестирования
- Moq для моков

## Архитектура

### Слои приложения:
1. **Models** - модели данных и DTO
2. **Data** - сервис для работы с JSON файлами
3. **Repositories** - репозитории для доступа к данным
4. **Services** - бизнес-логика
5. **Controllers** - API контроллеры
6. **Pages** - Razor Pages для веб-интерфейса

## Функциональность

### 1. Управление членами (Members)

#### Модель Member:
- Id (int)
- FirstName (string)
- LastName (string)
- Email (string) - уникальный
- Phone (string)
- DateOfBirth (DateTime)
- MembershipType (string) - Basic, Premium, VIP
- JoinDate (DateTime)
- IsActive (bool)

#### API Endpoints:
- GET `/api/members` - получить всех членов
- GET `/api/members/active` - получить активных членов
- GET `/api/members/{id}` - получить члена по ID
- POST `/api/members` - создать нового члена
- PUT `/api/members/{id}` - обновить члена
- DELETE `/api/members/{id}` - удалить члена
- PATCH `/api/members/{id}/deactivate` - деактивировать члена

#### Бизнес-логика:
- Email должен быть уникальным
- MembershipType должен быть одним из: Basic, Premium, VIP
- При создании автоматически устанавливается JoinDate = DateTime.Now и IsActive = true

#### Razor Pages:
- `/Members` - список всех членов
- `/Members/Create` - создание нового члена
- `/Members/Edit` - редактирование члена

### 2. Управление тренерами (Trainers)

#### Модель Trainer:
- Id (int)
- FirstName (string)
- LastName (string)
- Email (string) - уникальный
- Phone (string)
- Specialization (string)
- ExperienceYears (int) - от 0 до 50
- HireDate (DateTime)
- IsActive (bool)

#### API Endpoints:
- GET `/api/trainers` - получить всех тренеров
- GET `/api/trainers/{id}` - получить тренера по ID
- GET `/api/trainers/specialization/{specialization}` - получить тренеров по специализации
- POST `/api/trainers` - создать нового тренера
- PUT `/api/trainers/{id}` - обновить тренера
- DELETE `/api/trainers/{id}` - удалить тренера
- PATCH `/api/trainers/{id}/deactivate` - деактивировать тренера

#### Бизнес-логика:
- Email должен быть уникальным
- ExperienceYears должен быть от 0 до 50
- При создании автоматически устанавливается HireDate = DateTime.Now и IsActive = true

#### Razor Pages:
- `/Trainers` - список всех тренеров
- `/Trainers/Create` - создание нового тренера
- `/Trainers/Edit` - редактирование тренера

### 3. Управление тренировками (Workouts)

#### Модель Workout:
- Id (int)
- MemberId (int) - обязательное
- TrainerId (int?) - опциональное
- WorkoutDate (DateTime)
- StartTime (string)
- DurationMinutes (int) - от 15 до 180
- WorkoutType (string)
- Notes (string?)
- CreatedAt (DateTime)

#### API Endpoints:
- GET `/api/workouts` - получить все тренировки
- GET `/api/workouts/{id}` - получить тренировку по ID
- GET `/api/workouts/member/{memberId}` - получить тренировки члена
- GET `/api/workouts/trainer/{trainerId}` - получить тренировки тренера
- POST `/api/workouts` - создать новую тренировку
- PUT `/api/workouts/{id}` - обновить тренировку
- DELETE `/api/workouts/{id}` - удалить тренировку

#### Бизнес-логика:
- MemberId должен существовать и быть активным
- TrainerId (если указан) должен существовать и быть активным
- WorkoutDate не может быть в прошлом
- DurationMinutes должен быть от 15 до 180 минут
- При создании автоматически устанавливается CreatedAt = DateTime.Now

#### Razor Pages:
- `/Workouts` - список всех тренировок
- `/Workouts/Create` - создание новой тренировки
- `/Workouts/Edit` - редактирование тренировки

### 4. Управление оборудованием (Equipment)

#### Модель Equipment:
- Id (int)
- Name (string)
- EquipmentType (string)
- Brand (string)
- PurchaseDate (DateTime)
- Status (EquipmentStatus enum):
  - Available
  - InUse
  - Maintenance
  - OutOfOrder
- LastMaintenanceDate (DateTime?)
- Location (string)

#### API Endpoints:
- GET `/api/equipment` - получить всё оборудование
- GET `/api/equipment/available` - получить доступное оборудование
- GET `/api/equipment/status/{status}` - получить оборудование по статусу
- GET `/api/equipment/{id}` - получить оборудование по ID
- POST `/api/equipment` - создать новое оборудование
- PUT `/api/equipment/{id}` - обновить оборудование
- DELETE `/api/equipment/{id}` - удалить оборудование (нельзя удалить если InUse)
- PATCH `/api/equipment/{id}/maintenance` - запланировать обслуживание
- PATCH `/api/equipment/{id}/available` - пометить как доступное

#### Бизнес-логика:
- PurchaseDate не может быть в будущем
- Нельзя удалить оборудование со статусом InUse
- Maintenance date не может быть в прошлом
- При создании автоматически устанавливается Status = Available

#### Razor Pages:
- `/Equipment` - список всего оборудования
- `/Equipment/Create` - создание нового оборудования
- `/Equipment/Edit` - редактирование оборудования

## Хранение данных

- Данные хранятся в JSON файлах в папке `Data/`:
  - `members.json`
  - `trainers.json`
  - `workouts.json`
  - `equipment.json`

- Используется `JsonDataService` для работы с файлами
- Репозитории используют SemaphoreSlim для потокобезопасности

## Тестирование

- Unit тесты для всех сервисов
- Используется xUnit и Moq
- Тесты покрывают:
  - Успешные сценарии
  - Валидацию
  - Обработку ошибок
  - Граничные случаи

## Веб-интерфейс

- Главная страница (Dashboard) с статистикой
- CRUD операции для всех сущностей
- Современный дизайн с использованием CSS переменных
- Адаптивный дизайн
- Swagger UI для API документации

## Дополнительные функции

- CORS настроен для всех источников
- Swagger доступен по `/swagger`
- API Info endpoint: `/api/info`
- Валидация на всех уровнях
- Обработка ошибок с понятными сообщениями

