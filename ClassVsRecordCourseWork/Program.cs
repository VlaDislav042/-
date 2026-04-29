using System.Text;
using ClassVsRecordCourseWork;
using ClassVsRecordCourseWork.Data;
using ClassVsRecordCourseWork.Services;

Console.OutputEncoding = Encoding.UTF8;

var classService = new ClassStudentService();
var recordService = new RecordStudentService();

while (true)
{
    Console.WriteLine("==============================================================");
    Console.WriteLine("Курсова работа: Сравнение на class и record");
    Console.WriteLine("Сценарий: Подготовка на списък за студентски стипендии");
    Console.WriteLine("==============================================================");
    Console.WriteLine("1 - Демонстрация 1: Равенство на обекти от два източника");
    Console.WriteLine("2 - Демонстрация 2: Корекция на оценка и копиране на запис");
    Console.WriteLine("3 - Демонстрация 3: Обединяване на списъци и кандидати за стипендия");
    Console.WriteLine("4 - Демонстрация 4: Използване на обект като ключ в Dictionary");
    Console.WriteLine("5 - Изпълни всички демонстрации");
    Console.WriteLine("0 - Изход");
    Console.Write("Избор: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            RunEqualityDemo();
            break;
        case "2":
            RunCopyDemo();
            break;
        case "3":
            RunScholarshipDemo();
            break;
        case "4":
            RunDictionaryDemo();
            break;
        case "5":
            RunEqualityDemo();
            RunCopyDemo();
            RunScholarshipDemo();
            RunDictionaryDemo();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Невалиден избор.");
            break;
    }

    Console.WriteLine();
}

void RunEqualityDemo()
{
    Console.WriteLine("=== Демонстрация 1: Един и същ студент, импортиран от две системи ===");

    var classStudentFromDeanOffice = new StudentClass(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3);
    var classStudentFromELearning = new StudentClass(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3);

    var recordStudentFromDeanOffice = new StudentRecord(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3);
    var recordStudentFromELearning = new StudentRecord(101, "Иван Петров", 5.80, "Софтуерно инженерство", 3);

    Console.WriteLine("Class вариант:");
    Console.WriteLine(classStudentFromDeanOffice);
    Console.WriteLine(classStudentFromELearning);
    Console.WriteLine($"== -> {classStudentFromDeanOffice == classStudentFromELearning}");
    Console.WriteLine($".Equals() -> {classStudentFromDeanOffice.Equals(classStudentFromELearning)}");

    Console.WriteLine();

    Console.WriteLine("Record вариант:");
    Console.WriteLine(recordStudentFromDeanOffice);
    Console.WriteLine(recordStudentFromELearning);
    Console.WriteLine($"== -> {recordStudentFromDeanOffice == recordStudentFromELearning}");
    Console.WriteLine($".Equals() -> {recordStudentFromDeanOffice.Equals(recordStudentFromELearning)}");

    Console.WriteLine();
    Console.WriteLine("Извод:");
    Console.WriteLine("При class двата обекта не са равни по подразбиране, въпреки че имат еднакви данни.");
    Console.WriteLine("При record двата обекта са равни, защото сравняването е по стойност.");
}

void RunCopyDemo()
{
    Console.WriteLine("=== Демонстрация 2: Корекция на оценка след преглед на изпит ===");

    var originalClassStudent = new StudentClass(202, "Мария Георгиева", 5.40, "Информатика", 2);
    var updatedClassStudent = classService.UpdateGrade(originalClassStudent, 5.70);

    var originalRecordStudent = new StudentRecord(202, "Мария Георгиева", 5.40, "Информатика", 2);
    var updatedRecordStudent = recordService.UpdateGrade(originalRecordStudent, 5.70);

    Console.WriteLine("Class вариант:");
    Console.WriteLine($"Оригинал: {originalClassStudent}");
    Console.WriteLine($"Ново копие: {updatedClassStudent}");

    Console.WriteLine();

    Console.WriteLine("Record вариант:");
    Console.WriteLine($"Оригинал: {originalRecordStudent}");
    Console.WriteLine($"Ново копие: {updatedRecordStudent}");

    Console.WriteLine();
    Console.WriteLine("Извод:");
    Console.WriteLine("При class копието с промяна се създава ръчно чрез нов обект.");
    Console.WriteLine("При record същото става по-кратко и по-ясно чрез with.");
}

void RunScholarshipDemo()
{
    Console.WriteLine("=== Демонстрация 3: Обединяване на списъци и избор на кандидати за стипендия ===");

    var deanOfficeClassStudents = SampleData.GetDeanOfficeClassStudents();
    var eLearningClassStudents = SampleData.GetELearningClassStudents();

    var deanOfficeRecordStudents = SampleData.GetDeanOfficeRecordStudents();
    var eLearningRecordStudents = SampleData.GetELearningRecordStudents();

    var mergedClassStudents = classService.MergeStudents(deanOfficeClassStudents, eLearningClassStudents);
    var mergedRecordStudents = recordService.MergeStudents(deanOfficeRecordStudents, eLearningRecordStudents);

    var classScholarshipCandidates = classService.BuildScholarshipCandidates(mergedClassStudents, 5.50);
    var recordScholarshipCandidates = recordService.BuildScholarshipCandidates(mergedRecordStudents, 5.50);

    Console.WriteLine($"Class - брой след обединяване: {mergedClassStudents.Count}");
    Console.WriteLine("Class - кандидати за стипендия:");
    foreach (var student in classScholarshipCandidates)
    {
        Console.WriteLine(student);
    }

    Console.WriteLine();

    Console.WriteLine($"Record - брой след обединяване: {mergedRecordStudents.Count}");
    Console.WriteLine("Record - кандидати за стипендия:");
    foreach (var student in recordScholarshipCandidates)
    {
        Console.WriteLine(student);
    }

    Console.WriteLine();
    Console.WriteLine("Извод:");
    Console.WriteLine("При class един и същ студент от различни източници остава два пъти в обединения списък.");
    Console.WriteLine("При record дублираният студент се разпознава по стойност и не се добавя втори път.");
}

void RunDictionaryDemo()
{
    Console.WriteLine("=== Демонстрация 4: Проверка на обработен студент в Dictionary ===");

    var classRegister = new Dictionary<StudentClass, decimal>
    {
        [new StudentClass(303, "Николай Димов", 5.95, "Компютърни науки", 4)] = 1200m
    };

    var recordRegister = new Dictionary<StudentRecord, decimal>
    {
        [new StudentRecord(303, "Николай Димов", 5.95, "Компютърни науки", 4)] = 1200m
    };

    var classQuery = new StudentClass(303, "Николай Димов", 5.95, "Компютърни науки", 4);
    var recordQuery = new StudentRecord(303, "Николай Димов", 5.95, "Компютърни науки", 4);

    Console.WriteLine($"Class - студентът намерен ли е в речника: {classService.HasProcessedStudent(classRegister, classQuery)}");
    Console.WriteLine($"Record - студентът намерен ли е в речника: {recordService.HasProcessedStudent(recordRegister, recordQuery)}");

    Console.WriteLine();
    Console.WriteLine("Извод:");
    Console.WriteLine("При class нов обект със същите данни не се открива като същия ключ.");
    Console.WriteLine("При record ключът се разпознава коректно, защото равенството е по стойност.");
}
