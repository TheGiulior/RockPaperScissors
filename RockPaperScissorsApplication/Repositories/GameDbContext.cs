using Microsoft.EntityFrameworkCore;
using RockPaperScissorsApplication.Model;

namespace RockPaperScissorsApplication.Repositories
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options)
            : base(options)
        {
        }

        public DbSet<RoundResult> RoundResults { get; set; }
    }
}
