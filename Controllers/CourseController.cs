using Microsoft.AspNetCore.Mvc;
using UCMSAssignment3.Filters;
using UCMSAssignment3.Services;

namespace UCMSAssignment3.Controllers;

[ActivityLogFilter]
public class CourseController : Controller
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public IActionResult Index()
    {
        var courses = _courseService.GetAllCourses();
        return View("Index", courses);
    }

    public IActionResult Details(int id)
    {
        var course = _courseService.GetCourseById(id);
        if (course is null)
        {
            return NotFound();
        }

        return View("Details", course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _courseService.DeleteCourse(id);
        TempData["StatusMessage"] = "Course deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
