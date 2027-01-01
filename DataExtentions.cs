using Microsoft.EntityFrameworkCore;

namespace GameStoreAPI.Migrations
{
    public static class DataExtentions
    {
        public static void MigrateDB(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider
            .GetRequiredService<GameDBContext>();
            dbContext.Database.Migrate();
        }
    }
}