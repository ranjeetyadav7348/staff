using System;
using System.Collections.Generic;
using System.Linq;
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
    public class LogsController : Controller
    {
        private IRequestLogRepository _requestLogRepository;
        private IConfiguration _config;

        public LogsController(IRequestLogRepository requestLogRepository, IConfiguration config)
        {
            _requestLogRepository = requestLogRepository;
            _config = config;

        }

        [HttpPost("add")]
        public IActionResult Add([FromForm] LogData logData)
        {
            var log = _requestLogRepository.Add(logData.UserId, logData.Route);
            return Ok(log);
        }


        [HttpPost("list")]
        public IActionResult List([FromForm] LogFilter logFilter)
        {
            var log = _requestLogRepository.List(logFilter.UserId, logFilter.Page, logFilter.PageSize);
            return Ok(log);
        }


        [HttpPost("total")]
        public IActionResult Total([FromForm] LogData logData)
        {
            var log = _requestLogRepository.Total(logData.UserId, logData.Route);
            return Ok(log);
        }
    }
}
