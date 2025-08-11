using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IForgottenPasswordRequestRepository
    {
        /// <summary>
        /// Add method is used to submit a forgotten password request
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        ForgottenPasswordRequest Add(string username);

        /// <summary>
        /// View method is used to view a forgotten password request based on ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ForgottenPasswordRequest View(int id);

        /// <summary>
        /// ViewByUsername method is used to view a forgotten password request using a username
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        ForgottenPasswordRequest ViewByUsername(string username);

        /// <summary>
        /// List method is afilter to view forgotten password requests based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<ForgottenPasswordRequest> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.PENDING);

        /// <summary>
        /// Accept method is used to accept a pending forgotten password request
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        ForgottenPasswordRequest Accept(int id, string token);

        /// <summary>
        /// Reject method is used to reject a pending forgotten password request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ForgottenPasswordRequest Reject(int id);

        /// <summary>
        /// Delete method is to delete a specific forgotten password request
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        ForgottenPasswordRequest Delete(int id);

        /// <summary>
        /// ForgottenRequestsCountWithStatus is used for the accounting of forgotten password requests
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        int ForgottenRequestsCountWithStatus(int status);
    }
}
