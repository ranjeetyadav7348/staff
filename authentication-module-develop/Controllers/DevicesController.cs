using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models;
using AuthenticationModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Primitives;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : Controller
    {
        private IDeviceIdentificationRepository _deviceIdentificationRepository;
        private IIPHistoryRepository _iPHistoryRepository;
        private IHttpContextAccessor _accessor;
        private IConfiguration _config;
        private readonly IStringLocalizer<DevicesController> _localizer;

        public DevicesController(IStringLocalizer<DevicesController> localizer, IIPHistoryRepository iPHistoryRepository, IDeviceIdentificationRepository deviceIdentificationRepository, IConfiguration config, IHttpContextAccessor accessor)
        {
            _iPHistoryRepository = iPHistoryRepository;
            _deviceIdentificationRepository = deviceIdentificationRepository;
            _accessor = accessor;
            _config = config;
            _localizer = localizer;
        }

        /// <summary>
        /// AddDevice method is used to add a record of device information into the system
        /// </summary>
        /// <param name="addDevice"></param>
        /// <returns></returns>
        [Authorize(Roles = "DEVICEADD, SUPER")]
        [HttpPost("device/add")]
        public IActionResult AddDevice([FromForm] AddDevice addDevice)
        {
            // Getting user id from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Preparing object for device identification record
            var deviceIdentification = new DeviceIdentification() { IMEI = addDevice.IMEI, IMSI = addDevice.IMSI, MANUFACTURER = addDevice.MANUFACTURER, MODEL = addDevice.MODEL,  NETWORK = addDevice.NETWORK};
            deviceIdentification.UserId = userId;
            if (String.IsNullOrEmpty(deviceIdentification.IMEI) && String.IsNullOrEmpty(deviceIdentification.IMSI) && String.IsNullOrEmpty(deviceIdentification.MANUFACTURER) && String.IsNullOrEmpty(deviceIdentification.MODEL) && String.IsNullOrEmpty(deviceIdentification.NETWORK)) {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.VALID_IDENTIFIER_REQUIRED]));
            }
            deviceIdentification.CreatedAt = DateTime.Now;
            deviceIdentification.Status = (int) AppStatus.ACTIVE;

            // Adding record into database
            deviceIdentification = _deviceIdentificationRepository.Add(deviceIdentification);

            // Returning the added record
            return Ok(deviceIdentification);
        }


        /// <summary>
        /// IPAdd method is used to register the IP address assigned to device
        /// </summary>
        /// <param name="addIP"></param>
        /// <returns></returns>
        [Authorize(Roles = "IPADD, SUPER")]
        [HttpPost("ip/add")]
        public IActionResult AddIP([FromForm] AddIP addIP)
        {    
            // Getting user ID from token
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Preparing IP history object
            var iPHistory = new IPHistory() { IPAddress = addIP.IPAddress, PublicIPAddress = addIP.PublicIPAddress };
            iPHistory.UserId = userId;
            iPHistory.CreatedAt = DateTime.Now;
            iPHistory.Status = (int)AppStatus.ACTIVE;
            //iPHistory.PublicIPAddress = publicIp;

            // Adding IP history object to the database
            iPHistory = _iPHistoryRepository.Add(iPHistory);

            // Returning IP history record
            return Ok(iPHistory);
        }

        /// <summary>
        /// ListDevices method filters the device records based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "DEVICELIST, SUPER")]
        [HttpGet("device/list")]
        public IActionResult ListDevices([FromQuery] QueryForList _query)
        {
            // Getting filtered device records
            var devices = _deviceIdentificationRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Checking if records exist
            if (devices == null) {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            if (devices.Count() <= 0)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the filtered records
            return Ok(devices);
        }

        /// <summary>
        /// ListIPs method fiters the IP records based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "IPLIST, SUPER")]
        [HttpGet("ip/list")]
        public IActionResult ListIPs([FromQuery] QueryForList _query)
        {
            // Filtered IPs
            var ips = _iPHistoryRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // Checking if records exist
            if (ips == null)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            if (ips.Count() <= 0)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning IP records
            return Ok(ips);
        }


        // ViewDevice method is used to view a specific record based on ID
        [Authorize(Roles = "DEVICEVIEW, SUPER")]
        [HttpGet("device/{id}")]
        public IActionResult ViewDevice(int id)
        {
            // Getting a device record based on ID
            var device = _deviceIdentificationRepository.View(id);

            // Checking if record exists
            if (device == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the record
            return Ok(device);
        }

        /// <summary>
        /// ViewIP method is used to view a specific record based on ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "IPVIEW, SUPER")]
        [HttpGet("ip/{id}")]
        public IActionResult ViewIP(int id)
        {
            // Getting IP record based on ID
            var ip = _iPHistoryRepository.View(id);

            // Checking if the record exists
            if (ip == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the record
            return Ok(ip);
        }

        /// <summary>
        /// ViewDeviceByUser method is used to get records with user ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "DEVICEUSERVIEW, SUPER")]
        [HttpGet("device/user/{userId}")]
        public IActionResult ViewDeviceByUser(int userId)
        {
            // Getting records based on user ID
            var devices = _deviceIdentificationRepository.ViewByUser(userId);

            // Checking if records exist
            if (devices == null)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the records
            return Ok(devices);
        }


        /// <summary>
        /// ViewIPByUser method is used to get records with user ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "IPUSERVIEW, SUPER")]
        [HttpGet("ip/user/{userId}")]
        public IActionResult ViewIPByUser(int userId)
        {
            // Getting records based on user ID
            var ips = _iPHistoryRepository.ViewByUser(userId);

            // Checking if the records exist
            if (ips == null)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the records
            return Ok(ips);
        }

        /// <summary>
        /// DeleteDevice method is used to delete a device records based on ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "DEVICEDELETE, SUPER")]
        [HttpDelete("device/{id}")]
        public IActionResult DeleteDevice(int id)
        {
            // Deleting a record based in ID
            var device = _deviceIdentificationRepository.Delete(id);

            // Checking if record actually existed
            if (device == null)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the record
            return Ok(device);
        }

        /// <summary>
        /// DeleteIP method is used to delete a record based on ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "IPDELETE, SUPER")]
        [HttpDelete("ip/{id}")]
        public IActionResult DeleteIP(int id)
        {
            // Deleting record based on ID
            var ip = _iPHistoryRepository.Delete(id);


            // Checking if the record existed
            if (ip == null)
            {
                NotFound(ErrorBuilder.Build(_localizer[Values.RECORD_NOT_FOUND]));
            }

            // Returning the record
            return Ok(ip);
        }
    }
}
