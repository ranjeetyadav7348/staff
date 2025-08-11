using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLRemovedPermissionRepository : IRemovedPermissionRepository
    {
        public AppDbContext context { get; }
        public SQLRemovedPermissionRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to revoke a permission from a user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public RemovedPermission Add(int userId, int permissionId)
        {
            // Creating removed permissions object
            RemovedPermission removedPermission = new RemovedPermission()
            {
                UserId = userId,
                PermissionId = permissionId
            };

            // Adding removed permissions object to database
            context.RemovedPermissions.Add(removedPermission);

            // Saving database
            context.SaveChanges();

            // Returning newly created object
            return removedPermission;
        }

        /// <summary>
        /// Delete method is used to delete a specific permission revoked from a user
        /// </summary>
        /// <param name="revokedPermissionId"></param>
        /// <returns></returns>
        public RemovedPermission Delete(int revokedPermissionId)
        {
            // Getting removed permission
            var removedPermission = context.RemovedPermissions.Find(revokedPermissionId);

            // Checking if given object exists
            if (removedPermission == null)
            {
                return null;
            }

            // Removing object from database
            context.RemovedPermissions.Remove(removedPermission);

            // Saving database state
            context.SaveChanges();

            // Returning deleted object
            return removedPermission;
        }

        /// <summary>
        /// DeleteByUser method is used to un assign all revoked permissions from a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<RemovedPermission> DeleteByUser(int userId)
        {
            // Getting all revoked permissions of a user
            var removedPermissions = context.RemovedPermissions.Where(x => x.UserId == userId);

            // Checking if permissions are returned
            if (removedPermissions == null)
            {
                return null;
            }

            if (removedPermissions.Count() <= 0)
            {
                return null;
            }

            // Removing multiple revoked permissions
            context.RemovedPermissions.RemoveRange(removedPermissions);

            // Saving database state
            context.SaveChanges();

            // Returning deleted permissions array
            return removedPermissions;
        }

        /// <summary>
        /// ListPermissionsByUser method is used to view all revoked permissions of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<RemovedPermission> ListPermissionsByUser(int userId)
        {
            // Getting all permissions revoked from a user
            var removedPermissions = context.RemovedPermissions.Where(x => x.UserId == userId);

            // Returning assigned permissions
            return removedPermissions;
        }

        /// <summary>
        /// ListUsersByPermission method is used to view all users with a specific revoked permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public IEnumerable<RemovedPermission> ListUsersByPermission(int permissionId)
        {
            // Get all records where a particular permission is revoked
            var removedPermissions = context.RemovedPermissions.Where(x => x.PermissionId == permissionId);

            // Returning records
            return removedPermissions;
        }

        /// <summary>
        /// View method is used to view a specific revoked permission
        /// </summary>
        /// <param name="revokedPermissionId"></param>
        /// <returns></returns>
        public RemovedPermission View(int revokedPermissionId)
        {
            // Returning the specific revoked permission
            return context.RemovedPermissions.Find(revokedPermissionId);
        }
    }
}
