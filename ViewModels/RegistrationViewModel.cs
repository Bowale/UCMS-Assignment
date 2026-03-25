using UCMSAssignment3.Models;

namespace UCMSAssignment3.ViewModels;

public class RegistrationViewModel
{
    public StudentProfile Student { get; set; } = new();
    public IReadOnlyList<Course> AvailableCourses { get; set; } = [];
}
