using System;
namespace ChatModule.Models
{
    public class MessageTracker
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ChatId { get; set; }
        public MessageTracker()
        {
        }
    }
}
