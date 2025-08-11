using System;
namespace ChatModule.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime LastSeen { get; set; }
        public int Status { get; set; }
    }
}
