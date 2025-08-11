using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using KeysModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace KeysModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class KeysController : Controller
    {
        private IKeyRepository _keyRepository;
        private IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        public KeysController(IKeyRepository keyRepository, IConfiguration config, IHttpClientFactory clientFactory) {
            _keyRepository = keyRepository;
            _config = config;
            _clientFactory = clientFactory;

        }

        [Authorize(Roles = "INTERCOM, SUPER")]
        [HttpPost("")]
        public ActionResult Add([FromBody] int groupId)
        {
            var key = _keyRepository.Add(groupId);
            return Ok(key);
        }

        [Authorize(Roles = "INTERCOM, SUPER")]
        [HttpPost("groups")]
        public ActionResult Get([FromBody] int[] ids)
        {
            var keys = _keyRepository.Get(ids);
            return Ok(keys);
        }

    }
}
