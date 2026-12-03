# Modern Programming Labs — University

[![.NET CI](../../actions/workflows/dotnet.yml/badge.svg)](../../actions/workflows/dotnet.yml)

| Поле | Значення |
|------|----------|
| ПІБ | Терещенко О.Є. |
| Група | 301-пТК |
| Номер варіанта | 3 |
| Предметна область | Університет (University) |
| Версія .NET | 10 |
| Міні-проєкт (ЛР №13–15) | Запис на консультації |
| Команда | індивідуальне виконання |

## Предметна область

Застосунок моделює роботу університету: студенти записуються на навчальні курси,
виконують завдання та отримують оцінки. Зарахування (enrollment) пов'язує студента
з курсом і зберігає його статус та підсумкову оцінку. Міні-проєкт додає модуль
консультацій: викладач створює консультацію з обмеженою кількістю місць, студенти
записуються, а після завершення запису консультацію закривають.

## Функціональність

- Domain: `Course`, `Student`, `Enrollment`, `Assignment`, `Consultation`, `ConsultationBooking`.
- Правила: оцінка 0–100; один студент — одне зарахування на курс; не можна записатися
  на консультацію двічі, понад місткість або після закриття.
- Web API (ASP.NET Core Minimal API) + SQLite (EF Core 10), OpenAPI-документ.
- Консольний застосунок `University.App` з демонстраціями ЛР №1–10.
- Модульні тести xUnit та GitHub Actions.

## Структура

```
src/
  University.Domain/   предметна модель, прикладний сервіс, сповіщення
  University.App/      консольні демонстрації ЛР №1–10
  University.Api/      Web API (ЛР №11–15), EF Core, міграції
tests/
  University.Tests/    xUnit-тести
docs/
  project-plan.md      план міні-проєкту
.github/workflows/
  dotnet.yml           CI: restore, build, test
```

## Залежності

- .NET SDK 10
- Інструмент EF Core: `dotnet tool install --global dotnet-ef --version "10.*"`

## Запуск

```bash
dotnet restore
dotnet build

cd src/University.Api
dotnet ef database update      # створює university.db і застосовує міграції
dotnet run                     # API: http://localhost:5080
```

OpenAPI-документ: <http://localhost:5080/openapi/v1.json>

## Тести

```bash
dotnet test
```

## Приклади HTTP-запитів

Повний набір — у файлі `src/University.Api/University.Api.http`.

```http
POST http://localhost:5080/consultations
Content-Type: application/json

{ "topic": "EF Core Q&A", "teacherName": "Двірна О.А.", "startsAt": "2026-12-15T14:00:00", "capacity": 2 }
```

```http
POST http://localhost:5080/consultations/{id}/bookings
Content-Type: application/json

{ "studentName": "Anna Shevchenko", "studentEmail": "anna@uni.edu" }
```

| Маршрут | Коди |
|---------|------|
| `GET /consultations`, `GET /consultations/{id}` | 200, 404 |
| `POST /consultations` | 201, 400 |
| `POST /consultations/{id}/bookings` | 201, 400, 404, 409 |
| `POST /consultations/{id}/close` | 200, 404, 409 |
| `GET/POST /enrollments`, `POST /enrollments/{id}/grade`, `/complete` | 200, 201, 400, 404, 409 |

## Обмеження версії v1.0.0

Без автентифікації та користувацького інтерфейсу; один локальний файл SQLite;
студент у модулі консультацій ідентифікується за email.
