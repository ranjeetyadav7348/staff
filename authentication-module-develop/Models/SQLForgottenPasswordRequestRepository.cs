using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLForgottenPasswordRequestRepository : IForgottenPasswordRequestRepository
    {
        public AppDbContext context { get; }
        public SQLForgottenPasswordRequestRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Accept method is used to approve forgotten password requests
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest Accept(int id, string token)
        {
            // Finding the request based on request ID
            var password = context.ForgottenPasswordRequests.Find(id);

            // Checking if the request exists
            if (password == null) {
                return null;
            }

            // Setting status of the request to active
            password.Status = (int)AppStatus.ACTIVE;

            // Setting the temporary token
            password.Token = token;
            password.CreatedAt = DateTime.Now;
            // Updating the object in database
            context.ForgottenPasswordRequests.Attach(password);
            context.Entry(password).Property(x => x.Status).IsModified = true;
            context.Entry(password).Property(x => x.CreatedAt).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning the updated object
            return password;
        }

        /// <summary>
        /// Add method is used to submit a forgotten password request
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest Add(string username)
        {
            // Preparing forgotten password request object
            ForgottenPasswordRequest password = new ForgottenPasswordRequest() { Username = username, Status = (int)AppStatus.PENDING, CreatedAt = DateTime.Now };

            // Adding record to database
            context.ForgottenPasswordRequests.Add(password);

            // Saving database state
            context.SaveChanges();

            // Returning the newly created object
            return password;
        }


        /// <summary>
        /// Delete method is used to remove an existing record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest Delete(int id)
        {
            // Getting a specific record from database
            var password = context.ForgottenPasswordRequests.Find(id);

            // Checking if the record exists
            if (password == null)
            {
                return null;
            }

            // Changing and updating modified record
            password.Status = (int)AppStatus.DELETED;
            //New key to differentiate
            context.ForgottenPasswordRequests.Attach(password);
            context.Entry(password).Property(x => x.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Returning the deleted record
            return password;
        }

        /// <summary>
        /// Reject method is used to disapprove a forgotten password request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest Reject(int id)
        {
            // Getting the request based on request ID
            var password = context.ForgottenPasswordRequests.Find(id);

            // Checking if the request exists
            if (password == null)
            {
                return null;
            }

            // Updating the record
            password.Status = (int)AppStatus.REJECTED;
            context.ForgottenPasswordRequests.Attach(password);
            context.Entry(password).Property(x => x.Status).IsModified = true;

            // Saving the database state
            context.SaveChanges();

            // Returning the rejected record
            return password;
        }


        /// <summary>
        /// View method is used to get a speicfic record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest View(int id)
        {
            // Getting and returning a specific record based on its ID
            return context.ForgottenPasswordRequests.Find(id);
        }

        /// <summary>
        /// ViewByUserName method is used to get the most recent forgotten password request of a given user
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public ForgottenPasswordRequest ViewByUsername(string username)
        {
            // Getting all forgotten password request of a user
            var records = context.ForgottenPasswordRequests.Where(x => x.Username == username && x.Status != (int) AppStatus.DELETED);

            // Checking if a record exists
            if (records == null) {
                return null;
            }
            if (records.Count() <= 0) {
                return null;
            }

            // Returning the most recent record
            return records.Last();

        }


        /// <summary>
        /// List method is used to filter records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<ForgottenPasswordRequest> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 1)
        {

            // Getting all records
            var requests = context.ForgottenPasswordRequests.Where(x => x.Id > 0);

            // Checking default value of the page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking default value of page size
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Getting records based on the given status
            if (status > 0)
            {
                requests = requests.Where(x => x.Status == status);
            }
            else
            {
                requests = requests.Where(x => x.Status > -1);
            }

            // Checking if query string is given
            if (!string.IsNullOrEmpty(searchString))
            {
                // Searching string query based on search criterion
                if (searchBy == "Username")
                {
                    requests = requests.Where(x => x.Username == searchString);
                }
            }


            // Applying sort order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        requests = requests.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedAt":
                        requests = requests.OrderByDescending(x => x.CreatedAt);
                        break;
                    case "Status":
                        requests = requests.OrderByDescending(x => x.Status);
                        break;
                    case "Username":
                        requests = requests.OrderByDescending(x => x.Username);
                        break;
                    default:
                        requests = requests.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        requests = requests.OrderBy(x => x.Id);
                        break;
                    case "CreatedAt":
                        requests = requests.OrderBy(x => x.CreatedAt);
                        break;
                    case "Status":
                        requests = requests.OrderBy(x => x.Status);
                        break;
                    case "Username":
                        requests = requests.OrderBy(x => x.Username);
                        break;
                    default:
                        requests = requests.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            requests = requests.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning the filtered records
            return requests;
        }

        /// <summary>
        /// ForgottenRequestsCountWithStatus is used for the accounting of forgotten password requests
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int ForgottenRequestsCountWithStatus(int status)
        {
            // Filtering forgotten password requests based on status
            var requests = context.ForgottenPasswordRequests.Where(x => x.Status == status);

            // Returning count based on filtered rows
            return requests.Count();
        }
    }
}
