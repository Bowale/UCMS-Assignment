using UCMSAssignment3.Models;

namespace UCMSAssignment3.ViewModels;

public class StudentDashboardViewModel
{
    public StudentProfile Student { get; set; } = new();
    public IReadOnlyList<Course> RegisteredCourses { get; set; } = [];
}
