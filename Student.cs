using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_Teacher___Student;

public class Student : Person
{
    public List<Teacher> teachers = [];
    public StudentCode? StudentCode { get; set; }
    public override string ToString() =>
        base.ToString() + $" StudentCode: {StudentCode}";
}
