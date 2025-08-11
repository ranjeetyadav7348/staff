using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using DispatchDeliveryModule.Helpers;
using DispatchDeliveryModule.Models;
using DispatchDeliveryModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DispatchDeliveryModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : Controller
    {
        private ICommentRepository _commentRepository;
        private ITaskRepository _taskRepository;
        private IAssignmentRepository _assignmentRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IStringLocalizer<TasksController> _localizer;

        public CommentsController(IAssignmentRepository assignmentRepository, ITaskRepository taskRepository, ICommentRepository commentRepository, IStringLocalizer<TasksController> localizer, IHttpClientFactory clientFactory, IConfiguration config)
        {
            _commentRepository = commentRepository;
            _taskRepository = taskRepository;
            _assignmentRepository = assignmentRepository;
            _config = config;
            _clientFactory = clientFactory;
            _localizer = localizer;
        }


        /// <summary>
        /// AddAsync method is used to add a comment to task related conversation
        /// </summary>
        /// <param name="commentValidator"></param>
        /// <returns></returns>
        [Authorize(Roles = "COMMENTADD, SUPER")]
        [HttpPost("add")]
        public async Task<IActionResult> AddAsync([FromForm] CommentValidator commentValidator)
        {
            // Double checking if the given input parameter is valid
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Getting user Id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Preparing a comments object based on input parameter
            var comment = new Comment
            {
                TaskId = commentValidator.TaskId,
                Text = commentValidator.Text,
                CreatedOn = DateTime.Now,
                Status = (int) AppStatus.ACTIVE,
                UserId = Int32.Parse(userId),
                Name = commentValidator.Name
            };

            // Adding comment to database
            comment = _commentRepository.Add(comment);

            // Checking if comment was added or not
            if (comment != null) {

                // Getting all participants of a task
                var assignments = _assignmentRepository.List(0, 0, commentValidator.TaskId.ToString(), "TaskId", "", "", 0);
                
                // Iterating through the list of task participants
                foreach (var assignment in assignments)
                {
                    // Checking if the user is sender of the message
                    if (assignment.UserId != Int32.Parse(userId))
                    {
                        // Preparing to send notification to other participants
                        InterCom ic = new InterCom(_clientFactory);

                        // Preparing notification object
                        var notification = new Notification()
                        {
                            Title = "New Comment",
                            Description = comment.Text,
                            Entity = "TASK_COMMENT",
                            Target = assignment.UserId.ToString(),
                            Data = comment
                        };

                        // Sending notification based on user ID
                        await ic.SendNotification(notification, "userid");
                    }
                }
            }
            // Returning the added comment to the sending user
            return Ok(comment);
        }

        /// <summary>
        /// List method is used to filter objects based on given paramters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "COMMENTLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForList _query)
        {
            // Initializing a list of records
            List<TaskResponse> taskList = new List<TaskResponse>();

            // Getting records based on filters
            var comments = _commentRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Checking if the list contains records or not
            if (comments == null) {
                return NotFound();
            }
            if (comments.Count()<=0)
            {
                return NotFound();
            }

            // Returning records
            return Ok(comments);
        }


        /// <summary>
        /// ListAllByTaskAsynch method is used to get all records based on taskId
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        [Authorize(Roles = "COMMENTSOFTASK, SUPER")]
        [HttpGet("task_comments/{taskId}")]
        public async Task<IActionResult> ListAllByTaskAsync(int taskId)
        {
            // Getting task record based on ID
            var task = _taskRepository.View(taskId);

            // Confirming if the given id is valid or not
            if (task == null) {
                return NotFound("Task does not exist");
            }

            // Getting all participants of the tasks
            var assignments = _assignmentRepository.List(1, 1000, taskId.ToString(), "TaskId", "", "", 0);

            // Checking if there are participants assigned to the task
            if (assignments == null) {
                return NotFound("Task is not assigned to anyone so does not have comments.");
            }

            // Getting all comments of task
            var comments = _commentRepository.ListAllByTask(taskId);

            // Checking if comments exist or not
            if (comments == null)
            {
                return NotFound("No comments available");
            }
            if (comments.Count() <= 0)
            {
                return NotFound("No comments available");
            }

            // Preparing list of ids of particiapnts
            List<int> ids = new List<int>();
            bool hasAdmin = false;
            foreach (var assignment in assignments) {
                ids.Add(assignment.UserId);
                if (assignment.UserId == task.CreatedBy) {
                    hasAdmin = true;
                }
            }

            // Checking if admin has already been included or not
            if (!hasAdmin)
            {
                ids.Add(task.CreatedBy);
            }

            // Getting user accounts via inter service communication
            InterCom ic = new InterCom(_clientFactory);
            await ic.GetUsersByRange(ids.ToArray());

            // Getting response from the inter service communication object
            var membersObj = ic.Response;

            // Casting response to user account object
            List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

            // Iterating through the comments to add user names
            foreach (var comment in comments) {
                // Assigning Name of the sender to comment
                comment.Name = getUserName(members.ToArray(), comment.UserId);
            }

            // Retrning all the coments of a given task
            return Ok(comments);
        }

        /// <summary>
        /// getUserName method takes an array of users and a userID to find the name string with user ID
        /// </summary>
        /// <param name="users"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private string getUserName(User[] users, int userId) {

            // Iterating through users array
            foreach (var user in users) {

                // Checking if given ID matches any user ID
                if (user.Id == userId) {

                    // Returns user name 
                    return user.Name;
                }
            }

            // Returns anonymouse if not found
            return "Anonymous";
        }

        /// <summary>
        /// View method is used to view a specific object based on given ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "COMMENTVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            // Getting a record with ID
            var comment = _commentRepository.View(id);

            // Checking if the record exists
            if (comment == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer["Comment does not exist"]));
            }

            // Returning the record
            return Ok(comment);
        }


        /// <summary>
        /// Delete method is used to delete a record with given ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "COMMENTDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            // Deleting a record from database
            var comment = _commentRepository.Delete(id);

            // Checking if a record was deleted
            if (comment == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Comment does not exist"]));
            }

            // Returning successfully deleted record
            return Ok(comment);
        }
    }
}
