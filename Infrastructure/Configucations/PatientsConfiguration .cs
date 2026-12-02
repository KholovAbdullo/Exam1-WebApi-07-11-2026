using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class PatientsConfiguration : IEntityTypeConfiguration<Patients>
{
    public void Configure(EntityTypeBuilder<Patients> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.FullName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Phone).IsRequired().HasMaxLength(50);
        builder.Property(x => x.birthdate).IsRequired();
        builder.Property(x => x.Isactive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.Createdat).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}