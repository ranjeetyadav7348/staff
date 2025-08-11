using System;
namespace APIGatewayModule.Models
{
    public class TaskAssignment
    {
        public int Id { get; set; }
        public User User { get; set; }
        public Task Task { get; set; }
        public TaskAssignment()
        {
        }
    }
}
