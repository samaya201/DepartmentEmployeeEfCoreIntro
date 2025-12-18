using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WorkSystemEfCoreIntro.Context;

public class AppDbContext:DbContext
{
    public DbSet<Models.Department> Departments { get; set; }
    public DbSet<Models.Employee> Employees { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=DESKTOP-4SJQ49B\SQLEXPRESS;Database=WorkSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
       /* base.OnConfiguring(optionsBuilder);*/
    }
}
