using Microsoft.EntityFrameworkCore;
using Storage.Models;

namespace Storage;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) 
        : base(options)
    {
        Database.EnsureCreated();
    }
    
    
    
    public DbSet<Book> Books { get; set; }
}