using Microsoft.EntityFrameworkCore;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Repositories;
using RockPaperScissorsApplication.Services;

namespace RockPaperScissorsApplication
{
    public static class Bootstrap
    {
        public static void AddRockPaperScissors(this IHostApplicationBuilder builder)
        {
            builder.Services.AddTransient<IGameService, GameService>();
            builder.Services.AddTransient<IRoundRepository, RoundRepository>();

            builder.Services.AddDbContext<GameDbContext>(options => options.UseSqlite("Data Source=game.db"));
        }
    }
}
