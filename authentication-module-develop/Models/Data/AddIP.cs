using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class AddIP
    {
        [Required]
        public string IPAddress { get; set; }
        public string PublicIPAddress { get; set; }
        public AddIP()
        {
        }
    }
}
