using System;
using System.Collections.Generic;
using System.Linq;

namespace FilesAndMediaModule.Models
{
    public class SQLAttachmentRepository : IAttachmentRepository
    {
        public AppDbContext context { get; }
        public SQLAttachmentRepository(AppDbContext _context)
        {
            context = _context;
        }

        /// <summary>
        /// Add method is used to add a file record to database
        /// </summary>
        /// <param name="attachment"></param>
        /// <returns></returns>
        public Attachment Add(Attachment attachment)
        {
            // Adding record to database
            context.Attachments.Add(attachment);

            // Saving database state
            context.SaveChanges();

            // Returning the record
            return attachment;
        }

        /// <summary>
        /// Delete method is used to remove a record from the database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Attachment Delete(int id)
        {
            // Getting a file record
            var attachment = context.Attachments.Find(id);

            // Checkng if file exists
            if (attachment != null) {

                // Removing record
                context.Attachments.Remove(attachment);

                // Saving database
                context.SaveChanges();
            }

            // Returning record
            return attachment;
        }

        /// <summary>
        /// View method is used to get a file record with id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Attachment View(int id)
        {
            // Getting and returning a record based on its id
            return context.Attachments.Find(id);
        }

        /// <summary>
        /// List method is used to filter the records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Attachment> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            // Getting all records
            var attachments = context.Attachments.Where(q => q.Id > 0);

            // Checking defaults value of page
            if (page == 0)
            {
                page = 1;
            }

            // Checking default value of page size
            if (pageSize == 0)
            {
                pageSize = 20;
            }

            // Checking default value of status
            if (status > 0)
            {
                // Filtering records based on a given status
                attachments = context.Attachments.Where(q => q.Status == status);
            }
            else
            {
                // Filtering records based on all status values
                attachments = context.Attachments.Where(q => q.Status > -1);
            }

            // Checking for search query
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "FileName")
                {
                    // Filtering records based on file name
                    attachments = attachments.Where(q => q.FileName.Contains(searchString));
                }
                else if (searchBy == "Path")
                {
                    // Filtering records based on file path
                    attachments = attachments.Where(q => q.Path.Contains(searchString));
                }
            }

            // Applying sorting based on given sort order
            if (sortOrder == "DESC")
            {
                // Applying sorting based on given sorting crietrion
                switch (orderBy)
                {
                    case "Id":
                        attachments = attachments.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        attachments = attachments.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Owner":
                        attachments = attachments.OrderByDescending(x => x.Owner);
                        break;
                    case "FileName":
                        attachments = attachments.OrderByDescending(x => x.FileName);
                        break;
                    case "Status":
                        attachments = attachments.OrderByDescending(x => x.Status);
                        break;
                    default:
                        attachments = attachments.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        attachments = attachments.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        attachments = attachments.OrderBy(x => x.CreatedOn);
                        break;
                    case "Owner":
                        attachments = attachments.OrderBy(x => x.Owner);
                        break;
                    case "FileName":
                        attachments = attachments.OrderBy(x => x.FileName);
                        break;
                    case "Status":
                        attachments = attachments.OrderBy(x => x.Status);
                        break;
                    default:
                        attachments = attachments.OrderBy(x => x.Id);
                        break;
                }
            }

            // Applying pagination
            attachments = attachments.Skip((page - 1) * pageSize).Take(pageSize);

            // Returnng filtered results
            return attachments;
        }

        /// <summary>
        /// ViewByPath method is used to get a record with the file path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public Attachment ViewByPath(string path)
        {
            // Tokenization of path based on '/' which is encoded as %2F in a url
            string[] separator = {"%2F"};
            var tokens = path.Split(separator, StringSplitOptions.None);

            // Getting the last part as target token
            if (tokens.Length > 0) {
                path = tokens[tokens.Length - 1];
            }

            // Finding records based on given token
            var attachments = context.Attachments.Where(x => x.Path.Contains(path));

            // Checking if record exists
            if (attachments == null)
            {
                return null;
            }
            if (attachments.Count() <= 0) {
                return null;
            }

            // Returning the first best match
            return attachments.First();
        }

        public int CountAttachmentWithType(string extension)
        {
            var attachments = context.Attachments.Where(x => x.FileExtension == extension);
            return attachments.Count();
        }
    }
}
