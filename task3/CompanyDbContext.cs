using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using task3.Models;

namespace task3
{
    public class CompanyDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }

  
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=company.db");
        }
    }
}
