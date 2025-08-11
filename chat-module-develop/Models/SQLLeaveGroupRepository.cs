using System;
using System.Collections.Generic;
using System.Linq;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLLeaveGroupRepository : ILeaveGroupRepository
    {
        public AppDbContext context { get; }
        public SQLLeaveGroupRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a leave coversation request
        /// </summary>
        /// <param name="leaveGroupRequest"></param>
        /// <returns></returns>
        public LeaveGroup Add(LeaveGroup leaveGroupRequest)
        {
            var request = context.LeaveGroupRequests.Where( x => x.UserId == leaveGroupRequest.UserId && x.GroupId == leaveGroupRequest.GroupId && x.Status == (int)AppStatus.PENDING );
            if (request != null) {
                if (request.Count() > 0) {
                    return null;
                }
            }
            context.LeaveGroupRequests.Add(leaveGroupRequest);
            context.SaveChanges();
            return leaveGroupRequest;
        }


        /// <summary>
        ///  Delete method is used to remove a delete conversation request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public LeaveGroup Delete(int id)
        {
            var request = context.LeaveGroupRequests.Find(id);
            if (request == null) {
                return null;
            }
            context.LeaveGroupRequests.Remove(request);
            context.SaveChanges();
            return request;
        }


        /// <summary>
        /// List method is used to filter leave conversation requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<LeaveGroup> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            var requests = context.LeaveGroupRequests.Where(x => x.Id > 0);
            if (page <= 0)
            {
                page = 1;
            }
            if (pageSize <= 0)
            {
                pageSize = 20;
            }
            if (status > 0)
            {
                requests = requests.Where(x => x.Status == status);
            }
            else
            {
                requests = requests.Where(x => x.Status > -1);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "UserId")
                {
                    requests = requests.Where(x => x.UserId == Int32.Parse(searchString));
                }
                if (searchBy == "GroupId")
                {
                    requests = requests.Where(x => x.GroupId == Int32.Parse(searchString));
                }
            }

            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        requests = requests.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        requests = requests.OrderByDescending(x => x.UserId);
                        break;
                    case "Status":
                        requests = requests.OrderByDescending(x => x.Status);
                        break;
                    case "GroupId":
                        requests = requests.OrderByDescending(x => x.GroupId);
                        break;
                    case "CreatedOn":
                        requests = requests.OrderByDescending(x => x.CreatedOn);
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
                    case "UserId":
                        requests = requests.OrderBy(x => x.UserId);
                        break;
                    case "Status":
                        requests = requests.OrderBy(x => x.Status);
                        break;
                    case "GroupId":
                        requests = requests.OrderBy(x => x.GroupId);
                        break;
                    case "CreatedOn":
                        requests = requests.OrderBy(x => x.CreatedOn);
                        break;
                    default:
                        requests = requests.OrderBy(x => x.Id);
                        break;
                }
            }
            requests = requests.Skip((page - 1) * pageSize).Take(pageSize);
            return requests;
        }

        /// <summary>
        /// Update method is used to set the status of a leave conversation request
        /// </summary>
        /// <param name="leaveGroupRequest"></param>
        /// <returns></returns>
        public LeaveGroup Update(LeaveGroup leaveGroupRequest)
        {
            var request = context.LeaveGroupRequests.Find(leaveGroupRequest.Id);
            if (request == null)
            {
                return null;
            }
            if (request.Status != (int)AppStatus.PENDING) {
                return null;
            }
            request.Status = leaveGroupRequest.Status;
            context.LeaveGroupRequests.Attach(request);
            context.Entry(request).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return request;
        }

        /// <summary>
        /// View method is used to get a leave conversation request with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public LeaveGroup View(int id)
        {
            return context.LeaveGroupRequests.Find(id);
        }


        /// <summary>
        /// ViewByUser method is used to get leave conversations requests by a user id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public IEnumerable<LeaveGroup> ViewByUser(int userId)
        {
            var requests =  context.LeaveGroupRequests.Where(x => x.UserId == userId && x.Status == (int)AppStatus.PENDING);
            if (requests == null) {
                return null;
            }
            if (requests.Count() <= 0)
            {
                return null;
            }
            return requests;
        }


        /// <summary>
        /// ViewByUserInGroup method is used to get leave conversation request of user for a given convesation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public LeaveGroup ViewByUserInGroup(int userId, int groupId)
        {
            var requests = context.LeaveGroupRequests.Where(x => x.UserId == userId && x.GroupId == groupId && x.Status == (int)AppStatus.PENDING);
            if (requests == null)
            {
                return null;
            }
            if (requests.Count() <= 0)
            {
                return null;
            }
            return requests.First();
        }

        /// <summary>
        /// ViewByGroup method is used to get all leave requests of a particular conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<LeaveGroup> ViewByGroup(int groupId)
        {
            var requests = context.LeaveGroupRequests.Where(x => x.GroupId == groupId && x.Status == (int)AppStatus.PENDING);
            if (requests == null)
            {
                return null;
            }
            if (requests.Count() <= 0)
            {
                return null;
            }
            return requests;
        }
    }
}
