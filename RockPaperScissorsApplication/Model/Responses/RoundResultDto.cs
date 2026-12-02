namespace RockPaperScissorsApplication.Model.Responses
{
    public class RoundResultDto
    {
        public Move PlayerMove { get; set; }
        public Move ComputerMove { get; set; }
        public WinningResult WinningResult { get; set; } 
    }
}
