using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreguntasApi.Data;
using PreguntasApi.Models;
using PreguntasApi.DTOs;

namespace PreguntasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Topics)
                    .ThenInclude(t => t.Questions)
                        .ThenInclude(q => q.Options)
                .ToListAsync();

            var coursesDto = courses.Select(c => new CourseDto
            {
                Name = c.Name,
                Topics = c.Topics.Select(t => new TopicDto
                {
                    Name = t.Name,
                    Questions = t.Questions.Select(q => new QuestionDto
                    {
                        QuestionName = q.QuestionName,
                        CorrectOption = q.CorrectOption,
                        Options = q.Options.Select(o => new OptionDto
                        {
                            Letter = o.Letter,
                            Text = o.Text
                        }).ToList()
                    }).ToList()
                }).ToList()
            }).ToList();

            return Ok(coursesDto);
        }

        // GET: api/Courses/{courseName}/topics
        [HttpGet("{courseName}/topics")]
        public async Task<IActionResult> GetTopicsByCourse(string courseName)
        {
            var course = await _context.Courses
                .Include(c => c.Topics)
                    .ThenInclude(t => t.Questions)
                        .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(c => c.Name.ToLower() == courseName.ToLower());

            if (course == null)
                return NotFound($"Course '{courseName}' not found.");

            var topicsDto = course.Topics.Select(t => new TopicDto
            {
                Name = t.Name,
                Questions = t.Questions.Select(q => new QuestionDto
                {
                    QuestionName = q.QuestionName,
                    CorrectOption = q.CorrectOption,
                    Options = q.Options.Select(o => new OptionDto
                    {
                        Letter = o.Letter,
                        Text = o.Text
                    }).ToList()
                }).ToList()
            }).ToList();

            return Ok(topicsDto);
        }

        // GET: api/Courses/{courseName}/topics/{topicName}/questions
        [HttpGet("{courseName}/topics/{topicName}/questions")]
        public async Task<IActionResult> GetQuestionsByTopic(string courseName, string topicName)
        {
            var topic = await _context.Topics
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Options)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Name.ToLower() == topicName.ToLower() && t.Course.Name.ToLower() == courseName.ToLower());

            if (topic == null)
                return NotFound($"Topic '{topicName}' in course '{courseName}' not found.");

            var questionsDto = topic.Questions.Select(q => new QuestionDto
            {
                QuestionName = q.QuestionName,
                CorrectOption = q.CorrectOption,
                Options = q.Options.Select(o => new OptionDto
                {
                    Letter = o.Letter,
                    Text = o.Text
                }).ToList()
            }).ToList();

            return Ok(questionsDto);
        }
    }
}

