using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AccountingModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {

        public AccountController() { }
            
        // GET: api/values
        [HttpGet("list")]
        public IEnumerable<string> All()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/values/5
        [HttpGet("view/{id}")]
        public string View(int id)
        {
            return "value";
        }

        // POST api/values
        [HttpPost("add")]
        public void Add([FromBody]string value)
        {

        }

        // PUT api/values/5
        [HttpPut("update/{id}")]
        public void Update(int id, [FromBody]string value)
        {
        }

        // DELETE api/values/5
        [HttpDelete("delete/{id}")]
        public void Delete(int id)
        {
        }
    }
}
