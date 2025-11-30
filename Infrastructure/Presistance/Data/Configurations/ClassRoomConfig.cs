using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;
public class ClassRoomConfig : IEntityTypeConfiguration<ClassRoom>
{
    public void Configure(EntityTypeBuilder<ClassRoom> builder)
    {
        builder.ToTable("ClassRooms");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(5);

        builder.HasOne(c => c.Grade)
            .WithMany(r => r.ClassRooms)
            .HasForeignKey(r => r.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
