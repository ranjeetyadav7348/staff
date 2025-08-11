using System;
namespace AuthenticationModule.Models
{
    /// <summary>
    /// AdminContact model defines the database table that keeps defualt or admin contact details
    /// </summary>
    public class AdminContact
    {
        public int Id { get; set; }
        public int Contact { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
    }
}
