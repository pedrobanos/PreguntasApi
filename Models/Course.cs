using System.ComponentModel.DataAnnotations.Schema;

namespace PreguntasApi.Models
{
    [Table("Courses")]
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    }
}

