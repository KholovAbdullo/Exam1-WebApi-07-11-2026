using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class DoctorsConfiguration : IEntityTypeConfiguration<Doctors>
{
    public void Configure(EntityTypeBuilder<Doctors> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.FullName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Specialty).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Isactive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.Hiredat).IsRequired();
    }
}