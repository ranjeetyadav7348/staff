using System;
using System.Collections.Generic;

namespace AuthenticationModule.Models
{
    public interface IAdminContactRepository
    {
        /// <summary>
        /// Add method is used to add a contact as admin contact and is used as a default contact for all users
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        AdminContact Add(int UserId);

        /// <summary>
        /// View method is used to view the admin contacts
        /// </summary>
        /// <returns></returns>
        AdminContact View();

        /// <summary>
        /// List method is a filter to view admin contacts based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<AdminContact> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)Helpers.AppStatus.PENDING);

        /// <summary>
        /// Delete method is used to delete a specific admin contact
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        AdminContact Delete(int Id);
    }
}
