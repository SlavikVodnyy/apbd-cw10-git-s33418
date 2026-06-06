using StudentPanel.Blazor.Models;

namespace StudentPanel.Blazor.Services;

public sealed class ObservedStudentsState
{
    private readonly Dictionary<int, StudentDto> _students = [];

    public event Action? Changed;

    public int Count => _students.Count;

    public IReadOnlyList<StudentDto> Students => _students.Values
        .OrderBy(student => student.LastName)
        .ThenBy(student => student.FirstName)
        .ToList();

    public bool Contains(int studentId) => _students.ContainsKey(studentId);

    public void Add(StudentDto student)
    {
        _students[student.Id] = student;
        Changed?.Invoke();
    }

    public void Remove(int studentId)
    {
        if (_students.Remove(studentId))
        {
            Changed?.Invoke();
        }
    }

    public void Toggle(StudentDto student)
    {
        if (Contains(student.Id))
        {
            Remove(student.Id);
            return;
        }

        Add(student);
    }
}
