using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ChatModule.Models;
using ChatModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ChatModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LocationsController : Controller
    {
        private ILocationRepository _locationRepository;
        private IRequestLogRepository _requestLogRepository;
        private IConfiguration _config;

        public LocationsController(IRequestLogRepository requestLogRepository, ILocationRepository locationRepository, IConfiguration config)
        {
            _locationRepository = locationRepository;
            _requestLogRepository = requestLogRepository;
            _config = config;
        }

        /// <summary>
        /// Add method is used to submit a new location record 
        /// </summary>
        /// <param name="locationData"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONADD, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromBody] Location locationData)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_add");

            // Creating a new location record
            var location = _locationRepository.Add(locationData);

            // Returning the newly created record
            return Ok(location);
        }

        /// <summary>
        /// Bulk method is used to add multiple location records
        /// </summary>
        /// <param name="locationsData"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONADDBULK, SUPER")]
        [HttpPost("bulk")]
        public IActionResult Bulk([FromBody] List<Location> locationsData)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_bulk");

            // Adding multiple location records
            var locations = _locationRepository.Bulk(locationsData);

            // Returning all records
            return Ok(locations);
        }

        /// <summary>
        /// View method is used to get a record with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_view");
            // Getting location record with id
            var location = _locationRepository.View(id);

            // Returning location record
            return Ok(location);
        }

        /// <summary>
        /// List method is used to filter location records based on parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONSLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForListWithTime _query)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_list");

            // Getting location records based on given paramters
            var locations = _locationRepository.List(_query.startTime, _query.endTime, _query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Returning location records
            return Ok(locations);
        }

        /// <summary>
        /// Delete method is used to remove a location record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_delete");
            // Removing a location record
            var location = _locationRepository.Delete(id);

            // Returning deleted location record
            return Ok(location);
        }

        /// <summary>
        /// DeleteRange method is used to remove multiple location record of all user with a given time range
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONSDELETEBYTIME, SUPER")]
        [HttpDelete("deleterange/{startTime}/{endTime}")]
        public IActionResult DeleteRange(DateTime startTime, DateTime endTime)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_deleterange");
            // Removing location records based on start and end time
            var locations = _locationRepository.DeleteRange(startTime, endTime);

            // Returning removed records
            return Ok(locations);
        }

        /// <summary>
        /// DeleteRangeByUser method is used to remove multiple location records for a user by time ranage
        /// </summary>
        /// <param name="id"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCATIONSDELETEBYUSERANDTIME, SUPER")]
        [HttpDelete("deleterangebyuser/{id}/{startTime}/{endTime}")]
        public IActionResult DeleteRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            var claimsIdentity = this.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            _requestLogRepository.Add(userId, "location_deleterangebyuser");
            // Removing multiple loction records based on time range for a user
            var locations = _locationRepository.DeleteRangeByUser(id, startTime, endTime);

            // Returning removed records
            return Ok(locations);
        }
    }
}
