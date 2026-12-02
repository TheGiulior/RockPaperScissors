using Microsoft.AspNetCore.Mvc;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Requests;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController(IGameService gameService) : ControllerBase
    {
        [HttpPost("play")]
        public async Task<ActionResult<RoundResultDto>> Play(PlayRequest request) => Ok(await gameService.PlayRound(request.PlayerMove));

        [HttpGet]
        public async Task<ActionResult<List<RoundResult>>> GetRoundHistory() => Ok(await gameService.GetRoundHistory());
    }
}