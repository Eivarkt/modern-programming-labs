# План міні-проєкту: «Запис на консультації»

**Варіант:** 3 — Університет
**Команда:** індивідуальне виконання — Терещенко О.Є. (група 301-пТК)
**Технології:** .NET 10, ASP.NET Core Minimal API, EF Core 10 + SQLite, xUnit, GitHub Actions

## Мета

Додати до університетського API модуль, через який викладач створює консультацію
з обмеженою кількістю місць, а студенти записуються на неї. Коли запис завершено,
викладач закриває консультацію.

## Основний сценарій (MVP)

1. Викладач створює консультацію (тема, викладач, дата, місткість, за бажанням — курс).
2. Студент переглядає консультації та записується на обрану.
3. Викладач закриває запис.

## Бізнес-правила

- Студент не може записатися на ту саму консультацію двічі (порівняння за email).
- Кількість записів не може перевищувати місткість консультації.
- На закриту консультацію записатися не можна; закрити двічі не можна.
- Місткість — від 1 до 100; тема та ім'я викладача обов'язкові.

## Обмеження

Без авторизації, UI, хостингу та мікросервісів. Дані — у локальному SQLite-файлі.

## Модель даних

```
Course (ЛР №12)  0..1 ──────< Consultation 1 ──────< N ConsultationBooking
```

```mermaid
erDiagram
    COURSES ||--o{ CONSULTATIONS : "optional CourseRowId"
    CONSULTATIONS ||--o{ CONSULTATION_BOOKINGS : "ConsultationRowId"
    COURSES {
        guid Id PK
        string Department
        int Number
        string Title
    }
    CONSULTATIONS {
        guid Id PK
        string Topic
        string TeacherName
        datetime StartsAt
        int Capacity
        string Status
        guid CourseRowId FK
    }
    CONSULTATION_BOOKINGS {
        guid Id PK
        guid ConsultationRowId FK
        string StudentName
        string StudentEmail
        datetime BookedAt
    }
```

## API-маршрути

| Method | Route | Призначення | Тіло запиту | Відповіді |
|--------|-------|-------------|-------------|-----------|
| GET | `/consultations` | Список (фільтр `?status=Open`) | — | 200, 400 |
| GET | `/consultations/{id}` | Одна консультація з записами | — | 200, 404 |
| POST | `/consultations` | Створити консультацію | `CreateConsultationRequest` | 201, 400 |
| POST | `/consultations/{id}/bookings` | Записати студента | `CreateBookingRequest` | 201, 400, 404, 409 |
| POST | `/consultations/{id}/close` | Закрити запис | — | 200, 404, 409 |

```
POST /consultations
Request: { "topic": "...", "teacherName": "...", "startsAt": "2026-12-15T14:00:00", "capacity": 10, "courseId": null }
Success: 201 Created
Validation error: 400 Bad Request

POST /consultations/{id}/bookings
Request: { "studentName": "...", "studentEmail": "..." }
Success: 201 Created
Validation error: 400 · Not found: 404 · Duplicate / no places / closed: 409 Conflict
```

## Задачі (Git Issues)

| # | Задача | Відповідальний | Критерії приймання |
|---|--------|----------------|--------------------|
| 1 | Проєктування та база даних | Терещенко О.Є. | Сутності, DbContext, міграція `MiniProjectModule` застосовується без помилок |
| 2 | Предметна логіка та API | Терещенко О.Є. | 5 маршрутів, коди 201/400/404/409 відповідають таблиці |
| 3 | Тести та CI | Терещенко О.Є. | ≥ 4 тести проходять локально й у GitHub Actions |
