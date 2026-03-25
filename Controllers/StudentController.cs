using Microsoft.AspNetCore.Mvc;
using UCMSAssignment3.Services;
using UCMSAssignment3.ViewModels;

namespace UCMSAssignment3.Controllers;

public class StudentController : Controller
{
    private readonly ICourseService _courseService;

    public StudentController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public IActionResult Profile()
    {
        var student = _courseService.GetStudentProfile();
        var model = new StudentDashboardViewModel
        {
            Student = student,
            RegisteredCourses = _courseService.GetRegisteredCourses(student.StudentNumber)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Registration()
    {
        var student = _courseService.GetStudentProfile();
        var registeredCourseIds = _courseService
            .GetRegisteredCourses(student.StudentNumber)
            .Select(course => course.Id)
            .ToHashSet();
        var model = new RegistrationViewModel
        {
            Student = student,
            AvailableCourses = _courseService
                .GetAllCourses()
                .Where(course => !registeredCourseIds.Contains(course.Id))
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Registration(int courseId)
    {
        var student = _courseService.GetStudentProfile();
        _courseService.RegisterStudent(student.StudentNumber, courseId);
        TempData["StatusMessage"] = "Course registration completed successfully.";
        return RedirectToAction(nameof(Profile));
    }
}
