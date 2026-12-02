using Domain.Models;
using Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Data;

public class Database(DbContextOptions<Database> options):DbContext(options)
{
    public DbSet<Doctors> Doctors { get; set; }
    public DbSet<Patients> Patients { get; set; }
    public DbSet<Rooms> Rooms { get; set; }
    public DbSet<AppUsers> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new DoctorsConfiguration());
        modelBuilder.ApplyConfiguration(new PatientsConfiguration());
        modelBuilder.ApplyConfiguration(new RoomsConfiguration());
        modelBuilder.ApplyConfiguration(new AppUserConfiguration());
    }

}
