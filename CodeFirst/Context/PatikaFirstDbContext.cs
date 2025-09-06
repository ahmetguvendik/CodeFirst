using CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Context;

public class PatikaFirstDbContext : DbContext
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Game> Games { get; set; }  

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=PatikaCodeFirstDb1;User Id=sa;Password=Ahmet.123;Encrypt=True;TrustServerCertificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
}