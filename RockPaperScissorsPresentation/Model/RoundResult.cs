namespace RockPaperScissorsPresentation.Model
{
    public class RoundResult
    {
        public Guid Id { get; set; }

        public string PlayerMove { get; set; } = "";

        public string ComputerMove { get; set; } = "";

        public string WinningResult { get; set; } = "";

        public DateTime TimePlayed { get; set; }
    }
}
