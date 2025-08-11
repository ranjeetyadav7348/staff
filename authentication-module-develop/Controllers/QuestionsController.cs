using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models;
using AuthenticationModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AuthenticationModule.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : Controller
    {
        private IQuestionRepository _questionRepository;
        private IConfiguration _config;

        public QuestionsController(IQuestionRepository questionRepository, IConfiguration config)
        {
            _questionRepository = questionRepository;
            _config = config;
        }

        /// <summary>
        /// List is used to filter the existing question based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns>Array of questions</returns>
        [AllowAnonymous]
        [HttpGet("list")]
        public ActionResult List([FromQuery] QueryForList _query)
        {
            // Filering questions based on the given parameters
            var questions = _questionRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.OrderBy, _query.SortOrder, _query.Status);

            // Returning the filtered questions list
            return Ok(questions);
        }


        /// <summary>
        /// Get is used to see all active questions
        /// </summary>
        /// <returns>Array of questions</returns>
        [AllowAnonymous]
        [HttpGet("")]
        public ActionResult Get()
        {
            // Getting active questions
            var questions = _questionRepository.Get();

            // Returning active questions
            return Ok(questions);
        }

        /// <summary>
        /// View is used to view a specific questions
        /// </summary>
        /// <param name="id"></param>
        /// <returns>the specific question</returns>
        [Authorize(Roles = "QUESTIONVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public ActionResult<string> View(int id)
        {
            return Ok(_questionRepository.View(id));
        }


        /// <summary>
        /// Add is used to submit a new questin to the system
        /// </summary>
        /// <param name="question"></param>
        /// <returns>the submitted questions</returns>
        [Authorize(Roles = "QUESTIONADD, SUPER")]
        [HttpPost("add")]
        public ActionResult Add([FromBody] Question question)
        {
            // Adding the question to the system
            question = _questionRepository.Add(question);

            // Checking if the question was added or not
            if (question == null) {
                return BadRequest("Similar question already exists.");
            }

            // Returning the object
            return Ok(question);
        }


        /// <summary>
        /// Approve is used to approve a question to be available for the users
        /// </summary>
        /// <param name="id"></param>
        /// <returns>the approved question</returns>
        [Authorize(Roles = "QUESTIONAPPROVE, SUPER")]
        [HttpPost("approve")]
        public ActionResult Approve([FromForm] int id)
        {
            // Accepting the question with the given ID
            var question = _questionRepository.Update(id, (int) AppStatus.ACTIVE);

            // Checking if the request was successfull.
            if (question == null) {
                return BadRequest("Please try again. Make sure given question id is correct.");
            }

            // Returning the object
            return Ok(question);
        }

        /// <summary>
        /// Reject is used to reject a new question
        /// </summary>
        /// <param name="id"></param>
        /// <returns>the rejected questins</returns>
        [Authorize(Roles = "QUESTIONREJECT, SUPER")]
        [HttpPost("reject")]
        public ActionResult Reject([FromForm] int id)

        {
            // Rejecting the question with the given ID
            var question = _questionRepository.Update(id, (int)AppStatus.REJECTED);

            // Checking if the request was successfull.
            if (question == null)
            {
                return BadRequest("Please try again. Make sure given question id is correct.");
            }

            // Returning the object
            return Ok(question);
        }


        /// <summary>
        /// Delete is used to delete a given question from the system
        /// </summary>
        /// <param name="id"></param>
        /// <returns>The deleted question</returns>
        [Authorize(Roles = "QUESTIONDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public ActionResult Delete(int id)
        {
            // Deleting the question with the given ID
            var question  = _questionRepository.Delete(id);

            // Checking if the request was successfull
            if(question == null){
                return NotFound();
            }

            // Returning the object
            return Ok(question);
        }
    }
}
