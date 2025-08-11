using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLAssignedPermissionRepository : IAssignedPermissionRepository
    {
        public AppDbContext context { get; }
        public SQLAssignedPermissionRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to create assigned permissions record to database
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public AssignedPermission Add(int userId, int permissionId)
        {
            var alreadyAssigned = context.AssignedPermissions.Where(x => x.PermissionId == permissionId);

            if (alreadyAssigned != null) {
                if (alreadyAssigned.Count() > 0) {
                    return null;
                }
            }
            // Creating assigned permissions object
            AssignedPermission assignedPermission = new AssignedPermission()
            {
                UserId = userId,
                PermissionId = permissionId
            };

            // Adding assigned permissions object to database
            context.AssignedPermissions.Add(assignedPermission);

            // Saving database
            context.SaveChanges();

            // Returning newly created object
            return assignedPermission;
        }

        /// <summary>
        /// Delete method is used to delete an assigned permission
        /// </summary>
        /// <param name="assignedPermissionId"></param>
        /// <returns></returns>
        public AssignedPermission Delete(int assignedPermissionId)
        {
            // Getting assigned permission
            var assignedPermission = context.AssignedPermissions.Find(assignedPermissionId);

            // Checking if given object exists
            if (assignedPermission == null) {
                return null;
            }

            // Removing object from database
            context.AssignedPermissions.Remove(assignedPermission);

            // Saving database state
            context.SaveChanges();

            // Returning deleted object
            return assignedPermission;
        }

        /// <summary>
        /// List method is used to get all available assigned permissions
        /// </summary>
        /// <returns></returns>
        public IEnumerable<AssignedPermission> List()
        {
            // Returning assigned permissions
            return context.AssignedPermissions;
        }

        /// <summary>
        /// ListPermissionsByUser method is used to view all permissions assigned to a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<AssignedPermission> ListPermissionsByUser(int userId)
        {
            // Getting all permissions assigned to a user
            var assignedPermissions = context.AssignedPermissions.Where(x => x.UserId == userId);

            // Returning assigned permissions
            return assignedPermissions;
        }

        /// <summary>
        /// ListUsersByPermission method is used to get all users based on an assigned permission
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public IEnumerable<AssignedPermission> ListUsersByPermission(int permissionId)
        {
            // Get all records where a particular permission is assigned
            var assignedPermissions = context.AssignedPermissions.Where(x => x.PermissionId == permissionId);

            // Returning records
            return assignedPermissions;
        }

        public AssignedPermission Update(AssignedPermission assignedPermission)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// View method is used to get a specific assigned permission record
        /// </summary>
        /// <param name="assignedPermissionId"></param>
        /// <returns></returns>
        public AssignedPermission View(int assignedPermissionId)
        {
            // Returning the specific assigned permission
            return context.AssignedPermissions.Find(assignedPermissionId);
        }

        /// <summary>
        /// DeleteByUser method is used to delete assigned permissions of a given user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<AssignedPermission> DeleteByUser(int userId)
        {
            // Getting all assigned permissions of a user
            var assignedPermissions = context.AssignedPermissions.Where(x => x.UserId == userId);

            // Checking if permissions are returned
            if (assignedPermissions == null) {
                return null;
            }

            if (assignedPermissions.Count() <= 0) {
                return null;
            }

            // Removing multiple assigned permissions
            context.AssignedPermissions.RemoveRange( assignedPermissions );

            // Saving database state
            context.SaveChanges();

            // Returning deleted permissions array
            return assignedPermissions;
        }
    }
}
