using System;
namespace APIGatewayModule.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public Message Message { get; set; }
        public User Receiver { get; set; }
        public int Status { get; set; }

        public Notification()
        {
        }
    }
}
