using System;
namespace AuthenticationModule.Models
{
    /// <summary>
    /// Reactivate model defines the database table that keeps the records for the
    /// user account reactivation requests
    /// </summary>
    public class Reactivate
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string DeactivateReason { get; set; }
        public string ReactivateReason { get; set; }
        public int Status { get; set; }
    }
}
