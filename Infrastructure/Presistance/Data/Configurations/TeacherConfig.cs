
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;

public class TeacherConfig : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(t => t.LastName).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Specialization).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Salary).IsRequired().HasColumnName("decimal(15,2)");
        builder.Property(t => t.Phone).IsRequired().HasMaxLength(11);
        builder.Property(t => t.Email).IsRequired().HasMaxLength(50);

        builder.HasOne(s => s.Department)
            .WithMany(c => c.Teachers)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.User)
            .WithOne()
            .HasForeignKey<Teacher>(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
