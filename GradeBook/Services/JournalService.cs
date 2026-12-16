namespace GradeBook.Services;

public interface IJournalService
{
    IReadOnlyList<Student> Students { get; }
    IReadOnlyList<Course> Courses { get; }
    void AddStudent(string name);
    void AddCourse(string title);
    void AddGrade(Grade grade);
    void DeleteGrade(Grade grade);
    List<Grade> GetGrades(int studentId, int courseId);
}


public class JournalService(Data.ApplicationDbContext db) : IJournalService
{
    public IReadOnlyList<Student> Students => db.Students.ToList();
    public IReadOnlyList<Course> Courses => db.Courses.ToList();

    public void AddStudent(string name) { db.Students.Add(new Student { Name = name }); db.SaveChanges(); }
    public void AddCourse(string title) { db.Courses.Add(new Course { Title = title }); db.SaveChanges(); }
    public void AddGrade(Grade grade) { db.Grades.Add(grade); db.SaveChanges(); }
    public void DeleteGrade(Grade grade) { db.Grades.Remove(grade); db.SaveChanges(); }

    
    public List<Grade> GetGrades(int studentId, int courseId) => db.Grades
        .Where(g => studentId == 0 || g.StudentId == studentId)
        .Where(g => courseId == 0 || g.CourseId == courseId)
        .ToList();
}

  

