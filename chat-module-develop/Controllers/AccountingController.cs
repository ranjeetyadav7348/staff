using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatModule.Helpers;
using ChatModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AccountingController : Controller
    {
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IActivityRepository _activityRepository;
        private IMemberRepository _memberRepository;

        public AccountingController(IActivityRepository activityRepository, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository)
        {
            _memberRepository = memberRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _activityRepository = activityRepository;
        }

        [Authorize(Roles = "GROUPSACCOUNTING, SUPER")]
        [HttpGet("groups")]
        public IActionResult GroupConversations()
        {
            var accounting = new {
                Single = _groupRepository.GroupsCountWithStatus(-1, (int)Conversation.ONE_TO_ONE),
                Group = _groupRepository.GroupsCountWithStatus(-1, (int)Conversation.ONE_TO_MANY),
                Active = _groupRepository.GroupsCountWithStatus((int)AppStatus.ACTIVE, -1),
                Deleted = _groupRepository.GroupsCountWithStatus((int)AppStatus.DELETED, -1),
            };

            return Ok(accounting);
        }

        [Authorize(Roles = "MESSAGESACCOUNTING, SUPER")]
        [HttpGet("messages")]
        public IActionResult Messages()
        {
            var accounting = new
            {
                Active = _chatRepository.MessageCountWihtStatus((int)AppStatus.ACTIVE, -1, -1),
                Deleted = _chatRepository.MessageCountWihtStatus((int)AppStatus.DELETED, -1, -1),
                Text = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.TEXT),
                Image = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.IMAGE),
                File = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.PDF),
                Audio = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.AUDIO),
                Video = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.VIDEO),
                Location = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.LOCATION),
                ScreenShot = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.SCREEN_SHOT),
                Contact = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.LOCATION),
                JoinedGroup = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.JOINED_GROUP),
                LeftGroup = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.LEFT_GROUP),
                Shared = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.SHARED),
                MissedVideoCall = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.MISSED_VIDEO_CALL),
                MissedAudioCall = _chatRepository.MessageCountWihtStatus(-1, -1, (int)MessageTypes.MISSED_AUDIO_CALL),
            };

            return Ok(accounting);
        }

        [Authorize(Roles = "ACTIVITYACCOUNTING, SUPER")]
        [HttpGet("users")]
        public IActionResult Activity()
        {
            var offline = 0;
            var online = 1;
            var accounting = new
            {
                Online = _activityRepository.UsersWithStatus(online),
                Offline = _activityRepository.UsersWithStatus(offline),
            };

            return Ok(accounting);
        }
    }
}
