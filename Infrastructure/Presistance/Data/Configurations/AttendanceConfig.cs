
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;
public class AttendanceConfig : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Date).IsRequired();
        builder.Property(a => a.IsPresent).IsRequired();

    }
}
