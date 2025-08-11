using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AccountingModule.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET api/values
        [HttpGet("list")]
        public ActionResult<IEnumerable<string>> Get()
        {
            return new string[] { "Aleem", "Kaleem", "Waqas", "Shaheryar", "Ali Kirmani" };
        }

        // GET api/values/5
        [HttpGet("view/{id}")]
        public ActionResult<string> Get(int id)
        {
            return "value";
        }

        // POST api/values
        [HttpPost("add")]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/values/5
        [HttpPut("update/{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/values/5
        [HttpDelete("delete/{id}")]
        public void Delete(int id)
        {
        }
    }
}
