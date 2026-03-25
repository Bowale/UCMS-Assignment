namespace UCMSAssignment3.Models;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int Capacity { get; set; }
    public int EnrolledStudents { get; set; }
    public string DeliveryMode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public bool HasActiveEnrollments => EnrolledStudents > 0;
    public bool SeatsAvailable => EnrolledStudents < Capacity;
}
