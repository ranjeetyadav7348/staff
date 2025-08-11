using System;
namespace APIGatewayModule.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public Location PickupPoint { get; set; }
        public Location DropOffPoint { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Status { get; set; }
        public Task()
        {
        }
    }
}
