using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PreguntasApi.Data;
using PreguntasApi.Models;
using System.Text;
using System.Text.Json;



var builder = WebApplication.CreateBuilder(args);

// Configurar DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // en desarrollo
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});



var app = builder.Build();

// Migraciones y carga de datos inicial
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Crear cursos si no existen
    var inicialCourse = db.Courses
        .Include(c => c.Topics)
        .FirstOrDefault(c => c.Name == "Inicial") ?? new Course { Name = "Inicial" };

    var reciclajeCourse = db.Courses
        .Include(c => c.Topics)
        .FirstOrDefault(c => c.Name == "Reciclaje") ?? new Course { Name = "Reciclaje" };

    var mocksPath = Path.Combine(app.Environment.ContentRootPath, "mocks");

    foreach (var file in Directory.GetFiles(mocksPath, "*.json"))
    {
        var fileName = Path.GetFileNameWithoutExtension(file);

        // Determinar curso
        var course = fileName.Contains("_T2") ? reciclajeCourse : inicialCourse;

        // Topic name (sin "_T2")
        var topicName = fileName.Replace("_T2", "");

        // Buscar si ya existe el topic en ese curso
        var topic = db.Topics
            .Include(t => t.Questions)
            .FirstOrDefault(t => t.Name == topicName && t.CourseId == course.Id);

        if (topic == null)
        {
            topic = new Topic { Name = topicName, Course = course };
            db.Topics.Add(topic);
        }

        // Leer JSON
        var json = File.ReadAllText(file);
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var questionMocks = JsonSerializer.Deserialize<List<QuestionMock>>(json, opts);

        if (questionMocks != null)
        {
            foreach (var qm in questionMocks)
            {
                // Evitar duplicar preguntas (si quieres comprobar antes)
                if (!topic.Questions.Any(q => q.QuestionName == qm.Question))
                {
                    var question = new Question
                    {
                        QuestionName = qm.Question,
                        CorrectOption = qm.CorrectOption,
                        Options = qm.Options ?? new List<Option>()
                    };
                    topic.Questions.Add(question);
                }
            }
        }
    }

    if (inicialCourse.Id == 0) db.Courses.Add(inicialCourse);
    if (reciclajeCourse.Id == 0) db.Courses.Add(reciclajeCourse);

    db.SaveChanges();
}

//JWT Config





// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Y luego
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers(); // <- Muy importante
app.Run();

