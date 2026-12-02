using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Repositories;

namespace RockPaperScissorsApplication.Services
{
    public class GameService(IRoundRepository roundRepository) : IGameService
    {
        Dictionary<Move, Move> playerWins = new()
        {
            { Move.Rock, Move.Scissors },
            { Move.Paper, Move.Rock },
            { Move.Scissors, Move.Paper }
        };

        public async Task<Model.Responses.RoundResultDto> PlayRound(Move playerMove)
        {
            var computerMove = (Move)Random.Shared.Next(0, 3);

            var result = new Model.Responses.RoundResultDto
            {
                PlayerMove = playerMove,
                ComputerMove = computerMove
            };

            if (playerMove == computerMove)
            {
                result.WinningResult = Model.WinningResult.Draw;
            }
            else if (playerWins[playerMove] == computerMove)
            {
                result.WinningResult = Model.WinningResult.Win;
            }
            else
            {
                result.WinningResult = Model.WinningResult.Loss;
            }

            await roundRepository.SaveRoundResultAsync(result);

            return result;
        }

        public async Task<List<RoundResult>> GetRoundHistory() => await roundRepository.GetAllRounds();
    }
}
