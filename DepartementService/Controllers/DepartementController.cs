using DepartementService.Data;
using DepartementService.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace DepartementService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartementController : ControllerBase
    {
        private readonly DepartementDbContext _context;
        public DepartementController(DepartementDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<ActionResult<Departement>> Create(Departement Departement)
        {
            _context.Departements.Add(Departement);
            _context.SaveChanges();

            // 👇 ही नवीन ओळ जोडा जी RabbitMQ मध्ये मेसेज पाठवेल!
            await SendDepartmentMessage(Departement);

            return CreatedAtAction(nameof(GetById), new { id = Departement.Id }, Departement);
        }

        [HttpGet("{id}")]
        public ActionResult<Departement> GetById(int id)
        {
            var item = _context.Departements.Find(id);
            if (item == null) return NotFound();
            return item;
        }
        // मेसेज भेजने का मेथड
        [NonAction]
        public async Task SendDepartmentMessage(object departmentData)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using (var connection = await factory.CreateConnectionAsync())
            using (var channel = await connection.CreateChannelAsync())
            {
                // १. Queue (क्यू) डिक्लेयर करें
                await channel.QueueDeclareAsync(queue: "department-queue",
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                // २. डेटा को JSON स्ट्रिंग और बाइट्स में बदलें
                var message = JsonSerializer.Serialize(departmentData);
                var body = Encoding.UTF8.GetBytes(message);

                // ३. RabbitMQ में मेसेज भेजें
               await channel.BasicPublishAsync(exchange: "",
                                     routingKey: "department-queue",
                                     body: body);

                Console.WriteLine($"[x] Sent Message: {message}");
            }
        }
    }
}
