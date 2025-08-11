using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models.Data
{
    public class BulkContacts
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int[] Contacts { get; set; }
        public BulkContacts()
        {
        }
    }
}
