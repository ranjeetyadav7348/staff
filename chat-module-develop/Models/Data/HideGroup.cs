using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class HideGroup
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public string GroupIds { get; set; }
        public HideGroup()
        {
        }
    }
}
