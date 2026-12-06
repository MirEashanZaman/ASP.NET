using Code_First_Task.CF;
using Microsoft.EntityFrameworkCore;

namespace Code_First_Task.CF
{
    public class CodeFirstTaskDbContext(DbContextOptions<CodeFirstTaskDbContext> options) : DbContext(options)
    {
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Title = "CSE", CourseCount = 52 },
                new Department { Id = 2, Title = "EEE", CourseCount = 44 },
                new Department { Id = 3, Title = "BBA", CourseCount = 36 }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FullName = "Mir Eashan Zaman", Designation = "Software Engineer", Salary = 80000, DepartmentId = 1 },
                new Employee { Id = 2, FullName = "Morshed Milton", Designation = "Telecommunications Engineer", Salary = 75000, DepartmentId = 2 },
                new Employee { Id = 3, FullName = "Tanjim Ahamad", Designation = "Financial Analyst", Salary = 70000, DepartmentId = 3 }
            );
        }
    }
}