using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLDefinedPermissionRepository : IDefinedPermissionRepository
    {
        public AppDbContext context { get; }
        public SQLDefinedPermissionRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to assign permissions to a role
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public DefinedPermission Add(int roleId, int permissionId)
        {

            var alreadyDefined = context.DefinedPermissions.Where(x => x.PermissionId == permissionId && x.RoleId == roleId);

            if (alreadyDefined != null) {
                if (alreadyDefined.Count() > 0) {
                    return null;
                }
            }

            // Preparing defined permissions object
            DefinedPermission definedPermission = new DefinedPermission()
            {
                RoleId = roleId,
                PermissionId = permissionId
            };

            // Adding defined permissions object to database
            context.DefinedPermissions.Add(definedPermission);

            // Saving changes to database
            context.SaveChanges();

            // Returning defined permissions object
            return definedPermission;
        }

        /// <summary>
        /// Delete method is used to remove a permission assigned to a role
        /// </summary>
        /// <param name="definedPermissionId"></param>
        /// <returns></returns>
        public DefinedPermission Delete(int definedPermissionId)
        {
            // Getting a specific permission assigned to a role based on its id
            var definedPermission = context.DefinedPermissions.Find(definedPermissionId);

            // Checking if the record exists
            if (definedPermission == null)
            {
                return null;
            }

            // Removing the permission from database
            context.DefinedPermissions.Remove(definedPermission);

            // Saving database state
            context.SaveChanges();

            // Returning the removed permission record
            return definedPermission;
        }

        /// <summary>
        /// List method is used to return all permissions assinged to roles
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DefinedPermission> List()
        {
            // Getting and Returning all permissions assigned to roles
            return context.DefinedPermissions;
        }

        /// <summary>
        /// ListPermissionsByRole method is used to get all permissions assigned to a role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public IEnumerable<DefinedPermission> ListPermissionsByRole(int roleId)
        {
            // Getting permissions assigned to a role by role ID
            var definedPermissions = context.DefinedPermissions.Where(x => x.RoleId == roleId);

            // Returning the permissions
            return definedPermissions;
        }

        /// <summary>
        /// ListRolesByPermission method is used to get all roles that have a specific permission assigned to them
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public IEnumerable<DefinedPermission> ListRolesByPermission(int permissionId)
        {
            // Getting all records where a permission to assigned to different roles
            var definedPermissions = context.DefinedPermissions.Where(x => x.PermissionId == permissionId);

            // Returning the required records
            return definedPermissions;
        }

        /// <summary>
        /// View method is used to get a specific record where a permission is assigned to a role
        /// </summary>
        /// <param name="definedPermissionId"></param>
        /// <returns></returns>
        public DefinedPermission View(int definedPermissionId)
        {
            // Getting and returning an assigned permission to a role record based on its id
            return context.DefinedPermissions.Find(definedPermissionId);
        }
    }
}