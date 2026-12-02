using Microsoft.EntityFrameworkCore;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Repositories
{
    public class RoundRepository(GameDbContext gameDbContext) : IRoundRepository
    {
        public async Task SaveRoundResultAsync(RoundResultDto roundResult)
        {
            var saveResult = new RoundResult
            {
                Id = Guid.NewGuid(),
                PlayerMove = roundResult.PlayerMove,
                ComputerMove = roundResult.ComputerMove,
                WinningResult = roundResult.WinningResult,
                TimePlayed = DateTime.Now
            };

            await gameDbContext.RoundResults.AddAsync(saveResult);
            await gameDbContext.SaveChangesAsync();
        }

        public async Task<List<RoundResult>> GetAllRounds()
        {
            return await gameDbContext.RoundResults
                .OrderByDescending(x => x.TimePlayed)
                .ToListAsync();
        }
    }
}
