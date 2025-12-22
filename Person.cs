using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_Teacher___Student;

public abstract class Person : Course
{
    public int? Id { get; set; }
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
    public string? FullName { get => $"{Firstname} {Lastname}"; }
    public required NationalCode? NationalCode { get; set; }
    public override string ToString() =>
       $"Id: {Id} FullName: {FullName} NationalCode: {NationalCode}" + base.ToString();
}