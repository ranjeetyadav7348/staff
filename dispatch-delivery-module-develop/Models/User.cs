using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [StringLength(50)]
        public string Email { get; set; }
        [Required]
        [StringLength(20)]
        public string Contact { get; set; }
        [Required]
        [StringLength(20)]
        public string Username { get; set; }
        [Required]
        [StringLength(10)]
        public string Gender { get; set; }
        [MaxLength(1000)]
        public byte[] PasswordHash { get; set; }
        [MaxLength(1000)]
        public byte[] PasswordSalt { get; set; }
        [StringLength(20)]
        public string SocialSecurityNumber { get; set; }
        [Required]
        [StringLength(20)]
        public string Terms { get; set; }
        [Required]
        [StringLength(500)]
        public string SecurityQuestion { get; set; }
        [Required]
        [StringLength(100)]
        public string SecurityAnswer { get; set; }
        public DateTime DateOfBirth { get; set; }
        [StringLength(1000)]
        public string Address { get; set; }
        [StringLength(1000)]
        public string ImagePath { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Status { get; set; }
        [StringLength(1000)]
        public string EncryptedKey { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime LastSeen { get; set; }
        public int ActivityStatus { get; set; }
        [StringLength(1000)]
        public string Token { get; set; }
        [StringLength(20)]
        public string Role { get; set; }
        [StringLength(500)]
        public string IMSI { get; set; }
        [StringLength(500)]
        public string IMEI { get; set; }
        [StringLength(50)]
        public string IP { get; set; }
        public int RoleId { get; set; }
        public User()
        {
        }
    }
}
