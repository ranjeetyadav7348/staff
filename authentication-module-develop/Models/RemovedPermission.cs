using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthenticationModule.Models
{

    /// <summary>
    /// RemovedPermission model defines the database table that keeps the records of revoked permissions
    /// from a user with a specific role
    /// </summary>
    public class RemovedPermission
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PermissionId { get; set; }
        [NotMapped]
        public Permission permission { get; set; }
        public RemovedPermission()
        {
        }
    }
}
