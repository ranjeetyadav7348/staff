using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ChatModule.Hubs;
using ChatModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SeenController : Controller
    {
        private IMemberRepository _memberRepository;
        private IRequestLogRepository _requestLogRepository;
        private ISeenMessgeRepository _seenMessageRepository;
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IConnectionRepository _connectionRepository;
        private ILeaveGroupRepository _leaveGroupRepository;
        private IMessageTrackerRepository _messageTrackerRepository;
        private readonly IHttpClientFactory _clientFactory;
        private IConfiguration _config;
        private readonly IHubContext<ChatHub> _hubContext;

        public SeenController(IMessageTrackerRepository messageTrackerRepository, IRequestLogRepository requestLogRepository, ISeenMessgeRepository seenMessageRepository, ILeaveGroupRepository leaveGroupRepository, IConnectionRepository connectionRepository, IHubContext<ChatHub> hubContext, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository, IConfiguration config, IHttpClientFactory clientFactory)
        {

            _memberRepository = memberRepository;
            _seenMessageRepository = seenMessageRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _config = config;
            _clientFactory = clientFactory;
            _hubContext = hubContext;
            _leaveGroupRepository = leaveGroupRepository;
            _connectionRepository = connectionRepository;
            _requestLogRepository = requestLogRepository;
            _messageTrackerRepository = messageTrackerRepository;
        }

        /// <summary>
        /// Add method is used to create a record if a user has received a message
        /// </summary>
        /// <param name="seenMessage"></param>
        /// <returns></returns>
        [Authorize(Roles = "SEENADD, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromForm]SeenMessage seenMessage)
        {
            // Adding a record to database for a seen message
            seenMessage = _seenMessageRepository.Add(seenMessage);

            // Returning the record
            return Ok(seenMessage);
        }

        /// <summary>
        /// Seen method is used to mark messages of a conversation as seen messages
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "SEENMARK, SUPER")]
        [HttpGet("seen/{groupId}")]
        public IActionResult Seen(int groupId)
        {
            // Marking messages of a conversation as seen
            var readMessage = _seenMessageRepository.ReadMessage(groupId);

            // Returning object
            return Ok(readMessage);
        }

        /// <summary>
        /// List method is used to list all seen messages records
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "SEENLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List()
        {
            // Getting all seen messages records
            var seenMessages = _seenMessageRepository.List();

            // Retruning all records
            return Ok(seenMessages);
        }

        /// <summary>
        /// ListByGroup method is used to list seen messages of members of a group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [Authorize(Roles = "SEENBYGROUP, SUPER")]
        [HttpGet("list/{groupId}")]
        public IActionResult ListByGroup(int groupId)
        {
            // Getting seen messages of all members of a group
            var seenMessages = _seenMessageRepository.ListByGroup(groupId);
            return Ok(seenMessages);
        }



        /// <summary>
        /// ListByGroup method is used to list seen messages of members of a group
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "SEENBYGROUP, SUPER")]
        [HttpGet("received/{userId}")]
        public IActionResult ViewReceived(int userId)
        {
            // Getting seen messages of all members of a group
            var messageTracker = _messageTrackerRepository.View(userId);
            return Ok(messageTracker);
        }

    }
}
