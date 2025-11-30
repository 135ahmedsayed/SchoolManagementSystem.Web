
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;
public class ExamConfig : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("Exams");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExamName).IsRequired().HasMaxLength(50);
        builder.Property(e => e.ExamDate).IsRequired();
        builder.Property(e => e.TotalMark).IsRequired();
        builder.HasOne(e => e.Subject)
            .WithMany(c => c.Exams)
            .HasForeignKey(e => e.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.ClassRooms)
            .WithMany(c => c.Exams)
            .UsingEntity(j => j.ToTable("ExamClassRooms"));

    }
}
