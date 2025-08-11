using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// Role is a model that defines the database for saving roles related records
    /// </summary>
    public class Role
    {
		public int Id { get; set; }
        [StringLength(20), MinLength(1)]
		public string Title { get; set; }
		public bool Default { get; set; }
        public DateTime CreatedOn { get; set; }
		public DateTime UpdatedOn { get; set; }
		public Role()
        {
        }
    }
}
