using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    public class ContactsController : Controller
    {
        private IUserRepository _userRepository;
        private IContactRepository _contactRepository;
        private IAdminContactRepository _adminContactRepository;
        private IConfiguration _config;
        private readonly IStringLocalizer<ContactsController> _localizer;

        /// <summary>
        /// ContactsController constructor to inject the dependencies
        /// </summary>
        /// <param name="adminContactRepository"></param>
        /// <param name="localizer"></param>
        /// <param name="userRepository"></param>
        /// <param name="contactRepository"></param>
        /// <param name="config"></param>
        public ContactsController(IAdminContactRepository adminContactRepository, IStringLocalizer<ContactsController> localizer, IUserRepository userRepository, IContactRepository contactRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _adminContactRepository = adminContactRepository;
            _config = config;
            _localizer = localizer;
        }

        /// <summary>
        /// Add method is used to assign a new contact to a give user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="contactId"></param>
        /// <returns>A contact object is returned</returns>
        [Authorize(Roles = "CONTACTADD, SUPER")]
        [HttpPost("add")]
        public IActionResult Add([FromForm] int userId, int contactId) {

            // Getting user object
            var user = _userRepository.GetUser(userId);
            if (user == null) {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.OWNER_NOT_FOUND].Value));
            }

            // Getting user as contact object
            var contactUser = _userRepository.GetUser(contactId);
            if (contactUser == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.CONTACT_NOT_FOUND].Value));
            }

            // Creating a contact object with user and contact IDs
            var contact = new Contact() { UserId = userId, ContactId = contactId };

            // Adding contact object to the system
            contact = _contactRepository.Add(contact);
            if (contact == null) {
                return BadRequest("Contact already exists");
            }

            // Returning the object
            return Ok(contact);
        }

        /// <summary>
        /// AddBulk method is used to assign multiple contacts to a given user
        /// </summary>
        /// <param name="bulkAdd"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTBULKADD, SUPER")]
        [HttpPost("add_bulk")]
        public IActionResult AddBulk([FromBody] BulkContacts bulkAdd)
        {
            // Getting user object
            var user = _userRepository.GetUser(bulkAdd.UserId);
            if (user == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.OWNER_NOT_FOUND].Value));
            }

            // Preparig contacts list
            var contactList = new List<Contact>();
            foreach (var contactId in bulkAdd.Contacts) {
                // Getting users as contacts one by one
                var contactUser = _userRepository.GetUser(contactId);
                if (contactUser == null)
                {
                    continue;
                }

                // Creating contact objects by providing user and contact IDs
                var contact = new Contact() { UserId = bulkAdd.UserId, ContactId = contactId };
                contactList.Add(contact);
            }

            // Assigning contacts in bulk
            var bulkContacts = _contactRepository.AddBulk(contactList.ToArray());

            if (bulkContacts.Count() == 0)
            {
                return BadRequest("Already in contacts list");
            }

            // Returning the array of contacts
            return Ok(bulkContacts);
        }

        /// <summary>
        /// List method is used to filter contacts based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForList _query)
        {
            // Filter for contacts 
            var contacts = _contactRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);
            List<Object> list = new List<Object>();

            // Filtering contacts one by one
            foreach (Contact contact in contacts) {
                var tempData = new { Id = contact.Id,  User = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.UserId)), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.ContactId)), Status = contact.Status, CreatedOn = contact.CreatedOn };
                if (tempData.Contact == null)
                {
                    continue;
                }
                list.Add(tempData);
            }

            // Returing the list of contacts
            return Ok(list);
        }


        /// <summary>
        /// MyContacts is a method to return contacts of a given user with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTME, SUPER")]
        [HttpGet("my_contacts/{id}")]
        public IActionResult MyContacts(string id)
        {
            // Getting the default contact
            var defaultContact = _adminContactRepository.View();

            // Filtering the contacts based on user ID with active status
            var contacts = _contactRepository.List(1, 100000, id, "UserId", "", "", (int)AppStatus.ACTIVE);

            // Preparing list for contacts
            List<Object> list = new List<Object>();
            var alreadyExists = false;

            // Going through filtered contacts one by one
            foreach (Contact contact in contacts) {
                // Checking for the duplication of admin contact
                if (contact.ContactId == defaultContact.Contact) {
                    alreadyExists = true;
                }

                // Filtering the sensitive details from user accounts
                var tempData = new { Id = contact.Id,  User = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.UserId)), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.ContactId)), Status = contact.Status, CreatedOn = contact.CreatedOn };
                if (tempData.Contact == null) {
                    continue;
                }

                // Adding valid contacts to the list
                list.Add(tempData);
            }

            // Finalizing the list
            if (!alreadyExists && Int32.Parse(id) != defaultContact.Contact) {
                var tempData = new { Id = 0, User = FilterFieldsBeforeReturn(_userRepository.GetUser(Int32.Parse(id))), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(defaultContact.Contact)), Status = (int) AppStatus.ACTIVE, CreatedOn = defaultContact.CreatedOn };
                if (tempData.Contact != null)
                {
                    list.Add(tempData);
                }
            }

            // Returning the list of contacts
            return Ok(list);
        }

        /// <summary>
        /// View is used to get a specific contact with ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            // Checking if contact exists
            var contact = _contactRepository.View(id);
            if (contact == null) {
                return NotFound(ErrorBuilder.Build(_localizer[Values.CONTACT_NOT_FOUND].Value));
            }

            // Filtering the sensitive information
            var tempData = new { Id = contact.Id, User = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.UserId)), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.ContactId)), Status = contact.Status, CreatedOn = contact.CreatedOn };
            if (tempData.Contact == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.CONTACT_NOT_FOUND].Value));
            }

            // Retrning the contact
            return Ok(tempData);
        }


        /// <summary>
        /// Delete method is to remove a contact from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            // Deleting the object based on id
            var contact = _contactRepository.Delete(id);
            if (contact == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.CONTACT_NOT_FOUND].Value));
            }

            // Filtering sensitive user details
            var tempData = new { Id = contact.Id, User = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.UserId)), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.ContactId)), Status = contact.Status, CreatedOn = contact.CreatedOn };

            // Returning the object
            return Ok(tempData);
        }

        /// <summary>
        /// Update methos is used to update a given contact
        /// </summary>
        /// <param name="id"></param>
        /// <param name="contactId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTUPDATE, SUPER")]
        [HttpPut("update/{id}")]
        public IActionResult Update(int id, [FromForm] int contactId)
        {
            
            var contact = _contactRepository.View(id);
            if (contact == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer[Values.CONTACT_NOT_FOUND].Value));
            }
            var tempData = new { Id = contact.Id, User = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.UserId)), Contact = FilterFieldsBeforeReturn(_userRepository.GetUser(contact.ContactId)), Status = contact.Status, CreatedOn = contact.CreatedOn };
            return Ok(tempData);
        }

        /// <summary>
        /// SetDefault is used to set a contact as default contact for a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTSETDEFAULT, SUPER")]
        [HttpPost("default")]
        public IActionResult SetDefault(int UserId)
        {
            // Geting the user object
            var user = _userRepository.GetUser(UserId);
            if (user == null)
            {
                return BadRequest(ErrorBuilder.Build(_localizer[Values.OWNER_NOT_FOUND].Value));
            }

            // Assigning it as a Admin Contact
            var contact = _adminContactRepository.Add(UserId);
            if (contact == null) {
                return BadRequest(ErrorBuilder.Build("Default contact was not processed. Try again."));
            }

            // Returning the contact object
            return Ok(contact);
        }

        /// <summary>
        /// GetDefault is used to get default contact for user
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CONTACTGETDEFAULT, SUPER")]
        [HttpGet("default")]
        public IActionResult GetDefault()
        {
            // Get admin contact set for default
            var contact = _adminContactRepository.View();
            if (contact == null)
            {
                return BadRequest(ErrorBuilder.Build("Default contact does not exist. Add set a default contact first."));
            }

            // Returning contact
            return Ok(contact);
        }

        /// <summary>
        /// This method is used to filter the sensitive user details
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private User FilterFieldsBeforeReturn(User user)
        {
            if(user != null){
                user.PasswordHash = new byte[] { 0x20 };
                user.PasswordSalt = new byte[] { 0x20 };
                user.EncryptedKey = "";
                user.SecurityAnswer = "";
            }
            return user;
        }

    }
}
