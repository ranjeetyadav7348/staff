using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ChatModule.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50), MinLength(2)]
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
        [DefaultValue("")]
        public string SecurityQuestion { get; set; }
        [Required]
        [StringLength(100)]
        [DefaultValue("")]
        public string SecurityAnswer { get; set; }
        public DateTime DateOfBirth { get; set; }
        [StringLength(1000)]
        [DefaultValue("")]
        public string Address { get; set; }
        [StringLength(1000)]
        [DefaultValue("")]
        public string ImagePath { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Status { get; set; }
        [StringLength(1000)]
        [DefaultValue("")]
        public string EncryptedKey { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime LastSeen { get; set; }
        public int ActivityStatus { get; set; }
        [StringLength(1000)]
        [DefaultValue("")]
        public string Token { get; set; }
        [StringLength(20)]
        [DefaultValue("")]
        public string Role { get; set; }
        [StringLength(500)]
        [DefaultValue("")]
        public string IMSI { get; set; }
        [StringLength(500)]
        [DefaultValue("")]
        public string IMEI { get; set; }
        [StringLength(50)]
        [DefaultValue("")]
        public string IP { get; set; }
        [StringLength(1000)]
        [DefaultValue("")]
        public string Remarks { get; set; }
        public int RoleId { get; set; }
        public User()
        {
        }
    }
}
