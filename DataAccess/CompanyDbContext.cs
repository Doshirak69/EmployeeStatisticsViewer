using EmployeeStatsViewer.Domain.Models;
using System.Configuration;
using System.Data.Entity;

namespace EmployeeStatsViewer.DataAccess
{
    public class CompanyDbContext:DbContext
    {
        public CompanyDbContext() 
            : base(Properties.Settings.Default.ConnectionString) { }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
