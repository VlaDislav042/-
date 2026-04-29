namespace ClassVsRecordCourseWork.Services;

public class ClassStudentService
{
    public StudentClass UpdateGrade(StudentClass student, double newGrade)
    {
        return new StudentClass(
            student.Id,
            student.Name,
            newGrade,
            student.Specialty,
            student.Semester);
    }

    public List<StudentClass> MergeStudents(IEnumerable<StudentClass> deanOfficeStudents, IEnumerable<StudentClass> eLearningStudents)
    {
        return new HashSet<StudentClass>(deanOfficeStudents.Concat(eLearningStudents)).ToList();
    }

    public List<StudentClass> BuildScholarshipCandidates(IEnumerable<StudentClass> students, double minGrade)
    {
        return students
            .Where(s => s.Grade >= minGrade)
            .OrderByDescending(s => s.Grade)
            .ThenBy(s => s.Name)
            .ToList();
    }

    public bool HasProcessedStudent(Dictionary<StudentClass, decimal> scholarshipRegister, StudentClass student)
    {
        return scholarshipRegister.ContainsKey(student);
    }
}
