namespace ClassVsRecordCourseWork;

public record StudentRecord(int Id, string Name, double Grade, string Specialty, int Semester)
{
    public override string ToString()
    {
        return $"Id={Id}, Name={Name}, Grade={Grade:F2}, Specialty={Specialty}, Semester={Semester}";
    }
}
