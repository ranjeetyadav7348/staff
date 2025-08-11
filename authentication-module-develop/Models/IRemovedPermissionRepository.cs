using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IRemovedPermissionRepository
    {
        /// <summary>
        /// Add method is used to revoke a permission from a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
		RemovedPermission Add(int userId, int permissionId);

        /// <summary>
        /// View method is used to view a specific revoked permission
        /// </summary>
        /// <param name="revokedPermissionId"></param>
        /// <returns></returns>
        RemovedPermission View(int revokedPermissionId);

        /// <summary>
        /// ListUsersByPermission method is used to view all users with a specific revoked permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        IEnumerable<RemovedPermission> ListUsersByPermission(int permissionId);

        /// <summary>
        /// ListPermissionsByUser method is used to view all revoked permissions of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<RemovedPermission> ListPermissionsByUser(int userId);

        /// <summary>
        /// Delete method is used to delete a specific permission revoked from a user
        /// </summary>
        /// <param name="revokedPermissionId"></param>
        /// <returns></returns>
        RemovedPermission Delete(int revokedPermissionId);

        /// <summary>
        /// DeleteByUser method is used to un assign all revoked permissions from a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        IEnumerable<RemovedPermission> DeleteByUser(int userId);
    }
}
