using System;
namespace ChatModule.Models
{
    public class RequestLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Route { get; set; }
        public DateTime Time { get; set; }
    }
}
