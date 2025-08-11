using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLChangeRepository : IChangeRepository
    {
        AppDbContext context { get; set; }
        IUserRepository userRepository { get; set; }
        public SQLChangeRepository(AppDbContext _context, IUserRepository _userRepository)
        {
            context = _context;
            userRepository = _userRepository;
        }

        /// <summary>
        /// Add method is used to submit a account details change request
        /// </summary>
        /// <param name="change"></param>
        /// <returns></returns>
        public Change Add(Change change)
        {
            // Checking if a change request is already submitted or not
            var previous = context.Changes.Where(x => x.UserId == change.UserId && x.Status == (int)AppStatus.PENDING);
            if (previous.Count() > 0) {
                return null;
            }

            // Removing already submitted request
            context.Changes.UpdateRange(previous);

            // Updating status
            change.Status = (int)AppStatus.PENDING;

            // Adding the new change request
            context.Changes.Add(change);

            // Saving database state
            context.SaveChanges();

            // Returning newly created object
            return change;
        }


        /// <summary>
        /// CreatePasswordHash method is used to generate the password hash to return by reference
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordHash"></param>
        /// <param name="passwordSalt"></param>
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            // Generating password Salt and Hash
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }


        /// <summary>
        /// Delete method is used to remove an existing request from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Change Delete(int id)
        {
            // Getting the targeted object from the database
            var change = context.Changes.Find(id);

            // Remove object
            context.Changes.Remove(change);

            // Saving database state
            context.SaveChanges();

            // Returning deleted object
            return change;
        }

        /// <summary>
        /// AcceptChanges method is used to accept the changes requested by a user
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        public User AcceptChanges(int changeId) {
            // Getting the change request
            var change = context.Changes.Find(changeId);
            if (change == null) {
                return null;
            }

            // Checking if the sate is pending
            if (change.Status != (int)AppStatus.PENDING) {
                return null;
            }

            // Getting the user account
            User user = context.Users.Find(change.UserId);
            if (user == null) {
                return null;
            }

            // Updating requested changes
            user.Email = change.Email;
            //user.Email = change.Email;
            //user.Contact = change.Contact;
            user.Contact = change.Contact;
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Email).IsModified = true;
            context.Entry(user).Property(x => x.Contact).IsModified = true;
            change.Status = (int)AppStatus.ACTIVE;

            // Updating database record
            context.Changes.Attach(change);
            context.Entry(change).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Hiding secure details
            user.SecurityAnswer = "";
            user.SecurityQuestion = "";
            user.PasswordHash = new byte[] { 0x20 };
            user.PasswordSalt = new byte[] { 0x20 };

            // Returning updated user object
            return user;
        }

        /// <summary>
        /// RejectChanges method is used to reject a request submitted by a user
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        public Change RejectChanges(int changeId)
        {
            // Get the desired request
            var change = context.Changes.Find(changeId);
            if (change == null) {
                return null;
            }

            // Checking if its in pending state
            if (change.Status != (int)AppStatus.PENDING)
            {
                return null;
            }

            // Updating status of request
            change.Status = (int)AppStatus.REJECTED;

            // Updating database object
            context.Changes.Attach(change);
            context.Entry(change).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning updated request object
            return change;
        }

        /// <summary>
        /// List method is used filter account change requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Change> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int) AppStatus.PENDING)
        {
            // Getting all changes
            var changes = context.Changes.Where(x => x.Id > 0);

            // Checking for default page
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
                changes = changes.Where(x => x.Status == status);
            }

            // Checking for search string
            if (!string.IsNullOrEmpty(searchString))
            {
                // Checking search criteria
                if (searchBy == "Email")
                {
                    changes = changes.Where(x => x.Email.Contains(searchString));
                }
                else if (searchBy == "Contact")
                {
                    changes = changes.Where(x => x.Contact.Contains(searchString));
                }
                else if (searchBy == "Reason")
                {
                    changes = changes.Where(x => x.Reason.Contains(searchString));
                }

            }

            // Checking for sort orders
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        changes = changes.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        changes = changes.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Status":
                        changes = changes.OrderByDescending(x => x.Status);
                        break;
                    case "Email":
                        changes = changes.OrderByDescending(x => x.Email);
                        break;
                    case "Contact":
                        changes = changes.OrderByDescending(x => x.Contact);
                        break;
                    default:
                        changes = changes.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        changes = changes.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        changes = changes.OrderBy(x => x.CreatedOn);
                        break;
                    case "Status":
                        changes = changes.OrderBy(x => x.Status);
                        break;
                    case "Email":
                        changes = changes.OrderBy(x => x.Email);
                        break;
                    case "Contact":
                        changes = changes.OrderBy(x => x.Contact);
                        break;
                    default:
                        changes = changes.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying page and page size
            changes = changes.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning filtered requests
            return changes;
        }

        /// <summary>
        /// View method is used to view a specific account change request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Change View(int id)
        {
            // Finding and returning an account change request based on ID
            return context.Changes.Find(id);
        }

        /// <summary>
        /// ViewByUserId method is used to view account change request of a specific user by user ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Change ViewByUserId(int userId)
        {
            // Getting pending request based on user ID
            var changes = context.Changes.Where(x => x.UserId == userId && x.Status == (int)AppStatus.PENDING);

            // Checking if the request exists
            if (changes == null) {
                return null;
            }
            if (changes.Count() > 0)
            {
                // Return latest pending request
                return changes.First();
            }
            else {
                return null;
            }
        }

        /// <summary>
        /// StatusBasedRequests method is used for accounting to get requests based on status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int StatusBasedRequests(int status)
        {
            // Returning requests count based on a given status
            return context.Changes.Count(x => x.Status == status);
        }
    }
}
