using System;
using System.Collections.Generic;

namespace API.Data.Entities;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int DepartmentId { get; set; }

    public double Cgpa { get; set; }

    public virtual Department Department { get; set; } = null!;
}
