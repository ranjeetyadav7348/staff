using System;
namespace APIGatewayModule.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public string ChatType { get; set; }
        public User Owner { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }

        public Chat()
        {
        }
    }
}
