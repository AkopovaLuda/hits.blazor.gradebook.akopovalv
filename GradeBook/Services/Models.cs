namespace GradeBook.Services;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
}

public class Grade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Value { get; set; } = 5;
    public DateTime Date { get; set; } = DateTime.Today;
}
