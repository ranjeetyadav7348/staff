using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace APIGatewayModule.Models
{
    public class User : IdentityUser
    {
        public string Name { get; set; }
        public string SocialSecurityNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Status { get; set; }
        public string EncryptedKey { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime LastSeen { get; set; }
        public int ActivityStatus { get; set; }
        public User()
        {
        }
    }
}
