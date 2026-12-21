using MicroserviceDemo.Data;
using MicroserviceDemo.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        //Employee
        public EmployeeController(EmployeeDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }
        [HttpPost]
        public ActionResult<Employee> Create(Employee Employee)
        {
            _context.Employees.Add(Employee);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = Employee.Id }, Employee);
        }

        [HttpGet("{id}")]
        public async Task <ActionResult<Employee>> GetById(int id)
        {
            var item = await _context.Employees.FindAsync(id);
            if (item == null) return NotFound();
             var Client = _httpClientFactory.CreateClient("DepartementService");
            try
            {
                var Departements = await Client.GetFromJsonAsync<DepartementDTO>($"{item.Id}");


                if (Departements != null)
                {
                    item.Departement = Departements;
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it, return an error response, etc.)
                Console.WriteLine($"Error fetching department data: {ex.Message}");
            }
            return item;
        }
    }
}
