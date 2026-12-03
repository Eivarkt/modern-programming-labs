using Microsoft.EntityFrameworkCore;
using University.Api.Contracts;
using University.Api.Data;
using University.Domain;
using University.Domain.Application;
using University.Domain.Exceptions;

namespace University.Api.Endpoints;

public static class EnrollmentEndpoints
{
    public static IEndpointRouteBuilder MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        // GET /courses — довідник курсів (AsNoTracking: лише читання)
        app.MapGet("/courses", async (UniversityDbContext db, CancellationToken ct) =>
        {
            var courses = await db.Courses
                .AsNoTracking()
                .Include(c => c.Enrollments)
                .OrderBy(c => c.Department).ThenBy(c => c.Number)
                .ToListAsync(ct);

            return Results.Ok(courses.Select(c => c.ToResponse()));
        });

        var group = app.MapGroup("/enrollments");

        // GET /enrollments?status=Active — фільтрація через LINQ to Entities
        group.MapGet("/", async (string? status, UniversityDbContext db, CancellationToken ct) =>
        {
            IQueryable<EnrollmentRow> query = db.Enrollments.AsNoTracking().Include(e => e.Course);

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse(status, ignoreCase: true, out EnrollmentStatus parsed))
                    return Results.BadRequest(new ErrorResponse($"Unknown status '{status}'."));

                string statusText = parsed.ToString();
                query = query.Where(e => e.Status == statusText);
            }

            var rows = await query.OrderBy(e => e.StudentName).ToListAsync(ct);
            return Results.Ok(rows.Select(e => e.ToResponse()));
        });

        // GET /enrollments/{id}
        group.MapGet("/{id:guid}", async (Guid id, UniversityDbContext db, CancellationToken ct) =>
        {
            var row = await db.Enrollments.AsNoTracking()
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            return row is null
                ? Results.NotFound(new ErrorResponse($"Enrollment {id} not found."))
                : Results.Ok(row.ToResponse());
        });

        // POST /enrollments — зарахувати студента (правило про дублікат перевіряє domain Course)
        group.MapPost("/", async (CreateEnrollmentRequest request, UniversityDbContext db, CancellationToken ct) =>
        {
            var courseRow = await db.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == request.CourseId, ct);
            if (courseRow is null)
                return Results.NotFound(new ErrorResponse($"Course {request.CourseId} not found."));

            try
            {
                // Якщо студент уже навчається на іншому курсі — використовуємо його StudentId
                string email = request.StudentEmail?.Trim() ?? "";
                var known = await db.Enrollments.AsNoTracking()
                    .FirstOrDefaultAsync(e => e.StudentEmail == email, ct);

                var student = new Student
                {
                    Id = known?.StudentId ?? Guid.NewGuid(),
                    Name = known?.StudentName ?? request.StudentName,
                    Email = request.StudentEmail!,
                    MiddleName = request.MiddleName
                };

                Course course = courseRow.ToDomain();
                Enrollment enrollment = course.EnrollStudent(student);

                var row = enrollment.ToRow();
                db.Enrollments.Add(row);
                await db.SaveChangesAsync(ct);

                row.Course = courseRow;
                return Results.Created($"/enrollments/{row.Id}", row.ToResponse());
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse(ex.Message));
            }
            catch (DomainRuleViolationException ex)
            {
                return Results.Conflict(new ErrorResponse(ex.Message));
            }
        });

        // POST /enrollments/{id}/grade — призначити оцінку через прикладний сервіс з ЛР №10
        group.MapPost("/{id:guid}/grade", async (Guid id, GradeRequest request,
            UniversityDbContext db, IEnrollmentApplicationService service, CancellationToken ct) =>
        {
            var row = await LoadTrackedAsync(db, id, ct);
            if (row is null)
                return Results.NotFound(new ErrorResponse($"Enrollment {id} not found."));

            Enrollment enrollment = ToDomainEnrollment(row);
            var result = service.AssignGrade(enrollment, request.Grade);

            if (result != GradeAssignmentResult.Success)
            {
                return result == GradeAssignmentResult.InvalidGrade
                    ? Results.BadRequest(new ErrorResponse("Grade must be in range 0..100."))
                    : Results.Conflict(new ErrorResponse($"Enrollment is {enrollment.Status}; the grade cannot be changed."));
            }

            enrollment.CopyStateTo(row);
            await db.SaveChangesAsync(ct);
            return Results.Ok(row.ToResponse());
        });

        // POST /enrollments/{id}/complete — завершити навчання
        group.MapPost("/{id:guid}/complete", async (Guid id, UniversityDbContext db, CancellationToken ct) =>
        {
            var row = await LoadTrackedAsync(db, id, ct);
            if (row is null)
                return Results.NotFound(new ErrorResponse($"Enrollment {id} not found."));

            Enrollment enrollment = ToDomainEnrollment(row);
            try
            {
                enrollment.Complete();
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new ErrorResponse(ex.Message));
            }

            enrollment.CopyStateTo(row);
            await db.SaveChangesAsync(ct);
            return Results.Ok(row.ToResponse());
        });

        return app;
    }

    private static Task<EnrollmentRow?> LoadTrackedAsync(UniversityDbContext db, Guid id, CancellationToken ct) =>
        db.Enrollments
          .Include(e => e.Course!)
          .ThenInclude(c => c.Enrollments)
          .FirstOrDefaultAsync(e => e.Id == id, ct);

    private static Enrollment ToDomainEnrollment(EnrollmentRow row) =>
        row.Course!.ToDomain().Enrollments.Single(e => e.Id == row.Id);
}
