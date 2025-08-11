using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLAdminContanctRepository: IAdminContactRepository
    {
        public AppDbContext context { get; }
        public SQLAdminContanctRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to add admin contact as defualt cotact for users
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public AdminContact Add(int UserId)
        {
            // Creating new contact object
            var newContact = new AdminContact()
            {
                Contact = UserId,
                CreatedOn = DateTime.Now,
                Status = (int)AppStatus.ACTIVE
            };

            // Adding contact to database
            context.AdminContacts.Add(newContact);

            // Saving database changes
            context.SaveChanges();

            // Returning newly created object
            return newContact;
        }

        /// <summary>
        /// Delete method is to delete admin contact from database
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public AdminContact Delete(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// List method is used to filter admin contacts based on parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<AdminContact> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 1)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// View method is used to get the latest contact added as admin contact
        /// </summary>
        /// <returns></returns>
        public AdminContact View()
        {
            // Getting admin contacts
            var contacts = context.AdminContacts;

            // Checking if contact exists
            if (contacts == null) {
                return null;
            }

            if (contacts.Count() <= 0) {
                return null;
            }

            // Getting latest contact
            return contacts.Last();
        }
    }
}
