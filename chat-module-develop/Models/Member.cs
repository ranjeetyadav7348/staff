using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models
{
    public class Member
    {
        public int Id { get; set; }
        [Required]
        public int GroupId { get; set; }
        [Required]
        public int UserId { get; set; }
        [DefaultValue("")]
        public string Name { get; set; }
        [DefaultValue("")]
        public string ImagePath { get; set; }
        [DefaultValue("")]
        public string Role { get; set; }
        public int Status { get; set; }
        [DefaultValue("")]
        public string UniqueId { get; set; } 
        public DateTime JoinedOn { get; set; }
        public Member()
        {
        }
    }
}
