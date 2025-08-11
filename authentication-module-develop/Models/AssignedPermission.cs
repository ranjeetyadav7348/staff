using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// AssignedPermission model defines the database table that keeps records of permissions assigned to a user
    /// </summary>
    public class AssignedPermission
	{
		public int Id { get; set; }
		public int UserId { get; set; }
		public int PermissionId { get; set; }
        [NotMapped]
        public Permission permission { get; set; }
        public AssignedPermission()
        {
        }
    }
}
