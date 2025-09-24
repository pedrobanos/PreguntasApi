namespace PreguntasApi.Models
{
    public class Option
    {
        public int Id { get; set; }
        public string Letter { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;
    }

}
