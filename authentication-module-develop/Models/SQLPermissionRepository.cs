using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthenticationModule.Models
{
    public class SQLPermissionRepository : IPermissionRepository
    {
        public AppDbContext context { get; }
        public SQLPermissionRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to create a new permission
        /// </summary>
        /// <param name="permissionTitle"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        public Permission Add(string permissionTitle, string description)
        {
            // Checking if a permission with the same title already exists or not
            var permissions = context.Permissions.Where(x => x.Title == permissionTitle);
            if (permissions.Count() > 0)
            {
                return null;
            }

            // Preparing new permission object
            Permission permission = new Permission() {
                Title = permissionTitle,
                Description = description,
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now
            };

            // Adding record to database
            context.Permissions.Add(permission);

            // Saving database state
            context.SaveChanges();

            // Returning newly created record
            return permission;
        }

        /// <summary>
        /// View method is used to view a specific record
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public Permission View(int permissionId)
        {
            // Getting and returning a record based on its ID
            return context.Permissions.Find(permissionId);
        }

        /// <summary>
        /// List method is used to get all available permissions
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Permission> List()
        {
            // Getting and returning all available permissions
            return context.Permissions;
        }


        /// <summary>
        /// Generate method is used to add necessary permissions to the database at the time of installation
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Permission> Generate()
        {
            // Preparing list of permissions
            List<Permission> permissions = new List<Permission>();


            /********

            ADMINISTERATION PERMISSIONS

            ********/

            permissions.Add(new Permission() { Title = "SUPER", Description = "Super permission to access any thing." });
            permissions.Add(new Permission() { Title = "INTERCOM", Description = "To call interservice APIs" });
            permissions.Add(new Permission() { Title = "HUBMASTER", Description = "To get all realtime communication" });

            /********

            AAA MODULE

            ********/

            permissions.Add(new Permission() { Title = "PASSWORDRESET", Description = "To Reset user account password." });
            permissions.Add(new Permission() { Title = "FORGOTTENLIST", Description = "To list forgotten password requests." });
            permissions.Add(new Permission() { Title = "FORGOTTENUPDATE", Description = "To accept or to reject a forgotten password request." });
            permissions.Add(new Permission() { Title = "USERLIST", Description = "To list all users with filters and pagination." });
            permissions.Add(new Permission() { Title = "USERVIEW", Description = "To view public details of a user." });
            permissions.Add(new Permission() { Title = "USERFULLVIEW", Description = "To view complete details of a user." });
            permissions.Add(new Permission() { Title = "USERDELETE", Description = "To permanently delete a user account." });
            permissions.Add(new Permission() { Title = "USERSOFTDELETE", Description = "To softly delete a user account by status." });
            permissions.Add(new Permission() { Title = "USERUPDATE", Description = "To update certian user information." });
            permissions.Add(new Permission() { Title = "USERUPDATEPROFILE", Description = "To update certian user information from applications." });
            permissions.Add(new Permission() { Title = "USERSETSTATUS", Description = "To change the status of the users." });
            permissions.Add(new Permission() { Title = "ACCOUNTING", Description = "To view statistics of users and usage." });

            permissions.Add(new Permission() { Title = "QUESTIONVIEW", Description = "To view a question." });
            permissions.Add(new Permission() { Title = "QUESTIONADD", Description = "To add a question for registeration security." });
            permissions.Add(new Permission() { Title = "QUESTIONEDIT", Description = "To edit a question." });
            permissions.Add(new Permission() { Title = "QUESTIONDELETE", Description = "To delete a question." });

            permissions.Add(new Permission() { Title = "DEVICEADD", Description = "To add information about device." });
            permissions.Add(new Permission() { Title = "IPADD", Description = "To add information about network IP." });
            permissions.Add(new Permission() { Title = "DEVICELIST", Description = "To list all the devices data with filters." });
            permissions.Add(new Permission() { Title = "IPLIST", Description = "To list all IPs connected with filters." });
            permissions.Add(new Permission() { Title = "DEVICEVIEW", Description = "To view a single device." });
            permissions.Add(new Permission() { Title = "IPVIEW", Description = "To view a single IP." });
            permissions.Add(new Permission() { Title = "DEVICEUSERVIEW", Description = "To view all devices of a user." });
            permissions.Add(new Permission() { Title = "IPUSERVIEW", Description = "To view all IPs of a user." });
            permissions.Add(new Permission() { Title = "DEVICEDELETE", Description = "To delete a record about device." });
            permissions.Add(new Permission() { Title = "IPDELETE", Description = "To delete a record about IP." });

            permissions.Add(new Permission() { Title = "CONTACTADD", Description = "To add a contact to a user's contact list." });
            permissions.Add(new Permission() { Title = "CONTACTBULKADD", Description = "To add contacts to a user's contact list in bulk." });
            permissions.Add(new Permission() { Title = "CONTACTLIST", Description = "To list all the contacts with filters" });
            permissions.Add(new Permission() { Title = "CONTACTME", Description = "To list all the contacts of the current user." });
            permissions.Add(new Permission() { Title = "CONTACTVIEW", Description = "To view a single contact." });
            permissions.Add(new Permission() { Title = "CONTACTDELETE", Description = "To delete a contact with id." });
            permissions.Add(new Permission() { Title = "CONTACTUPDATE", Description = "To update a contact." });
            permissions.Add(new Permission() { Title = "CONTACTSETDEFAULT", Description = "To set a default contact." });
            permissions.Add(new Permission() { Title = "CONTACTGETDEFAULT", Description = "To get a default contact." });

            permissions.Add(new Permission() { Title = "CHANGELIST", Description = "To list all requests of profile change with filters." });
            permissions.Add(new Permission() { Title = "CHANGEVIEW", Description = "To view a request of profile change with filters." });
            permissions.Add(new Permission() { Title = "CHANGEME", Description = "To view pending profile changes of the current user." });
            permissions.Add(new Permission() { Title = "CHANGEADD", Description = "To add a profile update request." });
            permissions.Add(new Permission() { Title = "CHANGEACCEPT", Description = "To accept the profile changes requested by a user." });
            permissions.Add(new Permission() { Title = "CHANGEREJECT", Description = "To reject the profile changes requested by a user." });
            permissions.Add(new Permission() { Title = "CHANGEDELETE", Description = "To delete the profile changes requested by a user." });

            permissions.Add(new Permission() { Title = "DELETEREQUESTSLIST", Description = "To list all requests to delete account with filters." });
            permissions.Add(new Permission() { Title = "DELETEREQUESTVIEW", Description = "To view a request to delete account with filters." });
            permissions.Add(new Permission() { Title = "DELETEREQUESTADD", Description = "To add an account delete request." });
            permissions.Add(new Permission() { Title = "DELETEREQUESTACCEPT", Description = "To accept the delete account request by a user." });
            permissions.Add(new Permission() { Title = "DELETEREQUESTREJECT", Description = "To reject the delete account request by a user." });
            permissions.Add(new Permission() { Title = "DELETEREQUESTDELETE", Description = "To delete the delete account request by a user." });


            /*******

            FILES AND MEDIA MODULE
    
            *******/

            permissions.Add(new Permission() { Title = "FILEADD", Description = "To add any file or media to the system." });
            permissions.Add(new Permission() { Title = "SPLASHADD", Description = "To add splash image for the app." });
            permissions.Add(new Permission() { Title = "FILESLIST", Description = "To list all media files with filters." });
            permissions.Add(new Permission() { Title = "FILEVIEW", Description = "To view a media file with file id." });
            permissions.Add(new Permission() { Title = "FILEPATHVIEW", Description = "To view a media file with file path." });
            permissions.Add(new Permission() { Title = "FILEDELETE", Description = "To delete a media file with id." });


            /*******

            DISPATCH AND DELIVERY MODULE

            *******/

            permissions.Add(new Permission() { Title = "TASKADD", Description = "To add a new task." });
            permissions.Add(new Permission() { Title = "TASKASSIGN", Description = "To assign a task to agent." });
            permissions.Add(new Permission() { Title = "TASKUNASSIGN", Description = "To remove an agent from a task." });
            permissions.Add(new Permission() { Title = "TASKSLIST", Description = "To list tasks with filters." });
            permissions.Add(new Permission() { Title = "TASKVIEW", Description = "To view a task." });
            permissions.Add(new Permission() { Title = "TASKDELETE", Description = "To delete a task." });
            permissions.Add(new Permission() { Title = "TASKUPDATE", Description = "To update a task." });
            permissions.Add(new Permission() { Title = "TASKUPDATESTATUS", Description = "To change task status." });
            permissions.Add(new Permission() { Title = "TASKPROGRESSSTATUS", Description = "To update progress status of task." });
            permissions.Add(new Permission() { Title = "TASKPROGRESSPERCENTAGE", Description = "To update progress percentage of task." });
            permissions.Add(new Permission() { Title = "TASKSME", Description = "To get all tasks of current agent." });
            permissions.Add(new Permission() { Title = "TASKSASSIGNED", Description = "To get all tasks of an agent." });

            permissions.Add(new Permission() { Title = "COMMENTADD", Description = "To add a comment to a task." });
            permissions.Add(new Permission() { Title = "COMMENTLIST", Description = "To list all comments with filters." });
            permissions.Add(new Permission() { Title = "COMMENTSOFTASK", Description = "To list all comments of a task." });
            permissions.Add(new Permission() { Title = "COMMENTVIEW", Description = "To get all tasks of an agent." });
            permissions.Add(new Permission() { Title = "COMMENTDELETE", Description = "To get all tasks of an agent." });


            /********

            CHAT MODULE

            ********/

            permissions.Add(new Permission() { Title = "CHATLISTBYGROUP", Description = "To get messages greater than provided message id for a group." });
            permissions.Add(new Permission() { Title = "CHATPAGINATE", Description = "Paginate messages of conversations." });
            permissions.Add(new Permission() { Title = "CHATLISTMEBYGROUP", Description = "To get messages greater than provided message id for current user by a group." });
            permissions.Add(new Permission() { Title = "CHATBYLATEST", Description = "To get all messages greater than given message id." });
            permissions.Add(new Permission() { Title = "CHATDELETEFORALL", Description = "To soft delete a message for all users." });
            permissions.Add(new Permission() { Title = "CHATDELETEBULK", Description = "To soft delete multiple messages of a conversation." });
            permissions.Add(new Permission() { Title = "CHATDELETEALL", Description = "To soft delete all messages of a conversation for a user." });
            permissions.Add(new Permission() { Title = "CHATDELETEPERMANENT", Description = "To permanenetly delete any message with id." });
            permissions.Add(new Permission() { Title = "CHATSOFTDELETEANY", Description = "To soft delete any messages with id." });

            permissions.Add(new Permission() { Title = "GROUPSLIST", Description = "To list conversastions using filters." });
            permissions.Add(new Permission() { Title = "GROUPSME", Description = "To list all conversations of a user." });
            permissions.Add(new Permission() { Title = "GROUPVIEW", Description = "To view a conversation by id." });
            permissions.Add(new Permission() { Title = "GROUPADD", Description = "To create a new conversation." });
            permissions.Add(new Permission() { Title = "GROUPUPDATE", Description = "To update a conversation." });
            permissions.Add(new Permission() { Title = "GROUPDELETE", Description = "To delete a conversation." });
            
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTSLIST", Description = "To list leave group request using filters." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTSBYGROUP", Description = "To list all leave group requests by users in a group." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTME", Description = "To view a leave group request by user in group." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTVIEW", Description = "To view a leave group request." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTADD", Description = "To make a leave group request." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTDELETE", Description = "To delete leave group request of a user." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTACCEPT", Description = "To accept leave group request of a user." });
            permissions.Add(new Permission() { Title = "LEAVEGROUPREQUESTREJECT", Description = "To reject leave group request of a user." });
            
            permissions.Add(new Permission() { Title = "MEMBERSLIST", Description = "To list members in conversations using filters." });
            permissions.Add(new Permission() { Title = "MEMBERVIEW", Description = "To view a member by member Id." });
            permissions.Add(new Permission() { Title = "MEMBERSBYGROUP", Description = "To view all members in a conversation." });
            permissions.Add(new Permission() { Title = "MEMBERINGROUPS", Description = "To view all conversations of user." });
            permissions.Add(new Permission() { Title = "MEMBERADD", Description = "To add a member to a conversation." });
            permissions.Add(new Permission() { Title = "MEMBERHIDE", Description = "To hide a conversation for a member." });
            permissions.Add(new Permission() { Title = "MEMBERBULKADD", Description = "To add members in bulk in a conversation." });
            permissions.Add(new Permission() { Title = "MEMBERSDELETEBYGROUP", Description = "To soft delete all members of a group." });
            permissions.Add(new Permission() { Title = "MEMBERDELETEBYID", Description = "To reject leave group request of a user." });

            permissions.Add(new Permission() { Title = "SEENADD", Description = "To add seen pointer of a user." });
            permissions.Add(new Permission() { Title = "SEENMARK", Description = "To get all seen marker in a conversation." });
            permissions.Add(new Permission() { Title = "SEENLIST", Description = "To list all seen pointers." });
            permissions.Add(new Permission() { Title = "SEENBYGROUP", Description = "To list all seen pointers in a group." });

            permissions.Add(new Permission() { Title = "LOCATIONADD", Description = "To add a new location" });
            permissions.Add(new Permission() { Title = "LOCATIONADDBULK", Description = "To add new locations" });
            permissions.Add(new Permission() { Title = "LOCATIONVIEW", Description = "To view a location by Id" });
            permissions.Add(new Permission() { Title = "LOCATIONSLIST", Description = "To list locations" });
            permissions.Add(new Permission() { Title = "LOCATIONSBYUSER", Description = "To list locations by users" });
            permissions.Add(new Permission() { Title = "LOCATIONSBYTIME", Description = "To list locations by time range" });
            permissions.Add(new Permission() { Title = "LOCATIONSBYUSERANDTIME", Description = "To list locations of user by time range" });
            permissions.Add(new Permission() { Title = "LOCATIONDELETE", Description = "To delete a location" });
            permissions.Add(new Permission() { Title = "LOCATIONSDELETEBYTIME", Description = "To delete locations by time range" });
            permissions.Add(new Permission() { Title = "LOCATIONSDELETEBYUSERANDTIME", Description = "To delete locations of user by time range" });

            permissions.Add(new Permission() { Title = "CONNECTIONSLIST", Description = "To list all connections" });
            permissions.Add(new Permission() { Title = "CONNECTIONBYUSER", Description = "To list connection by user" });
            permissions.Add(new Permission() { Title = "CONNECTIONDELETEBYUSER", Description = "To delete a connection of user" });

            /********

            CALLS MODULE

            ********/
            
            permissions.Add(new Permission() { Title = "CALLCREATE", Description = "To create a call" });
            permissions.Add(new Permission() { Title = "CALLINVITE", Description = "To invite users to a call" });
            permissions.Add(new Permission() { Title = "CALLSILENT", Description = "To Join Call as silent member" });
            permissions.Add(new Permission() { Title = "CALLVIEW", Description = "To view call record" });
            permissions.Add(new Permission() { Title = "CALLHISTORY", Description = "To get call history" });
            permissions.Add(new Permission() { Title = "CALLPROGRESS", Description = "To set call progress" });
            permissions.Add(new Permission() { Title = "CALLDELETE", Description = "To delete a call record" });
            permissions.Add(new Permission() { Title = "CALLDELETERANGE", Description = "To delete multiple call records" });
            permissions.Add(new Permission() { Title = "CALLSOFTDELETEBULK", Description = "To soft delete calls in bulk" });
            permissions.Add(new Permission() { Title = "CALLACCOUNTING", Description = "To view usage statistics of calls module" });

            


            // Preparing list of generated records
            List<Permission> generated = new List<Permission>();

            // Iterating over list of permissions to be added
            foreach(var perm in permissions){
                // Checking if a permission already exists
                var existing = context.Permissions.Where(x => x.Title == perm.Title);

                // Skipping if a permission already exists
                if (existing.Count() > 0)
                {
                    continue;
                }
                else
                {
                    // Preparing permission object
                    Permission permission = new Permission()
                    {
                        Title = perm.Title,
                        Description = perm.Description,
                        CreatedOn = DateTime.Now,
                        UpdatedOn = DateTime.Now
                    };

                    // Adding permission to generated records list
                    generated.Add(permission);

                    // Adding permisison to database
                    context.Permissions.Add(permission);
                }
            }

            // Saving database state
            context.SaveChanges();

            // Returning generated permissions
            return generated;
        }

        /// <summary>
        /// Update method is used to edit a record
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        public Permission Update(Permission permission)
        {
            // Getting a record based on its ID
            var temp = context.Permissions.Find(permission.Id);

            // Checking if record exists
            if (temp == null)
            {
                return null;
            }

            // Checking if the given title is empty or not
            if (string.IsNullOrEmpty(permission.Title)) {
                return null;
            }

            // Updating values of the existing record
            permission.UpdatedOn = DateTime.Now;
            context.Permissions.Attach(permission);
            context.Entry(permission).Property(x => x.Title).IsModified = true;
            context.Entry(permission).Property(x => x.Description).IsModified = true;
            context.Entry(permission).Property(x => x.UpdatedOn).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated record
            return permission;
        }

        /// <summary>
        /// Delete method is used to delete a record based on its ID
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public Permission Delete(int permissionId)
        {
            // Getting a specific record based on its ID
            var permission = context.Permissions.Find(permissionId);

            // Checking if record exists
            if (permission == null) {
                return null;
            }

            // Removing record from database
            context.Permissions.Remove(permission);

            // Saving database state
            context.SaveChanges();

            // Returning deleted record
            return permission;
        }

        /// <summary>
        /// AssignedPermissions method is used to populate assigned permissons object with full permission object
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public AssignedPermission[] AssignedPermissions(int userId)
        {
            // Preparing list of permission IDs
            List<int> permissionIds = new List<int>();

            // Getting assigned permissions to a user
            var assignedPermissions = context.AssignedPermissions.Where(x => x.UserId == userId);

            // Iterating through all assigned permissions
            foreach (var assignedPermission in assignedPermissions) {

                // Getting full permission object of each assigned permission based on its ID
                var permission = context.Permissions.Find(assignedPermission.PermissionId);

                // Attaching full permission object
                assignedPermission.permission = permission;
            }

            // Returning populated assgined permissions
            return assignedPermissions.ToArray();
        }


        /// <summary>
        /// RemovedPermissions method is used to populate revoked permissons object with full permission object
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public RemovedPermission[] RemovedPermissions(int userId)
        {
            // Preparing list of permission IDs
            List<int> permissionIds = new List<int>();

            // Getting revoked permissions of a user
            var removedPermissions  = context.RemovedPermissions.Where(x => x.UserId == userId);

            // Iterating through all revoked permissions
            foreach (var removedPermission in removedPermissions)
            {

                // Getting full permission object of each revoked permission based on its ID
                var permission = context.Permissions.Find(removedPermission.PermissionId);

                // Attaching full permission object
                removedPermission.permission = permission;
            }

            // Returning populated revoked permissions
            return removedPermissions.ToArray();
        }

        /// <summary>
        /// DefinedPermissions method is used to populated defined permissions object with full permission object
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public DefinedPermission[] DefinedPermissions(int roleId)
        {
            // Preparing list of permission IDs
            List<int> permissionIds = new List<int>();

            // Getting defined permissions to a user
            var definedPermissions = context.DefinedPermissions.Where(x => x.RoleId == roleId);

            // Iterating through all defined permissions
            foreach (var definedPermission in definedPermissions)
            {
                // Getting full permission object of each defined permission based on its ID
                var permission = context.Permissions.Find(definedPermission.PermissionId);

                // Attaching full permission object
                definedPermission.permission = permission;
            }

            // Returning populated defined permissions
            return definedPermissions.ToArray();
        }
    }
}
