using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IDefinedPermissionRepository
    {
        /// <summary>
        /// Add method is used to assign a permission to a role 
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
		DefinedPermission Add(int roleId, int permissionId);

        /// <summary>
        /// View mehod is used to view a specific record of assigned permission to a role
        /// </summary>
        /// <param name="definedPermissionId"></param>
        /// <returns></returns>
        DefinedPermission View(int definedPermissionId);

        /// <summary>
        /// List method is used to view all defined permissions
        /// </summary>
        /// <returns></returns>
		IEnumerable<DefinedPermission> List();

        /// <summary>
        /// ListRolesByPermission method is used to view all roles that have a specific permisson
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
		IEnumerable<DefinedPermission> ListRolesByPermission(int permissionId);

        /// <summary>
        /// ListPermissionsByRole method is used to view all permissions assigned to a role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
		IEnumerable<DefinedPermission> ListPermissionsByRole(int roleId);

        /// <summary>
        /// Delete method is used to delete a specific defined permissions record
        /// </summary>
        /// <param name="definedPermissionId"></param>
        /// <returns></returns>
        DefinedPermission Delete(int definedPermissionId);
    }
}
