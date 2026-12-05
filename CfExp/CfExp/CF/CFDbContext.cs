using CfExp.CF;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CfExp.CF
{
    public class CFDbContext : DbContext
    {
        public CFDbContext(DbContextOptions<CFDbContext> options) : base(options)
        { }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(new Department()
            {
                Id = 1,
                Title = "CSE",
                CourseCount = 52
            }, new Department()
            { Id = 2, Title = "BBA", CourseCount = 44 });
        }
    }
}
