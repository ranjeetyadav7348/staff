using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CallsModule.Helpers;
using CallsModule.Models;
using CallsModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CallsModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CallsController : Controller
    {
        private ICallRepository _callRepository;
        private IAttendeeRepository _attendeeRepository;
        //private IDataProtector _protector;
        public CallsController(
            ICallRepository callRepository,
            IAttendeeRepository attendeeRepository
            //IDataProtectionProvider provider
            ) {
            _callRepository = callRepository;
            _attendeeRepository = attendeeRepository;
            //_protector = provider.CreateProtector("Contoso.CallsController.v1");
        }

        /// <summary>
        /// Add method is used to create a call record along with attendees
        /// </summary>
        /// <param name="createCall"></param>
        /// <returns></returns>
        [Authorize(Roles = "CALLCREATE, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromForm] CreateCall createCall)
        {
            // Checks if the object is valid. Returns bad request if invalid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Getting attendees of the call
            var attendeeIds = JsonConvert.DeserializeObject<List<int>>(createCall.Attendees);

            


            // Preparing list of attendee records
            List<Attendee> attendees = new List<Attendee>();

            // Checking if caller is inside the list or not
            if (!attendeeIds.Contains(userId))
            {
                // Adding caller to the attendees list
                attendeeIds.Add(userId);
            }

            var isGroupCall = false;

            if (attendeeIds.Count() > 2)
            {
                isGroupCall = true;
            }

            var callTime = DateTime.Now;
            // Creating a call record
            Call call = new Call() {
                DialedBy = userId,
                DialedAt = callTime,
                CallType = createCall.CallType,
                IsGroupCall = isGroupCall,
                GroupId = createCall.GroupId,
                Status = (int)AppStatus.ACTIVE,
            };

            call = _callRepository.Add(call);

            if (call == null) {
                return BadRequest(ErrorBuilder.Build(""));
            }

            // Attendees Count
            var attendeesCount = 0;

            // Iterating through the list of attendees
            foreach (var attendeeId in attendeeIds) {
                bool isCaller = false;
                if (attendeeId == userId) {
                    isCaller = true;
                }
                // Creating temporary attendee object
                Attendee tempAttendee = new Attendee()
                {
                    CallId = call.Id,
                    UserId = attendeeId,
                    StartedAt = callTime,
                    IsCaller = isCaller,
                    CallType = createCall.CallType,
                    IsSilent = false,
                    CallProgress = (int)CallProgress.MISSED,
                    Status = (int) AppStatus.ACTIVE
                };

                attendeesCount++;
                tempAttendee = _attendeeRepository.Add(tempAttendee);
                attendees.Add(tempAttendee);
            }

            // Preparing CallData Object
            CallData callData = new CallData()
            {
                Id = call.Id,
                DialedBy = call.DialedBy,
                DialedAt = call.DialedAt,
                CallType = call.CallType,
                IsGroupCall = call.IsGroupCall,
                GroupId = call.GroupId,
                Status = call.Status,
                AddedNow = attendeesCount,
                Attendees = attendees.ToArray()
            };

            // Returning record
            return Ok(callData);
        }

        [Authorize(Roles = "CALLINVITE, SUPER")]
        [HttpPost("invite")]
        public IActionResult Invite([FromForm] InviteCall inviteCall)
        {
            // Checks if the object is valid. Returns bad request if invalid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            List<int> attendeeIds;
            // Getting attendees of the call
            try
            {
                attendeeIds = JsonConvert.DeserializeObject<List<int>>(inviteCall.Attendess);
            }
            catch (Exception e) {
                return BadRequest("Format of Attendees key is not correct");
            }

            // Getting previous attendees of call
            var allAttendees = _attendeeRepository.GetByCall(inviteCall.CallId);

            if (allAttendees == null)
            {
                return NotFound();
            }

            // Preparing list of attendee records
            List<Attendee> attendees = allAttendees.ToList();

            // Checking if caller is inside the list or not
            if (!attendeeIds.Contains(userId))
            {
                // Adding caller to the attendees list
                attendeeIds.Add(userId);
            }

            // Get call object based on id
            var call = _callRepository.View(inviteCall.CallId);

            // Checking if call exists
            if (call == null)
            {
                return NotFound();
            }


            // Attendees Count
            var attendeesCount = 0;

            var callTime = DateTime.Now;
            // Iterating through the list of attendees
            foreach (var attendeeId in attendeeIds)
            {
                // Checking if person is already in call or not
                bool isAlreadyInCall = false;
                foreach (var attendee in attendees) {
                    if (attendee.UserId == attendeeId) {
                        isAlreadyInCall = true;
                        break;
                    }
                }

                // Skipping if person is already in call
                if (isAlreadyInCall) {
                    continue;
                }

                // Checking if the person is caller or not
                bool isCaller = false;
                if (attendeeId == userId)
                {
                    isCaller = true;
                }
                // Creating temporary attendee object
                Attendee tempAttendee = new Attendee()
                {
                    CallId = call.Id,
                    UserId = attendeeId,
                    StartedAt = callTime,
                    IsCaller = isCaller,
                    CallType = call.CallType,
                    IsSilent = false,
                    CallProgress = 0,
                    Status = (int)AppStatus.ACTIVE
                };

                attendeesCount++;
                // Adding attendee to database
                tempAttendee = _attendeeRepository.Add(tempAttendee);

                // Adding new attendee to the list of attendees
                attendees.Add(tempAttendee);
            }


            // Preparing CallData Object
            CallData callData = new CallData()
            {
                Id = call.Id,
                DialedBy = call.DialedBy,
                DialedAt = call.DialedAt,
                CallType = call.CallType,
                IsGroupCall = attendees.Count() > 2 ? true : false,
                GroupId = call.GroupId,
                Status = call.Status,
                AddedNow = attendeesCount,
                Attendees = attendees.ToArray()
            };

            call.IsGroupCall = attendees.Count() > 2 ? true : false;

            
            _callRepository.Update(call);


            // Returning record
            return Ok(callData);
        }

        [Authorize(Roles = "CALLSILENT, SUPER")]
        [HttpPost("silent")]
        public IActionResult Silent([FromForm] int callId)
        {
            // Checks if the object is valid. Returns bad request if invalid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            

            // Getting previous attendees of call
            var allAttendees = _attendeeRepository.GetByCall(callId);

            if (allAttendees == null)
            {
                return NotFound();
            }

            // Preparing list of attendee records
            List<Attendee> attendees = allAttendees.ToList();


            // Get call object based on id
            var call = _callRepository.View(callId);

            // Checking if call exists
            if (call == null)
            {
                return NotFound();
            }


            // Attendees Count
            var attendeesCount = 0;

            var callTime = DateTime.Now;

            // Checking if person is already in call or not
            bool isAlreadyInCall = false;
            foreach (var attendee in attendees)
            {
                if (attendee.UserId == userId)
                {
                    isAlreadyInCall = true;
                    break;
                }
            }

            // Skipping if person is already in call
            if (isAlreadyInCall)
            {
                return BadRequest("You are already in the call.");
            }
            // Creating temporary attendee object
            Attendee tempAttendee = new Attendee()
            {
                CallId = call.Id,
                UserId = userId,
                StartedAt = callTime,
                IsCaller = false,
                CallType = call.CallType,
                IsSilent = true,
                CallProgress = 0,
                Status = (int)AppStatus.ACTIVE
            };

            attendeesCount++;
            // Adding attendee to database
            tempAttendee = _attendeeRepository.Add(tempAttendee);

            // Adding new attendee to the list of attendees
            attendees.Add(tempAttendee);

            // Preparing CallData Object
            CallData callData = new CallData()
            {
                Id = call.Id,
                DialedBy = call.DialedBy,
                DialedAt = call.DialedAt,
                CallType = call.CallType,
                IsGroupCall = attendees.Count() > 2 ? true : false,
                GroupId = call.GroupId,
                Status = call.Status,
                AddedNow = attendeesCount,
                Attendees = attendees.ToArray()
            };

            // Returning record
            return Ok(callData);
        }

        [Authorize(Roles = "CALLVIEW, SUPER")]
        [HttpGet("view/{callId}")]
        public IActionResult View(int callId){
            // Get call object based on id
            var call = _callRepository.View(callId);

            // Checking if call exists
            if (call == null)
            {
                return NotFound();
            }

            var attendees = _attendeeRepository.GetByCall(call.Id);

            if (attendees == null) {
                return NotFound();
            }


            CallData callData = new CallData()
            {
                Id = call.Id,
                DialedBy = call.DialedBy,
                DialedAt = call.DialedAt,
                CallType = call.CallType,
                IsGroupCall = call.IsGroupCall,
                GroupId = call.GroupId,
                Status = call.Status,
                Attendees = attendees
            };

            // Returning record
            return Ok(callData);
        }

        [Authorize(Roles = "CALLHISTORY, SUPER")]
        [HttpGet("call_history")]
        public IActionResult CallHistory()
        {
            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            List<CallData> history = new List<CallData>();
            var myCalls = _attendeeRepository.GetByUser(userId);
            if (myCalls != null)
            {
                foreach (Attendee attendee in myCalls)
                {
                    // Get call object based on id
                    var call = _callRepository.View(attendee.CallId);

                    // Checking if call exists
                    if (call == null)
                    {
                        continue;
                    }

                    var attendees = _attendeeRepository.GetByCall(call.Id);

                    if (attendees == null)
                    {
                        continue;
                    }


                    CallData callData = new CallData()
                    {
                        Id = call.Id,
                        DialedBy = call.DialedBy,
                        DialedAt = call.DialedAt,
                        CallType = call.CallType,
                        IsGroupCall = call.IsGroupCall,
                        GroupId = call.GroupId,
                        Status = call.Status,
                        Attendees = attendees
                    };
                    history.Add(callData);
                }
            }
            // Returning record
            return Ok(history);
        }

        [Authorize(Roles = "CALLPROGRESS, SUPER")]
        [HttpPost("call_progress")]
        public IActionResult UpdateProgress([FromForm] ProgressStatus progressStatus)
        {
            var attendee = _attendeeRepository.Progress(progressStatus.AttendeeId, progressStatus.Status);

            if (attendee == null) {
                return NotFound();
            }
            return Ok(attendee);
        }

        [Authorize(Roles = "INTERCOM, SUPER")]
        [HttpPost("set_internal_status")]
        public IActionResult IntercomUpdateProgress([FromBody] IntercomData intercomData)
        {
            var attendee = _attendeeRepository.IntercomProgress(intercomData.CallId, intercomData.UserId, intercomData.Status);

            if (attendee == null)
            {
                return NotFound();
            }
            return Ok(attendee);
        }

        [Authorize(Roles = "CALLDELETE, SUPER")]
        [HttpDelete("delete_before")]
        public IActionResult DeleteBefore([FromForm] int callId)
        {
            var calls = _callRepository.DeleteBefore(callId);
            var attendees = _attendeeRepository.DeleteBeforeCallId(callId);
            return Ok(new { calls = calls.ToArray(), attendees = attendees.ToArray()});
        }

        [Authorize(Roles = "CALLDELETERANGE, SUPER")]
        [HttpDelete("soft_delete_all")]
        public IActionResult SoftDeleteAll()
        {
            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var attendees = _attendeeRepository.SoftDeleteAll(userId);
            return Ok(attendees);
        }

        [Authorize(Roles = "CALLSOFTDELETEBULK, SUPER")]
        [HttpPost("soft_delete_bulk")]
        public IActionResult SoftDeleteRange([FromForm] string callIds)
        {
            // Getting caller Id
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var callIdsInt = JsonConvert.DeserializeObject<List<int>>(callIds);
            var attendees = _attendeeRepository.SoftDeleteRange(callIdsInt.ToArray(), userId);
            return Ok(attendees);
        }

        [Authorize(Roles = "CALLACCOUNTING, SUPER")]
        [HttpPost("accounting")]
        public IActionResult Accounting()
        {
            var accounting = new
            {
                Audio = _callRepository.CallCounter((int)CallType.AUDIO, -1),
                Video = _callRepository.CallCounter((int)CallType.VIDEO, -1),
                One_One = _callRepository.CallCounter(-1, 1),
                Group = _callRepository.CallCounter(-1, 2),
            };

            return Ok(accounting);
        }
    }
}
