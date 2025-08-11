using System;
using System.ComponentModel.DataAnnotations;

namespace ChatModule.Models.Data
{
    public class BulkMembers
    {
        [Required]
        public int GroupId { get; set; }
        [Required]
        public string UserList { get; set; }
        public BulkMembers()
        {
        }
    }
}
