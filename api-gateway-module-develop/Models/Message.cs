using System;
namespace APIGatewayModule.Models
{
    public class Message
    {
        public Message()
        {
        }
        public int Id { get; set; }
        public object MyProperty { get; set; }
        public string Text { get; set; }
        public Attachement Attachements { get; set; }
        public User Sender { get; set; }
        public int Receiver { get; set; }
        public DateTime SentAt { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
        public string Links { get; set; }
        public int ActionType { get; set; }
    }
}
