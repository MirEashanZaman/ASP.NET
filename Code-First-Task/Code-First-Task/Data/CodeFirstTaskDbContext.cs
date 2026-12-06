using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Code_First_Task.Data;

public partial class CodeFirstTaskDbContext : DbContext
{
    public CodeFirstTaskDbContext()
    {
    }

    public CodeFirstTaskDbContext(DbContextOptions<CodeFirstTaskDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=CodeFirstTaskDbContext");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
