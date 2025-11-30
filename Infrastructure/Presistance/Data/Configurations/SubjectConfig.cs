
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;
public class SubjectConfig : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subjects");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SubjectName).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Description)
            .HasColumnType("nvarchar")
            .IsRequired(false)
            .HasMaxLength(200);
        builder.HasOne(s => s.Grade)
            .WithOne()
            .HasForeignKey<Subject>(s => s.GradeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Teacher)
            .WithMany()
            .HasForeignKey(s => s.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
