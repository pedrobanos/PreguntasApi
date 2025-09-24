namespace PreguntasApi.DTOs
{
    public class TopicDto
    {
        public string Name { get; set; } = string.Empty;
        public List<QuestionDto> Questions { get; set; } = new();
    }
}
