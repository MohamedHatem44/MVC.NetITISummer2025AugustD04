using Microsoft.EntityFrameworkCore;
using MVCDemoD04.Models;

namespace MVCDemoD04.Context
{
    public class CompanyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=MVCDay04;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var departments = new List<Department>()
            {
                new Department {  DeptId = 1 , DeptName = "SD" },
                new Department {  DeptId = 2 , DeptName = "UI" },
                new Department {  DeptId = 3 , DeptName = "Mob" },
                new Department {  DeptId = 4 , DeptName = "Network" },
            };

            var employees = new List<Employee>()
            {
                new Employee { Id = 1, Name = "Ahmed", Age = 26 , Salary = 1234, DeptId = 1 },
                new Employee { Id = 2, Name = "Mohamed", Age = 36 , Salary = 2234, DeptId = 2 },
                new Employee { Id = 3, Name = "Sara", Age = 46 , Salary = 4234, DeptId = 3 },
                new Employee { Id = 4, Name = "Omar", Age = 25 , Salary = 5234, DeptId = 4 },
                new Employee { Id = 5, Name = "Ali", Age = 23 , Salary = 6234, DeptId = 1 },
                new Employee { Id = 6, Name = "Mai", Age = 36 , Salary = 7234, DeptId = 2 },
                new Employee { Id = 7, Name = "Ramy", Age = 49 , Salary = 8234, DeptId = 3 },
                new Employee { Id = 8, Name = "Hamada", Age = 18 , Salary = 9234, DeptId = 4 },
                new Employee { Id = 9, Name = "Hatem", Age = 26 , Salary = 10234, DeptId = 1 },
                new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234, DeptId = 2 },
            };

            modelBuilder
                .Entity<Department>()
                .HasData(departments);

            modelBuilder
                .Entity<Employee>()
                .HasData(employees);

            base.OnModelCreating(modelBuilder);
        }

        #region Tables
        public virtual DbSet<Employee> Employees {  get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        #endregion
    }
}
