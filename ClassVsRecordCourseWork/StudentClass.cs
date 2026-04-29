namespace ClassVsRecordCourseWork;

public class StudentClass
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Grade { get; set; }
    public string Specialty { get; set; }
    public int Semester { get; set; }

    public StudentClass(int id, string name, double grade, string specialty, int semester)
    {
        Id = id;
        Name = name;
        Grade = grade;
        Specialty = specialty;
        Semester = semester;
    }

    public override string ToString()
    {
        return $"Id={Id}, Name={Name}, Grade={Grade:F2}, Specialty={Specialty}, Semester={Semester}";
    }
}
