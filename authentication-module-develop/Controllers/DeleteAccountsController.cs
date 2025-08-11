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
    public class DeleteAccountsController : Controller
    {
        private IDeleteRequestRepository _deleteRequestRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;

        public DeleteAccountsController(IHttpClientFactory clientFactory, IDeleteRequestRepository deleteRequestRepository, IConfiguration config)
        {
            _deleteRequestRepository = deleteRequestRepository;
            _config = config;
            _clientFactory = clientFactory;
        }

        /// <summary>
        /// List method is used to filter the account deltion requests based on the given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns>A list of account deletion objects</returns>
        [Authorize(Roles = "DELETEREQUESTSLIST, SUPER")]
        [HttpGet("list")]
        public ActionResult List([FromQuery] QueryForList _query)
        {
            // applying filters to get the account deletion requests
            var deleteRequests = _deleteRequestRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Returning the list of account deletion requests
            return Ok(deleteRequests);
        }

        /// <summary>
        /// View method is used to get a specific account deletion request with object id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A specific account deletion request</returns>
        [Authorize(Roles = "DELETEREQUESTVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public ActionResult<string> View(int id)
        {
            return Ok(_deleteRequestRepository.View(id));
        }

        /// <summary>
        /// ViewByUserId is used to view the account deletion request of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>A specific account deletion request of the given user</returns>
        [AllowAnonymous]
        [HttpGet("{userId}")]
        public ActionResult<string> ViewByUserId(int userId)
        {
            // checing if the user has account deletion request pending
            var deleteRequests = _deleteRequestRepository.ViewByUserId(userId);
            if (deleteRequests == null)
            {
                return NotFound();
            }

            // Returning the account deletion request
            return Ok(deleteRequests);
        }

        /// <summary>
        /// Add is used to submit an account deletion request to the system
        /// </summary>
        /// <param name="reason"></param>
        /// <returns>The new account deletion request</returns>
        [Authorize(Roles = "DELETEREQUESTADD, SUPER")]
        [HttpPost("add")]
        public ActionResult Add([FromForm] string reason)
        {
            // Checking if the reason is provided
            if (string.IsNullOrEmpty(reason)) {
                return BadRequest("Reason is required");
            }

            // Getting user id from the token of the request
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Preparing deletion request object
            DeleteRequest deleteRequest = new DeleteRequest()
            {
                UserId = userId,
                Reason = reason,
                CreatedOn = DateTime.Now,
                Status = (int)AppStatus.PENDING
            };

            // Adding and returning the account deletion object
            return Ok(_deleteRequestRepository.Add(deleteRequest));
        }

        /// <summary>
        /// AcceptAsync is used to confirm the account deletion request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns>The user with updated status after sending a notification to the user</returns>
        [Authorize(Roles = "DELETEREQUESTACCEPT, SUPER")]
        [HttpPost("accept")]
        public async Task<ActionResult> AcceptAsync([FromForm] int requestId)
        {
            var deleteRequest = _deleteRequestRepository.View(requestId);
            if (deleteRequest == null)
            {
                return BadRequest("Request cannot be processed");
            }
            // Get the user associated to the request after updating the status of the request
            var user = _deleteRequestRepository.AcceptRequest(requestId);

            // Preparing notification
            Notification notification = new Notification() { Target = user.Username };
            notification.Title = "Request Accepted";
            notification.Description = "Admin has accepted your deactivate account request.";
            notification.Entity = "DELETE_REQUEST_ACCEPTED";
            notification.Data = user;

            // Sending the notification
            InterCom ic = new InterCom(_clientFactory);
            await ic.SendNotification(notification, "username");

            // Returning the user object
            return Ok(user);
        }

        /// <summary>
        /// RejectAsync is used to reject the account deletion request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns>The user object associated to the account deletion request and a notification is also sent to the user</returns>
        [Authorize(Roles = "DELETEREQUESTREJECT, SUPER")]
        [HttpPost("reject")]
        public async Task<ActionResult> RejectAsync([FromForm] int requestId)
        {
            var deleteRequest = _deleteRequestRepository.View(requestId);
            if (deleteRequest == null)
            {
                return BadRequest("Request cannot be processed");
            }
            // Get the user associated to the request after updating the status of the request
            var user = _deleteRequestRepository.RejectRequest(requestId);

            // Preparing the notification object
            Notification notification = new Notification() { Target = user.Username };
            notification.Title = "Request Denied";
            notification.Description = "Admin has rejected your deactivate account request.";
            notification.Entity = "DELETE_REQUEST_REJECTED";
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
        [Authorize(Roles = "DELETEREQUESTDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public ActionResult Delete(int id)
        {
            var deleteRequest = _deleteRequestRepository.View(id);
            if (deleteRequest == null)
            {
                return BadRequest("Request cannot be processed");
            }
            return Ok(_deleteRequestRepository.Delete(id));
        }
    }
}
