using Microsoft.EntityFrameworkCore;

public class GameDBContext : DbContext
{
    private readonly IConfiguration _configuration ;
    public GameDBContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_configuration["ConnectionStrings:DB"]);
        optionsBuilder.UseSeeding((context, _) =>
        {
            if (!context.Set<Games>().Any())
            {
                context.Set<Games>().AddRange(
                        new Games { Id = 1, Name = "GTA", Release = DateTime.Today, Downloads = 30 },
                        new Games { Id = 2, Name = "FIFA", Release = DateTime.Today, Downloads = 15 }
                );
                context.SaveChanges();
            }
        });

    }
    public DbSet<Games> games { set; get; }
}