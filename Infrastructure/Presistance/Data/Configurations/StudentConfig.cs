using Domain.Models.SchoolEntity;

namespace Presentation.Data.Configurations;

public class StudentConfig : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.StudentCode).IsRequired().HasMaxLength(50);
        builder.Property(s => s.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(s => s.LastName).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Email).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Address).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Phone).IsRequired().HasMaxLength(11);
        builder.Property(s => s.ParentPhone).IsRequired().HasMaxLength(11);
        builder.Property(s => s.DOB).IsRequired();
        
        builder.HasOne(s => s.ClassRoom)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassRoomId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(s => s.Department)
            .WithMany(c => c.students)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.User)
            .WithOne()
            .HasForeignKey<Student>(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);


    }
}
