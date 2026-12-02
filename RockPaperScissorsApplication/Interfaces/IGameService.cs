using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Interfaces
{
    public interface IGameService
    {
        public Task<RoundResultDto> PlayRound(Move playerMove);
        public Task<List<RoundResult>> GetRoundHistory();
    }
}
