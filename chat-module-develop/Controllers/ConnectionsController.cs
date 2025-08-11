using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ChatModule.Models;
using ChatModule.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ConnectionsController : Controller
    {
        private IMemberRepository _memberRepository;
        private IGroupRepository _groupRepository;
        private IChatRepository _chatRepository;
        private IConnectionRepository _connectionRepository;
        private IRequestLogRepository _requestLogRepository;
        private IConfiguration _config;

        public ConnectionsController(IRequestLogRepository requestLogRepository, IConnectionRepository connectionRepository, IChatRepository chatRepository, IMemberRepository memberRepository, IGroupRepository groupRepository, IConfiguration config)
        {
            _memberRepository = memberRepository;
            _groupRepository = groupRepository;
            _chatRepository = chatRepository;
            _connectionRepository = connectionRepository;
            _requestLogRepository = requestLogRepository;
            _config = config;
        }

        /// <summary>
        /// List method is used to filter connections to hub based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONNECTIONSLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForList _query)
        {

            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "connection_list");

            // Getting all connections based on given parameters
            var connections = _connectionRepository.GetConnections(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Checking if connections are returned
            if (connections.Count() <= 0 )
            {
                return NotFound();
            }

            // Returning filtered connections
            return Ok(connections);
        }

        /// <summary>
        /// View method is used to get the connection of a given user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONNECTIONBYUSER, SUPER")]
        [HttpGet("view/{userId}")]
        public IActionResult View(int userId)
        {

            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId1 = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId1, "connection_view");

            // Getting connection based on userId
            var connection = _connectionRepository.GetConnection(userId);

            // Checking if connection record exists
            if (connection == null)
            {
                return NotFound();
            }

            // Returning connection record
            return Ok(connection);
        }

        /// <summary>
        /// Delete method is used to delete a connection record from database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONNECTIONDELETEBYUSER, SUPER")]
        [HttpDelete("delete/{userId}")]
        public IActionResult Delete(int userId)
        {
            // Getting user Id from token
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var activeUser = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(activeUser, "connection_delete");

            // Getting connection of a given userIs
            var connection = _connectionRepository.DeleteByUser(userId);

            // Checking if connection was deleted
            if (connection == null)
            {
                return NotFound();
            }

            // Returning deleted connection
            return Ok(connection);
        }
    }
}
