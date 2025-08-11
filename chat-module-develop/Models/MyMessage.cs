using System;
namespace ChatModule.Models
{
    public class MyMessage
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public int GroupId { get; set; }
        public int Status { get; set; }
        public MyMessage()
        {
        }
    }
}
