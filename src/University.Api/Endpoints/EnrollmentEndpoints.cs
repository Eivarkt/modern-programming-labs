using University.Api.Contracts;
using University.Api.Storage;
using University.Domain;
using University.Domain.Application;
using University.Domain.Exceptions;

namespace University.Api.Endpoints;

public static class EnrollmentEndpoints
{
    public static IEndpointRouteBuilder MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/courses", (UniversityStore store) =>
            Results.Ok(store.Courses.Select(c => c.ToResponse())));

        var group = app.MapGroup("/enrollments");

        // GET /enrollments?status=Active
        group.MapGet("/", (string? status, UniversityStore store) =>
        {
            IEnumerable<Enrollment> enrollments = store.GetEnrollments();

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse(status, ignoreCase: true, out EnrollmentStatus parsed))
                    return Results.BadRequest(new ErrorResponse($"Unknown status '{status}'."));
                enrollments = enrollments.Where(e => e.Status == parsed);
            }

            return Results.Ok(enrollments.Select(e => e.ToResponse()));
        });

        // GET /enrollments/{id}
        group.MapGet("/{id:guid}", (Guid id, UniversityStore store) =>
            store.FindEnrollment(id) is { } enrollment
                ? Results.Ok(enrollment.ToResponse())
                : Results.NotFound(new ErrorResponse($"Enrollment {id} not found.")));

        // POST /enrollments — зарахувати студента на курс
        group.MapPost("/", (CreateEnrollmentRequest request, UniversityStore store) =>
        {
            var course = store.FindCourse(request.CourseId);
            if (course is null)
                return Results.NotFound(new ErrorResponse($"Course {request.CourseId} not found."));

            try
            {
                lock (store.SyncRoot)
                {
                    var student = store.FindStudentByEmail(request.StudentEmail ?? "")
                                  ?? new Student
                                  {
                                      Name = request.StudentName,
                                      Email = request.StudentEmail!,
                                      MiddleName = request.MiddleName
                                  };

                    var enrollment = course.EnrollStudent(student);
                    return Results.Created($"/enrollments/{enrollment.Id}", enrollment.ToResponse());
                }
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

        // POST /enrollments/{id}/grade — призначити оцінку через прикладний сервіс
        group.MapPost("/{id:guid}/grade", (Guid id, GradeRequest request,
            UniversityStore store, IEnrollmentApplicationService service) =>
        {
            var enrollment = store.FindEnrollment(id);
            if (enrollment is null)
                return Results.NotFound(new ErrorResponse($"Enrollment {id} not found."));

            GradeAssignmentResult result;
            lock (store.SyncRoot)
                result = service.AssignGrade(enrollment, request.Grade);

            return result switch
            {
                GradeAssignmentResult.Success => Results.Ok(enrollment.ToResponse()),
                GradeAssignmentResult.InvalidGrade => Results.BadRequest(new ErrorResponse("Grade must be in range 0..100.")),
                _ => Results.Conflict(new ErrorResponse($"Enrollment is {enrollment.Status}; the grade cannot be changed."))
            };
        });

        // POST /enrollments/{id}/complete — додаткова предметна дія
        group.MapPost("/{id:guid}/complete", (Guid id, UniversityStore store) =>
        {
            var enrollment = store.FindEnrollment(id);
            if (enrollment is null)
                return Results.NotFound(new ErrorResponse($"Enrollment {id} not found."));

            try
            {
                lock (store.SyncRoot)
                    enrollment.Complete();
                return Results.Ok(enrollment.ToResponse());
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new ErrorResponse(ex.Message));
            }
        });

        return app;
    }
}
