using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Interfaces
{
    public interface IRoundRepository
    {
        public Task SaveRoundResultAsync(RoundResultDto roundResult);
        public Task<List<RoundResult>> GetAllRounds();
    }
}
