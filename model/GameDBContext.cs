using Microsoft.EntityFrameworkCore;

public class GameDBContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=ABDALLA\\SQLEXPRESS;database=gamestore;Integrated Security=True;TrustServerCertificate=True");
    }
    
}