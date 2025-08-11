using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    public class ChatsController : Controller
    {
        private IMemberRepository _memberRepository;
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IMyMessageRepository _myMessageRepository;
        private IDeletedMessageRepository _deletedMessageRepository;
        private IRequestLogRepository _requestLogRepository;
        private IConfiguration _config;
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatsController(IRequestLogRepository requestLogRepository, IHubContext<ChatHub> hubContext, IMyMessageRepository myMessageRepository, IDeletedMessageRepository deletedMessageRepository, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository, IConfiguration config)
        {
            _memberRepository = memberRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _myMessageRepository = myMessageRepository;
            _deletedMessageRepository = deletedMessageRepository;
            _config = config;
            _hubContext = hubContext;
            _requestLogRepository = requestLogRepository;
        }

        /// <summary>
        /// ListByGroup method is used to get all messages of a conversation that are greater then a given message id
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="lastMessageId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATLISTBYGROUP, SUPER")]
        [HttpGet("list_chat/{groupId}/{lastMessageId}")]
        public IActionResult ListByGroup(int groupId, int lastMessageId)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "list_chat");
            // Getting messages of a conversation greater than a given message Id
            var chats = _chatRepository.GetByGroup(groupId, lastMessageId);

            // Checking if messages are available
            if (chats == null) {
                return NotFound();
            }

            // Retuning messages
            return Ok(chats);
        }

        /// <summary>
        /// GetMessages method is used to filter messages based on given parameters
        /// </summary>
        /// <param name="messageFilter"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATPAGINATE, SUPER")]
        [HttpPost("messages")]
        public IActionResult GetMessages([FromForm] MessageFilter messageFilter)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "messages");
            // Getting messages based on give filter parameters
            var messages = _chatRepository.GetMessages(messageFilter.UserId, messageFilter.GroupId, messageFilter.Page, messageFilter.PageSize, messageFilter.order);

            // Checking if messages exist
            if (messages == null)
            {
                return BadRequest();
            }

            // Returning messages
            return Ok(messages);
        }

        /// <summary>
        /// ListByUserInGroup method is used to get messages of current user in a conversation greater than a given message Id
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="lastMessageId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATLISTMEBYGROUP, SUPER")]
        [HttpGet("me/{groupId}/{lastMessageId}")]
        public IActionResult ListByUserInGroup(int groupId, int lastMessageId)
        {   // Getting userId from the token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "message");
            // Getting messages of a conversation greater than the given id
            var chats = _chatRepository.GetByGroup(groupId, lastMessageId);

            // Checking if messages exist
            if (chats == null)
            {
                return NotFound();
            }

            // Getting messages that a user has marked as delted in the conversation
            var deletedMessages = _deletedMessageRepository.ListByUserInGroup(userId, groupId);

            // Checking if deleted messages exist
            if (deletedMessages == null)
            {
                return Ok(chats);
            }

            // Preparing a row for deleted messages Ids
            int[] Ids = new int[deletedMessages.Count()];
            int count = 0;

            // Adding delted messages Ids to the array
            foreach (var deletedMessage in deletedMessages)
            {
                Ids[count] = deletedMessage.MessageId;
                count++;
            }

            // Preparing filtered array of messages
            var filtered = new List<Chat>();

            // Excluding delted messages from the filtered messages array
            foreach (var chat in chats) {
                if (!Ids.Contains(chat.Id)) {
                    filtered.Add(chat);
                }
            }

            // Returning filtered messages
            return Ok(filtered);
        }

        /// <summary>
        /// LatestMessages method is used to fetch all messages of a user in all conversations based on last seen
        /// </summary>
        /// <param name="lastMessageId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATBYLATEST, SUPER")]
        [HttpGet("latest/{lastMessageId}")]
        public IActionResult LatestMessages(int lastMessageId)
        {
            // Checking if input is valid
            if (lastMessageId.GetType() != typeof(int)) {
                return BadRequest(ErrorBuilder.Build("Please provide a valid integer input."));
            }
            if (lastMessageId < 0) {
                return BadRequest(ErrorBuilder.Build("Please provide latest message id."));
            }

            // Getting userId from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_latest");
            // Preparing list of conversation objects
            List<GroupData> groupData = new List<GroupData>();

            // Getting conversations in which current user is participating
            var members = _memberRepository.GetByUser(userId);

            // Preparing list of recent messages
            List<Chat> latestChats = new List<Chat>();
            foreach(var member in members){
                // Getting recent messages
                var chats = _chatRepository.GetByGroup(member.GroupId, lastMessageId);
                if (chats != null) {
                    if (chats.Count() > 0) {
                        foreach (var chat in chats)
                        {
                            // Adding list of messages in list of conversations
                            latestChats.Add(chat);
                        }
                    }
                }
            }

            // Checking if any conversations are returned
            if (latestChats.Count() > 0)
            {
                // Sorting conversations based on Id
                latestChats.Sort((x,y) => x.Id.CompareTo(y.Id));

                // Returning list of conversations
                return Ok(latestChats);
            }
            else {
                return NotFound();
            }
        }

        /// <summary>
        /// SoftDeleteAsync method is used to soft delete a message from database
        /// </summary>
        /// <param name="deleteMessageData"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATDELETEFORALL, SUPER")]
        [HttpPost("soft_delete")]
        public async Task<IActionResult> SoftDeleteAsync([FromForm] DeleteMessageData deleteMessageData)
        {
            // Getting userId from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_soft_delete");
            // Getting members of a conversation by conversation Id
            var members = _memberRepository.GetByGroup(deleteMessageData.GroupId);

            // Preparing singleton array of deleted message Id
            int[] messageIds = new int[1];
            messageIds[0] = deleteMessageData.MessageId;

            // Iterating through messages for all members of the conversation
            foreach (var member in members) {
                if (member.UserId == userId)
                {
                    // Marking message as hidden for current user
                    _myMessageRepository.Update(messageIds, member.UserId, (int)AppStatus.HIDDEN);
                }
                else
                {
                    // Marking message as deleted for other users
                    _myMessageRepository.Update(messageIds, member.UserId, (int)AppStatus.DELETED);
                }
            }

            // Sending message deleted notification to all participants
            await _hubContext.Clients.Group("group" + deleteMessageData.GroupId).SendAsync("DeletedMessage", new { messageId = deleteMessageData.MessageId, groupId = deleteMessageData.GroupId, userId = userId });

            // Returning the delted message object
            return Ok(deleteMessageData);
        }

        /// <summary>
        /// BulkSoftDelete method is used to soft delete multiple messages from database
        /// </summary>
        /// <param name="bulkSoftDelete"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATDELETEBULK, SUPER")]
        [HttpPost("bulk_soft_delete")]
        public IActionResult BulkSoftDelete([FromForm] BulkSoftDelete bulkSoftDelete)
        {
            // Getting user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_bulk_soft_delete");

            // Preparing list of message Ids to be deleted
            var messageIds = new List<int>();
            try
            {
                // Casting string of messages Ids to List of integers
                messageIds = JsonConvert.DeserializeObject<List<int>>(bulkSoftDelete.MessagesList);
            }
            catch (Exception e)
            {
                return BadRequest("Given messages data is not correct.");
            }

            // Updating status of messages
            var updatedMessages = _myMessageRepository.Update(messageIds.ToArray(), userId, (int)AppStatus.HIDDEN);

            // Returning updated messages with status
            return Ok(updatedMessages);
        }

        /// <summary>
        /// SoftDeleteAll method is used to soft delete all messages of a conversation for a user
        /// </summary>
        /// <param name="GroupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATDELETEALL, SUPER")]
        [HttpPost("soft_delete_all")]
        public IActionResult SoftDeleteAll([FromForm] int GroupId)
        {
            // Gettng user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_soft_delete_all");

            // Getting all messages of a conversation
            var messages = _chatRepository.GetByGroup(GroupId, 0);

            // Preparing a list of message Ids
            List<int> messageIds = new List<int>();
            foreach (var message in messages)
            {
                messageIds.Add(message.Id);
            }

            // Updating status of all messages
            var updatedMessages = _myMessageRepository.Update(messageIds.ToArray(), userId, (int)AppStatus.HIDDEN);

            // Retuning list of updated messages
            return Ok(updatedMessages);
        }

        /// <summary>
        /// Delete method is used to parmanenetly delte a message
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATDELETEPERMANENT, SUPER")]
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            // Getting user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_delete");

            // Deleting message if it belongs to user
            var chats = _chatRepository.Delete(id, userId);

            // Checking if message is delted
            if (chats == null)
            {
                return NotFound();
            }

            // Returning delted message
            return Ok(chats);
        }

        /// <summary>
        /// SoftDelete method is used to softdelete any message of a user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHATSOFTDELETEANY, SUPER")]
        [HttpDelete("soft_delete/{id}")]
        public IActionResult SoftDelete(int id)
        {
            // Getting user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "chat_soft_delete_id");

            // Soft deleting a given message
            var chats = _chatRepository.SoftDelete(id, userId);

            // Checking if a message was delted
            if (chats == null)
            {
                return NotFound();
            }

            // Returning deleted message
            return Ok(chats);
        }


        [Authorize(Roles = "USERMEDIA, SUPER")]
        [HttpPost("media")]
        public IActionResult GetUserMedia([FromForm] MessageFilter messageFilter)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "media");
            // Getting user media based on give filter parameters
            var userMedia = _chatRepository.GetUserMedia(messageFilter.UserId, messageFilter.GroupId, messageFilter.Page, messageFilter.PageSize);

            // Checking if media exist
            if (userMedia == null)
            {
                return BadRequest();
            }

            // Returning media with pagination
            return Ok(userMedia);
        }


        [Authorize(Roles = "SEARCHMESSAGES, SUPER")]
        [HttpPost("search")]
        public IActionResult SearchMessages([FromForm] SearchMessage searchMessage)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "media");
            // Getting user media based on give filter parameters
            var userMessages = _chatRepository.SearchMessages(searchMessage.UserId, searchMessage.GroupId, searchMessage.searchQuery, searchMessage.Page, searchMessage.PageSize);

            // Checking if media exist
            if (userMessages == null)
            {
                return BadRequest();
            }

            // Returning media with pagination
            return Ok(userMessages);
        }
    }
}
