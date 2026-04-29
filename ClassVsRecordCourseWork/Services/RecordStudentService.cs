namespace ClassVsRecordCourseWork.Services;

public class RecordStudentService
{
    public StudentRecord UpdateGrade(StudentRecord student, double newGrade)
    {
        return student with { Grade = newGrade };
    }

    public List<StudentRecord> MergeStudents(IEnumerable<StudentRecord> deanOfficeStudents, IEnumerable<StudentRecord> eLearningStudents)
    {
        return new HashSet<StudentRecord>(deanOfficeStudents.Concat(eLearningStudents)).ToList();
    }

    public List<StudentRecord> BuildScholarshipCandidates(IEnumerable<StudentRecord> students, double minGrade)
    {
        return students
            .Where(s => s.Grade >= minGrade)
            .OrderByDescending(s => s.Grade)
            .ThenBy(s => s.Name)
            .ToList();
    }

    public bool HasProcessedStudent(Dictionary<StudentRecord, decimal> scholarshipRegister, StudentRecord student)
    {
        return scholarshipRegister.ContainsKey(student);
    }
}
