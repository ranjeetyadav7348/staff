using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class MemberForGroup
    {
        [Required]
        public int GroupId { get; set; }
        [Required]
        public int UserId { get; set; }
        public MemberForGroup()
        {
        }
    }
}
