using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceDemo.Model
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public decimal Salary { get; set; }

        [NotMapped]
        public DepartementDTO Departement { get; set; }
    }
}
