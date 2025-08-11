using System;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// Permission model defines the database table that keeps the permissions related records
    /// </summary>
    public class Permission
    {
        public int Id { get; set; }
        [StringLength(100), MinLength(1)]
        public string Title { get; set; }
        [StringLength(2000), MinLength(1)]
        public string Description { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Permission()
        {
        }
    }
}
