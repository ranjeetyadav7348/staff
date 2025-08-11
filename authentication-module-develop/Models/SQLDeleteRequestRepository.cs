using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public class SQLDeleteRequestRepository: IDeleteRequestRepository
    {
        AppDbContext context { get; set; }
        IUserRepository userRepository { get; set; }
        public SQLDeleteRequestRepository(AppDbContext _context, IUserRepository _userRepository)
        {
            context = _context;
            userRepository = _userRepository;
        }

        /// <summary>
        /// Add method is used to submit an account deletion request to the database
        /// </summary>
        /// <param name="deleteRequest"></param>
        /// <returns></returns>
        public DeleteRequest Add(DeleteRequest deleteRequest)
        {
            // Getting any previously submited request that has pending status
            var previous = context.DeleteRequests.Where(x => x.UserId == deleteRequest.UserId && x.Status == (int)AppStatus.PENDING);

            // Setting pending records to rejected state
            foreach (var record in previous)
            {
                record.Status = (int)AppStatus.REJECTED;
            }

            // Updating previous records in database
            context.DeleteRequests.UpdateRange(previous);

            // Setting new request status to pending 
            deleteRequest.Status = (int)AppStatus.PENDING;

            // Adding new request to database
            context.DeleteRequests.Add(deleteRequest);

            // Saving database state
            context.SaveChanges();

            // Returning the newly submited account deletion request
            return deleteRequest;
        }

        /// <summary>
        /// Delete method is used to remove a specific account deletion request record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeleteRequest Delete(int id)
        {
            // Getting an account deletion request with request ID
            var deleteRequest = context.DeleteRequests.Find(id);

            // Removing the record from database
            context.DeleteRequests.Remove(deleteRequest);

            // Saving the database state
            context.SaveChanges();

            // Returning the deleted record
            return deleteRequest;
        }

        /// <summary>
        /// AccpetRequest method is used to approve a pending account deletion request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public User AcceptRequest(int requestId)
        {
            // Getting an account deletion request based on its ID
            var deleteRequest = context.DeleteRequests.Find(requestId);

            // Checking if the request exists
            if (deleteRequest == null)
            {
                return null;
            }

            // Getting the user object of the account
            User user = context.Users.Find(deleteRequest.UserId);

            // Checking if the user exists
            if (user == null)
            {
                return null;
            }

            // Setting the status of user to deactivated
            user.Status = (int)AppStatus.DEACTIVATED;

            // Marking modification flags 
            context.Users.Attach(user);
            context.Entry(user).Property(x => x.Email).IsModified = true;
            context.Entry(user).Property(x => x.Contact).IsModified = true;

            // Setting account deletion request status
            deleteRequest.Status = (int)AppStatus.ACTIVE;

            // Marking modification flags
            context.DeleteRequests.Attach(deleteRequest);
            context.Entry(deleteRequest).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Filtering sensitive information
            user.SecurityAnswer = "";
            user.SecurityQuestion = "";
            user.PasswordHash = new byte[] { 0x20 };
            user.PasswordSalt = new byte[] { 0x20 };

            // Returning the deactivated user
            return user;
        }

        /// <summary>
        /// RejectRequest method is used to disapprove a pending account deletion request
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        public User RejectRequest(int changeId)
        {
            // Getting an account deletion request based on its ID
            var deleteRequest = context.DeleteRequests.Find(changeId);

            // Checking if the request exists
            if (deleteRequest == null)
            {
                return null;
            }

            // Getting the user object of the account
            User user = context.Users.Find(deleteRequest.UserId);

            // Checking if the user exists
            if (user == null)
            {
                return null;
            }

            // Setting account deletion request status
            deleteRequest.Status = (int)AppStatus.REJECTED;

            // Marking modification flags
            context.DeleteRequests.Attach(deleteRequest);
            context.Entry(deleteRequest).Property(c => c.Status).IsModified = true;

            // Saving database state
            context.SaveChanges();

            // Filtering sensitive information
            user.SecurityAnswer = "";
            user.SecurityQuestion = "";
            user.PasswordHash = new byte[] { 0x20 };
            user.PasswordSalt = new byte[] { 0x20 };

            // Returning the deactivated user
            return user;
        }

        /// <summary>
        /// List method is used to filter the account deletion requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<DeleteRequest> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING)
        {
            // Getting all account deletion requests
            var deleteRequests = context.DeleteRequests.Where(x => x.Id > 0);

            // Checking for default value of page
            if (page <= 0)
            {
                page = 1;
            }

            // Checking for default value of page size
            if (pageSize <= 0)
            {
                pageSize = 20;
            }

            // Filtering records based on given status
            if (status > 0)
            {
                deleteRequests = deleteRequests.Where(x => x.Status == status);
            }

            // Checking if a search string is given
            if (!string.IsNullOrEmpty(searchString))
            {
                // Searching based on given search criterion
                if (searchBy == "UserId")
                {
                    deleteRequests = deleteRequests.Where(x => x.UserId == Int32.Parse(searchString));
                }
                else if (searchBy == "Status")
                {
                    deleteRequests = deleteRequests.Where(x => x.Status == Int32.Parse(searchString));
                }

            }


            // Applying sort order based on sorting criterion
            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        deleteRequests = deleteRequests.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        deleteRequests = deleteRequests.OrderByDescending(x => x.UserId);
                        break;
                    case "CreatedOn":
                        deleteRequests = deleteRequests.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Status":
                        deleteRequests = deleteRequests.OrderByDescending(x => x.Status);
                        break;
                    default:
                        deleteRequests = deleteRequests.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        deleteRequests = deleteRequests.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        deleteRequests = deleteRequests.OrderBy(x => x.CreatedOn);
                        break;
                    case "Status":
                        deleteRequests = deleteRequests.OrderBy(x => x.Status);
                        break;
                    default:
                        deleteRequests = deleteRequests.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            deleteRequests = deleteRequests.Skip((page - 1) * pageSize).Take(pageSize);

            // Returning the filtered records
            return deleteRequests;
        }


        /// <summary>
        /// View method is used to get a specific record based on its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeleteRequest View(int id)
        {
            // Getting and returning an account deletion request record based on its ID
            return context.DeleteRequests.Find(id);
        }

        /// <summary>
        /// ViewByUserId method is used to get account deletion request of a user by user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public DeleteRequest ViewByUserId(int userId)
        {
            // Getting account deletion request of a given user
            var deleteRequests = context.DeleteRequests.Where(x => x.UserId == userId && x.Status == (int)AppStatus.PENDING);

            // Checking if there exist a record
            if (deleteRequests == null)
            {
                return null;
            }
            if (deleteRequests.Count() > 0)
            {
                // Returning the most recent record
                return deleteRequests.Last();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// DeactivateRequestsCountWithStatus is used for the accounting of account deactivation requests
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public int DeactivateRequestsCountWithStatus(int status)
        {
            // Filtering dactivate account requests based on status
            var deactivate = context.DeleteRequests.Where(x => x.Status == status);

            // Returning count of filtered records
            return deactivate.Count();
        }
    }
}
