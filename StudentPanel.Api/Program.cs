using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddSingleton<StudentsStore>();

var app = builder.Build();

app.UseCors();

app.MapGet("/api/students", (StudentsStore store) => store.GetStudents());

app.MapGet("/api/students/{id:int}", (int id, StudentsStore store) =>
{
    var student = store.GetStudentDetails(id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

app.MapPost("/api/students", (CreateStudentRequest request, StudentsStore store) =>
{
    var validation = Validate(request);
    if (validation.Count > 0)
    {
        return Results.ValidationProblem(validation);
    }

    var created = store.CreateStudent(request);
    return Results.Created($"/api/students/{created.Id}", created);
});

app.MapGet("/api/courses", (StudentsStore store) => store.GetCourses());

app.MapPost("/api/students/{id:int}/courses", (int id, AssignCourseRequest request, StudentsStore store) =>
{
    var validation = Validate(request);
    if (validation.Count > 0)
    {
        return Results.ValidationProblem(validation);
    }

    var assignment = store.AssignCourse(id, request.CourseId);
    return assignment switch
    {
        AssignCourseResult.NotFound => Results.NotFound(),
        AssignCourseResult.CourseNotFound => Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(request.CourseId)] = ["Choose an existing course."]
        }),
        AssignCourseResult.Success success => Results.Ok(success.Assignment),
        _ => Results.Problem("Unexpected course assignment result.")
    };
});

app.Run();

static Dictionary<string, string[]> Validate<T>(T model)
{
    var results = new List<ValidationResult>();
    var context = new ValidationContext(model!);

    if (Validator.TryValidateObject(model!, context, results, validateAllProperties: true))
    {
        return [];
    }

    return results
        .SelectMany(result => result.MemberNames.DefaultIfEmpty(string.Empty),
            (result, memberName) => new { memberName, result.ErrorMessage })
        .GroupBy(error => error.memberName)
        .ToDictionary(
            group => group.Key,
            group => group.Select(error => error.ErrorMessage ?? "Invalid value.").ToArray());
}

public sealed class StudentsStore
{
    private readonly object _lock = new();
    private readonly List<StudentDto> _students =
    [
        new(1, "s33418", "Maja", "Nowak", "maja.nowak@example.edu", 4),
        new(2, "s33419", "Adam", "Kowalski", "adam.kowalski@example.edu", 2),
        new(3, "s33420", "Julia", "Zielinska", "julia.zielinska@example.edu", 6)
    ];

    private readonly List<CourseDto> _courses =
    [
        new(1, "Blazor Fundamentals", 4),
        new(2, "Databases", 5),
        new(3, "Web API Design", 3),
        new(4, "Software Testing", 4)
    ];

    private readonly List<StudentCourseDto> _assignments =
    [
        new(1, 1, DateTimeOffset.UtcNow.AddDays(-12)),
        new(1, 3, DateTimeOffset.UtcNow.AddDays(-4)),
        new(2, 2, DateTimeOffset.UtcNow.AddDays(-8))
    ];

    public IReadOnlyList<StudentDto> GetStudents()
    {
        lock (_lock)
        {
            return _students.OrderBy(student => student.LastName).ThenBy(student => student.FirstName).ToList();
        }
    }

    public StudentDetailsDto? GetStudentDetails(int id)
    {
        lock (_lock)
        {
            var student = _students.SingleOrDefault(candidate => candidate.Id == id);
            if (student is null)
            {
                return null;
            }

            var courses = _assignments
                .Where(assignment => assignment.StudentId == id)
                .Join(_courses,
                    assignment => assignment.CourseId,
                    course => course.Id,
                    (assignment, course) => new AssignedCourseDto(course.Id, course.Name, course.Ects, assignment.AssignedAt))
                .OrderBy(course => course.Name)
                .ToList();

            return new StudentDetailsDto(student, courses);
        }
    }

    public StudentDto CreateStudent(CreateStudentRequest request)
    {
        lock (_lock)
        {
            var id = _students.Count == 0 ? 1 : _students.Max(student => student.Id) + 1;
            var student = new StudentDto(
                id,
                request.IndexNumber.Trim(),
                request.FirstName.Trim(),
                request.LastName.Trim(),
                request.Email.Trim(),
                request.Semester);

            _students.Add(student);
            return student;
        }
    }

    public IReadOnlyList<CourseDto> GetCourses()
    {
        lock (_lock)
        {
            return _courses.OrderBy(course => course.Name).ToList();
        }
    }

    public AssignCourseResult AssignCourse(int studentId, int courseId)
    {
        lock (_lock)
        {
            if (!_students.Any(student => student.Id == studentId))
            {
                return new AssignCourseResult.NotFound();
            }

            if (!_courses.Any(course => course.Id == courseId))
            {
                return new AssignCourseResult.CourseNotFound();
            }

            var existing = _assignments.SingleOrDefault(assignment =>
                assignment.StudentId == studentId && assignment.CourseId == courseId);
            if (existing is not null)
            {
                return new AssignCourseResult.Success(existing);
            }

            var assignment = new StudentCourseDto(studentId, courseId, DateTimeOffset.UtcNow);
            _assignments.Add(assignment);
            return new AssignCourseResult.Success(assignment);
        }
    }
}

public record StudentDto(int Id, string IndexNumber, string FirstName, string LastName, string Email, int Semester);

public record CourseDto(int Id, string Name, int Ects);

public record StudentCourseDto(int StudentId, int CourseId, DateTimeOffset AssignedAt);

public record AssignedCourseDto(int Id, string Name, int Ects, DateTimeOffset AssignedAt);

public record StudentDetailsDto(StudentDto Student, IReadOnlyList<AssignedCourseDto> Courses);

public sealed class CreateStudentRequest
{
    [Required]
    public string IndexNumber { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, 8)]
    public int Semester { get; set; } = 1;
}

public sealed class AssignCourseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    public int CourseId { get; set; }
}

public abstract record AssignCourseResult
{
    public sealed record Success(StudentCourseDto Assignment) : AssignCourseResult;

    public sealed record NotFound : AssignCourseResult;

    public sealed record CourseNotFound : AssignCourseResult;
}
