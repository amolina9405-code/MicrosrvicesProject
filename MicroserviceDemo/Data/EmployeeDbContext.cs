using MicroserviceDemo.Model;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceDemo.Data
{
    public class EmployeeDbContext :DbContext
    {
        public EmployeeDbContext(
           DbContextOptions<EmployeeDbContext> options)
           : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

