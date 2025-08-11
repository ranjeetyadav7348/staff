using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace AuthenticationModule.Models
{
    public interface IContactRepository
    {
        /// <summary>
        /// Add method is used to assign a contact to a user
        /// </summary>
        /// <param name="contact"></param>
        /// <returns></returns>
        Contact Add(Contact contact);

        /// <summary>
        /// AddBulk method is used to assign multiple contacts to a user
        /// </summary>
        /// <param name="contacts"></param>
        /// <returns></returns>
        IEnumerable<Contact> AddBulk(Contact[] contacts);

        /// <summary>
        /// List method is a filter to view contact records based on given paramters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Contact> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// View method is used to view a specific contact by a given ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Contact View(int id);

        /// <summary>
        /// Delete method is used to delete a specific contact record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Contact Delete(int id);

        /// <summary>
        /// Update method is used to edit a specific contact record
        /// </summary>
        /// <param name="contact"></param>
        /// <returns></returns>
        Contact Update(Contact contact);
    }
}
