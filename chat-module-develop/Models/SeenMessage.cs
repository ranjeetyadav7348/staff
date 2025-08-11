using System;
namespace ChatModule.Models
{
    public class SeenMessage
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int UserId { get; set; }
        public int MessageId { get; set; }
        public DateTime SeenAt { get; set; }
        public SeenMessage()
        {
        }
    }
}
