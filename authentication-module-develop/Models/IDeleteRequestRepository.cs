using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IDeleteRequestRepository
    {
        /// <summary>
        /// This method filters account deletion requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<DeleteRequest> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING);

        /// <summary>
        /// This method is used to subit an account deletion request
        /// </summary>
        /// <param name="deleteRequest"></param>
        /// <returns></returns>
        DeleteRequest Add(DeleteRequest deleteRequest);

        /// <summary>
        /// This method is used to accept an account deletion request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        User AcceptRequest(int requestId);

        /// <summary>
        /// This method is used to reject an account deletion request
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        User RejectRequest(int requestId);

        /// <summary>
        /// This method is used to delete an account deletion request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DeleteRequest Delete(int id);

        /// <summary>
        /// This method is used to view a specific account deletion request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        DeleteRequest View(int id);

        /// <summary>
        /// This method is used to view account deletion request of a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        DeleteRequest ViewByUserId(int userId);

        /// <summary>
        /// DeactivateRequestsCountWithStatus is used for the accounting of account deactivation requests
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int DeactivateRequestsCountWithStatus(int status);
    }
}
