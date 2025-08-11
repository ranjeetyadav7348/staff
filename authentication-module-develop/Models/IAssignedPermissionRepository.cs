using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IAssignedPermissionRepository
    {
        /// <summary>
        /// Add method is used to assign a permission to a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
		AssignedPermission Add(int userId, int permissionId);

        /// <summary>
        /// View method is used to view a specific permission
        /// </summary>
        /// <param name="assignedPermissionId"></param>
        /// <returns></returns>
        AssignedPermission View(int assignedPermissionId);

        /// <summary>
        /// List method is used to view all assigned permissions
        /// </summary>
        /// <returns></returns>
		IEnumerable<AssignedPermission> List();

        /// <summary>
        /// ListUsersByPermission method is used to view all users with a specific permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        IEnumerable<AssignedPermission> ListUsersByPermission(int permissionId);

        /// <summary>
        /// ListPermissionsByUser method is used to view all permissions of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<AssignedPermission> ListPermissionsByUser(int userId);

        /// <summary>
        /// Update method is used to edit a speicific permission assigned to a user
        /// </summary>
        /// <param name="assignedPermission"></param>
        /// <returns></returns>
        AssignedPermission Update(AssignedPermission assignedPermission);

        /// <summary>
        /// Delete method is used to delete a specific permission assigned to a user
        /// </summary>
        /// <param name="assignedPermissionId"></param>
        /// <returns></returns>
        AssignedPermission Delete(int assignedPermissionId);

        /// <summary>
        /// DeleteByUser method is used to un assign all assigned permissions to a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<AssignedPermission> DeleteByUser(int userId);
    }
}
