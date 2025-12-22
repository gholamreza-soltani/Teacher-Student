using Exercise_Teacher___Student;

Instance.instance(out List<Student> students, out List<Teacher> teachers);




News("Teacher1(AH)");
string TeacherName1 = Console.ReadLine().ToLower();
Console.Clear();

var t1 = teachers.FirstOrDefault(x => x.FullName.Equals(TeacherName1, StringComparison.OrdinalIgnoreCase));

if (t1 != null)
{

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(t1.ToString());
    Console.WriteLine("\nStudents:");
    foreach (var student in t1.Students)
        Console.WriteLine($" - {student.ToString()}");
}

News("Teacher2(SD)");
string TeacherName2 = Console.ReadLine().ToLower();
Console.Clear();

var t2 = teachers.FirstOrDefault(x => x.FullName.Equals(TeacherName2, StringComparison.OrdinalIgnoreCase));

if (t2 != null)
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("------------------------------------------------------------------------------");
    Console.ResetColor();
    //Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine(t2.ToString());
    Console.WriteLine("\nStudents:");
    foreach (var student in t2.Students)
        Console.WriteLine($" - {student.ToString()}");
}

News("Student");
string StudentName = Console.ReadLine().ToLower();
Console.Clear();

var s = students.FirstOrDefault(x => x.FullName.Equals(StudentName, StringComparison.OrdinalIgnoreCase));

if (s != null)
{
    Console.WriteLine(s.ToString());
    Console.WriteLine("\nTeachers:");
    foreach (var teacher in s.teachers)
        Console.WriteLine($" - {teacher.ToString()}");
}

Console.ReadKey();

void News(string Message)
{
    Console.WriteLine($"Enter {Message} Name.");
}