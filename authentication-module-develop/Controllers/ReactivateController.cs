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
using Microsoft.Extensions.Localization;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReactivateController : Controller
    {
        private IUserRepository _userRepository;
        private IReactivateRepository _reactivateRepository;
        private IConfiguration _config;
        private readonly IStringLocalizer<ContactsController> _localizer;
        private readonly IHttpClientFactory _clientFactory;

        /// <summary>
        /// ReactivateController constructor to inject the dependencies
        /// </summary>
        /// <param name="localizer"></param>
        /// <param name="userRepository"></param>
        /// <param name="reactivateRepository"></param>
        /// <param name="config"></param>
        public ReactivateController(IHttpClientFactory clientFactory, IReactivateRepository reactivateRepository, IStringLocalizer<ContactsController> localizer, IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _reactivateRepository = reactivateRepository;
            _config = config;
            _localizer = localizer;
            _clientFactory = clientFactory;
        }
        /// <summary>
        /// List method is used to filter the account reactivation requests based on the given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns>A list of account reactivation requests objects</returns>
        [Authorize(Roles = "REACTIVATEREQUESTSLIST, SUPER")]
        [HttpGet("list")]
        public ActionResult List([FromQuery] QueryForList _query)
        {
            // applying filters to get the account reactivation requests
            var reactivateRequests = _reactivateRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Returning the list of account reactivation requests
            return Ok(reactivateRequests);
        }

        /// <summary>
        /// View method is used to get a specific account reactivation request with object id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A specific account reactivation request</returns>
        [Authorize(Roles = "REACTIVATEREQUESTVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public ActionResult<string> View(int id)
        {
            return Ok(_reactivateRepository.View(id));
        }

        /// <summary>
        /// ViewByUserId is used to view the account reactivation request of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>A specific account reactivation request of the given user</returns>
        [AllowAnonymous]
        [HttpGet("{userId}")]
        public ActionResult<string> ViewByUserId(int userId)
        {
            // checing if the user has account reactivation request pending
            var deleteRequests = _reactivateRepository.ViewByUserId(userId);
            if (deleteRequests == null)
            {
                return NotFound();
            }

            // Returning the account reactivation request
            return Ok(deleteRequests);
        }

        /// <summary>
        /// Add is used to submit an account reactivation request to the system
        /// </summary>
        /// <param name="reason"></param>
        /// <returns>The new account reactivation request</returns>
        [AllowAnonymous]
        [HttpPost("add")]
        public ActionResult Add([FromForm] ReactivateData reactivateData)
        {
            // Checking if the username is provided
            if (string.IsNullOrEmpty(reactivateData.Username))
            {
                return BadRequest("Username is required");
            }
            // Checking if the reason is provided
            if (string.IsNullOrEmpty(reactivateData.Reason))
            {
                return BadRequest("Reason is required");
            }

            var user =_userRepository.FindWithUsername(reactivateData.Username);

            if (user == null) {
                return NotFound("User does not exist");
            }

            if (user.Status == (int)AppStatus.DEACTIVATED)
            {
                // Preparing reactivation request object
                Reactivate reactivateRequest = new Reactivate()
                {
                    UserId = user.Id,
                    ReactivateReason = reactivateData.Reason,
                    CreatedAt = DateTime.Now,
                    Status = (int)AppStatus.PENDING
                };

                // Adding and returning the account reactivation object
                return Ok(_reactivateRepository.Add(reactivateRequest));
            }
            else {
                return BadRequest("Only a deactivated account can be reactivated");
            }

            
        }

        /// <summary>
        /// AcceptAsync is used to confirm the account reactivation request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns>The user with updated status after sending a notification to the user</returns>
        [Authorize(Roles = "REACTIVATEREQUESTACCEPT, SUPER")]
        [HttpPost("accept")]
        public async Task<ActionResult> AcceptAsync([FromForm] int requestId)
        {
            // Get the user associated to the request after updating the status of the request
            var user = _reactivateRepository.Accept(requestId);

            // Preparing notification
            Notification notification = new Notification() { Target = user.Username };
            notification.Title = "Account Reactivated";
            notification.Description = "Admin has activated your account.";
            notification.Entity = "REACTIVATE_REQUEST_ACCEPTED";
            notification.Data = user;

            // Sending the notification
            InterCom ic = new InterCom(_clientFactory);
            await ic.SendNotification(notification, "username");

            // Returning the user object
            return Ok(user);
        }

        /// <summary>
        /// RejectAsync is used to reject the account reactivation request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns>The user object associated to the account reactivation request and a notification is also sent to the user</returns>
        [Authorize(Roles = "REACTIVATEREQUESTREJECT, SUPER")]
        [HttpPost("reject")]
        public async Task<ActionResult> RejectAsync([FromForm] int requestId)
        {
            // Get the user associated to the request after updating the status of the request
            var user = _reactivateRepository.Reject(requestId);

            // Preparing the notification object
            Notification notification = new Notification() { Target = user.Username };
            notification.Title = "Reactivation Denied";
            notification.Description = "Admin has rejected your account reactivation request.";
            notification.Entity = "REACTIVATE_REQUEST_REJECTED";
            notification.Data = user;

            // Sending the notification to the user
            InterCom ic = new InterCom(_clientFactory);
            await ic.SendNotification(notification, "username");

            // Return the user object
            return Ok(user);
        }

        /// <summary>
        /// Delete is used to delete an account deletion request
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Returns the request that is being deleted</returns>
        [Authorize(Roles = "REACTIVATEREQUESTDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public ActionResult Delete(int id)
        {
            return Ok(_reactivateRepository.Delete(id));
        }
    }
}
