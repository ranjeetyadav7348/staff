using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using DispatchDeliveryModule.Helpers;
using DispatchDeliveryModule.Models;
using DispatchDeliveryModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;

namespace DispatchDeliveryModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : Controller
    {
        private ITaskRepository _taskRepository;
        private IAssignmentRepository _assignmentRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IStringLocalizer<TasksController> _localizer;

        public TasksController(IAssignmentRepository assignmentRepository, IStringLocalizer<TasksController> localizer, IHttpClientFactory clientFactory, ITaskRepository taskRepository, IConfiguration config)
        {
            _taskRepository = taskRepository;
            _config = config;
            _clientFactory = clientFactory;
            _localizer = localizer;
            _assignmentRepository = assignmentRepository;
        }

        /// <summary>
        /// Add method is used to create a new task
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKADD, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromForm] TaskValidator task)
        {
            // Double checking if the given object is valid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Getting user Id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Setting priority
            var priority = (int)TaskPriority.NORMAL;

            if (task.Priority >= 1 && task.Priority <= 3)
            {
                priority = task.Priority;
            }
            else
            {
                return BadRequest("Please set task priority.");
            }

            // Checking if the start and end times are consistent
            if (task.EndsAt.CompareTo(task.BeginsAt) <= 0)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["End time cannot be less than Start time."]));
            }

            // Creating task object
            var taskToCreate = new Task
            {
                Title = task.Title,
                Description = task.Description,
                PickupAddress = task.PickupAddress,
                PickupLat = task.PickupLat,
                PickupLng = task.PickupLng,
                DropoffAddress = task.DropoffAddress,
                DropoffLat = task.DropoffLat,
                DropoffLng = task.DropoffLng,
                CreatedBy = userId,
                CreatedAt = DateTime.Now,
                BeginsAt = task.BeginsAt,
                EndsAt = task.EndsAt,
                Status = (int)AppStatus.ACTIVE,
                ProgressStatus = (int)Helpers.TaskStatus.NEW,
                Progress = 0,
                Priority = priority
            };

            // Adding task to database
            var createdTask = _taskRepository.Add(taskToCreate);

            // Preparing task response
            TaskResponse taskResponse = new TaskResponse()
            {
                Task = createdTask,
                AssignedTo = null,
                Assignments = null,
            };

            // Returning task object
            return Ok(taskResponse);
        }

        /// <summary>
        /// AssignAsync method is used to assing task to a user
        /// </summary>
        /// <param name="assignment"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKASSIGN, SUPER")]
        [HttpPost("assign")]
        public async System.Threading.Tasks.Task<IActionResult> AssignAsync([FromForm] Assignment assignment)
        {
            // Double checking if the given input is valid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Checking if the task is already assigned to a user or not
            var tempAssignment = _assignmentRepository.Exists(assignment.TaskId, assignment.UserId);
            if (tempAssignment != null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["This task is already assigned to this user."]));
            }

            // Preparing singleton array of user id
            int[] ids = new int[1];
            ids[0] = assignment.UserId;

            // Getting user account through inter service commnication
            InterCom ic = new InterCom(_clientFactory);
            await ic.GetUsersByRange(ids);

            // Getting response from inter communication service
            var membersObj = ic.Response;

            // Checking if the user exists
            if (membersObj == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Provided user does not exist"]));
            }
            List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);
            if (members == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Provided user does not exist"]));
            }
            if (members.Count() <= 0)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Provided user does not exist"]));
            }

            // Getting the task object from database
            var task = _taskRepository.View(assignment.TaskId);

            // Checking if the task object exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Provided task does not exist"]));
            }

            // Checking if the status of task is consistent for assignment of users
            if (!(task.ProgressStatus == (int)Helpers.TaskStatus.IN_PROGRESS || task.ProgressStatus == (int)Helpers.TaskStatus.NEW))
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Either 'NEW' or 'IN PROGRESS' Tasks can be assigned."]));
            }

            if (task.Status != (int)AppStatus.ACTIVE)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["The given task is not active. Agents can only be assigned to an active task."]));
            }

            if (task.EndsAt.CompareTo(DateTime.Now) <= 0)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Expiry date of this task has already passed."]));
            }

            // Assigning a task to a user
            assignment = _assignmentRepository.Add(assignment);

            // Checking if the assignment was successfull
            if (assignment == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task was not assigned. Check parameters again."]));
            }

            // Setting Closing remarks to empty string
            if (string.IsNullOrEmpty(task.ClosingRemarks))
            {
                task.ClosingRemarks = "";
            }
            try
            {
                // Getting all assigned users
                var assignments = _assignmentRepository.List(0, 0, task.Id.ToString(), "TaskId", "", "", 0);

                // Preparing task response object
                TaskResponse taskResponse = new TaskResponse();

                // Assigning task object to task response
                taskResponse.Task = task;

                // Assigning task assignments to task response
                taskResponse.Assignments = assignments.ToArray();


                // Assigning user objects to task assignments
                if (assignments.Count() > 0)
                {
                    // Preparing list of Ids for inter communication service
                    ids = new int[assignments.Count()];
                    var count = 0;
                    foreach (var temp in assignments)
                    {
                        ids[count] = temp.UserId;
                        count++;
                    }

                    // Preparing inter service communication object
                    InterCom iCom = new InterCom(_clientFactory);
                    await iCom.GetUsersByRange(ids);

                    // Getting response from the inter service communication object
                    var membersObject = iCom.Response;

                    // Deserialising user account objects
                    List<User> mems = JsonConvert.DeserializeObject<List<User>>(membersObject);
                    taskResponse.AssignedTo = mems.ToArray();
                }

                // Preparing notification for assigned accounts via inter service communication
                ic = new InterCom(_clientFactory);
                foreach (var assigned in assignments)
                {
                    // Conditioning different notifications for new and older assignments
                    if (assigned.UserId == assignment.UserId)
                    {
                        // Preparing notification object
                        var notification = new Notification()
                        {
                            Title = "Task Assignment",
                            Description = task.Title,
                            Entity = "TASK_ASSIGNMENT",
                            Target = assigned.UserId.ToString(),
                            Data = taskResponse
                        };

                        // Sending notification object
                        await ic.SendNotification(notification, "userid");
                    }
                    else
                    {

                        // Preparing notification object
                        var notification = new Notification()
                        {
                            Title = "New Agent",
                            Description = task.Title,
                            Entity = "AGENT_ADDED",
                            Target = assigned.UserId.ToString(),
                            Data = taskResponse
                        };

                        // Sending notification object
                        await ic.SendNotification(notification, "userid");
                    }
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            // Returning assignment object
            return Ok(assignment);
        }

        /// <summary>
        /// UnAssignAsync method is used to remove a user from task assignment
        /// </summary>
        /// <param name="assignmentId"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKUNASSIGN, SUPER")]
        [HttpPost("unassign")]
        public async System.Threading.Tasks.Task<IActionResult> UnAssignAsync([FromForm] int assignmentId)
        {
            // Deleting the assignment with assignment ID
            var assignment = _assignmentRepository.Delete(assignmentId);

            // Checking if the record exists
            if (assignment == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Record does not exist"]));
            }

            // Prepaing inter communication service
            InterCom ic = new InterCom(_clientFactory);
            try
            {

                // Preparing notification
                var notification = new Notification()
                {
                    Title = "Agent Removed",
                    Description = "Admin has removed an agent from task.",
                    Entity = "AGENT_REMOVED",
                    Target = assignment.UserId.ToString(),
                    Data = assignment
                };

                // Sending notification to the user
                await ic.SendNotification(notification, "userid");
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            // Returning un assigned object
            return Ok(assignment);
        }

        /// <summary>
        /// ListAsync method is used to list records based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKSLIST, SUPER")]
        [HttpGet("list")]
        public async System.Threading.Tasks.Task<IActionResult> ListAsync([FromQuery] QueryForList _query)
        {
            // Prepraring a list of tasks response objects
            List<TaskResponse> taskList = new List<TaskResponse>();

            // Filtering tasks based on given paramters
            var tasks = _taskRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Iterating through each task
            foreach (var task in tasks)
            {

                // Getting assignements for a task
                var assignments = _assignmentRepository.List(0, 0, task.Id.ToString(), "TaskId", "", "", 0);

                // Preparing task response object
                TaskResponse taskResponse = new TaskResponse();

                // Assigning task to task response object
                taskResponse.Task = task;

                // Assinging task assignments to task response object
                taskResponse.Assignments = assignments.ToArray();

                // Checking if assignments exist
                if (assignments.Count() > 0)
                {
                    // Preparing a list of assigned users
                    int[] ids = new int[assignments.Count()];
                    var count = 0;
                    foreach (var assignment in assignments)
                    {
                        ids[count] = assignment.UserId;
                        count++;
                    }

                    // Preparing inter service communication object
                    InterCom ic = new InterCom(_clientFactory);
                    await ic.GetUsersByRange(ids);

                    // Getting response from the inter service communication object
                    var membersObj = ic.Response;

                    // Casting response to user accoutns
                    List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                    // Assinging members to task response object
                    taskResponse.AssignedTo = members.ToArray();
                }

                // Adding task response to task response list
                taskList.Add(taskResponse);
            }

            // Returning tasks response list
            return Ok(taskList);
        }

        /// <summary>
        /// ViewAsync method is used to get a record with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public async System.Threading.Tasks.Task<IActionResult> ViewAsync(int id)
        {
            // Getting task with id
            var task = _taskRepository.View(id);

            // Checking if the task exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Getting assignment records
            var assignments = _assignmentRepository.List(0, 0, task.Id.ToString(), "TaskId", "", "", 0);

            // Preparing task response object
            TaskResponse taskResponse = new TaskResponse();

            // Assigning task to task response object
            taskResponse.Task = task;

            // Assigning task assignments to task response object
            taskResponse.Assignments = assignments.ToArray();

            // checking if assingmet records exist
            if (assignments.Count() > 0)
            {

                // Getting ids of assigned users
                int[] ids = new int[assignments.Count()];
                var count = 0;
                foreach (var assignment in assignments)
                {
                    ids[count] = assignment.UserId;
                    count++;
                }

                // Preparing inter service communication object
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids);

                // Getting response for inter service communiction object
                var membersObj = ic.Response;

                // Casting the response to list of users
                List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                // Assigning users to task response object
                taskResponse.AssignedTo = members.ToArray();
            }

            // Returning task response object
            return Ok(taskResponse);
        }


        /// <summary>
        /// DeleteAsync method is used to delete a task with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public async System.Threading.Tasks.Task<IActionResult> DeleteAsync(int id)
        {
            // Deleting task based on given id
            var task = _taskRepository.Delete(id);

            // Checking if the task was delted
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Getting assignment records of the object
            var assignments = _assignmentRepository.List(0, 0, task.Id.ToString(), "TaskId", "", "", 0);

            // Preparing task response object
            TaskResponse taskResponse = new TaskResponse();

            // Assigning task object to task response object
            taskResponse.Task = task;

            // Assigning task assignments to task response object
            taskResponse.Assignments = assignments.ToArray();

            // Chekcing if assignments exist
            if (assignments.Count() > 0)
            {
                // Getting ids of assigned users
                int[] ids = new int[assignments.Count()];
                var count = 0;

                foreach (var assignment in assignments)
                {
                    ids[count] = assignment.UserId;
                    count++;
                }

                // Preparing inter service communication object
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids);

                // Getting response from inter service communication object
                var membersObj = ic.Response;

                // Casting response to users accounts
                List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                // Assigning users to task response object
                taskResponse.AssignedTo = members.ToArray();
            }

            // Returning task response object
            return Ok(taskResponse);
        }

        /// <summary>
        /// UpdateTask method is used to edit a task
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKUPDATE, SUPER")]
        [HttpPut("update")]
        public IActionResult Update([FromBody] Task updatedTask)
        {
            // Getting task based on its id
            var task = _taskRepository.View(updatedTask.Id);

            // Checking if the task exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Assinging updated values to the task
            task.Id = updatedTask.Id;
            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.PickupAddress = updatedTask.PickupAddress;
            task.PickupLat = updatedTask.PickupLat;
            task.PickupLng = updatedTask.PickupLng;
            task.DropoffAddress = updatedTask.DropoffAddress;
            task.DropoffLat = updatedTask.DropoffLat;
            task.DropoffLng = updatedTask.DropoffLng;
            task.BeginsAt = updatedTask.BeginsAt;
            task.EndsAt = updatedTask.EndsAt;
            task.Status = updatedTask.Status;
            task.Progress = updatedTask.Progress;
            task.Priority = updatedTask.Priority;
            task.ProgressStatus = updatedTask.ProgressStatus;
            task.ClosingRemarks = updatedTask.ClosingRemarks;
            task.UpdatedAt = DateTime.Now;

            // Saving updated task in database
            task = _taskRepository.Update(task);

            // Returning task object
            return Ok(task);
        }

        /// <summary>
        /// SetStatusAsync method is used to update task status
        /// </summary>
        /// <param name="taskStatus"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKUPDATESTATUS, SUPER")]
        [HttpPut("set_status")]
        public async System.Threading.Tasks.Task<IActionResult> SetStatusAsync([FromBody] TaskStatusAdmin taskStatus)
        {
            // Getting task based on given id
            var task = _taskRepository.View(taskStatus.TaskId);

            // Checking if task exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Setting task parameters
            task.Status = taskStatus.Status;
            task.ClosingRemarks = taskStatus.Reason;

            // Updating task object in database
            task = _taskRepository.Update(task);

            // Getting all assigned users records
            var agents = _assignmentRepository.List(1, 1000, task.Id.ToString(), "TaskId", "", "", 0);

            // Iterating through assined users objects
            foreach (var agent in agents)
            {
                // Preparing inter service communication object
                InterCom ic = new InterCom(_clientFactory);
                try
                {
                    // Preparing notification object
                    var notification = new Notification()
                    {
                        Title = "Task Updated",
                        Description = $"Task '{task.Title}' has been updated",
                        Entity = "TASK_UPDATED",
                        Target = agent.UserId.ToString(),
                        Data = task
                    };

                    // Sending notification
                    await ic.SendNotification(notification, "userid");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }

            // Returning task object
            return Ok(task);
        }

        /// <summary>
        /// CancelTask method is used to cancel an assigned task for all users
        /// </summary>
        /// <param name="taskStatus"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKCANCEL, SUPER")]
        [HttpPut("cancel_task")]
        public async System.Threading.Tasks.Task<IActionResult> CancelTask([FromBody] TaskProgressStatusAdmin taskStatus)
        {
            // Getting task with task id
            var task = _taskRepository.View(taskStatus.TaskId);

            // Checking if task exists or not
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Setting task parameters
            task.ProgressStatus = (int)(int)Helpers.TaskStatus.CANCELLED;
            task.ClosingRemarks = taskStatus.Reason;

            // Updating task object in database
            task = _taskRepository.Update(task);

            // Getting all assigned users to the task
            var agents = _assignmentRepository.List(1, 1000, task.Id.ToString(), "TaskId", "", "", 0);

            // Iterating through assigned users
            foreach (var agent in agents)
            {

                // Preparing inter service communication
                InterCom ic = new InterCom(_clientFactory);
                try
                {
                    // Preparing notification
                    var notification = new Notification()
                    {
                        Title = "Task Updated",
                        Description = $"Task '{task.Title}' has been updated",
                        Entity = "TASK_UPDATED",
                        Target = agent.UserId.ToString(),
                        Data = task
                    };

                    // Sending notification
                    await ic.SendNotification(notification, "userid");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }

            // Returning task object
            return Ok(task);
        }

        /// <summary>
        /// SetProgressStatus method is used to updated Progress Status of the task by agents
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKPROGRESSSTATUS, SUPER")]
        [HttpPost("status")]
        public async System.Threading.Tasks.Task<IActionResult> SetProgressStatus([FromForm] Models.Data.TaskStatus updatedTask)
        {
            // Getting user ID from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Getting task based on task id
            var task = _taskRepository.View(updatedTask.TaskId);

            // Checking if task exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Getting list of assined users
            var assignments = _assignmentRepository.List(0, 0, updatedTask.TaskId.ToString(), "TaskId", "", "", 0);

            // Checking if the given user is an assigned users to the task
            if (assignments == null)
            {
                return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
            }
            if (assignments.Count() <= 0)
            {
                return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
            }
            if (assignments.Count() > 0)
            {
                bool isAssignedToUser = false;
                foreach (var assignment in assignments)
                {
                    if (assignment.UserId == userId)
                    {
                        isAssignedToUser = true;
                    }
                }

                if (!isAssignedToUser)
                {
                    return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
                }
            }

            // Setting progress status based on given progress status value
            if (updatedTask.ProgressStatus == (int)Helpers.TaskStatus.IN_PROGRESS)
            {
                task.StartedAt = DateTime.Now;
            }

            if (updatedTask.ProgressStatus == (int)Helpers.TaskStatus.COMPLETED || updatedTask.ProgressStatus == (int)Helpers.TaskStatus.DELAYED)
            {
                if (task.EndsAt.CompareTo(DateTime.Now) < 0)
                {
                    updatedTask.ProgressStatus = (int)Helpers.TaskStatus.DELAYED;
                }
                task.FinishedAt = DateTime.Now;
            }

            if (updatedTask.ProgressStatus == (int)Helpers.TaskStatus.DELAYED)
            {
                if (String.IsNullOrEmpty(updatedTask.Remarks))
                {
                    return BadRequest(ErrorBuilder.Build(_localizer["Please provide a reason for the delay."]));
                }
                else
                {
                    task.ClosingRemarks = updatedTask.Remarks;
                }
            }


            // Setting new task parameters
            task.ProgressStatus = updatedTask.ProgressStatus;

            // Updating task object in database
            task = _taskRepository.UpdateProgress(task);
            if (string.IsNullOrEmpty(task.ClosingRemarks))
            {
                task.ClosingRemarks = "";
            }

            // Getting all assigned users
            var agents = _assignmentRepository.List(1, 100, task.Id.ToString(), "TaskId", "", "", 0);
            foreach (var agent in agents)
            {
                // Excluding current user
                if (agent.UserId == userId)
                {
                    continue;
                }

                // Preparing inter service communication object
                InterCom ic = new InterCom(_clientFactory);
                try
                {
                    // Preparing notification object
                    var notification = new Notification()
                    {
                        Title = "Task Updated",
                        Description = $"Task '{task.Title}' has been updated",
                        Entity = "TASK_UPDATED",
                        Target = agent.UserId.ToString(),
                        Data = task
                    };

                    // Sending notificaiton 
                    await ic.SendNotification(notification, "userid");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }

            // Returning task object
            return Ok(task);
        }

        /// <summary>
        /// SetProgress method is used to update the progress percentage of the task
        /// </summary>
        /// <param name="updatedTask"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKPROGRESSPERCENTAGE, SUPER")]
        [HttpPost("progress")]
        public async System.Threading.Tasks.Task<IActionResult> SetProgress([FromForm] TaskProgress updatedTask)
        {
            // Getting user id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Getting task based on give id
            var task = _taskRepository.View(updatedTask.TaskId);

            // Checking if the task exists
            if (task == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Task does not exist"]));
            }

            // Checking if a user can upadte the task status or not
            var assignments = _assignmentRepository.List(0, 0, updatedTask.TaskId.ToString(), "TaskId", "", "", 0);
            if (assignments == null)
            {
                return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
            }
            if (assignments.Count() <= 0)
            {
                return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
            }
            if (assignments.Count() > 0)
            {
                bool isAssignedToUser = false;
                foreach (var assignment in assignments)
                {
                    if (assignment.UserId == userId)
                    {
                        isAssignedToUser = true;
                    }
                }

                if (!isAssignedToUser)
                {
                    return Unauthorized(ErrorBuilder.Build(_localizer["You are not allowed to change the status"]));
                }
            }

            if (updatedTask.Progress < 0 || updatedTask.Progress > 100)
            {
                return BadRequest(ErrorBuilder.Build(_localizer["Invalid progress value. Must be between 0 and 100."]));
            }

            // Setting new task parameter values
            task.Progress = updatedTask.Progress;

            // Updating task in database
            task = _taskRepository.UpdateProgress(task);
            if (string.IsNullOrEmpty(task.ClosingRemarks))
            {
                task.ClosingRemarks = "";
            }

            // Getting all assigned users to the task
            var agents = _assignmentRepository.List(1, 100, task.Id.ToString(), "TaskId", "DESC");

            // Iterating through the list of assigned users
            foreach (var agent in agents)
            {
                // Exculding the current user
                if (agent.UserId == userId)
                {
                    continue;
                }

                // Prepaing inter service communication object
                InterCom ic = new InterCom(_clientFactory);
                try
                {
                    // Preparing notification object
                    var notification = new Notification()
                    {
                        Title = "Task Updated",
                        Description = $"Task '{task.Title}' has been updated",
                        Entity = "TASK_UPDATED",
                        Target = agent.UserId.ToString(),
                        Data = task
                    };

                    // Seding notificaiton
                    await ic.SendNotification(notification, "userid");
                }
                catch (Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
            }

            // Returning task object
            return Ok(task);
        }

        /// <summary>
        /// MyTaskAsync method is used to return the tasks assigned to current user
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "TASKSME, SUPER")]
        [HttpGet("me")]
        public async System.Threading.Tasks.Task<IActionResult> MyTasksAsync()
        {
            // Getting user id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Getting assigned tasks records to the user
            var assignmentsForTask = _assignmentRepository.List(1, 10000, userId.ToString(), "UserId", "", "", 0);

            // Preparing list of task response objects
            List<TaskResponse> taskResponses = new List<TaskResponse>();

            // Iterating through assinge tasks list
            foreach (var assignmentForTask in assignmentsForTask)
            {
                // Getting task with task id
                var tempTask = _taskRepository.View(assignmentForTask.TaskId);

                // Checking if task exists
                if (tempTask != null)
                {
                    // Preparing task response object
                    TaskResponse tempResponse = new TaskResponse();

                    // Assigning task to task response object
                    tempResponse.Task = tempTask;

                    // Getting all assignment records to the task
                    var assignments = _assignmentRepository.List(1, 10000, tempTask.Id.ToString(), "TaskId", "", "", 0);

                    // Assigning task assignment records to task response object
                    tempResponse.Assignments = assignments.ToArray();
                    if (assignments.Count() > 0)
                    {
                        // Getting user ids of all assigned users to task
                        int[] ids = new int[assignments.Count()];
                        var count = 0;
                        foreach (var assignment in assignments)
                        {
                            ids[count] = assignment.UserId;
                            count++;
                        }
                        try
                        {
                            // Preparing inter service communication object
                            InterCom ic = new InterCom(_clientFactory);
                            await ic.GetUsersByRange(ids);

                            // Getting response from inter service communication object
                            var membersObj = ic.Response;

                            // Casting response to user objects
                            List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                            // Assinging user to task response object
                            tempResponse.AssignedTo = members.ToArray();
                        }
                        catch (Exception e)
                        {
                            return BadRequest(e);
                        }
                    }

                    // Adding task response object to list of task response objects list
                    taskResponses.Add(tempResponse);
                }
            }

            // Returning task response list
            return Ok(taskResponses);
        }

        /// <summary>
        /// AssignedTasksAsync method is used to get assigned task of a user with its ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "TASKSASSIGNED, SUPER")]
        [HttpGet("assignedtasks/{userId}")]
        public async System.Threading.Tasks.Task<IActionResult> AssignedTasksAsync(int userId)
        {
            // Getting assigned task with user id
            var assignmentsForTask = _assignmentRepository.List(0, 0, userId.ToString(), "UserId", "", "", 0);

            // Preparing list of task response objects
            List<TaskResponse> taskResponses = new List<TaskResponse>();

            // Iterating through assinge tasks list
            foreach (var assignmentForTask in assignmentsForTask)
            {
                // Getting task with task id
                var tempTask = _taskRepository.View(assignmentForTask.TaskId);

                // Chekcing if task exists
                if (tempTask != null)
                {
                    // Preparing task response object
                    TaskResponse tempResponse = new TaskResponse();

                    // Assinging task to task response object
                    tempResponse.Task = tempTask;

                    // Getting all assignment records to a task
                    var assignments = _assignmentRepository.List(0, 0, tempTask.Id.ToString(), "TaskId", "", "", 0);

                    // Assigning task assingments to task response object
                    tempResponse.Assignments = assignments.ToArray();
                    if (assignments.Count() > 0)
                    {

                        // Preparing list of ids of assigned users 
                        int[] ids = new int[assignments.Count()];
                        var count = 0;
                        foreach (var assignment in assignments)
                        {
                            ids[count] = assignment.UserId;
                            count++;
                        }

                        // Preparing inter service communication object
                        InterCom ic = new InterCom(_clientFactory);
                        await ic.GetUsersByRange(ids);

                        // Getting response from inter service communication object
                        var membersObj = ic.Response;

                        // Casting response to users object
                        List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                        // Assinging user accounts to task response object
                        tempResponse.AssignedTo = members.ToArray();
                    }

                    // Add task response object to list of task response
                    taskResponses.Add(tempResponse);
                }
            }

            // Returning list of task respoonse objects
            return Ok(taskResponses);
        }

        [Authorize(Roles = "TASKACCOUNTING, SUPER")]
        [HttpGet("accounting")]
        public IActionResult Accounting()
        {
            var accounting = new {
                New = _taskRepository.TasksCountWithStatusAndPriority( (int)Helpers.TaskStatus.NEW, -1),
                InProgress = _taskRepository.TasksCountWithStatusAndPriority( (int)Helpers.TaskStatus.IN_PROGRESS, -1),
                Delayed = _taskRepository.TasksCountWithStatusAndPriority( (int)Helpers.TaskStatus.DELAYED, -1),
                Cancelled = _taskRepository.TasksCountWithStatusAndPriority( (int)Helpers.TaskStatus.CANCELLED, -1),
                Completed = _taskRepository.TasksCountWithStatusAndPriority( (int)Helpers.TaskStatus.COMPLETED, -1),
                Normal = _taskRepository.TasksCountWithStatusAndPriority(-1, (int)TaskPriority.NORMAL),
                Medium = _taskRepository.TasksCountWithStatusAndPriority(-1, (int)TaskPriority.MEDIUM),
                High = _taskRepository.TasksCountWithStatusAndPriority(-1, (int)TaskPriority.HIGH),
            };
            return Ok(accounting);
        }
    }
}
