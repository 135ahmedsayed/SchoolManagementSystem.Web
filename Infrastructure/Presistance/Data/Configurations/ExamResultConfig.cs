
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;
public class ExamResultConfig : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.ToTable("ExamResults");
        builder.HasKey(er => er.Id);
        builder.Property(er => er.Score).IsRequired()
            .HasColumnType("decimal(10,2)");
        builder.HasOne(er => er.Student)
            .WithMany(s => s.ExamResults)
            .HasForeignKey(er => er.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(er => er.Exam)
            .WithMany(e => e.Results)
            .HasForeignKey(er => er.ExamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
