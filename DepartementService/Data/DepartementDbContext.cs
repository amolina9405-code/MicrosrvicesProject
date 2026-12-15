using DepartementService.Model;
using Microsoft.EntityFrameworkCore;
namespace DepartementService.Data
{
    public class DepartementDbContext : DbContext
    {
      
            public DepartementDbContext(
             DbContextOptions<DepartementDbContext> options)
             : base(options)
            {
            }

            public DbSet<Departement> Departements { get; set; }
        
    }
}
