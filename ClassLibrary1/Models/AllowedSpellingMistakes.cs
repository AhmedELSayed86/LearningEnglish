namespace Domain.Models
{
    public class AllowedSpellingMistakes
    {
        public int MistakeID { get; set; }
        public int MeaningID { get; set; }
        public string WrongSpelling { get; set; }
        public string CorrectSpelling { get; set; }
        public string Notes { get; set; }
    }
}
