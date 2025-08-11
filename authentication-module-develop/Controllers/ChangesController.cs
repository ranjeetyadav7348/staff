using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models;
using AuthenticationModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ChangesController : Controller
    {
        private IChangeRepository _changeRepository;
        private IUserRepository _userRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;

        public ChangesController(IUserRepository userRepository, IHttpClientFactory clientFactory, IChangeRepository changeRepository, IConfiguration config)
        {
            _changeRepository = changeRepository;
            _userRepository = userRepository;
            _config = config;
            _clientFactory = clientFactory;
        }

        /// <summary>
        /// List is used to filter account change requests
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGELIST, SUPER")]
        [HttpGet("list")]
        public ActionResult List([FromQuery] QueryForList _query)
        {

            // Filtering the requests based on given parameters
            var changeRequests = _changeRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Returning the change requests
            return Ok(changeRequests);
        }

        /// <summary>
        /// View is used to get a specific change request with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public ActionResult<string> View(int id)
        {
            return Ok(_changeRepository.View(id));
        }

        /// <summary>
        /// ViewByUserId returns the change request of the current user
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEME, SUPER")]
        [HttpGet("me")]
        public ActionResult<string> MyChanges()
        {
            // Obtaining user id from the token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Getting change request by user Id
            var changes = _changeRepository.ViewByUserId(userId);
            if (changes == null) {
                return NotFound();
            }

            // Returning the changes request object
            return Ok(changes);
        }

        /// <summary>
        /// ViewByUserId returns the change request of the current user
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEME, SUPER")]
        [HttpGet("user/{userId}")]
        public ActionResult<string> ViewByUserId(int userId)
        {
            // Getting change request by user Id
            var changes = _changeRepository.ViewByUserId(userId);
            if (changes == null)
            {
                return NotFound();
            }

            // Returning the changes request object
            return Ok(changes);
        }

        /// <summary>
        /// Add method is used to submit an account change request
        /// </summary>
        /// <param name="changeRequest"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEADD, SUPER")]
        [HttpPost("add")]
        public ActionResult Add([FromForm] ChangeRequest changeRequest)
        {
            // Getting user ID from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Get user from user ID
            var currentUser = _userRepository.GetUser(userId);

            // Check if changed email already exists
            var emailExists = _userRepository.EmailExists(changeRequest.Email);

            // Check if given contact already exists
            var contactExists = _userRepository.ContactExists(changeRequest.Contact);

            if (emailExists && currentUser.Email != changeRequest.Email) {
                return BadRequest("Provided email has already been taken.");
            }

            if (contactExists && currentUser.Contact != changeRequest.Contact)
            {
                return BadRequest("Provided contact has already been taken.");
            }

            // Prepare change request object
            var change = new Change()
            {
                UserId = userId,
                Email = changeRequest.Email,
                Contact = changeRequest.Contact,
                Reason = changeRequest.Reason,
                CreatedOn = DateTime.Now,
                Status = (int)AppStatus.PENDING
            };

            // Adding change request object
            var request = _changeRepository.Add(change);
            if (request == null) {
                return BadRequest("A request is already pending for admin approval.");
            }

            // Returning change request object
            return Ok(request);
        }

        /// <summary>
        /// AcceptAsync method is used to accept the change requests
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEACCEPT, SUPER")]
        [HttpPost("accept")]
        public async Task<ActionResult> AcceptAsync([FromForm] int changeId)
        {
            // Accept changes and get updated user
            var user = _changeRepository.AcceptChanges(changeId);
            if (user == null)
            {
                return BadRequest("Request cannot be processed");
            }

            // Preparing notification object
            Notification notification = new Notification() { Target = user.Username };
            notification.Title = "Profile Updated";
            notification.Description = "Admin has accepted your account changes.";
            notification.Entity = "CHANGE_ACCEPTED";
            notification.Data = user;

            // Sending notification
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SendNotification(notification, "username");
            }
            catch (Exception e) {
                System.Console.WriteLine(e.Message);
            }

            // Returning updated user
            return Ok(user);
        }

        /// <summary>
        /// RejectAsync method is used to reject account change request
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEREJECT, SUPER")]
        [HttpPost("reject")]
        public async Task<ActionResult> RejectAsync([FromForm] int changeId)
        {
            // Rejecting account request changes
            var change = _changeRepository.RejectChanges(changeId);
            if (change == null) {
                return BadRequest("Request cannot be processed");
            }

            // Preparing notification
            Notification notification = new Notification() { Target = change.UserId.ToString() };
            notification.Title = "Profile Updated";
            notification.Description = "Admin has rejected your account changes.";
            notification.Entity = "CHANGE_REJECTED";
            notification.Data = change;


            // Sending notification
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SendNotification(notification, "userid");
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            // Returning object
            return Ok(change);
        }


        /// <summary>
        /// Delete method is used to delete a change request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHANGEDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public ActionResult Delete(int id)
        {
            var change = _changeRepository.View(id);
            if (change == null)
            {
                return BadRequest("Request cannot be processed");
            }
            // Deleting and returning change request
            return Ok(_changeRepository.Delete(id));
        }
    }
}
