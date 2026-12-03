using Microsoft.EntityFrameworkCore;

namespace University.Api.Data;

public sealed class UniversityDbContext(DbContextOptions<UniversityDbContext> options) : DbContext(options)
{
    public DbSet<CourseRow> Courses => Set<CourseRow>();
    public DbSet<EnrollmentRow> Enrollments => Set<EnrollmentRow>();

    // Міні-проєкт: запис на консультації
    public DbSet<ConsultationRow> Consultations => Set<ConsultationRow>();
    public DbSet<ConsultationBookingRow> ConsultationBookings => Set<ConsultationBookingRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CourseRow>(course =>
        {
            course.ToTable("Courses");
            course.HasKey(c => c.Id);
            course.Property(c => c.Department).HasMaxLength(10).IsRequired();
            course.Property(c => c.Title).HasMaxLength(200).IsRequired();
            course.Property(c => c.GradingType).HasMaxLength(20).IsRequired();
            course.HasIndex(c => new { c.Department, c.Number }).IsUnique();

            course.HasMany(c => c.Enrollments)
                  .WithOne(e => e.Course)
                  .HasForeignKey(e => e.CourseRowId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Початкові курси — потрапляють до міграції
            course.HasData(
                new { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Department = "CS", Number = 101,
                      Title = "Programming Basics", GradingType = "Percentage" },
                new { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Department = "CS", Number = 205,
                      Title = "Modern Programming Languages", GradingType = "Percentage" },
                new { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Department = "EN", Number = 201,
                      Title = "Technical English", GradingType = "PassFail" });
        });

        modelBuilder.Entity<EnrollmentRow>(enrollment =>
        {
            enrollment.ToTable("Enrollments");
            enrollment.HasKey(e => e.Id);
            enrollment.Property(e => e.StudentName).HasMaxLength(200).IsRequired();
            enrollment.Property(e => e.StudentEmail).HasMaxLength(200).IsRequired();
            enrollment.Property(e => e.Status).HasMaxLength(20).IsRequired();
            // Один студент — не більше одного зарахування на курс (страховка на рівні БД)
            enrollment.HasIndex(e => new { e.CourseRowId, e.StudentEmail }).IsUnique();
        });

        modelBuilder.Entity<ConsultationRow>(consultation =>
        {
            consultation.ToTable("Consultations");
            consultation.HasKey(c => c.Id);
            consultation.Property(c => c.Topic).HasMaxLength(200).IsRequired();
            consultation.Property(c => c.TeacherName).HasMaxLength(200).IsRequired();
            consultation.Property(c => c.Status).HasMaxLength(20).IsRequired();

            consultation.HasOne<CourseRow>()
                        .WithMany()
                        .HasForeignKey(c => c.CourseRowId)
                        .OnDelete(DeleteBehavior.SetNull);

            consultation.HasMany(c => c.Bookings)
                        .WithOne(b => b.Consultation)
                        .HasForeignKey(b => b.ConsultationRowId)
                        .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ConsultationBookingRow>(booking =>
        {
            booking.ToTable("ConsultationBookings");
            booking.HasKey(b => b.Id);
            booking.Property(b => b.StudentName).HasMaxLength(200).IsRequired();
            booking.Property(b => b.StudentEmail).HasMaxLength(200).IsRequired();
            // Студент не може записатися двічі на ту саму консультацію
            booking.HasIndex(b => new { b.ConsultationRowId, b.StudentEmail }).IsUnique();
        });
    }
}
