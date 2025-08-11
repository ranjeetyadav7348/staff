using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LocationTrackingModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LocationTrackingModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : Controller
    {
        private ILocationRepository _locationRepository;
        private IConfiguration _config;

        public LocationController(ILocationRepository locationRepository, IConfiguration config)
        {
            _locationRepository = locationRepository;
            _config = config;
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] Location locationData)
        {
            var location = _locationRepository.Create(locationData);
            return Ok(location);
        }

        [HttpPost("bulk")]
        public IActionResult Bulk([FromBody] List<Location> locationsData)
        {
            var locations = _locationRepository.Bulk(locationsData);
            return Ok(locations);
        }

        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            var location = _locationRepository.Location(id);
            return Ok(location);
        }

        [HttpGet("list")]
        public IActionResult List()
        {
            var locations = _locationRepository.Locations();
            return Ok(locations);
        }

        [HttpGet("listbyuser/{id}")]
        public IActionResult ListByUser(int id)
        {
            var locations = _locationRepository.GetByUser(id);
            return Ok(locations);
        }

        [HttpGet("listrange/{startTime}/{endTime}")]
        public IActionResult ListRange(DateTime startTime, DateTime endTime)
        {
            var locations = _locationRepository.GetRange(startTime, endTime);
            return Ok(locations);
        }

        [HttpGet("listrangebyuser/{id}/{startTime}/{endTime}")]
        public IActionResult ListRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            var locations = _locationRepository.GetRangeByUser(id, startTime, endTime);
            return Ok(locations);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var location = _locationRepository.Delete(id);
            return Ok(location);
        }

        [HttpDelete("deleterange/{startTime}/{endTime}")]
        public IActionResult DeleteRange(DateTime startTime, DateTime endTime)
        {
            var locations = _locationRepository.DeleteRange(startTime, endTime);
            return Ok(locations);
        }

        [HttpDelete("deleterangebyuser/{id}/{startTime}/{endTime}")]
        public IActionResult DeleteRangeByUser(int id, DateTime startTime, DateTime endTime)
        {
            var locations = _locationRepository.DeleteRangeByUser(id, startTime, endTime);
            return Ok(locations);
        }
    }
}
