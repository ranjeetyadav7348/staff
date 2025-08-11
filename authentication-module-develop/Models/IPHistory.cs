using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    public class IPHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [Required]
        public string IPAddress { get; set; }
        public string PublicIPAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
        public IPHistory()
        {
        }
    }
}
