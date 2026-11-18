using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Data;

public class Database(DbContextOptions<Database> options):DbContext(options)
{
    public DbSet<Doctors> Doctors { get; set; }
    public DbSet<Patients> Patients { get; set; }
    public DbSet<Rooms> Rooms { get; set; }
}
