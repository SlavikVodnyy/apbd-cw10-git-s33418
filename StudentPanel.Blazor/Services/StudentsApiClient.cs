using System.Net;
using System.Net.Http.Json;
using StudentPanel.Blazor.Models;

namespace StudentPanel.Blazor.Services;

public sealed class StudentsApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<StudentDto>> GetStudentsAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<IReadOnlyList<StudentDto>>("/api/students", cancellationToken) ?? [];
    }

    public async Task<StudentDetailsDto?> GetStudentAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"/api/students/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StudentDetailsDto>(cancellationToken);
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentRequest request, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/api/students", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StudentDto>(cancellationToken)
            ?? throw new InvalidOperationException("The API did not return the created student.");
    }

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<IReadOnlyList<CourseDto>>("/api/courses", cancellationToken) ?? [];
    }

    public async Task AssignCourseAsync(int studentId, AssignCourseRequest request, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/students/{studentId}/courses", request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
