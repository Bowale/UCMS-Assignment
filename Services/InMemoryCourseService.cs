using UCMSAssignment3.Models;

namespace UCMSAssignment3.Services;

public class InMemoryCourseService : ICourseService
{
    private readonly List<Course> _courses =
    [
        new Course
        {
            Id = 1,
            Code = "PROG8555",
            Title = "Advanced Web Technologies",
            Instructor = "John Doe",
            Credits = 3,
            Capacity = 30,
            EnrolledStudents = 24,
            DeliveryMode = "Hybrid",
            Description = "Build secure web applications using modern ASP.NET Core MVC patterns."
        },
        new Course
        {
            Id = 2,
            Code = "INFO8750",
            Title = "Enterprise Systems Integration",
            Instructor = "John Doe",
            Credits = 3,
            Capacity = 28,
            EnrolledStudents = 18,
            DeliveryMode = "In Person",
            Description = "Connect business systems using REST APIs, queues, and integration workflows."
        },
        new Course
        {
            Id = 3,
            Code = "CLOUD8600",
            Title = "Secure Cloud Development",
            Instructor = "John Doe",
            Credits = 3,
            Capacity = 24,
            EnrolledStudents = 0,
            DeliveryMode = "Online",
            Description = "Apply cloud-native practices for deployment, monitoring, and secure delivery."
        }
    ];

    private readonly StudentProfile _student = new()
    {
        StudentNumber = "8990011",
        FullName = "John Doe",
        ProgramName = "Computer Programming and Analysis",
        Semester = "Winter 2026",
        EmailAddress = "johndoe@conestogac.on.ca"
    };

    private readonly Dictionary<string, HashSet<int>> _studentRegistrations = new()
    {
        ["8990011"] = [1, 2]
    };

    public IReadOnlyList<Course> GetAllCourses()
    {
        return _courses
            .OrderBy(course => course.Code)
            .ToList();
    }

    public Course? GetCourseById(int id)
    {
        return _courses.FirstOrDefault(course => course.Id == id);
    }

    public void DeleteCourse(int id)
    {
        var course = GetCourseById(id) ?? throw new InvalidOperationException("Course not found.");

        if (course.HasActiveEnrollments)
        {
            throw new InvalidOperationException("A course with registered students cannot be deleted.");
        }

        _courses.Remove(course);

        foreach (var registrations in _studentRegistrations.Values)
        {
            registrations.Remove(id);
        }
    }

    public StudentProfile GetStudentProfile()
    {
        return _student;
    }

    public IReadOnlyList<Course> GetRegisteredCourses(string studentNumber)
    {
        if (!_studentRegistrations.TryGetValue(studentNumber, out var registeredCourseIds))
        {
            return [];
        }

        return _courses
            .Where(course => registeredCourseIds.Contains(course.Id))
            .OrderBy(course => course.Code)
            .ToList();
    }

    public void RegisterStudent(string studentNumber, int courseId)
    {
        var course = GetCourseById(courseId) ?? throw new InvalidOperationException("Course not found.");

        if (!_studentRegistrations.TryGetValue(studentNumber, out var registrations))
        {
            registrations = [];
            _studentRegistrations[studentNumber] = registrations;
        }

        if (registrations.Contains(courseId))
        {
            throw new InvalidOperationException("The student is already registered in this course.");
        }

        if (!course.SeatsAvailable)
        {
            throw new InvalidOperationException("The selected course is already full.");
        }

        registrations.Add(courseId);
        course.EnrolledStudents += 1;
    }
}
