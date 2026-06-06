using System.ComponentModel.DataAnnotations;

namespace StudentPanel.Blazor.Models;

public record StudentDto(int Id, string IndexNumber, string FirstName, string LastName, string Email, int Semester);

public record CourseDto(int Id, string Name, int Ects);

public record StudentCourseDto(int StudentId, int CourseId, DateTimeOffset AssignedAt);

public record AssignedCourseDto(int Id, string Name, int Ects, DateTimeOffset AssignedAt);

public record StudentDetailsDto(StudentDto Student, IReadOnlyList<AssignedCourseDto> Courses);

public sealed class CreateStudentRequest
{
    [Required(ErrorMessage = "Index number is required.")]
    public string IndexNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; } = 1;
}

public sealed class AssignCourseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    public int CourseId { get; set; }
}
