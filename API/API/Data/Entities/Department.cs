using System;
using System.Collections.Generic;

namespace API.Data.Entities;

public partial class Department
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int CourseCount { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
