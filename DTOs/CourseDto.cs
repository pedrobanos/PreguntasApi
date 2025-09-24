namespace PreguntasApi.DTOs
{
    public class CourseDto
    {
        public string Name { get; set; } = string.Empty;
        public List<TopicDto> Topics { get; set; } = new();
    }
}
