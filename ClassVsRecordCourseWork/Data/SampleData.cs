namespace ClassVsRecordCourseWork.Data;

public static class SampleData
{
    public static List<StudentClass> GetDeanOfficeClassStudents()
    {
        return new List<StudentClass>
        {
            new StudentClass(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3),
            new StudentClass(102, "Мария Георгиева", 5.40, "Информатика", 2),
            new StudentClass(103, "Николай Димов", 5.95, "Компютърни науки", 4)
        };
    }

    public static List<StudentClass> GetELearningClassStudents()
    {
        return new List<StudentClass>
        {
            new StudentClass(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3),
            new StudentClass(104, "Елена Стоянова", 5.60, "Софтуерни системи", 2),
            new StudentClass(105, "Петър Колев", 4.90, "Информационни технологии", 1)
        };
    }

    public static List<StudentRecord> GetDeanOfficeRecordStudents()
    {
        return new List<StudentRecord>
        {
            new StudentRecord(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3),
            new StudentRecord(102, "Мария Георгиева", 5.40, "Информатика", 2),
            new StudentRecord(103, "Николай Димов", 5.95, "Компютърни науки", 4)
        };
    }

    public static List<StudentRecord> GetELearningRecordStudents()
    {
        return new List<StudentRecord>
        {
            new StudentRecord(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3),
            new StudentRecord(104, "Елена Стоянова", 5.60, "Софтуерни системи", 2),
            new StudentRecord(105, "Петър Колев", 4.90, "Информационни технологии", 1)
        };
    }
}
