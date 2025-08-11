using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : Controller
    {
        private IMemberRepository _memberRepository;
        private IRequestLogRepository _requestLogRepository;
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IMyMessageRepository _myMessageRepository;
        private ISeenMessgeRepository _seenMessageRepository;
        private ILeaveGroupRepository _leaveGroupRepository;
        private IConfiguration _config;
        private IConnectionRepository _connectionRepository;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IHubContext<ChatHub> _hubContext;

        public MembersController(IRequestLogRepository requestLogRepository, IMyMessageRepository myMessageRepository, ILeaveGroupRepository leaveGroupRepository, ISeenMessgeRepository seenMessageRepository, IConnectionRepository connectionRepository, IHubContext<ChatHub> hubContext, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository, IConfiguration config, IHttpClientFactory clientFactory)
        {
            _leaveGroupRepository = leaveGroupRepository;
            _seenMessageRepository = seenMessageRepository;
            _memberRepository = memberRepository;
            _myMessageRepository = myMessageRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _config = config;
            _clientFactory = clientFactory;
            _hubContext = hubContext;
            _connectionRepository = connectionRepository;
            _requestLogRepository = requestLogRepository;
        }

        /// <summary>
        /// List method is used to filter members of conversations based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERSLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForList _query)
        {
            // Getting members of conversations based on given parameters
            var members = _memberRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Checking if members are returned
            if (members.Count() <= 0)
            {
                return NotFound();
            }

            // Returning filtered members
            return Ok(members);
        }

        /// <summary>
        /// View method is used to get a record with given id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            // Getting member with member id
            var member = _memberRepository.View(id);

            // Checking if member exists
            if (member == null)
            {
                return NotFound();
            }

            // Returning member
            return Ok(member);
        }

        /// <summary>
        /// MembersByGroup method is used to get all members of a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERSBYGROUP, SUPER")]
        [HttpGet("members/{groupId}")]
        public IActionResult MembersByGroup(int groupId)
        {
            // Getting members of a conversation
            var member = _memberRepository.GetByGroup(groupId);

            // Checking if members exist
            if (member.Count() <= 0)
            {
                return NotFound();
            }

            // Returning members
            return Ok(member);
        }

        /// <summary>
        /// GroupsByMember method is used to get all groups of a user
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERINGROUPS, SUPER")]
        [HttpGet("groups/{memberId}")]
        public IActionResult GroupsByMember(int memberId)
        {
            // Getting all membership records of a user
            var members = _memberRepository.GetByUser(memberId);

            // Checking if user is a member of atleast one group
            if (members.Count() <= 0)
            {
                return NotFound();
            }

            // Returning records
            return Ok(members);
        }

        /// <summary>
        /// Add method is used to create a new member record
        /// </summary>
        /// <param name="memberForGroup"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERADD, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromForm] MemberForGroup memberForGroup)
        {
            // Preparing member object
            var memberData = new Member() { UserId = memberForGroup.UserId, GroupId = memberForGroup.GroupId };

            // Creating member data
            var member = _memberRepository.Add(memberData);

            // Checking if member was added
            if (member == null)
            {
                return BadRequest("Cannot Add Member");
            }

            // Returning new record
            return Ok(member);
        }

        /// <summary>
        /// Hide method is used to clear a conversation for a user
        /// </summary>
        /// <param name="hideGroup"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERHIDE, SUPER")]
        [HttpPost("hide")]
        public IActionResult Hide([FromForm] HideGroup hideGroup)
        {
            // Hiding a conversation for conversations list
            var member = _memberRepository.Hide(hideGroup);

            // Checking if the conversation was hidden
            if (member == null)
            {
                return BadRequest();
            }

            // Returning hidden conversation
            return Ok(member);
        }

        /// <summary>
        /// AddBulkAsync method is used to add multiple members to a conversation
        /// </summary>
        /// <param name="bulkMembers"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERBULKADD, SUPER")]
        [HttpPost("add_bulk")]
        public async Task<IActionResult> AddBulkAsync([FromForm] BulkMembers bulkMembers)
        {
            // Getting conversation
            Group group = _groupRepository.View(bulkMembers.GroupId);

            // Checking if conversation exists 
            if (group == null) {
                return BadRequest("Group does not exist");
            }

            // Preparing list of member Ids
            var memberIds = new List<int>();
            try
            {
                // Casting input to list of Ids
                memberIds = JsonConvert.DeserializeObject<List<int>>(bulkMembers.UserList);
            }
            catch (Exception e) {
                return BadRequest("Given members data is not correct.");
            }

            // Preparing list of MembersData
            var membersData = new List<MemberForGroup>();
            foreach (int memberId in memberIds)
            {
                // Creating member objects
                membersData.Add(new MemberForGroup() { UserId = memberId, GroupId = bulkMembers.GroupId });
            }

            // Preparing list of members
            var members = new List<Member>();
            List<int> idList = new List<int>();
            foreach (MemberForGroup memberForGroup in membersData)
            {
                // Adding members to database
                var member = new Member() { UserId = memberForGroup.UserId, GroupId = memberForGroup.GroupId };
                var temp = _memberRepository.Add(member);

                // Checking if member was added successfully
                if (temp != null)
                {
                    members.Add(temp);
                    idList.Add(temp.UserId);
                }
            }

            // Creating formated GroupData object to return 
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
                Seen = _seenMessageRepository.ReadMessage(group.Id),
                Type = group.Type,
                Status = group.Status
            };

            // Preparing members data
            tempGroupData.Members = _memberRepository.GetByGroup(bulkMembers.GroupId).ToList();
            if (tempGroupData.Members != null) {
                // Get list of member ids
                memberIds = new List<int>();
                foreach (var memberByGroup in tempGroupData.Members) {
                    memberIds.Add(memberByGroup.UserId);
                }

                // Getting user data from AAA service
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(memberIds.ToArray());
                var membersObj = ic.Response;
                List<User> groupMembers = JsonConvert.DeserializeObject<List<User>>(membersObj);

                // Filtering active users
                var membersToRemove = new List<Member>();
                foreach (var mem in tempGroupData.Members)
                {
                    bool isActive = true;
                    foreach (var activeMem in groupMembers)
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

                // Removing non active users
                foreach (var member in membersToRemove)
                {
                    tempGroupData.Members.Remove(member);
                }

                // Assigning user details to members
                var count = 0;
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
                    foreach (var groupMember in groupMembers)
                    {
                        if (groupMember.Id == member.UserId)
                        {
                            member.Name = groupMember.Name;
                            member.Role = groupMember.Role;
                            member.ImagePath = groupMember.ImagePath;
                            break;
                        }
                    }
                }
            }

            // Preparing messages for each user for the notify addition of new users
            List<Chat> chatMessages = new List<Chat>();

            try
            {
                // Getting user data of all participants
                int[] ids = idList.ToArray();
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids);
                var membersObj = ic.Response;

                // Serializing all participants
                List<User> participants = JsonConvert.DeserializeObject<List<User>>(membersObj);
                var count = 0;
                foreach (var mem in participants)
                {
                    // Creating custom message for each participant
                    var message = new Chat()
                    {
                        Text = mem.Name + " has joined the group",
                        Attachments = mem.Id.ToString(),
                        Type = (int)MessageTypes.JOINED_GROUP,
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

                    // Adding the message to local variable
                    chatMessages.Add(message);
                    try
                    {
                        // Sending message to users via hub
                        var connection = _connectionRepository.GetConnectionByUser(mem.Id);
                        var groupName = "group" + tempGroupData.Id;
                        await _hubContext.Groups.AddToGroupAsync(connection.ConnectionString, groupName);
                    }
                    catch (Exception e)
                    {
                        System.Console.WriteLine("Adding Member Connections to Group Failed");
                    }
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            try {
                // Getting latest added members
                var latestMembers = _memberRepository.GetByGroup(tempGroupData.Id);
                foreach (var latestMember in latestMembers)
                {
                    // Getting connection string
                    var connection = _connectionRepository.GetConnectionByUser(latestMember.UserId);
                    var groupName = "group" + tempGroupData.Id;

                    // Checking if the users have in leave group request or not
                    var leaveRequest = _leaveGroupRepository.ViewByUserInGroup(latestMember.Id, group.Id);
                    if (leaveRequest != null)
                    {
                        // Setting default group status to pending
                        tempGroupData.Status = (int)AppStatus.PENDING;

                        // If member status is deleted then set group status to deleted as well.
                        if (latestMember.Status == (int)AppStatus.DELETED)
                        {
                            tempGroupData.Status = (int)AppStatus.DELETED;
                        }
                    }
                    if (latestMember.Status != (int)AppStatus.DELETED)
                    {
                        // Sending group data to newly added members only
                        tempGroupData.lastMessage = _chatRepository.LatestByUserInGroup(latestMember.UserId, group.Id);
                        await _hubContext.Clients.Client(connection.ConnectionString).SendAsync("GroupNotification", tempGroupData);
                    }
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
            }

            // Adding messages to database
            foreach (var chatMessage in chatMessages)
            {
                try
                {
                    // Adding the chat message
                    var msg = _chatRepository.Add(chatMessage);
                    foreach (var member in tempGroupData.Members)
                    {
                        if (member.Status == (int)AppStatus.ACTIVE)
                        {
                            // Adding message for the users who can view it
                            MyMessage myMessage = new MyMessage() { GroupId = member.GroupId, MessageId = msg.Id, UserId = member.UserId, Status = (int)AppStatus.ACTIVE };
                            _myMessageRepository.Add(myMessage);
                        }
                    }
                    msg.LocalId = msg.Id;
                }
                catch (Exception e)
                {
                    return BadRequest();
                }
            }

            // Returning records
            return Ok(members);
        }

        /// <summary>
        /// DeleteByGroup method is used to delete all member of a give group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERSDELETEBYGROUP, SUPER")]
        [HttpDelete("delete/{groupId}")]
        public IActionResult DeleteByGroup(int groupId)
        {
            // Deleteing all members of a given group id
            var members = _memberRepository.DeleteByGroup(groupId);

            // Checking if there were members
            if (members == null) {
                return NotFound();
            }

            // Returning deleted members
            return Ok(members);
        }

        /// <summary>
        /// DeleteAsync method is used to remove a single member from the group
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [Authorize(Roles = "MEMBERDELETEBYID, SUPER")]
        [HttpDelete("{memberId}")]
        public async Task<IActionResult> DeleteAsync(int memberId)
        {
            // Deleting member by member id
            var deleted = _memberRepository.Delete(memberId);

            // Checking if member with same id existed
            if (deleted == null)
            {
                return NotFound();
            }

            // Getting respective group details
            var group = _groupRepository.View(deleted.GroupId);

            // Getting other members of the group
            var membersEnumerable = _memberRepository.GetByGroup(deleted.GroupId);
            var members = membersEnumerable.ToList();

            // Preparing list of ids of all members
            List<int> ids = new List<int>();
            foreach (var member in members) {
                ids.Add(member.UserId);
            }
            var removedUser = new User();
            try
            {
                // Getting all members data
                InterCom ic = new InterCom(_clientFactory);
                await ic.GetUsersByRange(ids.ToArray());
                var membersObj = ic.Response;
                List<User> users = JsonConvert.DeserializeObject<List<User>>(membersObj);

                // Checking which users are not active users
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

                // Excluding removed members from members
                foreach (var member in membersToRemove)
                {
                    members.Remove(member);
                }

                // Assigning user details of members 
                count = 0;
                foreach (var user in users) {
                    // Getting user details of delete member
                    if (user.Id == deleted.UserId)
                    {
                        removedUser = user;
                    }

                    // Assigning basic info of users to members
                    foreach (var member in members)
                    {
                        if (user.Id == member.UserId)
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
            catch (Exception e) {
                System.Console.WriteLine(e.Message);
            }

            try
            {
                // Creating message to be sent to group members
                var message = new Chat()
                {
                    Text = removedUser.Name + " has been removed from the group",
                    Attachments = removedUser.Id.ToString(),
                    Type = (int) MessageTypes.LEFT_GROUP,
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

                // Getting updated group data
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

                // Getting seen message id
                groupData.Seen = _seenMessageRepository.ReadMessage(group.Id);
                var defaultStatus = groupData.Status;

                // Sending message to all active and recently deleted user
                foreach (var member in members) {
                    groupData.Status = defaultStatus;

                    // Setting group status for users
                    var leaveRequest = _leaveGroupRepository.ViewByUserInGroup(member.UserId, group.Id);
                    if (leaveRequest != null)
                    {
                        groupData.Status = (int)AppStatus.PENDING;
                    }

                    if (member.Status == (int)AppStatus.DELETED) {
                        groupData.Status = (int)AppStatus.DELETED;
                    }

                    if (member.Status != (int)AppStatus.DELETED || member.UserId == deleted.UserId)
                    {
                        // Sending the updated group data to all users
                        groupData.lastMessage = _chatRepository.LatestByUserInGroup(member.UserId, group.Id);
                        var connection = _connectionRepository.GetConnectionByUser(member.UserId);
                        await _hubContext.Clients.Client(connection.ConnectionString).SendAsync("GroupNotification", groupData);
                    }
                }
                // Saving message to data for all concerned users
                var msg = _chatRepository.Add(message);
                foreach (var member in members) {
                    if (member.Status == (int)AppStatus.ACTIVE || member.UserId == deleted.UserId) {
                        MyMessage myMessage = new MyMessage() { GroupId = member.GroupId, MessageId = msg.Id, UserId = member.UserId, Status = (int)AppStatus.ACTIVE };
                        _myMessageRepository.Add(myMessage);
                    }
                }
                msg.LocalId = msg.Id;
                // Removing deleted user from the hub
                var connectionString = _connectionRepository.GetConnectionByUser(deleted.UserId);
                await _hubContext.Groups.RemoveFromGroupAsync(connectionString.ConnectionString, "group" + deleted.GroupId.ToString());
            }
            catch (Exception e)
            {
                System.Console.WriteLine("Leave Group Exception", e.Message);
            }
            return Ok(deleted);
        }
    }
}
