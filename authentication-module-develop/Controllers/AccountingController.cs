using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models;
using AuthenticationModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AccountingController : Controller
    {
        private IUserRepository _userRepository;
        private IPermissionRepository _permissionRepository;
        private IAssignedPermissionRepository _assignedPermissionRepository;
        private IRemovedPermissionRepository _removedPermissionRepository;
        private IForgottenPasswordRequestRepository _forgottenPasswordRequestRepository;
        private IRoleRepository _roleRepository;
        private IQuestionRepository _questionRepository;
        private IChangeRepository _changeRepository;
        private IIPHistoryRepository _iPHistoryRepository;
        private IDeviceIdentificationRepository _deviceIdentificationRepository;
        private IDeleteRequestRepository _deleteRequestRepository;
        private IReactivateRepository _reactivateRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IStringLocalizer<UsersController> _localizer;

        public AccountingController(
            IDeviceIdentificationRepository deviceIdentificationRepository,
            IIPHistoryRepository iPHistoryRepository,
            IHttpClientFactory clientFactory,
            IStringLocalizer<UsersController> localizer,
            IForgottenPasswordRequestRepository forgottenPasswordRequestRepository,
            IUserRepository userRepository,
            IAssignedPermissionRepository assignedPermissionRepository,
            IRemovedPermissionRepository removedPermissionRepository,
            IDeleteRequestRepository deleteRequestRepository,
            IReactivateRepository reactivateRepository,
            IRoleRepository roleRepository,
            IPermissionRepository permissionRepository,
            IQuestionRepository questionRepository,
            IChangeRepository changeRepository,
            IConfiguration config)
        {
            _userRepository = userRepository;
            _deviceIdentificationRepository = deviceIdentificationRepository;
            _iPHistoryRepository = iPHistoryRepository;
            _permissionRepository = permissionRepository;
            _forgottenPasswordRequestRepository = forgottenPasswordRequestRepository;
            _assignedPermissionRepository = assignedPermissionRepository;
            _removedPermissionRepository = removedPermissionRepository;
            _roleRepository = roleRepository;
            _questionRepository = questionRepository;
            _changeRepository = changeRepository;
            _deleteRequestRepository = deleteRequestRepository;
            _reactivateRepository = reactivateRepository;
            _config = config;
            _localizer = localizer;
            _clientFactory = clientFactory;
        }

        [Authorize(Roles = "ACCOUNTINGUSER, SUPER")]
        [HttpGet("users/status")]
        public ActionResult Status()
        {
            var accounting = new {
                Pending = _userRepository.UserCountWithStatusAndRole((int) AppStatus.PENDING),
                Rejected = _userRepository.UserCountWithStatusAndRole((int) AppStatus.REJECTED),
                Active = _userRepository.UserCountWithStatusAndRole((int) AppStatus.ACTIVE),
                Banned = _userRepository.UserCountWithStatusAndRole((int) AppStatus.BANNED),
                Deleted = _userRepository.UserCountWithStatusAndRole((int) AppStatus.DELETED),
                Deactivated = _userRepository.UserCountWithStatusAndRole((int) AppStatus.DEACTIVATED)
            };
            return Ok(accounting);   
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("users/roles")]
        public ActionResult Roles()
        {
            var roles = _roleRepository.List();
            List<KeyValuePair<string, int>> roleBased = new List<KeyValuePair<string, int>>();
            foreach (var role in roles)
            {
                roleBased.Add(new KeyValuePair<string, int>(role.Title.ToLower(), _userRepository.RoleBasedCount(role.Title)));
            }
            return Ok(roleBased);
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("forgotten_password")]
        public ActionResult ForgottenPassword()
        {
            var accounting = new
            {
                Pending = _forgottenPasswordRequestRepository.ForgottenRequestsCountWithStatus((int)AppStatus.PENDING),
                Rejected = _forgottenPasswordRequestRepository.ForgottenRequestsCountWithStatus((int)AppStatus.REJECTED),
                Approved = _forgottenPasswordRequestRepository.ForgottenRequestsCountWithStatus((int)AppStatus.ACTIVE)
            };
            return Ok(accounting);
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("deactive")]
        public ActionResult Deactivate()
        {
            var accounting = new
            {
                Pending = _deleteRequestRepository.DeactivateRequestsCountWithStatus((int)AppStatus.PENDING),
                Rejected = _deleteRequestRepository.DeactivateRequestsCountWithStatus((int)AppStatus.REJECTED),
                Approved = _deleteRequestRepository.DeactivateRequestsCountWithStatus((int)AppStatus.ACTIVE)
            };
            return Ok(accounting);
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("reactivate")]
        public ActionResult Reactivate()
        {
            var accounting = new
            {
                Pending = _reactivateRepository.ReactivateRequestsCountWithStatus((int)AppStatus.PENDING),
                Rejected = _reactivateRepository.ReactivateRequestsCountWithStatus((int)AppStatus.REJECTED),
                Approved = _reactivateRepository.ReactivateRequestsCountWithStatus((int)AppStatus.ACTIVE)
            };
            return Ok(accounting);
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("questions")]
        public ActionResult Questions()
        {
            var accounting = new
            {
                Pending = _questionRepository.StatusBasedQuestions((int)AppStatus.PENDING),
                Rejected = _questionRepository.StatusBasedQuestions((int)AppStatus.REJECTED),
                Active = _questionRepository.StatusBasedQuestions((int)AppStatus.ACTIVE),
                Deleted = _questionRepository.StatusBasedQuestions((int)AppStatus.DELETED)
            };
            return Ok(accounting);
        }

        [Authorize(Roles = "SUPER")]
        [HttpGet("change_request")]
        public ActionResult ChangeRequests()
        {
            var accounting = new
            {
                Pending = _changeRepository.StatusBasedRequests((int)AppStatus.PENDING),
                Rejected = _changeRepository.StatusBasedRequests((int)AppStatus.REJECTED),
                Active = _changeRepository.StatusBasedRequests((int)AppStatus.ACTIVE),
                Deleted = _changeRepository.StatusBasedRequests((int)AppStatus.DELETED)
            };
            return Ok(accounting);
        }
    }
}

/*
 *

Remove existing photo on profile

 *
 */