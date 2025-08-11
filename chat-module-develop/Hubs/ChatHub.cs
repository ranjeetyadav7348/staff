using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using ChatModule.Helpers;
using ChatModule.Models;
using ChatModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ChatModule.Hubs
{
    public class ChatHub : Hub
    {
        private IMemberRepository _memberRepository;
        private IConnectionRepository _connectionRepository;
        private IChatRepository _chatRepository;
        private readonly IHttpClientFactory _clientFactory;
        private IGroupRepository _groupRepository;
        private ILocationRepository _locationRepository;
        private ISeenMessgeRepository _seenMessgeRepository;
        private IMyMessageRepository _myMessageRepository;
        private IRequestLogRepository _requestLogRepository;
        private IActivityRepository _activityRepository;
        public IMessageTrackerRepository _messageTrackerRepository { get; }

        private List<int> OnCalls = new List<int>();

        public ChatHub(IActivityRepository activityRepository, IRequestLogRepository requestLogRepository, IMyMessageRepository myMessageRepository, ISeenMessgeRepository seenMessgeRepository, ILocationRepository locationRepository, IGroupRepository groupRepository, IHttpClientFactory clientFactory, IMessageTrackerRepository messageTrackerRepository, IMemberRepository memberRepository, IChatRepository chatRepository, IConnectionRepository connectionRepository)
        {
            _seenMessgeRepository = seenMessgeRepository;
            _myMessageRepository = myMessageRepository;
            _messageTrackerRepository = messageTrackerRepository;
            _memberRepository = memberRepository;
            _connectionRepository = connectionRepository;
            _chatRepository = chatRepository;
            _clientFactory = clientFactory;
            _groupRepository = groupRepository;
            _locationRepository = locationRepository;
            _requestLogRepository = requestLogRepository;
            _activityRepository = activityRepository;
        }

        [Authorize]
        public async Task Typing(int groupId)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "Typing");
            await Clients.OthersInGroup(GroupName(groupId)).SendAsync("Typing", new { userId = userId, groupId = groupId });
        }

        [Authorize]
        public async Task UserStatus(int userId)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId1 = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId1, "Status");
            var activity = _activityRepository.View(userId);
            await Clients.Caller.SendAsync("UserStatus", activity);
        }

        [Authorize]
        public async Task Offline()
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "Offline");
            var activity =_activityRepository.Disconnect(userId);
            await Clients.Caller.SendAsync("Offline", activity);
        }

        [Authorize]
        public async Task MyStatus()
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "MyStatus");
            UpdateStatus(userId);
            await Clients.Caller.SendAsync("MyStatus", userId);
        }


        public void UpdateStatus(int userId) {
            _activityRepository.AddUpdate(userId);
        }

        /// <summary>
        /// SendMessage method is used to boradcast a message
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [Authorize]
        public async Task SendMessage(Chat message)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "SendMessage");

            var msg = _chatRepository.Add(message);
            await Clients.All.SendAsync("ReceiveMessage", msg);
        }

        /// <summary>
        /// NotifyGroup method is used to boradcast any changes in a group
        /// </summary>
        /// <param name="GroupId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task NotifyGroup(int GroupId)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "NotifyGroup");
            UpdateStatus(userId);
            var group = _groupRepository.View(GroupId);
            var latestMessage = _chatRepository.LatestByGroup(group.Id);
            latestMessage.LocalId = latestMessage.Id;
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
                lastMessage = latestMessage,
                Members = new List<Member>()
            };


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
                    continue;
                }
                else if (member == null && tempGroupData.Type == (int)Conversation.ONE_TO_MANY)
                {
                    continue;
                }
                if (members.ElementAt(count).Id != tempGroupData.CreatedBy)
                {
                    otherUser = members.ElementAt(count);
                }

                member.Name = members.ElementAt(count).Name;
                member.ImagePath = members.ElementAt(count).ImagePath;
                member.Role = members.ElementAt(count).Role;
                count++;
            }

            if (tempGroupData.Type == 0)
            {
                tempGroupData.Title = otherUser.Name;
                tempGroupData.Description = "";
                tempGroupData.GroupPicture = otherUser.ImagePath;
            }

            var groupName = GroupName(tempGroupData.Id);
            foreach (var member in tempGroupData.Members)
            {
                var connection = _connectionRepository.GetConnectionByUser(member.UserId);
                await Groups.AddToGroupAsync(connection.ConnectionString, groupName);
            }
            await Clients.OthersInGroup(groupName).SendAsync("GroupNotification", tempGroupData);
            await Clients.Group(AdminRoom()).SendAsync("GroupNotification", tempGroupData);
        }

        /// <summary>
        /// GroupName methos is used to create a new group room id
        /// </summary>
        /// <param name="GroupId"></param>
        /// <returns></returns>
        public string GroupName(int GroupId)
        {
            return "group" + GroupId.ToString();
        }

        /// <summary>
        /// Username method is used to create a personal room for a user based on id
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public string UserName(string username)
        {
            return "connect_" + username;
        }

        /// <summary>
        /// AdminRoom method is used to get admin room name
        /// </summary>
        /// <returns></returns>
        public string AdminRoom()
        {
            return "admin_room";
        }


        /// <summary>
        /// AddToGroup method is used to notify when a members is added to a conversation
        /// </summary>
        /// <param name="GroupId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task AddToGroup(int GroupId)
        {
            var groupName = GroupName(GroupId);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            await Clients.Group(groupName).SendAsync("Send", $"{Context.ConnectionId} has joined the group {groupName}.");
        }


        /// <summary>
        /// GroupKey method is used to get key of a group if caller is a member
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task GroupKey(int groupId)
        {
            var claimsIdentity1 = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity1.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var  member = _memberRepository.GetByUserInGroup(userId, groupId);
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
                    await Clients.Caller.SendAsync("GroupKeys", keys);
                }
                catch (Exception e) {
                    await Clients.Caller.SendAsync("GroupKeys", new List<Key>());
                }
            }
        }

        [Authorize]
        public async Task GroupKeys()
        {
            var claimsIdentity1 = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity1.FindFirst(ClaimTypes.NameIdentifier)?.Value);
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
                    await Clients.Caller.SendAsync("GroupKeys", keys);
                }
                catch (Exception e)
                {
                    await Clients.Caller.SendAsync("GroupKeys", e.Message);
                }
            }
        }

        /// <summary>
        /// GroupMessage method is used to broadcast a message in a conversation
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [Authorize]
        public async Task GroupMessage(Chat message)
        {
            var claimsIdentity1 = Context.User.Identity as ClaimsIdentity;
            var userId1 = Int32.Parse(claimsIdentity1.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId1, "GroupMessage");
            UpdateStatus(userId1);
            try
            {
                var groupName = GroupName(message.GroupId);
                var claimsIdentity = Context.User.Identity as ClaimsIdentity;
                var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                var msg = new Chat();

                var seen = new SeenMessage();

                if (message.Id > 0)
                {
                    message.IsEdited = true;
                    msg = _chatRepository.Update(message);
                    await Clients.Group(groupName).SendAsync("EditedMessage", msg);
                    await Clients.Group(AdminRoom()).SendAsync("EditedMessage", msg);
                }
                else
                {
                    msg = _chatRepository.Add(message);
                    seen = _seenMessgeRepository.Add(new SeenMessage() { UserId = userId, GroupId = message.GroupId, MessageId = msg.Id, SeenAt = DateTime.Now });
                    msg.LocalId = message.LocalId;
                    if (msg.Type == (int)MessageTypes.SCREEN_SHOT)
                    {
                        var group = _groupRepository.View(message.GroupId);
                        var targetConnection = _connectionRepository.GetConnectionByUser(group.CreatedBy);
                        var senderConnection = _connectionRepository.GetConnectionByUser(userId);
                        if (group.Type == (int)Conversation.ONE_TO_MANY)
                        {
                            await Clients.Client(senderConnection.ConnectionString).SendAsync("ReceiveMessage", msg);
                            await Clients.Client(targetConnection.ConnectionString).SendAsync("ReceiveMessage", msg);
                            await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                            var myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = userId, Status = (int)AppStatus.ACTIVE };
                            _myMessageRepository.Add(myMessage);
                            myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = group.CreatedBy, Status = (int)AppStatus.ACTIVE };
                            _myMessageRepository.Add(myMessage);
                        }
                        else
                        {
                            await Clients.Group(groupName).SendAsync("ReceiveMessage", msg);
                            await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                            var members = _memberRepository.GetByGroup(group.Id).ToList();
                            foreach (var member in members)
                            {
                                var myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = member.UserId, Status = (int)AppStatus.ACTIVE };
                                _myMessageRepository.Add(myMessage);
                            }
                        }
                    }
                    else if (msg.Type == (int)MessageTypes.SHARED)
                    {
                        var group = _groupRepository.View(message.GroupId);
                        var senderConnection = _connectionRepository.GetConnectionByUser(userId);
                        var sharedMessage = _chatRepository.View(Int32.Parse(msg.Attachments));
                        var targetConnection = _connectionRepository.GetConnectionByUser(sharedMessage.SenderId);

                        await Clients.Client(senderConnection.ConnectionString).SendAsync("ReceiveMessage", msg);
                        await Clients.Client(targetConnection.ConnectionString).SendAsync("ReceiveMessage", msg);
                        await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                        var myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = userId, Status = (int)AppStatus.ACTIVE };
                        _myMessageRepository.Add(myMessage);
                        myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = sharedMessage.SenderId, Status = (int)AppStatus.ACTIVE };
                        _myMessageRepository.Add(myMessage);
                        if (group.Type == (int)Conversation.ONE_TO_MANY)
                        {
                            if (group.CreatedBy != userId && group.CreatedBy != sharedMessage.SenderId)
                            {
                                var adminConnection = _connectionRepository.GetConnectionByUser(group.CreatedBy);
                                await Clients.Client(adminConnection.ConnectionString).SendAsync("ReceiveMessage", msg);
                                await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                                myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = group.CreatedBy, Status = (int)AppStatus.ACTIVE };
                                _myMessageRepository.Add(myMessage);
                            }
                        }
                    }
                    else
                    {
                        await Clients.Group(groupName).SendAsync("ReceiveMessage", msg);
                        await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                        var members = _memberRepository.GetByGroup(msg.GroupId).ToList();
                        foreach (var member in members)
                        {
                            if (member.Status != (int)AppStatus.ACTIVE)
                            {
                                continue;
                            }
                            var myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = member.UserId, Status = (int)AppStatus.ACTIVE };
                            _myMessageRepository.Add(myMessage);
                        }
                    }
                    var obj = new { groupId = msg.GroupId, seen = _seenMessgeRepository.ReadMessage(msg.GroupId) };
                    await Clients.Group(groupName).SendAsync("SeenMessage", obj);
                    await Clients.Group(AdminRoom()).SendAsync("SeenMessage", obj);
                }
            }
            catch (Exception e) {
                await Clients.Caller.SendAsync("HubException", "Server is unable to send this message.");
            }
        }

        /// <summary>
        /// SharedMessage method is used to notify if a message is shared 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [Authorize]
        public async Task SharedMessage(Chat message)
        {
            var groupName = GroupName(message.GroupId);
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            var msg = new Chat();
            message.IsEdited = false;
            message.SenderId = userId;
            message.IsForwarded = false;
            message.Type = (int) MessageTypes.SHARED;
            msg = _chatRepository.Add(message);
            msg.LocalId = message.LocalId;
            var connection = _connectionRepository.GetConnectionByUser( Int32.Parse(message.Attachments) );
            if (connection != null)
            {
                await Clients.Client(connection.ConnectionString).SendAsync("ReceiveMessage", msg);
                await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
                var myMessage = new MyMessage() { GroupId = msg.GroupId, MessageId = msg.Id, UserId = Int32.Parse(msg.Attachments), Status = (int)AppStatus.ACTIVE };
                _myMessageRepository.Add(myMessage);
            }
        }

        /// <summary>
        /// ReceivedMessage method is used to acknowledge the reciept of a message
        /// </summary>
        /// <param name="messageId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task ReceivedMessage(int messageId)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            MessageTracker messageTracker = _messageTrackerRepository.Add(new MessageTracker() { UserId = userId, ChatId = messageId });
            await Clients.Caller.SendAsync("MessageTracked", messageTracker);
        }


        /// <summary>
        /// ReceivedMessageByGroup method is used to acknowledge the reciept of the message in a conversation
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task ReceivedMessageByGroup(int messageId, int groupId)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            MessageTracker messageTracker = _messageTrackerRepository.Add(new MessageTracker() { UserId = userId, ChatId = messageId });
            await Clients.Caller.SendAsync("MessageTracked", messageTracker);
            await Clients.OthersInGroup(GroupName(groupId)).SendAsync("MessageDelivered", new { userId = userId, messageId = messageId, groupId = groupId });
        }

        /// <summary>
        /// SeenMessage method is used to notify if a user has seen a message
        /// </summary>
        /// <param name="seenMessage"></param>
        /// <returns></returns>
        [Authorize]
        public async Task SeenMessage(SeenMessage seenMessage)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            seenMessage.UserId = userId;
            seenMessage.SeenAt = DateTime.Now;
            seenMessage = _seenMessgeRepository.Add(seenMessage);
            var groupName = GroupName(seenMessage.GroupId);
            var obj = new { groupId = seenMessage.GroupId, seen = _seenMessgeRepository.ReadMessage(seenMessage.GroupId) };
            await Clients.Group(groupName).SendAsync("SeenMessage", obj);
        }

        /// <summary>
        /// MessageNotification method is to send pending messages to a user
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public async Task MessageNotification()
        {
            int lastMessageId = 0;
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            MessageTracker messageTracker = _messageTrackerRepository.View(userId);
            if (messageTracker != null)
            {
                lastMessageId = messageTracker.ChatId;
            }
            var members = _memberRepository.GetByUser(userId);
            foreach (var member in members)
            {
                var chats = _chatRepository.GetByUserInGroup(userId, member.GroupId, lastMessageId);
                if (chats != null)
                {
                    if (chats.Count() > 0)
                    {
                        foreach (var chat in chats)
                        {
                            chat.LocalId = chat.Id;
                            await Clients.Caller.SendAsync("ReceiveMessage", chat);
                            //await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", chat);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// TrackerName is used to generate room id for location tracker
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public string TackerName(int UserId)
        {
            return "tracker" + UserId.ToString();
        }

        /// <summary>
        /// JoinTracker method is used to subscribe location tracking of a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        [Authorize]
        public async Task JoinTracker(int UserId)
        {
            var trackerName = TackerName(UserId);
            await Groups.AddToGroupAsync(Context.ConnectionId, trackerName);
            await Clients.Group(trackerName).SendAsync("JoinedTracker", UserId);
        }

        /// <summary>
        /// UpdateLocation method is used to update location by a user in realtime
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        [Authorize]
        public async Task UpdateLocation(Location location)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            location.UserId = userId;
            var trackerName = TackerName(userId);
            location = _locationRepository.Add(location);
            await Clients.OthersInGroup(trackerName).SendAsync("UpdatedLocation", location);
            await Clients.Group(AdminRoom()).SendAsync("UpdatedLocation", location);
        }

        

        /// <summary>
        /// Notification method is used to send notifications through intercom by different microservices
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        [Authorize]
        public async Task Notification(Notification notification)
        {
            if (notification.Target == "all")
            {
                await Clients.All.SendAsync("Notification", notification);
                await Clients.Group(AdminRoom()).SendAsync("Notification", notification);
            }
            else
            {
                await Clients.Group(UserName(notification.Target)).SendAsync("Notification", notification);
                await Clients.Group(AdminRoom()).SendAsync("Notification", notification);
            }
        }

        /// <summary>
        /// AuthorizeMe method is used to authorize a user by a valid token 
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public async Task AuthorizeMe()
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            var userName = claimsIdentity.FindFirst(ClaimTypes.Name)?.Value;
            var userConnectionName = UserName(userName);
            await Groups.AddToGroupAsync(Context.ConnectionId, userConnectionName);
            var connectionString = Context.ConnectionId;
            _connectionRepository.CreateConnection(userId, connectionString);
            var members = _memberRepository.GetByUser(userId);
            foreach (Member member in members)
            {
                if (member.Status != (int)AppStatus.DELETED)
                {
                    var groupName = GroupName(member.GroupId);
                    await Groups.AddToGroupAsync(connectionString, groupName);
                }
            }
            await Clients.Caller.SendAsync("Connection", connectionString);
        }

        /// <summary>
        /// JoinAnnonymous method is used to connect to hub for limited messages
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task JoinAnonymous(string userName)
        {
            var userConnectionName = UserName(userName);
            await Groups.AddToGroupAsync(Context.ConnectionId, userConnectionName);
            await Clients.Group(userConnectionName).SendAsync("JoinedAnonymous", userName);
        }


        /// <summary>
        /// JoinAsAdmin method is used to add a person to admin group if is admin
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public async Task JoinAsAdmin()
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userClaims = claimsIdentity.FindAll(ClaimTypes.Role);
            List<string> userRoles = new List<string>();
            var isAdmin = false;
            foreach (var claim in userClaims) {
                userRoles.Add(claim?.Value);
                if (claim?.Value == "Admin" || claim?.Value == "JOINASADMIN") {
                    isAdmin = true;
                }
            }
            if (isAdmin)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, AdminRoom());
            }
            await Clients.Caller.SendAsync("JoinAsAdmin", isAdmin ? "Added" : "Not Added");
        }

        /// <summary>
        /// OnConnectedAsync method is called when a user is connected to the Hub
        /// </summary>
        /// <returns></returns>
        override
        public async Task OnConnectedAsync()
        {
            try
            {
                var claimsIdentity = Context.User.Identity as ClaimsIdentity;
                var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                UpdateStatus(userId);
                var userName = claimsIdentity.FindFirst(ClaimTypes.Name)?.Value;
                var userConnectionName = UserName(userName);
                await Groups.AddToGroupAsync(Context.ConnectionId, userConnectionName);
                await Groups.AddToGroupAsync(Context.ConnectionId, TackerName(userId));
                var connectionString = Context.ConnectionId;
                _connectionRepository.CreateConnection(userId, connectionString);
                var members = _memberRepository.GetByUser(userId);

                foreach (Member member in members)
                {
                    if (member.Status != (int)AppStatus.DELETED && member.Status != (int)AppStatus.HIDDEN) {
                        var groupName = GroupName(member.GroupId);
                        await Groups.AddToGroupAsync(connectionString, groupName);
                    }
                }
                await Clients.Caller.SendAsync("Connection", connectionString);
            }
            catch (Exception e)
            {
                var connectionString = Context.ConnectionId;
                await Clients.Caller.SendAsync("Connection", "unauthorized_" + connectionString);
            }
        }

        /// <summary>
        /// OnDisconnected method is called when a user disconnects from the hub
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        override
        public async Task OnDisconnectedAsync(Exception exception)
        {
            var connectionString = Context.ConnectionId;
            System.Console.WriteLine($"Disconnected User:{connectionString}");
            var connection = _connectionRepository.Delete(connectionString);
            _activityRepository.Disconnect(connection.UserId);
            await Clients.Group(AdminRoom()).SendAsync("Disconnection", $"{connection.UserId} with {connectionString} has disconnected");
        }

        /// Calls Related Remote Procedures below this line


        public string CallGroup(int callId)
        {
            return $"call_{callId}";
        }



        public string PeerToPeer(int callId, int senderId, int receiverId)
        {
            var roomId = "";
            if(senderId > receiverId){
                roomId = $"call_{callId}_{receiverId}_{senderId}";
            }else{
                roomId = $"call_{callId}_{senderId}_{receiverId}";
            }
            return roomId;
        }

        [Authorize]
        public async Task CreateCall(string callObject)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(userId);
            _requestLogRepository.Add(userId, "CreateCall");

            var callData = JsonConvert.DeserializeObject<CallData>(callObject);
            var callGroup = CallGroup(callData.Id);
            await Groups.AddToGroupAsync(Context.ConnectionId, callGroup);
            List<string> connectionStrings = new List<string>();
            foreach (var attendee in callData.Attendees) {
                if (userId != attendee.UserId)
                {
                    var receiverConnection = _connectionRepository.GetConnectionByUser(attendee.UserId);
                    if (receiverConnection != null)
                    {
                        var receiverConnectionString = receiverConnection.ConnectionString;
                        connectionStrings.Add(receiverConnectionString);
                        await Groups.AddToGroupAsync(receiverConnectionString, callGroup);
                    }
                    else {
                        connectionStrings.Add("");
                    }
                }
                else {
                    connectionStrings.Add(Context.ConnectionId);
                }
            }

            for(var i=0; i<callData.Attendees.Count()-1; i++){
                for (var j = i + 1; j < callData.Attendees.Count(); j++) {
                    var roomId = PeerToPeer(callData.Id, callData.Attendees[i].UserId, callData.Attendees[j].UserId);
                    await Groups.AddToGroupAsync(connectionStrings[i], roomId);
                    await Groups.AddToGroupAsync(connectionStrings[j], roomId);
                }
            }

            await Clients.OthersInGroup(callGroup).SendAsync("CreateCall", callData);
            await Clients.Caller.SendAsync("CreatedCall", callData);
            await Clients.Group(AdminRoom()).SendAsync("CreateCall", callData);
        }


        [Authorize]
        public async Task Invite(Invitation invitation)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "Invite");

            var callData = JsonConvert.DeserializeObject<CallData>(invitation.CallObject);
            var callGroup = CallGroup(callData.Id);
            await Groups.AddToGroupAsync(Context.ConnectionId, callGroup);
            Attendee targetAttendee = new Attendee();
            List<string> connectionStrings = new List<string>();
            var target = "";
            foreach (var attendee in callData.Attendees)
            {
                if (userId != attendee.UserId)
                {
                    var receiverConnection = _connectionRepository.GetConnectionByUser(attendee.UserId);
                    if (receiverConnection != null)
                    {
                        var receiverConnectionString = receiverConnection.ConnectionString;
                        connectionStrings.Add(receiverConnectionString);
                        if (attendee.UserId == invitation.UserId)
                        {
                            targetAttendee = attendee;
                            await Clients.Group(callGroup).SendAsync("InvitedMember", targetAttendee);
                            target = receiverConnectionString;
                            await Groups.AddToGroupAsync(receiverConnectionString, callGroup);
                        }
                    }
                    else
                    {
                        connectionStrings.Add("");
                    }
                }
                else
                {
                    connectionStrings.Add(Context.ConnectionId);
                }
            }

            for (var i = 0; i < callData.Attendees.Count(); i++)
            {
                if (callData.Attendees[i].UserId != invitation.UserId)
                {
                    var roomId = PeerToPeer(callData.Id, callData.Attendees[i].UserId, invitation.UserId);
                    await Groups.AddToGroupAsync(connectionStrings[i], roomId);
                    await Groups.AddToGroupAsync(target, roomId);
                }
            }
            await Clients.Client(target).SendAsync("Invite", callData);
        }

        [Authorize]
        public async Task Silent(string callObject)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "Invite");

            var callData = JsonConvert.DeserializeObject<CallData>(callObject);
            var callGroup = CallGroup(callData.Id);
            await Groups.AddToGroupAsync(Context.ConnectionId, callGroup);
            Attendee targetAttendee = new Attendee();
            List<string> connectionStrings = new List<string>();
            var target = "";
            foreach (var attendee in callData.Attendees)
            {
                var receiverConnection = _connectionRepository.GetConnectionByUser(attendee.UserId);
                if (receiverConnection != null)
                {
                    var receiverConnectionString = receiverConnection.ConnectionString;
                    connectionStrings.Add(receiverConnectionString);
                }
                else
                {
                    connectionStrings.Add("");
                }
            }

            var silentAttendee = new Attendee() {
                Id = 0,
                CallId = callData.Id,
                UserId = userId,
                CallType = callData.CallType,
                CallProgress = (int) CallProgress.MISSED,
                IsCaller = false,
                IsSilent = true,
                StartedAt = DateTime.Now,
                Status = (int) AppStatus.ACTIVE
            };

            var silentDatagram = new CallDatagram() {
                CallId = callData.Id,
                UserId = userId,
                Datagram = ""
            };

            for (var i = 0; i < callData.Attendees.Count(); i++)
            {
                var roomId = PeerToPeer(callData.Id, callData.Attendees[i].UserId, userId);
                await Groups.AddToGroupAsync(connectionStrings[i], roomId);
                await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
                await Clients.OthersInGroup(roomId).SendAsync("Silent", silentAttendee);
                await Clients.OthersInGroup(roomId).SendAsync("Available", silentDatagram);
            }
        }

        [Authorize]
        public async Task ReconnectCall(string callObject)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "ReconnectCall");

            var callData = JsonConvert.DeserializeObject<CallData>(callObject);
            var callGroup = CallGroup(callData.Id);
            await Groups.AddToGroupAsync(Context.ConnectionId, callGroup);
            
            for (var i = 0; i < callData.Attendees.Count(); i++)
            {
                if (callData.Attendees[i].UserId != userId)
                {
                    var roomId = PeerToPeer(callData.Id, callData.Attendees[i].UserId, userId);
                    await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
                }
            }
        }

        [Authorize]
        public async Task Offer(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(senderId, "Offer");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Offer", callDatagram);
        }

        [Authorize]
        public async Task Candidate(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(senderId, "Candidate");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Candidate", callDatagram);
        }

        [Authorize]
        public async Task Ringing(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(senderId, "Ringing");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Ringing", callDatagram);
        }

        [Authorize]
        public async Task Available(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            UpdateStatus(senderId);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Available");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Available", callDatagram);
        }

        [Authorize]
        public async Task Missed(MissedCallData callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Missed");

            var group = new Group();
            var uniqueId = $"{senderId}_{receiverId}";
            if (senderId > receiverId)
            {
                uniqueId = $"{receiverId}_{senderId}";
            }
            var groupId = callDatagram.GroupId > 0 ? callDatagram.GroupId : _memberRepository.GroupIdByUniqueChatId(uniqueId);
            User sender = JsonConvert.DeserializeObject<User>(callDatagram.User);
            var groupName = GroupName(groupId);
            Connection connection = _connectionRepository.GetConnectionByUser(receiverId);
            if (connection==null) {
                connection = new Connection() {
                    UserId = receiverId,
                    ConnectionString = "",
                    Connected = false,
                    Id = 0
                };
            }
            if (groupId > -1)
            {
                group = _groupRepository.View(groupId);
            }
            else {
                group.CreatedBy = senderId;
                group.Title = sender.Name;
                group.GroupPicture = sender.ImagePath;
                group.Status = (int)AppStatus.ACTIVE;
                group.CreatedOn = DateTime.Now;
                group.UpdatedOn = DateTime.Now;
                group.Type = (int)Conversation.ONE_TO_ONE;

                group = _groupRepository.Add(group);

                groupName = GroupName(group.Id);

                Member senderMember = new Member()
                {
                    GroupId = group.Id,
                    JoinedOn = DateTime.Now,
                    UniqueId = uniqueId,
                    Status = (int) AppStatus.ACTIVE,
                    UserId = senderId
                };
                Member receiverMember = new Member()
                {
                    GroupId = group.Id,
                    JoinedOn = DateTime.Now,
                    UniqueId = uniqueId,
                    Status = (int)AppStatus.ACTIVE,
                    UserId = receiverId
                };
                _memberRepository.Add(senderMember);
                _memberRepository.Add(receiverMember);
                await Groups.AddToGroupAsync(connection.ConnectionString, groupName);
            }

            var msg = new Chat()
            {
                Status = (int)AppStatus.ACTIVE,
                SenderId = senderId,
                SentAt = DateTime.Now,
                CreatedAt = DateTime.Now,
                HasLocation = false,
                IsEdited = false,
                IsForwarded = false,
                IsReply = false,
                HasAttachment = false,
                Text = callDatagram.CallType == 1 ? "Missed Voice Call" : "Missed Video Call",
                Type = callDatagram.CallType == 1 ? (int) MessageTypes.MISSED_AUDIO_CALL : (int)MessageTypes.MISSED_VIDEO_CALL,
                GroupId = group.Id
            };

            msg = _chatRepository.Add(msg);
            msg.LocalId = msg.Id;

            MyMessage myMessage = new MyMessage()
            {
                GroupId = msg.GroupId,
                MessageId = msg.Id,
                Status = msg.Status,
                UserId = receiverId
            };

            myMessage = _myMessageRepository.Add(myMessage);
            await Clients.Client(connection.ConnectionString).SendAsync("ReceiveMessage", msg);
            await Clients.Group(AdminRoom()).SendAsync("ReceiveMessage", msg);
        }

        [Authorize]
        public async Task Busy(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Busy");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Busy", callDatagram);
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SetCallStatus(callDatagram.CallId, receiverId, (int)CallProgress.BUSY);
                await ic.SetCallStatus(callDatagram.CallId, senderId, (int)CallProgress.BUSY);
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"Exception in Busy: {e.Message}");
            }
        }

        [Authorize]
        public async Task Answer(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Answer");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Answer", callDatagram);
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SetCallStatus(callDatagram.CallId, receiverId, (int)CallProgress.RECEIVED);
                await ic.SetCallStatus(callDatagram.CallId, senderId, (int)CallProgress.RECEIVED);
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"Exception in Answer: {e.Message}");
            }
        }

        [Authorize]
        public async Task Decline(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Decline");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Decline", callDatagram);
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SetCallStatus(callDatagram.CallId, receiverId, (int)CallProgress.DECLINED);
                await ic.SetCallStatus(callDatagram.CallId, senderId, (int)CallProgress.DECLINED);
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"Exception in Decline: {e.Message}");
            }
        }

        [Authorize]
        public async Task Cancel(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "Cancel");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("Cancel", callDatagram);
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SetCallStatus(callDatagram.CallId, receiverId, (int)CallProgress.CANCELLED);
                await ic.SetCallStatus(callDatagram.CallId, senderId, (int)CallProgress.CANCELLED);
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"Exception in Cancel: {e.Message}");
            }
        }

        [Authorize]
        public async Task End(CallDatagram callDatagram)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var receiverId = callDatagram.UserId;
            _requestLogRepository.Add(senderId, "End");
            var callGroup = PeerToPeer(callDatagram.CallId, senderId, callDatagram.UserId);
            callDatagram.UserId = senderId;
            await Clients.OthersInGroup(callGroup).SendAsync("End", callDatagram);
            await Clients.Caller.SendAsync("Ended", callDatagram);
            try
            {
                InterCom ic = new InterCom(_clientFactory);
                await ic.SetCallStatus(callDatagram.CallId, receiverId, (int)CallProgress.ENDED);
                await ic.SetCallStatus(callDatagram.CallId, senderId, (int)CallProgress.ENDED);
            }
            catch (Exception e) {
                System.Console.WriteLine($"Exception in End: {e.Message}");
            }
        }

        [Authorize]
        public async Task Toggle(ToggleAV toggleAV)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var senderId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(senderId, "Toggle");
            toggleAV.UserId = senderId;
            var callGroup = CallGroup(toggleAV.CallId);
            await Clients.OthersInGroup(callGroup).SendAsync("Toggle", toggleAV);
        }
    }
}
