using UCMSAssignment3.Models;

namespace UCMSAssignment3.Services;

public interface ICourseService
{
    IReadOnlyList<Course> GetAllCourses();
    Course? GetCourseById(int id);
    void DeleteCourse(int id);
    StudentProfile GetStudentProfile();
    IReadOnlyList<Course> GetRegisteredCourses(string studentNumber);
    void RegisterStudent(string studentNumber, int courseId);
}
