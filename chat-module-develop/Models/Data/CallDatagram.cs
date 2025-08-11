using System;
namespace ChatModule.Models.Data
{
    public class CallDatagram
    {
        public int CallId { get; set; }
        public int UserId { get; set; }
        public string Datagram { get; set; }
    }
}
