using Microsoft.EntityFrameworkCore;
namespace Mission6Assignment.Models;

public class MovieFormContext : DbContext
{
    public MovieFormContext(DbContextOptions<MovieFormContext> options) : base(options)
    {
        
    }
    
    // define the tables in the database
    public DbSet<MovieForm> Movies { get; set; }
    
    public DbSet<Category> Categories { get; set; }
}