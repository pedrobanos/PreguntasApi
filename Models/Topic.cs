using System.ComponentModel.DataAnnotations.Schema;

namespace PreguntasApi.Models
{
    [Table("Topics")]
    public class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
