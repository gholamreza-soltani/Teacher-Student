using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_Teacher___Student;

public static class Instance
{
    public static void instance(out List<Student> students, out List<Teacher> teachers)
    {
        students = new List<Student>
        {
            #region Instancek
    new Student()
    {
        Id = 1,
        Firstname="Ali",
        Lastname="Imani",
        NationalCode=NationalCode.Create("1234567890"),
        StudentCode=StudentCode.Create("12345678910001"),
        
    },
    new Student()
    {
        Id = 2,
        Firstname="Hasan",
        Lastname="Mehri",
        NationalCode=NationalCode.Create("0123456789"),
        StudentCode=StudentCode.Create("12345678910002")
    },
    new Student()
    {
        Id = 3,
        Firstname="Reza",
        Lastname="Soltani",
        NationalCode=NationalCode.Create("0987654321"),
        StudentCode=StudentCode.Create("12345678910003")
    },

    new Student()
    {
        Id = 4,
        Firstname="Samane",
        Lastname="Iragi",
        NationalCode=NationalCode.Create("9876543210"),
        StudentCode=StudentCode.Create("12345678910004")
    },
    new Student()
    {
        Id = 5,
        Firstname="Saman",
        Lastname="Asadi",
        NationalCode=NationalCode.Create("1516171819"),
        StudentCode=StudentCode.Create("12345678910005")
    },
    new Student()
    {
        Id = 6,
        Firstname="Amir",
        Lastname="Rezayi",
        NationalCode=NationalCode.Create("1112131415"),
        StudentCode=StudentCode.Create("12345678910006")
    },
    new Student()
    {
        Id = 7,
        Firstname="Hosein",
        Lastname="Mardi",
        NationalCode=NationalCode.Create("1617181920"),
        StudentCode=StudentCode.Create("12345678910007")
    },
    new Student()
    {
        Id = 8,
        Firstname="Mina",
        Lastname="Shami",
        NationalCode=NationalCode.Create("2224262830"),
        StudentCode=StudentCode.Create("12345678910008")
    },
    new Student()
    {
        Id = 9,
        Firstname="Mohamad",
        Lastname="Jani",
        NationalCode=NationalCode.Create("3234363840"),
        StudentCode=StudentCode.Create("12345678910009")
    },
    new Student()
    {
        Id = 10,
        Firstname="Hamed",
        Lastname="Teimori",
        NationalCode=NationalCode.Create("7887563201"),
        StudentCode=StudentCode.Create("12345678910010")
    }
    #endregion
        };

        var t1 = new Teacher
        {
            Id = 1,
            Firstname = "Ali",
            Lastname = "Hafezi",
            NationalCode = NationalCode.Create("0110698980"),
            TeacherCode = TeacherCode.Create("12345678"),
            CourseCode=CourseCode.Create("1234"),
            Title ="Barnamesazi 1"
        };
        var t2 = new Teacher
        {
            Id = 2,
            Firstname = "Sinderela",
            Lastname = "Dehnabi",
            NationalCode = NationalCode.Create("0090858090"),
            TeacherCode = TeacherCode.Create("85858585"),
            CourseCode = CourseCode.Create("4321"),
            Title = "farsi"
        };
        teachers = new List<Teacher> { t1, t2 };

        var k1 = students.Take(8).ToList();
        var k2 = students.Skip(3).Take(7).ToList();

        foreach (var item in k1)
        {
            t1.Students.Add(item);
            item.teachers.Add(t1);
        }
        foreach (var item in k2)
        {
            t2.Students.Add(item);
            item.teachers.Add(t2);
        }
    }
}
