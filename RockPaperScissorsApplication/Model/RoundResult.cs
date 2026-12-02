namespace RockPaperScissorsApplication.Model
{
    public class RoundResult
    {
        public Guid Id { get; set; }
        public Move PlayerMove { get; set; }
        public Move ComputerMove { get; set; }
        public WinningResult WinningResult { get; set; }
        public DateTime TimePlayed { get; set; }
    }
}
