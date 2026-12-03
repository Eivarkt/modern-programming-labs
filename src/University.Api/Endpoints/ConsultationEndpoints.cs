using Microsoft.EntityFrameworkCore;
using University.Api.Contracts;
using University.Api.Data;
using University.Domain.Consultations;
using University.Domain.Exceptions;

namespace University.Api.Endpoints;

/// <summary>Міні-проєкт (ЛР №13–15): запис на консультації.</summary>
public static class ConsultationEndpoints
{
    public static IEndpointRouteBuilder MapConsultationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/consultations").WithTags("Consultations");

        // GET /consultations?status=Open
        group.MapGet("/", async (string? status, UniversityDbContext db, CancellationToken ct) =>
        {
            IQueryable<ConsultationRow> query = db.Consultations.AsNoTracking().Include(c => c.Bookings);

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse(status, ignoreCase: true, out ConsultationStatus parsed))
                    return Results.BadRequest(new ErrorResponse($"Unknown status '{status}'."));

                string statusText = parsed.ToString();
                query = query.Where(c => c.Status == statusText);
            }

            var rows = await query.OrderBy(c => c.StartsAt).ToListAsync(ct);
            return Results.Ok(rows.Select(c => c.ToResponse()));
        });

        // GET /consultations/{id}
        group.MapGet("/{id:guid}", async (Guid id, UniversityDbContext db, CancellationToken ct) =>
        {
            var row = await db.Consultations.AsNoTracking()
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            return row is null
                ? Results.NotFound(new ErrorResponse($"Consultation {id} not found."))
                : Results.Ok(row.ToResponse());
        });

        // POST /consultations — створити консультацію (201 / 400)
        group.MapPost("/", async (CreateConsultationRequest request, UniversityDbContext db, CancellationToken ct) =>
        {
            if (request.CourseId is { } courseId && !await db.Courses.AnyAsync(c => c.Id == courseId, ct))
                return Results.BadRequest(new ErrorResponse($"Course {courseId} does not exist."));

            Consultation consultation;
            try
            {
                consultation = new Consultation(request.Topic, request.TeacherName,
                    request.StartsAt, request.Capacity, request.CourseId);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse(ex.Message));
            }

            var row = consultation.ToRow();
            db.Consultations.Add(row);
            await db.SaveChangesAsync(ct);

            return Results.Created($"/consultations/{row.Id}", row.ToResponse());
        });

        // POST /consultations/{id}/bookings — записати студента (201 / 400 / 404 / 409)
        group.MapPost("/{id:guid}/bookings", async (Guid id, CreateBookingRequest request,
            UniversityDbContext db, CancellationToken ct) =>
        {
            var row = await db.Consultations.Include(c => c.Bookings).FirstOrDefaultAsync(c => c.Id == id, ct);
            if (row is null)
                return Results.NotFound(new ErrorResponse($"Consultation {id} not found."));

            Consultation consultation = row.ToDomain();
            ConsultationBooking booking;
            try
            {
                booking = consultation.Book(request.StudentName, request.StudentEmail);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse(ex.Message));
            }
            catch (DomainRuleViolationException ex)
            {
                return Results.Conflict(new ErrorResponse(ex.Message));
            }

            // Додаємо через DbSet, щоб EF Core позначив запис як Added (ключ Guid уже заданий)
            db.ConsultationBookings.Add(booking.ToRow());
            await db.SaveChangesAsync(ct);

            return Results.Created($"/consultations/{id}", row.ToResponse());
        });

        // POST /consultations/{id}/close — закрити запис (200 / 404 / 409)
        group.MapPost("/{id:guid}/close", async (Guid id, UniversityDbContext db, CancellationToken ct) =>
        {
            var row = await db.Consultations.Include(c => c.Bookings).FirstOrDefaultAsync(c => c.Id == id, ct);
            if (row is null)
                return Results.NotFound(new ErrorResponse($"Consultation {id} not found."));

            Consultation consultation = row.ToDomain();
            try
            {
                consultation.Close();
            }
            catch (DomainRuleViolationException ex)
            {
                return Results.Conflict(new ErrorResponse(ex.Message));
            }

            row.Status = consultation.Status.ToString();
            await db.SaveChangesAsync(ct);
            return Results.Ok(row.ToResponse());
        });

        return app;
    }
}
