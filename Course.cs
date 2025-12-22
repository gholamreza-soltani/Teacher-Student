using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_Teacher___Student;

public abstract class Course
{
    public CourseCode? CourseCode { get; set; }
    public string? Title { get; set; }
    //public Teacher? Teacher { get; set; }
    //public List<Student>? Student { get; set; }
    public override string ToString() =>
          $" Title: {Title} CourseCode: {CourseCode}";

}
