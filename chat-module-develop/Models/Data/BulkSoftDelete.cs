using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class BulkSoftDelete
    {
        [Required]
        public int GroupId { get; set; }
        [Required]
        public string MessagesList { get; set; }
    }
}
