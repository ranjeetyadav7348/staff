using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AuthenticationModule.Models;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Localization;
using System.Net.Http;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private IUserRepository _userRepository;
        private IPermissionRepository _permissionRepository;
        private IDefinedPermissionRepository _definedPermissionRepository;
        private IAssignedPermissionRepository _assignedPermissionRepository;
        private IForgottenPasswordRequestRepository _forgottenPasswordRequestRepository;
        private IRoleRepository _roleRepository;
        private IQuestionRepository _questionRepository;
        private IChangeRepository _changeRepository;
        private IIPHistoryRepository _iPHistoryRepository;
        private IDeviceIdentificationRepository _deviceIdentificationRepository;
        private IDeleteRequestRepository _deleteRequestRepository;
        private IReactivateRepository _reactivateRepository;
        private ILocationThresholdRepository _locationThresholdRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IStringLocalizer<UsersController> _localizer;

        public UsersController(ILocationThresholdRepository locationThresholdRepository, IDefinedPermissionRepository definedPermissionRepository, IReactivateRepository reactivateRepository, IDeleteRequestRepository deleteRequestRepository, IDeviceIdentificationRepository deviceIdentificationRepository, IIPHistoryRepository iPHistoryRepository, IHttpClientFactory clientFactory, IStringLocalizer<UsersController> localizer, IForgottenPasswordRequestRepository forgottenPasswordRequestRepository, IUserRepository userRepository, IAssignedPermissionRepository assignedPermissionRepository, IRoleRepository roleRepository, IPermissionRepository permissionRepository, IQuestionRepository questionRepository, IChangeRepository changeRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _deviceIdentificationRepository = deviceIdentificationRepository;
            _definedPermissionRepository = definedPermissionRepository;
            _iPHistoryRepository = iPHistoryRepository;
            _permissionRepository = permissionRepository;
            _forgottenPasswordRequestRepository = forgottenPasswordRequestRepository;
            _assignedPermissionRepository = assignedPermissionRepository;
            _roleRepository = roleRepository;
            _questionRepository = questionRepository;
            _changeRepository = changeRepository;
            _deleteRequestRepository = deleteRequestRepository;
            _reactivateRepository = reactivateRepository;
            _locationThresholdRepository = locationThresholdRepository;
            _config = config;
            _localizer = localizer;
            _clientFactory = clientFactory;
        }


        /// <summary>
        /// Register method creates a new account for a user that is in pending state and must be approved by an
        /// authorized user.
        /// </summary>
        /// <param name="userForSignup"></param>
        /// <returns>
        /// User object is returned without sensitive information 
        /// </returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm]UserForSignup userForSignup)
        {
            // Checks if the object is valid. Returns bad request if invalid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Checks if username already exists or not.
            if (_userRepository.UserExists(userForSignup.username))
                return BadRequest(ErrorBuilder.Build(_localizer[Values.USERNAME_TAKEN].Value));

            // Checks if email already exists or not.
            if (_userRepository.EmailExists(userForSignup.email))
                return BadRequest(ErrorBuilder.Build(_localizer[Values.EMAIL_TAKEN].Value));
            // Checks if contact already exists or not.
            if (_userRepository.ContactExists(userForSignup.contact))
                return BadRequest(ErrorBuilder.Build(_localizer[Values.CONTACT_TAKEN].Value));

            var activityTime = DateTime.Now;

            // Gets the default role to assign to the user.
            var defaultRole = _roleRepository.Default();

            // Gets permissions assigned to the default role.
            //var defaultPermissions = _permissionRepository.DefinedPermissions(defaultRole.Id);

            // Initializes the user object with form data.
            var userToCreate = new User()
            {
                Name = userForSignup.name,
                Username = userForSignup.username,
                Email = userForSignup.email,
                Contact = userForSignup.contact,
                Gender = userForSignup.gender,
                Terms = userForSignup.terms,
                SecurityQuestion = userForSignup.securityQuestion,
                SecurityAnswer = userForSignup.securityAnswer,
                SocialSecurityNumber = "",
                Address = "",
                ImagePath = "",
                CreatedOn = activityTime,
                UpdatedOn = activityTime,
                Status = (int) AppStatus.PENDING,
                EncryptedKey = "",
                ActivityStatus = 0,
                Role = defaultRole.Title,
                RoleId = defaultRole.Id,
                Token = ""
            };
            var createdUser = _userRepository.Add(userToCreate, userForSignup.password);
            Notification notification = new Notification();
            notification.Title = _localizer["New Account Created"];
            notification.Description = string.Format("{0} just signed up. Review the account.", createdUser.Name);
            notification.Entity = JsonConvert.SerializeObject(createdUser) ;
            notification.Target = "admin_room";
            try
            {
                // Communicate with the Chat server to send notification
                InterCom ic = new InterCom(_clientFactory);
                await ic.SendNotification(notification, notification.Target);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return Ok(FilterFieldsBeforeReturn(createdUser));
            }
            return Ok(FilterFieldsBeforeReturn(createdUser));
        }

        /// <summary>
        /// Authenticate method is used to verify the credentials and to generate an access token for successfull
        /// verification
        /// </summary>
        /// <param name="userParam"></param>
        /// <returns>User object with authorization token</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromForm]UserForLogin userParam)
        {
            // Getting user with the given username
            var user = _userRepository.FindWithUsername(userParam.username);


            // Checking if user exists or not
            if (user == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND].Value));
            }

            if (string.IsNullOrEmpty(userParam.EncryptedKey))
            {
                Notification notification = new Notification();
                notification.Title = _localizer["Auto Logout"];
                notification.Description = _localizer["You have logged in from another device."];
                notification.Entity = "LOGOUT";
                notification.Target = $"{user.Id}";
                try
                {
                    // Communicate with the Chat server to send notification
                    InterCom ic = new InterCom(_clientFactory);
                    await ic.SendNotification(notification, "userid");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }

            // Authenticating user with given password
            user = _userRepository.Authenticate(userParam.username.ToLower(), userParam.password);

            // Checking if authorization fails or not
            if (user == null)
                return Unauthorized(ErrorBuilder.Build(_localizer[Values.INCORRECT_PASSWORD].Value));

            var deleteRequests = _deleteRequestRepository.ViewByUserId(user.Id);
            if (deleteRequests != null)
            {
                user.Status = (int)AppStatus.DEACTIVATING;
            }

            var forgottenRequest = _forgottenPasswordRequestRepository.ViewByUsername(user.Username);
            if (forgottenRequest != null)
            {
                if (forgottenRequest.Status == (int)AppStatus.PENDING || forgottenRequest.Status == (int)AppStatus.ACTIVE)
                {
                    user.Status = (int)AppStatus.FORGOTTEN;
                }
            }

            var reactivateRequests = _reactivateRepository.ViewByUserId(user.Id);
            if (reactivateRequests != null)
            {
                user.Status = (int)AppStatus.REACTIVATING;
            }

            // Checking for the ACTIVE status of the user
            if (user.Status == (int) AppStatus.ACTIVE){

                // Token generation with JSON Web Token
                var tokenHandler = new JwtSecurityTokenHandler();

                // Getting secret key from environment
                string secret = Environment.GetEnvironmentVariable("DispatchSecret").ToString();
                var key = Encoding.ASCII.GetBytes(secret);

                // Gets permissions assigned to the assigned role.
                var rolePermissions = _permissionRepository.DefinedPermissions(user.RoleId);

                // Getting assigned permissions based on user
                var assignedPermissions = _permissionRepository.AssignedPermissions(user.Id);

                // Getting revoked permissions based on user
                var removedPermissions = _permissionRepository.RemovedPermissions(user.Id);


                var finalPermissions = new List<Permission>();
                foreach (var rolePermission in rolePermissions) {
                    var temp = removedPermissions.Where(x => x.PermissionId == rolePermission.PermissionId);
                    if (temp.Count() <= 0)
                    {
                        finalPermissions.Add(rolePermission.permission);
                    }
                }

                foreach (var assignedPermission in assignedPermissions)
                {
                    var temp = finalPermissions.Where(x => x.Id == assignedPermission.PermissionId);
                    if (temp.Count() <= 0)
                    {
                        finalPermissions.Add(assignedPermission.permission);
                    }
                } 

                // Preparing claims for token
                List<Claim> claims = new List<Claim>();
                foreach (var finalPermission in finalPermissions) {
                    claims.Add(new Claim(ClaimTypes.Role, finalPermission.Title));
                }
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
                claims.Add(new Claim(ClaimTypes.Name, user.Username));
                claims.Add(new Claim(ClaimTypes.Role, user.Role));

                // Preparing descriptor for token
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims.ToArray()),
                    Expires = DateTime.Now.AddYears(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
                };


                // Generate Token
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);
                user.Token = tokenString;

                if (string.IsNullOrEmpty(userParam.EncryptedKey))
                {
                    var randomToken = RandomToken.RandomString(10);
                    user.EncryptedKey = randomToken;
                    _userRepository.SetUserSecurityKey(user);
                    user.Token = tokenString;
                }
                else if (userParam.EncryptedKey != user.EncryptedKey)
                {
                    user.Token = "";
                    user.EncryptedKey = userParam.EncryptedKey;
                }
            }
            if (user.LocationThreshold == 0)
            {
                var locationThreshold = _locationThresholdRepository.Get();
                user.LocationThreshold = locationThreshold.Value;
            }

            
            // Return user after filtering sensitive information with token
            return Ok(FilterFieldsBeforeReturn(user, true));
        }

        /// <summary>
        /// ResetPassword method is for authorized user to change password
        /// </summary>
        /// <param name="_userForReset"></param>
        /// <returns>A filtered user information</returns>
        [Authorize(Roles = "PASSWORDRESET, SUPER")]
        [HttpPost("reset_password")]
        public IActionResult ResetPassword([FromForm] UserForReset _userForReset)
        {
            // Getting user id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Checking if user with token is a real user
            var user = _userRepository.GetUser(userId);
            if (user == null) {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND].Value));
            }

            // Checking if security answer matches
            if (user.SecurityAnswer != _userForReset.answer)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.INCORRECT_ANSWER].Value));
            }

            // Assigning new password if new password is valid and old password matches
            user = _userRepository.ResetPassword(userId, _userForReset.password, _userForReset.oldPassword);


            // Checking if query is failed
            if (user == null) {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.INCORRECT_OLD_PASSWORD].Value));
            }

            // Returning user after filtering sensitive information
            user = FilterFieldsBeforeReturn(user);
            return Ok(user);
        }

        /// <summary>
        /// ChangePassword is used to change password after admin has approved. The request contains the token.
        /// </summary>
        /// <param name="_userForChange"></param>
        /// <returns>A filtered user information</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpPost("change_password")]
        public IActionResult ChangePassword([FromForm] UserForChange _userForChange)
        {
            // Check if a user with a username exists
            var user = _userRepository.FindWithUsername(_userForChange.username);
            if (user == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND].Value));
            }


            // Deleting previous requests if exists any
            var request = _forgottenPasswordRequestRepository.ViewByUsername(_userForChange.username);

            if (DateTime.Now.Subtract(request.CreatedAt).TotalHours > Values.TimeLimit) {
                _forgottenPasswordRequestRepository.Delete(request.Id);
                return BadRequest(ErrorBuilder.Build(_localizer[Values.EXPIRED_PASSWORD].Value));
            }

            // Change the password as final step after token has been generated
            user = _userRepository.ChangePassword(_userForChange.username, _userForChange.token, _userForChange.password);


            // Checking if record is added or not
            if (user == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.INCORRECT_OLD_PASSWORD].Value));
            }

            // Deleting previous requests if exists any
            _forgottenPasswordRequestRepository.Delete(request.Id);

            // Filter user before returning
            user = FilterFieldsBeforeReturn(user);
            return Ok(user);
        }


        /// <summary>
        /// DeleteForgottenRequest if a user remembers the password and does not want admin to approve the request
        /// </summary>
        /// <param name="id"></param>
        /// <returns>It will return the request object with an updated status</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpDelete("delete_forgotten_request/{id}")]
        public IActionResult DeleteForgottenRequest(int id)
        {
            var request = _forgottenPasswordRequestRepository.Delete(id);
            return Ok(request);
        }


        /// <summary>
        /// ForgotPassword is to add request for changing password to admin
        /// </summary>
        /// <param name="_userForForget"></param>
        /// <returns>The request added to the admin which is pending for approval</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpPost("forgot_password")]
        public IActionResult ForgotPassword([FromForm] UserForForget _userForForget)
        {
            // Check if user exists with username
            var user = _userRepository.FindWithUsername(_userForForget.username);
            if (user == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND].Value));
            }

            // Check if security asnswer is correct
            if (user.SecurityAnswer != _userForForget.securityAnswer)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.INCORRECT_ANSWER].Value));
            }

            // Get user if username and security question correnct and matches
            user = _userRepository.ForgotPassword(_userForForget.username, _userForForget.securityAnswer);
            if (user == null) {
                return NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND].Value));
            }

            // Check if status of user is active or not
            if (user.Status == (int)AppStatus.ACTIVE)
            {
                // Add request for admin to approve
                var request = _forgottenPasswordRequestRepository.Add(_userForForget.username);
                if (request == null)
                {
                    return NotFound(ErrorBuilder.Build(_localizer[Values.REQUEST_NOT_PROCESSED].Value));
                }
                return Ok(request);
            }
            else {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.REQUEST_NOT_PROCESSED].Value));
            }
        }

        /// <summary>
        /// SecurityQuestion is used to get the security question with username
        /// </summary>
        /// <param name="username"></param>
        /// <returns>Returns the question object</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpGet("security_question/{username}")]
        public IActionResult SecurityQuestion(string username)
        {
            // Get security question with user
            var securityQuestion = _userRepository.SecurityQuestion(username);
            if (securityQuestion == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }
            return Ok(securityQuestion);
        }

        /// <summary>
        /// Forgotten returns the latest request of the user that is submitted 
        /// </summary>
        /// <param name="username"></param>
        /// <returns>The forgotten request submitted to the admin is returned</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpGet("forgotten/{username}")]
        public IActionResult Forgotten(string username)
        {
            var forgottenRequest = _forgottenPasswordRequestRepository.ViewByUsername(username);
            if (forgottenRequest == null) {
                return NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }
            return Ok(forgottenRequest);
        }

        /// <summary>
        /// ForgottenRequests is a filter for authorized users to list the requests
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "FORGOTTENLIST, SUPER")]
        [HttpGet("forgotten_requests")]
        public IActionResult ForgottenRequests([FromQuery] QueryForList _query)
        {
            // Prepare a list for forgotten request
            List<ForgottenRequest> forgottenRequests = new List<ForgottenRequest>();

            // Filter function to get requests
            var requests = _forgottenPasswordRequestRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Plotting the details
            foreach (var request in requests)
            {
                // Get user with username
                var user = _userRepository.FindWithUsername(request.Username);
                // Filter sensitive information from user details
                user = FilterFieldsBeforeReturn(user);
                var tempRequest = new ForgottenRequest()
                {
                    Id = request.Id,
                    User = user,
                    CreatedAt = request.CreatedAt,
                    Username = request.Username,
                    Status = request.Status
                };
                forgottenRequests.Add(tempRequest);
            }

            return Ok(forgottenRequests);
        }

        /// <summary>
        /// UpdateRequestsAsync is for authorized user to accept and reject forgotten password requests
        /// </summary>
        /// <param name="requestStatus"></param>
        /// <returns>Returns the updated request and also sends a notification to the user</returns>
        [Authorize(Roles = "FORGOTTENUPDATE, SUPER")]
        [HttpPost("update_requests")]
        public async Task<IActionResult> UpdateRequestsAsync([FromForm] RequestStatus requestStatus)
        {
            // Check if the request exists with a give ID
            var existingRequest = _forgottenPasswordRequestRepository.View(requestStatus.RequestId);
            if (existingRequest == null) {
                return NotFound(_localizer[Values.RECORD_NOT_FOUND]);
            }

            // Check if the status of the request is pending or not
            if (existingRequest.Status != (int)AppStatus.PENDING) {
                return BadRequest(_localizer[Values.ACTION_ALREADY_TAKEN]);
            }

            var request = new ForgottenPasswordRequest();

            // Preparing for the notification and response based on different status
            Notification notification = new Notification();
            var randomToken = "";
            if (requestStatus.Status == (int)AppStatus.ACTIVE)
            {
                randomToken = RandomToken.RandomString();
                request = _forgottenPasswordRequestRepository.Accept(requestStatus.RequestId, randomToken);
                if (request != null)
                {
                    _userRepository.ChangePasswordForUser(request.Username, randomToken);
                }

                notification.Title = _localizer["Request Accepted"];
                notification.Description = _localizer[Values.ADMIN_ACCEPTS_PASSWORD];
                notification.Entity = "FORGOT_ACCEPTED";
            }
            else if (requestStatus.Status == (int)AppStatus.REJECTED)
            {
                request = _forgottenPasswordRequestRepository.Reject(requestStatus.RequestId);

                notification.Title = _localizer["Request Rejected"];
                notification.Description = _localizer[Values.ADMIN_REJECTS_PASSWORD];
                notification.Entity = "FORGOT_REJECTED";
            }
            else if (requestStatus.Status == (int)AppStatus.DELETED)
            {
                request = _forgottenPasswordRequestRepository.Delete(requestStatus.RequestId);
                notification.Title = _localizer["Request Deleted"];
                notification.Description = _localizer[Values.ADMIN_DELETES_PASSWORD];
                notification.Entity = "FORGOT_DELETED";
            }
            else
            {

            }
            notification.Data = request;
            notification.Target = request.Username;
            try
            {
                // Communicate with the Chat server to send notification
                InterCom ic = new InterCom(_clientFactory);
                await ic.SendNotification(notification, "username");
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            return Ok(request);
        }

        /// <summary>
        /// AccountStatus is used to check status of user account
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>The status of the account</returns>
        /// <para>
        /// This method does not require any kind of authorization and authentication to be called.
        /// </para>
        [AllowAnonymous]
        [HttpGet("status/{userId}")]
        public IActionResult AccountStatus(int userId)
        {
            var status = _userRepository.AccountStatus(userId);
            return Ok(status);
        }

        /// <summary>
        /// GetUsers is a filter for a users
        /// </summary>
        /// <param name="_query"></param>
        /// <returns>A list of users based on filter conditions</returns>
        [Authorize(Roles = "USERLIST, SUPER")]
        [HttpGet]
        public IActionResult GetUsers([FromQuery] QueryForList _query)
        {
            var users = _userRepository.GetUsers(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);
            // Filter users for sensitive information
            users = users.Select(user => user = FilterFieldsBeforeReturn(user)).ToList();
            var locationThreshold = _locationThresholdRepository.Get();
            foreach (var user in users) {
                if (user.LocationThreshold == 0)
                {
                    user.LocationThreshold = locationThreshold.Value;
                }
            }
            return Ok(users);
        }

        /// <summary>
        /// GetUser is used to get user with the user ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A filtered user</returns>
        [Authorize(Roles = "USERVIEW, SUPER")]
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            // Get the user with ID
            var user = _userRepository.GetUser(id);
            if (user == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND]));
            }

            // Filter user for sensitive information
            user = FilterFieldsBeforeReturn(user);
            if (user.LocationThreshold == 0)
            {
                var locationThreshold = _locationThresholdRepository.Get();
                user.LocationThreshold = locationThreshold.Value;
            }
            return Ok(user);
        }

        /// <summary>
        /// GetFullUser is used to get all the details of user
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A full user without filtered sensitive information</returns>
        [Authorize(Roles = "USERFULLVIEW, SUPER")]
        [HttpGet("full/{id}")]
        public IActionResult GetFullUser(int id)
        {
            var user = _userRepository.GetUser(id);
            if (user == null) {
                return NotFound(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND]));
            }
            user = AssignDeviceAndIpDetails(user);
            return Ok(user);
        }

        /// <summary>
        /// GetUsersByRange is used for getting array of users
        /// </summary>
        /// <param name="ids"></param>
        /// <returns>An array of users based on given IDs</returns>
        [HttpPost("range")]
        public IActionResult GetUsersByRange([FromBody]int[] ids)
        {
            System.Console.WriteLine($"IDs : {ids.Length}, Array IDs: {ids.ToString()}");
            var users = _userRepository.GetUsersByRange(ids);
            if(users == null){
                return NotFound();
            }

            // Filter users for sensitive information
            users = users.Select(user => user = FilterFieldsBeforeReturn(user)).ToList();
            return Ok(users);
        }

        /// <summary>
        /// PermanentDelete deletes the user record from the database
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Deleted user is returned</returns>
        [Authorize(Roles = "USERDELETE, SUPER")]
        [HttpDelete("permanent/{id}")]
        public IActionResult PermanentDelete(int id)
        {
            var user = _userRepository.Delete(id);
            if (user == null) {
                return NotFound(ErrorBuilder.Build(_localizer[Values.ACCOUNT_NOT_FOUND]));
            }
            user = FilterFieldsBeforeReturn(user);
            return Ok(user);
        }


        /// <summary>
        /// Delete is a soft delete that changes the status of the user
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A user with updated status</returns>
        [Authorize(Roles = "USERSOFTDELETE, SUPER")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            UserStatus userStatus = new UserStatus() { UserId = id, AccountStatus = (int)AppStatus.DELETED };
            // Check if the user with the given id exists
            var user = _userRepository.GetUser(userStatus.UserId);
            if (user == null)
            {
                return NotFound();
            }

            // Check if the user has right status to change the existing status
            if (userStatus.AccountStatus >= (int)AppStatus.PENDING && userStatus.AccountStatus <= (int)AppStatus.DEACTIVATED)
            {
                var temp = new User() { Id = user.Id, Name = user.Name, ImagePath = user.ImagePath, Gender=user.Gender, Status = userStatus.AccountStatus };
                // Updating the user status
                user = _userRepository.Update(temp);
                user = FilterFieldsBeforeReturn(user);
            }
            else
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Invalid Status Value."]));
            }
            return Ok(user);
        }


        /// <summary>
        /// Update is used to update any user information
        /// </summary>
        /// <param name="userChanges"></param>
        /// <returns>An updated object of user</returns>
        [Authorize(Roles = "USERUPDATE, SUPER")]
        [HttpPut]
        public IActionResult Update([FromBody] User userChanges)
        {
            var user = _userRepository.Update(userChanges);
            user = FilterFieldsBeforeReturn(user);
            return Ok(user);
        }

        /// <summary>
        /// Usage a method that return the different statistics
        /// </summary>
        /// <returns>An object with key value pair with statistics</returns>
        [Authorize(Roles = "ACCOUNTING, SUPER")]
        [HttpGet("usage")]
        public IActionResult Usage()
        {
            var roles = _roleRepository.List();
            List<KeyValuePair<string, List<KeyValuePair<string, int>>>> usageData = new List<KeyValuePair<string, List<KeyValuePair<string, int>>>>();
            List<KeyValuePair<string, int>> roleBased = new List<KeyValuePair<string, int>>();
            foreach (var role in roles)
            {
                roleBased.Add(new KeyValuePair<string, int>(role.Title.ToLower(), _userRepository.RoleBasedCount(role.Title)));
            }
            usageData.Add(new KeyValuePair<string, List<KeyValuePair<string, int>>>("user_roles", roleBased));

            string[] stringStatus = new string[6] { "pending", "rejected", "active", "banned", "deleted", "deactivated"};
            List<KeyValuePair<string, int>> statusBased = new List<KeyValuePair<string, int>>();
            for (int i = 0; i < 6; i++)
            {
                var tempStatus = stringStatus[i];
                if (i == 5) {
                    i++;
                }
                statusBased.Add(new KeyValuePair<string, int>(tempStatus, _userRepository.StatusBasedCount(i + 1)));
            }
            usageData.Add(new KeyValuePair<string, List<KeyValuePair<string, int>>>("user_status", statusBased));

            List<KeyValuePair<string, int>> questions = new List<KeyValuePair<string, int>>();
            for (int i = 0; i < 5; i++)
            {
                questions.Add(new KeyValuePair<string, int>(stringStatus[i], _questionRepository.StatusBasedQuestions(i + 1)));
            }
            usageData.Add(new KeyValuePair<string, List<KeyValuePair<string, int>>>("questions", questions));

            List<KeyValuePair<string, int>> requests = new List<KeyValuePair<string, int>>();
            for (int i = 0; i < 5; i++)
            {
                requests.Add(new KeyValuePair<string, int>(stringStatus[i], _changeRepository.StatusBasedRequests(i + 1)));
            }
            usageData.Add(new KeyValuePair<string, List<KeyValuePair<string, int>>>("requests", requests));

            return Ok(usageData);
        }

        /// <summary>
        /// UpdateProfile is for users to update selected information
        /// </summary>
        /// <param name="userForDirectChange"></param>
        /// <returns>An updated user object</returns>
        [Authorize(Roles = "USERUPDATEPROFILE, SUPER")]
        [HttpPost("update_profile")]
        public IActionResult UpdateProfile([FromForm] UserForDirectChange userForDirectChange)
        {
            // Checking if the model is valid or not
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Getting ID from the token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Getting user from the database based on ID
            var user = _userRepository.GetUser(userId);
            if (user == null)
            {
                return NotFound();
            }

            // Updating user properties
            user.Name = userForDirectChange.Name;
            if (string.IsNullOrEmpty(userForDirectChange.ImagePath))
            {
                user.ImagePath = "";
            }
            else
            {
                user.ImagePath = userForDirectChange.ImagePath;
            }

            user.Gender = userForDirectChange.Gender;

            // Saving updated user object
            user = _userRepository.UpdateProfile(user);

            // Filtering sensitive user information
            user = FilterFieldsBeforeReturn(user);
            return Ok(user);
        }

        /// <summary>
        /// SetStatus is to update the user status
        /// </summary>
        /// <param name="userStatus"></param>
        /// <returns>Updated user object is returned and a notification is sent to the user</returns>
        [Authorize(Roles = "USERSETSTATUS, SUPER")]
        [HttpPut("update_status")]
        public async Task<Object> SetStatus([FromForm] UserStatus userStatus)
        {
            // Get user from user ID
            var user = _userRepository.GetUser(userStatus.UserId);
            if (user == null)
            {
                return NotFound("User does not exist");
            }

            // Checking the right status for changing the user status

            if (userStatus.AccountStatus == user.Status)
            {
                return BadRequest(_localizer["User already has the same status."]);
            }

            if (userStatus.AccountStatus == (int)AppStatus.PENDING)
            {
                return BadRequest(_localizer["A user once activated cannot be sent back to pending state. Try some other status value."]);
            }

            if (userStatus.AccountStatus != (int)AppStatus.ACTIVE)
            {
                if (string.IsNullOrEmpty(userStatus.Remarks)) {
                    return BadRequest(_localizer["Provide a reason for this action"]);
                }
            }

            // Generating the notification 
            Notification notification = new Notification() { Target=user.Username };
            if (userStatus.AccountStatus >= (int)AppStatus.PENDING && userStatus.AccountStatus <= (int)AppStatus.DEACTIVATED && userStatus.AccountStatus != 6)
            {
                var temp = new User() { Id = user.Id, Name = user.Name, ImagePath = user.ImagePath, Status = userStatus.AccountStatus, Gender = user.Gender, Remarks = userStatus.Remarks };

                // Updating the user objct
                user = _userRepository.Update(temp);

                // Filtering the user object
                user = FilterFieldsBeforeReturn(user);

                // Checking and modifying notification object based on status
                if (userStatus.AccountStatus == (int)AppStatus.PENDING)
                {
                    notification.Title = "Account Pending";
                    notification.Description = "Admin has change your account back to pending";
                    notification.Entity = "ACCOUNT_PENDING";
                    notification.Data = user;

                }
                if (userStatus.AccountStatus == (int)AppStatus.ACTIVE)
                {
                    notification.Title = "Account Approved";
                    notification.Description = "Admin has approved your account";
                    notification.Entity = "ACCOUNT_APPROVED";
                    notification.Data = user;

                }
                if (userStatus.AccountStatus == (int)AppStatus.REJECTED)
                {
                    notification.Title = "Account Rejected";
                    notification.Description = "Admin has rejected your account";
                    notification.Entity = "ACCOUNT_REJECTED";
                    notification.Data = user;

                }
                if (userStatus.AccountStatus == (int)AppStatus.BANNED)
                {
                    notification.Title = "Account Banned";
                    notification.Description = "Admin has banned your account";
                    notification.Entity = "ACCOUNT_BANNED";
                    notification.Data = user;

                }
                if (userStatus.AccountStatus == (int)AppStatus.DELETED)
                {
                    notification.Title = "Account Deleted";
                    notification.Description = "Admin has deleted your account";
                    notification.Entity = "ACCOUNT_DELETED";
                    notification.Data = user;

                }
                if (userStatus.AccountStatus == (int)AppStatus.DEACTIVATED)
                {
                    notification.Title = "Account Deactivated";
                    notification.Description = "Admin has deactivated your account";
                    notification.Entity = "ACCOUNT_DEACTIVATED";
                    notification.Data = user;

                }

                // Sending the notification
                try
                {
                    InterCom ic = new InterCom(_clientFactory);
                    await ic.SendNotification(notification, "username");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }
            else {
                return BadRequest(ErrorBuilder.Build(_localizer["Invalid Status Value."]));
            }
            return Ok(user);
        }

        /// <summary>
        /// UpdateLocation is to update the user location
        /// </summary>
        /// <param name="locationData"></param>
        /// <returns>Updated user object is returned and a notification is sent to the user</returns>
        [Authorize(Roles = "USERSETLOCATION, SUPER")]
        [HttpPost("update_location")]
        public IActionResult UpdateLocation([FromForm] LocationData locationData) {
            // Getting user id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var user = _userRepository.UpdateLocation(userId, locationData.Latitude, locationData.Longitude);
            if (user == null) {
                return BadRequest(ErrorBuilder.Build(_localizer["Location Update Failed."]));
            }

            return Ok(user);
        }

        [Authorize(Roles = "SETTHRESHOLD, SUPER")]
        [HttpPost("set_threshold")]
        public IActionResult SetThreshold([FromForm] int value)
        {
            var locationThreshold = _locationThresholdRepository.Set(value);
            return Ok(locationThreshold);
        }

        [Authorize(Roles = "SETUSERTHRESHOLD, SUPER")]
        [HttpPost("set_user_threshold")]
        public IActionResult SetUserThreshold([FromForm] int userId, int value)
        {
            var locationThreshold = _locationThresholdRepository.ApplyToUser(userId, value);
            return Ok(locationThreshold);
        }

        [Authorize(Roles = "GETTHRESHOLD, SUPER")]
        [HttpGet("threshold")]
        public IActionResult GetThreshold()
        {
            var locationThreshold = _locationThresholdRepository.Get();
            return Ok(locationThreshold);
        }

        [AllowAnonymous]
        [HttpGet("superadmin")]
        public IActionResult CreateSuperAdmin()
        {
            var superAdmin = _userRepository.DefaultUser();
            if (superAdmin == null) {
                return BadRequest("Cannot create super admin");
            }
            _definedPermissionRepository.Add(1, 1);
            return Ok("Super admin created login with default credentials");
        }


        private User AssignDeviceAndIpDetails(User user) {
            var deviceInfo = _deviceIdentificationRepository.List(1, 1, $"{user.Id}", "UserId", "Id", "DESC");
            var ipInfo = _iPHistoryRepository.List(1, 1, $"{user.Id}", "UserId", "Id", "DESC");
            var device = new DeviceIdentification();
            var ip = new IPHistory();

            if (deviceInfo.Count() > 0) {
                device = deviceInfo.First();
            }
            if (ipInfo.Count() > 0)
            {
                ip = ipInfo.First();
            }

            user.IMEI = device.IMEI;
            user.IMSI = device.IMSI;
            user.DeviceModel = device.MODEL;
            user.NetworkProvider = device.NETWORK;
            user.IP = ip.PublicIPAddress;
            user.LocalIP = ip.IPAddress;
            return user;
        }


        /// <summary>
        /// FilterFieldsBeforeReturn is to hide the sensitive information form user object
        /// </summary>
        /// <param name="user"></param>
        /// <returns>A filtered user object</returns>
        private User FilterFieldsBeforeReturn(User user, bool token = false) {
            if (user != null)
            {
                user.PasswordHash = new byte[] { 0x20 };
                user.PasswordSalt = new byte[] { 0x20 };
                if (!token) {
                    user.Token = "";
                }
                user.SecurityAnswer = "";

                // Getting device details
                var deviceHistory = _deviceIdentificationRepository.RecentByUser(user.Id);

                // Getting the IP details
                var ipHistory = _iPHistoryRepository.RecentByUser(user.Id);
                if (deviceHistory != null)
                {
                    user.IMEI = deviceHistory.IMEI;
                    user.IMSI = deviceHistory.IMSI;
                    user.DeviceModel = deviceHistory.MODEL;
                    user.DeviceMenufacturer = deviceHistory.MANUFACTURER;
                    user.NetworkProvider = deviceHistory.NETWORK;
                }

                if (ipHistory != null)
                {
                    user.IP = ipHistory.PublicIPAddress;
                    user.LocalIP = ipHistory.IPAddress;
                }

                if (string.IsNullOrEmpty(user.EncryptedKey)) {
                    user.EncryptedKey = "";
                }

                if (user.IMEI == null)
                {
                    user.IMEI = "";
                }

                if (user.IMSI == null)
                {
                    user.IMSI = "";
                }

                if (user.DeviceModel == null)
                {
                    user.DeviceModel = "";
                }

                if (user.DeviceMenufacturer == null)
                {
                    user.DeviceMenufacturer = "";
                }

                if (user.NetworkProvider == null)
                {
                    user.NetworkProvider = "";
                }

                if (user.IP == null)
                {
                    user.IP = "";
                }

                if (user.Address == null)
                {
                    user.Address = "";
                }

                if (user.SocialSecurityNumber == null)
                {
                    user.SocialSecurityNumber = "";
                }

                if (user.ImagePath == null)
                {
                    user.ImagePath = "";
                }

                if (string.IsNullOrEmpty(user.Remarks))
                {
                    user.Remarks = "";
                }
            }
            return user;
        }
        
    }
}
