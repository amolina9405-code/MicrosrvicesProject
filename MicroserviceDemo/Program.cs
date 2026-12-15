using MicroserviceDemo.Data;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient("DepartementService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5052/api/Departement");
});

// RabbitMQ कडून मेसेज रिसिव्ह करण्यासाठी बॅकग्राउंड टास्क
_ = Task.Run(async () =>
{
    var factory = new ConnectionFactory() { HostName = "localhost" };
    using (var connection = await factory.CreateConnectionAsync())
    using (var channel = await connection.CreateChannelAsync())
    {
        await channel.QueueDeclareAsync(queue: "department-queue",
                                        durable: true,
                                        exclusive: false,
                                        autoDelete: false,
                                        arguments: null);

        var consumer = new RabbitMQ.Client.Events.AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            // मेसेज कन्सोलवर प्रिंट होईल
            Console.WriteLine($"[x] MicroserviceDemo Received: {message}");
            await Task.CompletedTask;
        };

        await channel.BasicConsumeAsync(queue: "department-queue",
                                       autoAck: true,
                                       consumer: consumer);

        // थ्रेड चालू ठेवण्यासाठी
        while (true) { await Task.Delay(1000); }
    }
});
var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
   
// }

app.UseSwagger();
    app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
