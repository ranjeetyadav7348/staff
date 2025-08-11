using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthenticationModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : Controller
    {
        private IPermissionRepository _permissionRepository;
        private IRoleRepository _roleRepository;
        private IAssignedPermissionRepository _assignedPermissionRepository;
        private IRemovedPermissionRepository _removedPermissionRepository;
        private IDefinedPermissionRepository _definedPermissionRepository;
        private IUserRepository _userRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;

        public PermissionsController(
            IPermissionRepository permissionRepository,
            IRoleRepository roleRepository,
            IAssignedPermissionRepository assignedPermissionRepository,
            IRemovedPermissionRepository removedPermissionRepository,
            IDefinedPermissionRepository definedPermissionRepository,
            IUserRepository userRepository,
            IConfiguration config,
            IHttpClientFactory clientFactory
        )
        {
            _permissionRepository = permissionRepository;
            _roleRepository = roleRepository;
            _assignedPermissionRepository = assignedPermissionRepository;
            _removedPermissionRepository = removedPermissionRepository;
            _definedPermissionRepository = definedPermissionRepository;
            _userRepository = userRepository;
            _config = config;
            _clientFactory = clientFactory;
        }

        /// <summary>
        /// ListPermissions method returns all existing permissions
        /// </summary>
        /// <returns></returns>
        [HttpGet("list_permissions")]
        public IActionResult ListPermissions()
        {
            // Getting all permissions
            var permissions = _permissionRepository.List();

            // Checking if the permissions are returned
            if (permissions.Count() <= 0) {
                return NotFound();
            }

            // Returning existing permissions
            return Ok(permissions);
        }


        /// <summary>
        /// GeneratePermissions method is used to generate permissions required to start the system at the time of deployment
        /// </summary>
        /// <returns></returns>
        [HttpGet("generate_permissions")]
        public IActionResult GeneratePermissions()
        {
            // Generating permissions
            var permissions = _permissionRepository.Generate();

            // Checking if permissions are generated
            if (permissions == null)
            {
                return BadRequest();
            }
            if (permissions.Count() <= 0)
            {
                return BadRequest();
            }

            // Return permissions
            return Ok(permissions);
        }

        /// <summary>
        /// GenerateRoles method is used to generate basic roles required to start the system at the time of deployment
        /// </summary>
        /// <returns></returns>
        [HttpGet("generate_roles")]
        public IActionResult GenerateRoles()
        {
            // Generating roles
            var roles = _roleRepository.Generate();

            // Checking if roles are generated
            if (roles == null)
            {
                return BadRequest();
            }
            if (roles.Count() <= 0)
            {
                return BadRequest();
            }

            // Return roles
            return Ok(roles);
        }

        //[Authorize(Roles = "PERMISSIONME, SUPER")]
        [HttpGet("my_permissions")]
        public IActionResult MyPermissions()
        {
            //var accessToken = Request.Headers["Authorization"];
            var claimTypes = User.FindAll(x => x.Type == ClaimTypes.Role);
            List<string> claims = new List<string>();
            foreach (var claimType in claimTypes) {
                claims.Add(claimType.Value);
            }
            if (claims.Count() <= 0)
            {
                return NotFound();
            }
            return Ok(claims);
        }

        /// <summary>
        /// ListRoles method is used to list all existing roles
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ROLELIST, SUPER")]
        [HttpGet("list_roles")]
        public IActionResult ListRoles()
        {
            // Get all roles
            var roles = _roleRepository.List();

            // Check roles exist
            if (roles.Count() <= 0)
            {
                return NotFound();
            }

            // Returning existing roles
            return Ok(roles);
        }


        /// <summary>
        /// SetDefaultRole method is used to assign a role as a defualt for new users
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpPost("default_role")]
        public IActionResult SetDefaultRole([FromForm] int roleId)
        {
            // Get default role
            var currentRole = _roleRepository.Default();

            if (currentRole != null)
            {
                // Check if the role is already default
                if (currentRole.Id == roleId)
                {
                    return BadRequest("Provided role is already set as default role.");
                }
            }

            // Set a role as default by given role Id
            var role = _roleRepository.SetDefault(roleId);

            // Check if the request is successfull
            if (role == null)
            {
                return BadRequest("Give role ID is invalid. Please try a valid ID.");
            }

            // Return the role
            return Ok(role);
        }

        /// <summary>
        /// DefaultRole method gets the default role
        /// </summary>
        /// <returns></returns>
        [HttpGet("default_role")]
        public IActionResult DefaultRole()
        {
            // Get default role
            var role = _roleRepository.Default();

            // Check if the default role exists
            if (role == null)
            {
                return NotFound();
            }

            // Return default role
            return Ok(role);
        }

        /// <summary>
        /// AddPermission method is used to add new permissions to the system
        /// </summary>
        /// <param name="permissionTitle"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        [HttpPost("add_permission")]
        public IActionResult AddPermission([FromForm] string permissionTitle, string description)
        {
            // Adding permission
            var permission = _permissionRepository.Add(permissionTitle, description);

            // Checking if the request was successfull
            if (permission == null)
            {
                return BadRequest("Permission with same title already exists");
            }

            // Returning new added permission
            return Ok(permission);
        }

        /// <summary>
        /// AddRole method is used to add a new role type to the system
        /// </summary>
        /// <param name="roleTitle"></param>
        /// <returns></returns>
        [HttpPost("add_role")]
        public IActionResult AddRole([FromForm] string roleTitle)
        {
            // Check if role title is valid
            if (string.IsNullOrEmpty(roleTitle)) {
                return BadRequest("Title cannot be empty.");
            }

            // Add role to the system
            var role = _roleRepository.Add(roleTitle);

            // Check if the role alrady existed in the system
            if (role == null)
            {
                return BadRequest("Role with same title already exists");
            }

            // Return the role
            return Ok(role);
        }

        /// <summary>
        /// Define method is used to assign a permission to a role
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        [HttpPost("define/{roleId}/{permissionId}")]
        public IActionResult Define(int roleId, int permissionId)
        {
            // Assigning a permission to a role
            var definedPermission = _definedPermissionRepository.Add(roleId, permissionId);

            // Checking if the permission is assigned to the role
            if (definedPermission == null)
            {
                return BadRequest("Cannot Define Permission");
            }

            // Returning the defined permission
            return Ok(definedPermission);
        }

        /// <summary>
        /// Undefine method is used to un assign an permission to a role
        /// </summary>
        /// <param name="definedPermissionId"></param>
        /// <returns></returns>
        [HttpPost("undefine")]
        public IActionResult Undefine([FromForm] int definedPermissionId)
        {
            // Removing a defined permission with its ID
            var definedPermission = _definedPermissionRepository.Delete(definedPermissionId);

            // Checking if the permission is un assigned
            if (definedPermission == null)
            {
                return NotFound();
            }

            // Returning un assigned permission
            return Ok(definedPermission);
        }

        /// <summary>
        /// ChangeRole method is used to assign a new role to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Authorize(Roles = "ROLECHANGE, SUPER")]
        [HttpPost("change_role/{userId}/{roleId}")]
        public async Task<IActionResult> ChangeRole(int userId, int roleId)
        {
            // Get defined permissions of the new role
            var definedPermissions = _definedPermissionRepository.ListPermissionsByRole(roleId);
            if (definedPermissions == null)
            {
                return BadRequest("Role does not have permissions defined");
            }

            // Delete assigned permissions of the user
            //var unassignedPermissions = _assignedPermissionRepository.DeleteByUser(userId);

            // Check if the permissions are deleted
            if (definedPermissions.Count() <= 0)
            {
                return BadRequest("Role does not have permissions defined"); // Fix needed change error string
            }

            // Change role of the user
            var user = _userRepository.SetUserRole(userId, roleId);

            if (user == null)
            {
                return BadRequest("User does not exist");
            }

            // Assing permissions according to new role to the user
            //List<AssignedPermission> assignedPermissions = new List<AssignedPermission>();
            //var definedArray = definedPermissions.ToArray();
            //foreach (var definedPermission in definedArray) {
            //    var assignedPermission = _assignedPermissionRepository.Add(userId, definedPermission.PermissionId);
            //    assignedPermissions.Add(assignedPermission);
            //}

            // Preparing Notification
            Notification notification = new Notification();
            
            notification.Title = "Role Changed";
            notification.Description = "Admin has changed your role.";
            notification.Entity = "ROLE_CHANGED";
            
            notification.Data = user;
            notification.Target = user.Username;

            // Sending Notification
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SendNotification(notification, "username");
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            // Returning newly assigned permissions of the user
            return Ok(definedPermissions);
        }

        /// <summary>
        /// Assign method is used to assign additional but specific permissions to user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        [Authorize(Roles = "ASSIGN, SUPER")]
        [HttpPost("assign/{userId}/{permissionId}")]
        public IActionResult Assign(int userId, int permissionId)
        {
            // Assigning a new permission based on permission ID
            var assignedPermission = _assignedPermissionRepository.Add(userId, permissionId);

            // Checking if permission has been assigned
            if (assignedPermission == null)
            {
                return BadRequest("Cannot Assign Permission");
            }

            // Returning assigned permission
            return Ok(assignedPermission);
        }


        /// <summary>
        /// Unassign method is used to remove specific assigned permissions from a user
        /// </summary>
        /// <param name="assignedPermissionId"></param>
        /// <returns></returns>
        [Authorize(Roles = "UNASSIGN, SUPER")]
        [HttpPost("unassign")]
        public IActionResult Unassign([FromForm]int assignedPermissionId)
        {
            // Remove an assigned permission
            var assignedPermission = _assignedPermissionRepository.Delete(assignedPermissionId);

            // Check if permission exists
            if (assignedPermission == null)
            {
                return NotFound();
            }

            // Returning un assigned permission
            return Ok(assignedPermission);
        }

        /// <summary>
        /// AssignedPermissions method is used to get assigned permissions of a given user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "PERMISSIONSASSIGNED, SUPER")]
        [HttpGet("user/{userId}")]
        public IActionResult AssignedPermissions(int userId)
        {
            // Getting assigned permissions of a user
            var assignedPermissions = _permissionRepository.AssignedPermissions(userId);

            // Checkin if permissions are received
            if (assignedPermissions.Count() <= 0)
            {
                return NotFound();
            }

            // Returning assigned permissions of a specific user
            return Ok(assignedPermissions);
        }


        /// <summary>
        /// Revoke method is used to revoke additional but specific permissions to user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        [Authorize(Roles = "REVOKE, SUPER")]
        [HttpPost("revoke/{userId}/{permissionId}")]
        public IActionResult Revoke(int userId, int permissionId)
        {
            // Revoking a new permission based on permission ID
            var removedPermission = _removedPermissionRepository.Add(userId, permissionId);

            // Checking if permission has been revoked
            if (removedPermission == null)
            {
                return NotFound();
            }

            // Returning revoked permission
            return Ok(removedPermission);
        }


        /// <summary>
        /// UnRevoke method is used to remove specific revoked permissions from a user
        /// </summary>
        /// <param name="revokedPermissionId"></param>
        /// <returns></returns>
        [Authorize(Roles = "UNREVOKE, SUPER")]
        [HttpPost("unrevoke")]
        public IActionResult UnRevoke([FromForm]int revokedPermissionId)
        {
            // Remove an revoked permission
            var removedPermission = _removedPermissionRepository.Delete(revokedPermissionId);

            // Check if permission exists
            if (removedPermission == null)
            {
                return NotFound();
            }

            // Returning un unrevoked permission
            return Ok(removedPermission);
        }

        /// <summary>
        /// AssignedPermissions method is used to get assigned permissions of a given user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "PERMISSIONSREVOKED, SUPER")]
        [HttpGet("revoked/{userId}")]
        public IActionResult RemovedPermissions(int userId)
        {
            // Getting revoked permissions of a user
            var removedPermissions = _permissionRepository.RemovedPermissions(userId);

            // Checkin if permissions are received
            if (removedPermissions.Count() <= 0)
            {
                return NotFound();
            }

            // Returning revoked permissions of a specific user
            return Ok(removedPermissions);
        }



        /// <summary>
        /// DefinedPermissions method is used to get permissions assigned to specific roles
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Authorize(Roles = "PERMISSIONSDEFINED, SUPER")]
        [HttpGet("role/{roleId}")]
        public IActionResult DefinedPermissions(int roleId)
        {
            // Getting assigned permissions to the role with role ID
            var definedPermissions = _permissionRepository.DefinedPermissions(roleId);

            // Checking if permissions are retreived
            if (definedPermissions.Count() <= 0)
            {
                return NotFound();
            }

            // Returning defined permissions
            return Ok(definedPermissions);
        }

        /// <summary>
        /// DeletePermission method is used to delete specific permissions with ID
        /// </summary>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        [Authorize(Roles = "PERMISSIONDELETE, SUPER")]
        [HttpDelete("delete_permission/{permissionId}")]
        public IActionResult DeletePermission(int permissionId)
        {
            // Delete an exisiting permission with ID
            var permission = _permissionRepository.Delete(permissionId);

            // Checking if deletion is successfull
            if (permission == null)
            {
                return NotFound();
            }

            // Returning deleted object
            return Ok(permission);
        }

        /******* Fall back role for default and no default roles *********/


        /// <summary>
        /// DeleteRole is to delete a specific role with ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Authorize(Roles = "ROLEDELETE, SUPER")]
        [HttpDelete("delete_role/{roleId}")]
        public IActionResult DeleteRole(int roleId)
        {
            // Deleting a specific role with its ID
            var role = _roleRepository.Delete(roleId);

            // Checking if the role is deleted
            if (role == null)
            {
                return NotFound();
            }

            // Returning deleted role
            return Ok(role);
        }

    }
}
