using System;
namespace AuthenticationModule.Models
{
    /// <summary>
    /// Contact model defines the database table that keeps records of contact details
    /// </summary>
    public class Contact
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ContactId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public Contact()
        {
        }
    }
}
