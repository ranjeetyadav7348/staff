using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IPermissionRepository
    {
        /// <summary>
        /// This method adds a new permission to the system
        /// </summary>
        /// <param name="permissionTitle"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        Permission Add(string permissionTitle, string description);

        /// <summary>
        /// This method is used to view a specific permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        Permission View(int permissionId);

        /// <summary>
        /// This method is used to list existing permissions
        /// </summary>
        /// <returns></returns>
        IEnumerable<Permission> List();

        /// <summary>
        /// This method is used to generate initial permissions to make system work at the time of installation
        /// </summary>
        /// <returns></returns>
        IEnumerable<Permission> Generate();

        /// <summary>
        /// This mehod updates an existing permission
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        Permission Update(Permission permission);

        /// <summary>
        /// This method returns the permissions assigned to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        AssignedPermission[] AssignedPermissions(int userId);

        /// <summary>
        /// This method returns the permissions revoked from a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        RemovedPermission[] RemovedPermissions(int userId);

        /// <summary>
        /// This method returns the permissions assigned to a specific role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        DefinedPermission[] DefinedPermissions(int roleId);

        /// <summary>
        /// This method deletes a given permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        Permission Delete(int permissionId);
    }
}
