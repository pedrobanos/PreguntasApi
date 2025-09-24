namespace PreguntasApi.Models
{
    using System.Collections.Generic;

    public class Question
    {
        public int Id { get; set; }
        public string QuestionName { get; set; } = string.Empty;
        public string CorrectOption { get; set; } = string.Empty;
        public int TopicId { get; set; }
        public Topic Topic { get; set; } = null!;
        public ICollection<Option> Options { get; set; } = new List<Option>();
    }

}
