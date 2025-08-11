using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthenticationModule.Models
{
    /// <summary>
    /// DefinedPermission model defines the database table that keeps record of permissions assigned to a role
    /// </summary>
    public class DefinedPermission
    {
		public int Id { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        [NotMapped]
        public Permission permission { get; set; }
        public DefinedPermission()
        {
        }
    }
}
