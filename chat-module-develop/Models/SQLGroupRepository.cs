using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLGroupRepository : IGroupRepository
    {
        /// Conversation types
        /// 0 for 1-1 conversations
        /// 1 for group conversations
        public AppDbContext context { get; }
        public SQLGroupRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Add method is used to create a new conversation
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        public Group Add(Group groupData)
        {
            context.Groups.Add(groupData);
            context.SaveChanges();
            return groupData;
        }

        /// <summary>
        /// Delete method is used to set the status of conversation as deleted
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Group Delete(int id)
        {
            Group group = context.Groups.Find(id);
            if (!Exists(id)) {
                return null;
            }
            group.Status = (int)AppStatus.DELETED;
            group.UpdatedOn = DateTime.Now;
            context.Groups.Attach(group);
            context.Entry(group).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return group;
        }

        /// <summary>
        /// View method is used get a conversation with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Group View(int id)
        {
            return context.Groups.Find(id);
        }

        /// <summary>
        /// Exists method checks if a conversation with a given id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Exists(int id)
        {
            Group group = context.Groups.Find(id);
            if (group == null)
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// List method is used to filter conversations based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Group> List(int page, int pageSize, string searchString, string searchBy, string orderBy, string sortOrder, int status)
        {
            var groups = context.Groups.Where(x => x.Id > 0);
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
                groups = groups.Where(x => x.Status == status);
            }
            else
            {
                groups = groups.Where(x => x.Status > -1);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "Title")
                {
                    groups = groups.Where(x => x.Title.Contains(searchString));
                }
                else if (searchBy == "Description")
                {
                    groups = groups.Where(x => x.Description.Contains(searchString));
                }
                else if (searchBy == "CreatedBy")
                {
                    groups = groups.Where(x => x.CreatedBy == Int32.Parse(searchString));
                }
                else if (searchBy == "Type")
                {
                    groups = groups.Where(x => x.Type == Int32.Parse(searchString));
                }

            }

            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        groups = groups.OrderByDescending(x => x.Id);
                        break;
                    case "CreatedOn":
                        groups = groups.OrderByDescending(x => x.CreatedOn);
                        break;
                    case "Title":
                        groups = groups.OrderByDescending(x => x.Title);
                        break;
                    case "Description":
                        groups = groups.OrderByDescending(x => x.Description);
                        break;
                    case "Status":
                        groups = groups.OrderByDescending(x => x.Status);
                        break;
                    case "Type":
                        groups = groups.OrderByDescending(x => x.Type);
                        break;
                    case "CreatedBy":
                        groups = groups.OrderByDescending(x => x.CreatedBy);
                        break;
                    default:
                        groups = groups.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        groups = groups.OrderBy(x => x.Id);
                        break;
                    case "CreatedOn":
                        groups = groups.OrderBy(x => x.CreatedOn);
                        break;
                    case "Title":
                        groups = groups.OrderBy(x => x.Title);
                        break;
                    case "Description":
                        groups = groups.OrderBy(x => x.Description);
                        break;
                    case "Status":
                        groups = groups.OrderBy(x => x.Status);
                        break;
                    case "Type":
                        groups = groups.OrderBy(x => x.Type);
                        break;
                    case "CreatedBy":
                        groups = groups.OrderBy(x => x.CreatedBy);
                        break;
                    default:
                        groups = groups.OrderBy(x => x.Id);
                        break;
                }
            }
            groups = groups.Skip((page - 1) * pageSize).Take(pageSize);
            return groups;
        }

        /// <summary>
        /// Update method is used to edit basic information of a conversation 
        /// </summary>
        /// <param name="groupChanges"></param>
        /// <returns></returns>
        public Group Update(Group groupChanges)
        {
            Group group = context.Groups.Find(groupChanges.Id);
            if (group == null) {
                return null;
            }
            group.Title = groupChanges.Title;
            group.Description = groupChanges.Description;
            group.GroupPicture = groupChanges.GroupPicture;
            context.Groups.Attach(group);
            context.Entry(group).Property(x => x.Title).IsModified = true;
            context.Entry(group).Property(x => x.Description).IsModified = true;
            context.Entry(group).Property(x => x.GroupPicture).IsModified = true;
            context.Entry(group).Property(x => x.UpdatedOn).IsModified = true;
            context.SaveChanges();
            return group;
        }

        public int GroupsCountWithStatus(int status, int type)
        {
            var selectedGroups = context.Groups.Where(x => x.Id > 0);
            if (type >= 0)
            {
                selectedGroups = selectedGroups.Where(x => x.Type == type);
            }
            if (status > 0)
            {
                selectedGroups = selectedGroups.Where(x => x.Status == status);
            }
            return selectedGroups.Count();
        }

        public Group PermanentDelete(int id)
        { 
            Group group = context.Groups.Find(id);
            if (!Exists(id)) {
                return null;
            }
            context.Groups.Remove(group);
            context.SaveChanges();
            return group;   
        }
    }
}
