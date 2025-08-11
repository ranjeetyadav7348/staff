using System;
using System.Collections.Generic;
using FilesAndMediaModule.Helpers;

namespace FilesAndMediaModule.Models
{
    public interface IAttachmentRepository
    {
        /// <summary>
        /// View method is used to get a file with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Attachment View(int id);

        /// <summary>
        /// ViewByPath is used to get a file by its file path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        Attachment ViewByPath(string path);

        /// <summary>
        /// Add method is used to add a file record to database
        /// </summary>
        /// <param name="attachement"></param>
        /// <returns></returns>
        Attachment Add(Attachment attachement);

        /// <summary>
        /// List method is used to get files based on given filter parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Attachment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Delete method is used to remove a file based on its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Attachment Delete(int id);

        int CountAttachmentWithType(string extensions);
    }
}
