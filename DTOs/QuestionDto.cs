namespace PreguntasApi.DTOs
{
    public class QuestionDto
    {
        public string QuestionName { get; set; } = string.Empty;
        public string CorrectOption { get; set; } = string.Empty;
        public List<OptionDto> Options { get; set; } = new();
    }
}
