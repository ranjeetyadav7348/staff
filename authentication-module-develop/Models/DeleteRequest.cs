using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// DeleteRequest model defines the database table that records deactivation requests
    /// </summary>
    public class DeleteRequest
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public string Reason { get; set; }
        [NotMapped]
        public User User { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public DeleteRequest()
        {
        }
    }
}
