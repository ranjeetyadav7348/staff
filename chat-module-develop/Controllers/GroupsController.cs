using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ChatModule.Helpers;
using ChatModule.Hubs;
using ChatModule.Models;
using ChatModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : Controller
    {
        private IMemberRepository _memberRepository;
        private ISeenMessgeRepository _seenMessageRepository;
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IMyMessageRepository _myMessageRepository;
        private IConnectionRepository _connectionRepository;
        private ILeaveGroupRepository _leaveGroupRepository;
        private readonly IHttpClientFactory _clientFactory;
        private IRequestLogRepository _requestLogRepository;
        private IConfiguration _config;
        private readonly IHubContext<ChatHub> _hubContext;

        public GroupsController(IRequestLogRepository requestLogRepository, IMyMessageRepository myMessageRepository, ISeenMessgeRepository seenMessageRepository, ILeaveGroupRepository leaveGroupRepository, IConnectionRepository connectionRepository, IHubContext<ChatHub> hubContext, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository, IConfiguration config, IHttpClientFactory clientFactory)
        {

            _memberRepository = memberRepository;
            _seenMessageRepository = seenMessageRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _myMessageRepository = myMessageRepository;
            _config = config;
            _clientFactory = clientFactory;
            _hubContext = hubContext;
            _leaveGroupRepository = leaveGroupRepository;
            _connectionRepository = connectionRepository;
            _requestLogRepository = requestLogRepository;
        }

        /// <summary>
        /// List method is used to filter all conversations based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPSLIST, SUPER")]
        [HttpGet("list")]
        public async Task<Object> List([FromQuery] QueryForList _query)
        {
            // Getting user id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_list");

            // Preparing list of groups
            List<GroupData> groupData = new List<GroupData>();

            // Getting filtered group records
            var groups = _groupRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);
            foreach (var group in groups)
            {
                // Assining group basic group datails to groupData object
                GroupData tempGroupData = new GroupData()
                {
                    Id = group.Id,
                    CreatedBy = group.CreatedBy,
                    Title = group.Title,
                    Description = group.Description,
                    GroupPicture = group.GroupPicture,
                    CreatedOn = group.CreatedOn,
                    UpdatedOn = group.UpdatedOn,
                    Status = group.Status,
                    Type = group.Type,
                    lastMessage = _chatRepository.LatestByGroup(group.Id),
                    Members = new List<Member>()
                };

                // Checing assigning an empty string for possible null values
                if (string.IsNullOrEmpty(tempGroupData.Title))
                {
                    tempGroupData.Title = "";
                }

                if (string.IsNullOrEmpty(tempGroupData.Description))
                {
                    tempGroupData.Description = "";
                }

                if (string.IsNullOrEmpty(tempGroupData.GroupPicture))
                {
                    tempGroupData.GroupPicture = "";
                }

                // Getting members
                tempGroupData.Members = _memberRepository.GetByGroup(group.Id).ToList();

                // Preparing list of member Ids
                int[] ids = new int[tempGroupData.Members.Count()];
                int count = 0;
                foreach (var mem in tempGroupData.Members)
                {
                    ids[count] = mem.UserId;
                    count++;
                }

                // Getting member details
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids);
                var membersObj = ic.Response;
                List<User> mems = new List<User>();
                try
                {
                    mems = JsonConvert.DeserializeObject<List<User>>(membersObj);
                }
                catch (Exception e)
                {
                    continue;
                }
                count = 0;

                // Preparing a list of deleted members
                var membersToRemove = new List<Member>();

                // Checking which members are active members
                foreach (var mem in tempGroupData.Members)
                {
                    bool isActive = true;
                    foreach (var activeMem in mems)
                    {
                        if (activeMem.Id == mem.Id)
                        {
                            isActive = false;
                            break;
                        }
                    }

                    if (!isActive)
                    {
                        membersToRemove.Add(mem);
                    }
                }

                foreach (var member in membersToRemove)
                {
                    tempGroupData.Members.Remove(member);
                }

                // Assigning users details to members
                foreach (var mem in tempGroupData.Members)
                {
                    try
                    {
                        if (mems.ElementAt(count) == null)
                        {
                            continue;
                        }

                        // Assigning old value
                        //mem.Name = mems.ElementAt(count).Name;
                        //mem.ImagePath = mems.ElementAt(count).ImagePath;
                        //mem.Role = mems.ElementAt(count).Role;


                        // Assigning latest values
                        foreach (var participant in mems)
                        {
                            if (mem.UserId == participant.Id)
                            {
                                mem.Name = participant.Name;
                                mem.Role = participant.Role;
                                mem.ImagePath = participant.ImagePath;
                                break;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        System.Console.WriteLine(e.Message);
                    }
                    count++;
                }
                groupData.Add(tempGroupData);
            }

            // Ordering by latest message
            //groupData = groupData.OrderByDescending(x => x.lastMessage.SentAt).ToList();

            return Ok(groupData);
        }

        /// <summary>
        /// MyGroups returns the conversations of current user
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "GROUPSME, SUPER")]
        [HttpGet("me")]
        public async Task<Object> MyGroups()
        {
            // Getting user id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_me");

            // Preparing list of GroupData for all conversations
            List<GroupData> groupData = new List<GroupData>();
            var members = _memberRepository.GetByUser(userId);

            // Iterating through all conversations to add full details
            foreach (var member in members)
            {
                // Checking if the message status is hidden from the user
                if (member.Status == (int)AppStatus.HIDDEN) {
                    continue;
                }

                // Getting conversation with id
                var group = _groupRepository.View(member.GroupId);
                if (group != null)
                {
                    // Creating GroupData object for full conversation details
                    GroupData tempGroupData = new GroupData()
                    {
                        Id = group.Id,
                        CreatedBy = group.CreatedBy,
                        Title = group.Title,
                        Description = group.Description,
                        GroupPicture = group.GroupPicture,
                        CreatedOn = group.CreatedOn,
                        UpdatedOn = group.UpdatedOn,
                        Status = group.Status,
                        Type = group.Type,
                        lastMessage = _chatRepository.LatestByGroup(group.Id),
                        Members = new List<Member>()
                    };

                    // Getting all members of the conversation
                    tempGroupData.Members = _memberRepository.GetByGroup(group.Id).ToList();

                    // Preparing list of members
                    int[] ids = new int[tempGroupData.Members.Count()];
                    int count = 0;
                    foreach (var mem in tempGroupData.Members)
                    {
                        ids[count] = mem.UserId;
                        count++;
                    }

                    // Getting user details
                    InterCom ic = new InterCom(_clientFactory);
                    await ic.GetUsersByRange(ids);
                    var membersObj = ic.Response;
                    List<User> mems = new List<User>();
                    try
                    {
                        mems = JsonConvert.DeserializeObject<List<User>>(membersObj);
                    }
                    catch (Exception e)
                    {
                        System.Console.WriteLine(e.Message);
                        continue;
                    }
                    count = 0;
                    var otherUser = new User();
                    var membersToRemove = new List<Member>();

                    // Checking for deleted members
                    foreach (var mem in tempGroupData.Members)
                    {
                        bool isActive = true;
                        foreach (var activeMem in mems)
                        {
                            if (activeMem.Id == mem.Id)
                            {
                                isActive = false;
                                break;
                            }
                        }

                        if (!isActive)
                        {
                            membersToRemove.Add(mem);
                        }
                    }

                    // Removing deleted members from the active members list
                    foreach (var memberToRemove in membersToRemove)
                    {
                        tempGroupData.Members.Remove(memberToRemove);
                    }

                    // Assigning basic user info to active members
                    foreach (var mem in tempGroupData.Members)
                    {
                        try
                        {
                            if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                            {
                                return NotFound();
                            }
                            else if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_MANY)
                            {
                                continue;
                            }
                            if (mems.ElementAt(count).Id != userId)
                            {
                                otherUser = mems.ElementAt(count);
                            }

                            foreach (var participant in mems)
                            {
                                if (mem.UserId == participant.Id)
                                {
                                    mem.Name = participant.Name;
                                    mem.Role = participant.Role;
                                    mem.ImagePath = participant.ImagePath;
                                    break;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            System.Console.WriteLine(e.Message);
                            continue;
                        }
                        count++;
                    }

                    // Assinging empty string to possible null values
                    if (string.IsNullOrEmpty(tempGroupData.Title))
                    {
                        tempGroupData.Title = "";
                    }

                    if (string.IsNullOrEmpty(tempGroupData.Description))
                    {
                        tempGroupData.Description = "";
                    }

                    if (string.IsNullOrEmpty(tempGroupData.GroupPicture))
                    {
                        tempGroupData.GroupPicture = "";
                    }

                    // Assigning other username as group title for one-to-one conversation
                    if (tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                    {
                        tempGroupData.Title = otherUser.Name;
                        tempGroupData.GroupPicture = otherUser.ImagePath;
                    }

                    groupData.Add(tempGroupData);
                }
            }

            foreach (var group in groupData)
            {
                // Finding last seen message id for the conversation
                group.Seen = _seenMessageRepository.ReadMessage(group.Id);

                // Checking if the users has a pending leave request for the group
                var leaveRequest = _leaveGroupRepository.ViewByUserInGroup(userId, group.Id);
                if (leaveRequest != null) {
                    group.Status = (int)AppStatus.PENDING;
                }
            }

            foreach (var group in groupData)
            {
                // Checking if the user is a deleted from the conversation
                var member = _memberRepository.GetByUserInGroup(userId, group.Id);
                if (member.Status == (int)AppStatus.DELETED)
                {
                    group.Status = (int)AppStatus.DELETED;
                }
            }

            // Ordering by latest message
            //groupData = groupData.OrderByDescending(x => x.lastMessage.SentAt).ToList();

            // Returning conversations
            return Ok(groupData);
        }


        /// <summary>
        /// View method is used to get a conversation by its Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public async Task<Object> View(int id)
        {
            // Getting user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_view");

            // Getting conversation from id
            var group = _groupRepository.View(id);
            if (group == null)
            {
                return NotFound();
            }

            // Prparing GroupData object for complete conversation details
            GroupData tempGroupData = new GroupData()
            {
                Id = group.Id,
                CreatedBy = group.CreatedBy,
                Title = group.Title,
                Description = group.Description,
                GroupPicture = group.GroupPicture,
                CreatedOn = group.CreatedOn,
                UpdatedOn = group.UpdatedOn,
                Status = group.Status,
                Type = group.Type,
                lastMessage = _chatRepository.LatestByGroup(group.Id),
                Members = new List<Member>()
            };

            // Assigning empty strings to possible null values
            if (string.IsNullOrEmpty(tempGroupData.Title))
            {
                tempGroupData.Title = "";
            }

            if (string.IsNullOrEmpty(tempGroupData.Description))
            {
                tempGroupData.Description = "";
            }

            if (string.IsNullOrEmpty(tempGroupData.GroupPicture))
            {
                tempGroupData.GroupPicture = "";
            }

            // Preparing list of member Ids
            tempGroupData.Members = _memberRepository.GetByGroup(group.Id).ToList();
            int[] ids = new int[tempGroupData.Members.Count()];
            int count = 0;
            foreach (var member in tempGroupData.Members)
            {
                ids[count] = member.UserId;
                count++;
            }

            // Getting user details of members
            InterCom ic = new InterCom(_clientFactory);
            await ic.GetUsersByRange(ids);
            var membersObj = ic.Response;
            List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);
            count = 0;

            var otherUser = new User();

            // Excluding deleted members
            var membersToRemove = new List<Member>();
            foreach (var mem in tempGroupData.Members)
            {
                bool isActive = true;
                foreach (var activeMem in members)
                {
                    if (activeMem.Id == mem.Id)
                    {
                        isActive = false;
                        break;
                    }
                }

                if (!isActive)
                {
                    membersToRemove.Add(mem);
                }
            }
            foreach (var member in membersToRemove)
            {
                tempGroupData.Members.Remove(member);
            }


            // Assinging basic user info to members
            foreach (var member in tempGroupData.Members)
            {
                if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                {
                    return NotFound();
                }
                else if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_MANY)
                {
                    tempGroupData.Members.Remove(member);
                    continue;
                }
                if (members.ElementAt(count).Id != userId)
                {
                    otherUser = members.ElementAt(count);
                }
                member.Name = members.ElementAt(count).Name;
                member.ImagePath = members.ElementAt(count).ImagePath;
                member.Role = members.ElementAt(count).Role;
                count++;
            }

            // Assing other user name for one-to-one group
            if (tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
            {
                tempGroupData.Title = otherUser.Name;
                tempGroupData.GroupPicture = otherUser.ImagePath;
            }
            return Ok(tempGroupData);
        }

        /// <summary>
        /// Add method is used to create a new conversation
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPADD, SUPER")]
        [HttpPost("add")]
        public async Task<Object> Add([FromForm] CreateGroupData groupData)
        {
            if (string.IsNullOrEmpty(groupData.GroupPicture))
            {
                groupData.GroupPicture = "";
            }
            Key key = new Key();
            Group group = new Group();

            // Getting user id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_add");
            groupData.CreatedBy = userId;
            string uniqueId = "";

            // Deserialization of given members
            var MemberIds = JsonConvert.DeserializeObject<List<int>>(groupData.MembersList);
            if (!MemberIds.Contains(userId))
            {
                MemberIds.Add(userId);
            }

            // Validating if a conversation with given parameters is possible
            bool groupExists = false;
            if (MemberIds.Count() < 2)
            {
                ClientErrorData error = new ClientErrorData()
                {
                    Title = "Select at least one user to start this conversation."
                };
                return BadRequest(error);
            }

            if (groupData.Type == (int)Conversation.ONE_TO_ONE)
            {
                if (MemberIds.Count() != 2)
                {
                    ClientErrorData error = new ClientErrorData()
                    {
                        Title = "This conversation cannot have more than two participants"
                    };
                    return BadRequest(error);
                }

                // Checking if the one-one conversation already exists
                uniqueId = $"{MemberIds.ElementAt(0)}_{MemberIds.ElementAt(1)}";
                if (MemberIds.ElementAt(0) > MemberIds.ElementAt(1))
                {
                    uniqueId = $"{MemberIds.ElementAt(1)}_{MemberIds.ElementAt(0)}";
                }
                var groupId = _memberRepository.GroupIdByUniqueChatId(uniqueId);
                if (groupId > -1)
                {
                    groupExists = true;
                    group = _groupRepository.View(groupId);

                }
            }
            else
            {
                // Validating conversation if it is a group 
                if (string.IsNullOrEmpty(groupData.Title))
                {
                    ClientErrorData error = new ClientErrorData()
                    {
                        Title = "Title cannot be empty"
                    };
                    return BadRequest(error);
                }
                else if (string.IsNullOrEmpty(groupData.Description))
                {
                    ClientErrorData error = new ClientErrorData()
                    {
                        Title = "Description cannot be empty"
                    };
                    return BadRequest(error);
                }
            }

            if (!groupExists)
            {
                // Creating new conversation
                group = new Group()
                {
                    Title = groupData.Title,
                    Description = groupData.Description,
                    GroupPicture = groupData.GroupPicture,
                    CreatedBy = groupData.CreatedBy,
                    Type = groupData.Type,
                    CreatedOn = DateTime.Now,
                    UpdatedOn = DateTime.Now,
                    Status = (int)AppStatus.ACTIVE
                };
                group = _groupRepository.Add(group);
                try
                {
                    InterCom interComKeys = new InterCom(_clientFactory);
                    await interComKeys.AddKey(group.Id);
                    var keyString = interComKeys.Response;
                    key = JsonConvert.DeserializeObject<Key>(keyString);
                }
                catch (Exception e)
                {
                    System.Console.WriteLine($"Add Key Exception: {e.Message}");
                }
            }


            // Preparing full conversation details object
            GroupData tempGroupData = new GroupData()
            {
                Id = group.Id,
                Title = group.Title,
                Description = group.Description,
                GroupPicture = group.GroupPicture,
                lastMessage = null,
                Members = new List<Member>(),
                CreatedBy = group.CreatedBy,
                CreatedOn = group.CreatedOn,
                UpdatedOn = group.UpdatedOn,
                Type = group.Type,
                Status = group.Status
            };

            if (!groupExists)
            {
                // Getting user details of members
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(MemberIds.ToArray());
                var membersObj = ic.Response;
                List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);

                // Assinging user details to member objects
                foreach (var member in members)
                {
                    if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                    {
                        return NotFound();
                    }
                    else if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_MANY)
                    {
                        members.Remove(member);
                        continue;
                    }

                    // Preparing member objects
                    Member temp = new Member()
                    {
                        GroupId = group.Id,
                        UserId = member.Id,
                        Name = member.Name,
                        ImagePath = member.ImagePath,
                        UniqueId = uniqueId,
                        JoinedOn = DateTime.Now,
                        Status = (int)AppStatus.ACTIVE
                    };

                    // Creating new member
                    var newMember = _memberRepository.Add(temp);
                    try
                    {
                        // Adding members to group at Hub
                        var connection = _connectionRepository.GetConnectionByUser(member.Id);
                        var groupName = "group" + tempGroupData.Id;
                        await _hubContext.Groups.AddToGroupAsync(connection.ConnectionString, groupName);
                    }
                    catch (Exception e)
                    {
                        System.Console.WriteLine(e);
                    }
                    tempGroupData.Members.Add(newMember);
                }

                // Sending the new group notification to all the members
                await _hubContext.Clients.Group("group" + tempGroupData.Id).SendAsync("GroupNotification", tempGroupData);
                var keys = new List<Key>();
                keys.Add(key);
                //await _hubContext.Clients.Group("group" + tempGroupData.Id).SendAsync("GroupKeys", keys);

                return Ok(tempGroupData);
            }
            else
            {
                // Returning the existing group information
                
                tempGroupData.Members = _memberRepository.GetByGroup(group.Id).ToList();
                int[] ids = new int[tempGroupData.Members.Count()];
                int count = 0;
                foreach (var member in tempGroupData.Members)
                {
                    ids[count] = member.UserId;
                    count++;
                }
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids);
                var membersObj = ic.Response;
                List<User> members = JsonConvert.DeserializeObject<List<User>>(membersObj);
                count = 0;
                var otherUser = new User();
                foreach (var member in tempGroupData.Members)
                {
                    if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                    {
                        return NotFound();
                    }
                    else if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_MANY)
                    {
                        tempGroupData.Members.Remove(member);
                        continue;
                    }
                    if (members.ElementAt(count).Id != userId)
                    {
                        otherUser = members.ElementAt(count);
                    }
                    member.Name = members.ElementAt(count).Name;
                    member.ImagePath = members.ElementAt(count).ImagePath;
                    member.Role = members.ElementAt(count).Role;
                    count++;
                }
                tempGroupData.lastMessage = _chatRepository.LatestByGroup(group.Id);


                if (string.IsNullOrEmpty(tempGroupData.Title))
                {
                    tempGroupData.Title = "";
                }

                if (string.IsNullOrEmpty(tempGroupData.Description))
                {
                    tempGroupData.Description = "";
                }

                if (string.IsNullOrEmpty(tempGroupData.GroupPicture))
                {
                    tempGroupData.GroupPicture = "";
                }

                if (tempGroupData.Type == (int)Conversation.ONE_TO_ONE)
                {
                    tempGroupData.Title = otherUser.Name;
                    tempGroupData.Description = "";
                    tempGroupData.GroupPicture = otherUser.ImagePath;
                }

                return Ok(tempGroupData);
            }
        }

        /// <summary>
        /// NotificationAsync method is used to inter services Notifications
        /// </summary>
        /// <param name="notification"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("notification/{type}")]
        public async Task<IActionResult> NotificationAsync([FromBody] Notification notification, string type)
        {
            // Checking the target of the notification
            if(type == "admin_room")
            {
                await _hubContext.Clients.Group(type).SendAsync("Registration", notification);
            }
            else if (type == "all")
            {
                await _hubContext.Clients.All.SendAsync("Notification", notification);
            }
            else if (type == "username")
            {
                await _hubContext.Clients.Group("connect_" + notification.Target).SendAsync("Notification", notification);
            }
            else if (type == "userid")
            {
                await _hubContext.Clients.Group("tracker" + notification.Target).SendAsync("Notification", notification);
            }
            return Ok(notification);
        }

        /// <summary>
        /// Update method is used to change basic conversation details
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPUPDATE, SUPER")]
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromForm] UpdateGroupData groupData)
        {
            // Getting user id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_update");

            // Preparing updated object
            Group group = new Group() { Id = groupData.Id, Title = groupData.Title, Description = groupData.Description, GroupPicture = groupData.GroupPicture };
            group.UpdatedOn = DateTime.Now;

            // Updating conversation
            group = _groupRepository.Update(group);

            // Notifying members with updated details
            await _hubContext.Clients.Group("group" + group.Id.ToString()).SendAsync("GroupUpdate", group);
            return Ok(group);
        }

        /// <summary>
        /// Delete method is used to delete a conversation with id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPDELETE, SUPER")]
        [HttpDelete("permanent_delete/{id}")]
        public IActionResult PermanentDelete(int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_delete");

            var members = _memberRepository.PermanentDelete(id);
            var group = _groupRepository.PermanentDelete(id);
            return Ok(group);
        }


        /// <summary>
        /// Delete method is used to delete a conversation with id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "GROUPDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_delete");

            var members = _memberRepository.DeleteByGroup(id);
            var group = _groupRepository.Delete(id);
            if (group == null)
            {
                return NotFound();
            }

            var message = new Chat()
            {
                Text = $"Group admin has deleted {group.Title}",
                Type = (int)MessageTypes.LEFT_GROUP,
                HasAttachment = false,
                IsForwarded = false,
                IsReply = false,
                HasLocation = false,
                CreatedAt = DateTime.Now,
                SentAt = DateTime.Now,
                SenderId = group.CreatedBy,
                Status = (int)AppStatus.ACTIVE,
                DeliveryStatus = (int)AppStatus.ACTIVE,
                Duration = 0,
                FileName = "",
                GroupId = group.Id
            };

            GroupData groupData = new GroupData()
            {
                Id = group.Id,
                CreatedBy = group.CreatedBy,
                Title = group.Title,
                Description = group.Description,
                GroupPicture = group.GroupPicture,
                CreatedOn = group.CreatedOn,
                UpdatedOn = group.UpdatedOn,
                Status = (int)AppStatus.DELETED,
                Type = group.Type,
                lastMessage = _chatRepository.LatestByGroup(group.Id),
                Members = members.ToList()
            };

            List<int> ids = new List<int>();
            foreach (var member in members)
            {
                ids.Add(member.UserId);
            }
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids.ToArray());
                var membersObj = ic.Response;
                List<User> users = JsonConvert.DeserializeObject<List<User>>(membersObj);
                var count = 0;
                foreach (var member in groupData.Members) {
                    foreach (var user in users)
                    {
                        if (member.UserId == user.Id)
                        {
                            member.Name = user.Name;
                            member.Role = user.Role;
                            member.ImagePath = user.ImagePath;
                            break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            try
            {
                await _hubContext.Clients.Group("group"+group.Id.ToString()).SendAsync("GroupNotification", groupData);
                foreach (var member in groupData.Members)
                {
                    if (member.Status != (int)AppStatus.HIDDEN)
                    {
                        var connectionString = _connectionRepository.GetConnectionByUser(member.UserId);
                        await _hubContext.Groups.RemoveFromGroupAsync(connectionString.ConnectionString, "group" + group.Id.ToString());
                    }
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }
            return Ok(group);
        }


        /// <summary>
        /// ListRequests method is used to filter leave conversation requests
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTSLIST, SUPER")]
        [HttpGet("leave_request/list")]
        public IActionResult ListRequests([FromQuery] QueryForList _query)
        {
            var requests = _leaveGroupRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);
            if (requests == null)
            {
                return BadRequest("Try again with correct parameters.");
            }

            if (requests.Count() <= 0)
            {
                return NotFound("No requests found.");
            }

            return Ok(requests);
        }

        /// <summary>
        /// Getting leave request by a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTSBYGROUP, SUPER")]
        [HttpGet("leave_request/group/{groupId}")]
        public IActionResult RequestsByGroup(int groupId)
        {

            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request");

            var requests = _leaveGroupRepository.ViewByGroup(groupId);
            if (requests == null)
            {
                return NotFound("No requests found.");
            }

            if (requests.Count() <= 0)
            {
                return NotFound("No requests found.");
            }

            return Ok(requests);
        }

        /// <summary>
        /// MyRequest method is used to get leave request for current user in a given convseration
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTME, SUPER")]
        [HttpGet("leave_request/me/{groupId}")]
        public IActionResult MyRequest(int groupId)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_me");

            var request = _leaveGroupRepository.ViewByUser(userId);
            
            if (request == null)
            {
                return NotFound("You do not have any pending request.");
            }

            return Ok(request);
        }

        /// <summary>
        /// ViewRequest method is used to get a leave request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTVIEW, SUPER")]
        [HttpGet("leave_request/view/{id}")]
        public IActionResult ViewRequest(int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_view");
            var request = _leaveGroupRepository.View(id);

            if (request == null)
            {
                return NotFound("Request does not exist.");
            }

            return Ok(request);
        }

        /// <summary>
        /// AddRequestAsync method is used to create a leave request
        /// </summary>
        /// <param name="leaveGroup"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTADD, SUPER")]
        [HttpPost("leave_request/add")]
        public async Task<IActionResult> AddRequestAsync([FromForm] LeaveGroup leaveGroup)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_add");
            leaveGroup.UserId = userId;
            leaveGroup.CreatedOn = DateTime.Now;
            leaveGroup.Status = (int)AppStatus.PENDING;
            var request = _leaveGroupRepository.Add(leaveGroup);

            if (request == null)
            {
                return BadRequest("Try again with correct parameters.");
            }

            var group = _groupRepository.View(leaveGroup.GroupId);

            var connection = _connectionRepository.GetConnectionByUser(group.CreatedBy);

            try
            {
                await _hubContext.Clients.Client(connection.ConnectionString).SendAsync("LeaveGroupRequest", leaveGroup);
            }
            catch (Exception e)
            {
                System.Console.WriteLine("Accept Leave Group", e.Message);
            }

            return Ok(request);
        }


        /// <summary>
        /// DeleteRequest method is used to delete an exisint leave conversation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTDELETE, SUPER")]
        [HttpDelete("leave_request/delete")]
        public IActionResult DeleteRequest([FromForm] int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_delete");
            var request = _leaveGroupRepository.Delete(id);

            if (request == null)
            {
                return NotFound("Request does not exist.");
            }

            return Ok(request);
        }

        /// <summary>
        /// AcceptRequestAsync method is used to approve leave request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTACCEPT, SUPER")]
        [HttpPost("leave_request/accept")]
        public async Task<IActionResult> AcceptRequestAsync([FromForm] int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_delete");

            var leaveGroup = new LeaveGroup() { Id = id, Status = (int) AppStatus.ACTIVE };
            var request = _leaveGroupRepository.Update(leaveGroup);
            if (request == null)
            {
                return BadRequest("Action not allowed");
            }

            var deleted = _memberRepository.GetByUserInGroup(request.UserId, request.GroupId);
            deleted = _memberRepository.Delete(deleted.Id);

            var group = _groupRepository.View(deleted.GroupId);
            var membersEnumerable = _memberRepository.GetByGroup(deleted.GroupId);
            var members = membersEnumerable.ToList();
            List<int> ids = new List<int>();
            foreach (var member in members)
            {
                ids.Add(member.UserId);
            }
            var removedUser = new User();
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids.ToArray());
                var membersObj = ic.Response;
                List<User> users = JsonConvert.DeserializeObject<List<User>>(membersObj);


                var count = 0;
                var membersToRemove = new List<Member>();
                foreach (var mem in members)
                {
                    bool isActive = true;
                    foreach (var activeMem in users)
                    {
                        if (activeMem.Id == mem.Id)
                        {
                            isActive = false;
                            break;
                        }
                    }

                    if (!isActive)
                    {
                        membersToRemove.Add(mem);
                    }
                }
                foreach (var member in membersToRemove)
                {
                    members.Remove(member);
                }

                count = 0;
                foreach (var user in users)
                {
                    if (user.Id == deleted.UserId)
                    {
                        removedUser = user;
                    }
                    //members.ElementAt(count).Name = user.Name;
                    //members.ElementAt(count).Role = user.Role;
                    //members.ElementAt(count).ImagePath = user.ImagePath;

                    foreach (var member in members)
                    {
                        if (member.UserId == user.Id)
                        {
                            member.Name = user.Name;
                            member.Role = user.Role;
                            member.ImagePath = user.ImagePath;
                            break;
                        }
                    }

                    count++;
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            try
            {
                var message = new Chat()
                {
                    Text = removedUser.Name + " has been removed from the group",
                    Attachments = removedUser.Id.ToString(),
                    Type = (int)MessageTypes.LEFT_GROUP,
                    HasAttachment = false,
                    IsForwarded = false,
                    IsReply = false,
                    HasLocation = false,
                    CreatedAt = DateTime.Now,
                    SentAt = DateTime.Now,
                    SenderId = group.CreatedBy,
                    Status = (int)AppStatus.ACTIVE,
                    DeliveryStatus = (int)AppStatus.ACTIVE,
                    Duration = 0,
                    FileName = "",
                    GroupId = deleted.GroupId
                };

                GroupData groupData = new GroupData()
                {
                    Id = group.Id,
                    CreatedBy = group.CreatedBy,
                    Title = group.Title,
                    Description = group.Description,
                    GroupPicture = group.GroupPicture,
                    CreatedOn = group.CreatedOn,
                    UpdatedOn = group.UpdatedOn,
                    Status = group.Status,
                    Type = group.Type,
                    lastMessage = _chatRepository.LatestByGroup(group.Id),
                    Members = members
                };

                groupData.Seen = _seenMessageRepository.ReadMessage(group.Id);
                var defaultStatus = groupData.Status;
                foreach (var member in members)
                {
                    groupData.Status = defaultStatus;
                    var connection = _connectionRepository.GetConnectionByUser(member.UserId);
                    var leaveRequest = _leaveGroupRepository.ViewByUserInGroup(member.UserId, group.Id);
                    if (leaveRequest != null)
                    {
                        groupData.Status = (int)AppStatus.PENDING;
                    }

                    if (member.Status == (int)AppStatus.DELETED || member.UserId == deleted.UserId)
                    {
                        groupData.Status = (int)AppStatus.DELETED;
                    }

                    await _hubContext.Clients.Client(connection.ConnectionString).SendAsync("GroupNotification", groupData);
                }

                var msg = _chatRepository.Add(message);
                foreach (var member in groupData.Members)
                {
                    if (member.Status == (int)AppStatus.ACTIVE || member.UserId == deleted.UserId)
                    {
                        MyMessage myMessage = new MyMessage() { GroupId = member.GroupId, MessageId = msg.Id, UserId = member.UserId, Status = (int)AppStatus.ACTIVE };
                        _myMessageRepository.Add(myMessage);
                    }
                }
                //msg.LocalId = msg.Id;
                //await _hubContext.Clients.Group("group" + deleted.GroupId.ToString()).SendAsync("ReceiveMessage", msg);

                var connectionString = _connectionRepository.GetConnectionByUser(deleted.UserId);
                await _hubContext.Groups.RemoveFromGroupAsync(connectionString.ConnectionString, "group" + deleted.GroupId.ToString());
            }
            catch (Exception e)
            {
                System.Console.WriteLine("Left Group", e.Message);
            }

            return Ok(request);
        }

        /// <summary>
        /// RejectRequestAsync method is used to reject the leave conversation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LEAVEGROUPREQUESTREJECT, SUPER")]
        [HttpPost("leave_request/reject")]
        public async Task<IActionResult> RejectRequestAsync([FromForm] int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "group_leave_request_reject");
            var leaveGroup = new LeaveGroup() { Id = id, UserId = userId, Status = (int) AppStatus.REJECTED};
            var request = _leaveGroupRepository.Update(leaveGroup);

            if (request == null)
            {
                return BadRequest("Action not allowed");
            }
            

            Notification notification = new Notification()
            {
                Title = "Request Rejected",
                Description = "Your request to leave group is rejected",
                Entity = "LEAVE_GROUP_REJECTED",
                Target = "userid",
                Data = request
            };

            try
            {
                await _hubContext.Clients.Group("tracker" + request.UserId.ToString()).SendAsync("Notification", notification);
            }
            catch (Exception e)
            {
                System.Console.WriteLine("Accept Leave Group", e.Message);
            }

            return Ok(request);
        }

        [Authorize(Roles = "GETGROUPKEY, SUPER")]
        [HttpGet("get_key/{groupId}")]
        public async Task<IActionResult> GetKey([FromForm] int groupId)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var member = _memberRepository.GetByUserInGroup(userId, groupId);
            if (member != null)
            {
                try
                {
                    var ids = new List<int>();
                    ids.Add(groupId);
                    InterCom interComKeys = new InterCom(_clientFactory);
                    await interComKeys.GetKeys(ids.ToArray());
                    var keyString = interComKeys.Response;
                    var keys = JsonConvert.DeserializeObject<List<Key>>(keyString);
                    return Ok(keys);
                }
                catch (Exception e)
                {
                    //await Clients.Caller.SendAsync("GroupKeys", e.Message);
                    return BadRequest(e);
                }
            }

            return NotFound("You are not a memeber of any group yet.");
        }


        [Authorize(Roles = "GETGROUPKEYS, SUPER")]
        [HttpGet("get_keys")]
        public async Task<IActionResult> GetKeys()
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var members = _memberRepository.GetByUser(userId);
            var ids = new List<int>();
            foreach (var member in members) {
                ids.Add(member.GroupId);
            }
            if (ids.Count()>0)
            {
                try
                {
                    InterCom interComKeys = new InterCom(_clientFactory);
                    await interComKeys.GetKeys(ids.ToArray());
                    var keyString = interComKeys.Response;
                    var keys = JsonConvert.DeserializeObject<List<Key>>(keyString);
                    return Ok(keys);
                }
                catch (Exception e)
                {
                    //await Clients.Caller.SendAsync("GroupKeys", e.Message);
                    return BadRequest(e);
                }
            }

            return NotFound("You are not a memeber of any group yet.");
        }
    }
}
