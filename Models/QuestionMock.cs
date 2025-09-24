namespace PreguntasApi.Models
{
    public class QuestionMock
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public List<Option> Options { get; set; } = new();
        public string CorrectOption { get; set; } = string.Empty;
    }
}
