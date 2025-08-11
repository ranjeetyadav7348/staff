using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationModule.Models
{
    public class SQLContactRepository : IContactRepository
    {
        public AppDbContext context { get; }
        public SQLContactRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to assign a new contact to a user
        /// </summary>
        /// <param name="contact"></param>
        /// <returns></returns>
        public Contact Add(Contact contact)
        {
            // Checking if a contact already exists or not
            var exists = context.Contacts.Any(x => x.UserId == contact.UserId && x.ContactId == contact.ContactId);
            if (exists) {
                return null;
            }

            // Preparing contact object
            contact.Status = (int)AppStatus.ACTIVE;
            contact.CreatedOn = DateTime.Now;

            // Adding contact to database
            context.Contacts.Add(contact);

            // Saving database state
            context.SaveChanges();

            // Returning new contact
            return contact;
        }

        /// <summary>
        /// AddBulk method is used to assign multiple contacts to a user
        /// </summary>
        /// <param name="contacts"></param>
        /// <returns></returns>
        public IEnumerable<Contact> AddBulk(Contact[] contacts)
        {
            // Preparing list of contact objects to be added
            List<Contact> tempContacts = new List<Contact>();
            foreach (Contact contact in contacts) {

                // Checking if a contact already exists
                var existingContact = context.Contacts.Where(x => x.UserId == contact.UserId && x.ContactId == contact.ContactId);

                // Assigning the metadata
                if (existingContact.Count() == 0)
                {
                    contact.Status = (int)AppStatus.ACTIVE;
                    contact.CreatedOn = DateTime.Now;

                    // Managing the list
                    tempContacts.Add(contact);
                }
            }

            // Adding multiple contact objects in database
            context.Contacts.AddRange(tempContacts);

            // Saving database state
            context.SaveChanges();

            // Returning list of added contacts
            return (IEnumerable<Contact>)tempContacts;
        }

        /// <summary>
        /// Delete method is used to remove an assigned contact from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Contact Delete(int id)
        {
            // Getting the required contact
            var contact = context.Contacts.Find(id);

            // Checking if contact exists
            if (contact == null) {
                return null;
            }

            // Removing contact from database
            context.Remove(contact);

            // Saving database state
            context.SaveChanges();

            // Returning deleted contact
            return contact;
        }

        /// <summary>
        /// List method is used to filter assigned contacts based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Contact> List(int page, int pageSize, string searchString, string searchBy, string orderBy, string sortOrder, int status)
        {
            // Getting all contacts
            var contacts = context.Contacts.Where(x => x.Id > 0);

            // Checking for default value of page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking for default page size
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Checking for default status
            if (status > 0)
            {
                contacts = contacts.Where(x => x.Status == status);
            }
            else
            {
                contacts = contacts.Where(x => x.Status > -1);
            }

            // Checking if search query is present
            if (!string.IsNullOrEmpty(searchString))
            {
                // Conditions of searching criterion
                if (searchBy == "UserId")
                {
                    contacts = contacts.Where(x => x.UserId == Int32.Parse(searchString));
                }
                else if (searchBy == "ContactId")
                {
                    contacts = contacts.Where(x => x.ContactId == Int32.Parse(searchString));
                }
            }

            // Conditions for sort order
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        contacts = contacts.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        contacts = contacts.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Status":
                        contacts = contacts.OrderByDescending(x => x.Status);
                        break;
                    case "ContactId":
                        contacts = contacts.OrderByDescending(x => x.ContactId);
                        break;
                    case "UserId":
                        contacts = contacts.OrderByDescending(x => x.UserId);
                        break;
                    default:
                        contacts = contacts.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        contacts = contacts.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        contacts = contacts.OrderBy(x => x.CreatedOn);
                        break;
                    case "Status":
                        contacts = contacts.OrderBy(x => x.Status);
                        break;
                    case "ContactId":
                        contacts = contacts.OrderBy(x => x.ContactId);
                        break;
                    case "UserId":
                        contacts = contacts.OrderBy(x => x.UserId);
                        break;
                    default:
                        contacts = contacts.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            contacts = contacts.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning filtered contacts
            return contacts;
        }

        // Updating an existing contact
        public Contact Update(Contact contact)
        {
            // Getting the contact with ID
            var existingContact = context.Contacts.Find(contact.Id);

            // Checking if contact exists
            if (existingContact == null)
            {
                return null;
            }

            // Preparing the chagnes
            existingContact.ContactId = contact.ContactId;
            context.Contacts.Attach(existingContact);

            // Marking the keys to be altered
            context.Entry(existingContact).Property(x => x.ContactId).IsModified = true;
            context.Entry(existingContact).Property(x => x.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated contact
            return existingContact;
        }

        /// <summary>
        /// View method is used to view a specific contact based on a given record ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Contact View(int id)
        {
            // Finding and returning a contact based on id
            return context.Contacts.Find(id);
        }
    }
}
