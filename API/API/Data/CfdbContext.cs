
using API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public partial class CfdbContext : DbContext
{
    public CfdbContext()
    {
    }

    public CfdbContext(DbContextOptions<CfdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Name=CFDbContext");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.Title).HasMaxLength(250);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.HasIndex(e => e.DepartmentId, "IX_Student_DepartmentId");

            entity.Property(e => e.Cgpa).HasColumnName("CGPA");
            entity.Property(e => e.Name).HasMaxLength(250);

            entity.HasOne(d => d.Department)
                .WithMany(p => p.Students)
                .HasForeignKey(d => d.DepartmentId);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");

            entity.HasKey(e => e.EmployeeId);

            entity.Property(e => e.FullName)
                .HasMaxLength(250);

            entity.Property(e => e.Designation)
                .HasMaxLength(150);

            entity.Property(e => e.Salary)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Department)
                .WithMany()
                .HasForeignKey(e => e.DepartmentId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
