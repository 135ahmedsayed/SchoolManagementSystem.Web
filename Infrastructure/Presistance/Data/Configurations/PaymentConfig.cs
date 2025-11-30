
using Domain.Models.SchoolEntity;

namespace Presistance.Data.Configurations;

public class PaymentConfig : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).IsRequired().HasColumnType("decimal(15,2)");
        builder.Property(p => p.PaymentDate).IsRequired();
        builder.HasOne(p => p.Student)
            .WithMany(s => s.Payments)
            .HasForeignKey(p => p.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(n => n.Notes)
            .HasColumnType("nvarchar")
            .IsRequired(false)
            .HasMaxLength(200);
    }
}
