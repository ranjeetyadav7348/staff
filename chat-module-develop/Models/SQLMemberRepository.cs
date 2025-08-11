using System;
using System.Collections.Generic;
using System.Linq;
using ChatModule.Helpers;
using ChatModule.Models.Data;
using Newtonsoft.Json;

namespace ChatModule.Models
{
    public class SQLMemberRepository : IMemberRepository
    {
        public AppDbContext context { get; }

        public SQLMemberRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// View method is used to get a member record with its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Member View(int id)
        {
            return context.Members.Find(id);
        }

        /// <summary>
        /// List method is used to filter members records based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IEnumerable<Member> List(int page, int pageSize, string searchString, string searchBy, string orderBy, string sortOrder, int status)
        {
            var members = context.Members.Where(x => x.Id > 0);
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
                members = members.Where(x => x.Status == status);
            }
            else
            {
                members = members.Where(x => x.Status > -1);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchBy == "Name")
                {
                    members = members.Where(x => x.Name.Contains(searchString));
                }
            }

            if (sortOrder == "DESC")
            {
                switch (orderBy)
                {
                    case "Id":
                        members = members.OrderByDescending(x => x.Id);
                        break;
                    case "UserId":
                        members = members.OrderByDescending(x => x.UserId);
                        break;
                    case "Name":
                        members = members.OrderByDescending(x => x.Name);
                        break;
                    case "Status":
                        members = members.OrderByDescending(x => x.Status);
                        break;
                    case "UniqueId":
                        members = members.OrderByDescending(x => x.UniqueId);
                        break;
                    case "JoinedOn":
                        members = members.OrderByDescending(x => x.JoinedOn);
                        break;
                    default:
                        members = members.OrderByDescending(x => x.Id);
                        break;
                }
            }
            else
            {
                switch (orderBy)
                {
                    case "Id":
                        members = members.OrderBy(x => x.Id);
                        break;
                    case "UserId":
                        members = members.OrderBy(x => x.UserId);
                        break;
                    case "Name":
                        members = members.OrderBy(x => x.Name);
                        break;
                    case "Status":
                        members = members.OrderBy(x => x.Status);
                        break;
                    case "UniqueId":
                        members = members.OrderBy(x => x.UniqueId);
                        break;
                    case "JoinedOn":
                        members = members.OrderBy(x => x.JoinedOn);
                        break;
                    default:
                        members = members.OrderBy(x => x.Id);
                        break;
                }
            }
            members = members.Skip((page - 1) * pageSize).Take(pageSize);
            return members;
        }

        /// <summary>
        /// Add method is used to create a new member record
        /// </summary>
        /// <param name="memberData"></param>
        /// <returns></returns>
        public Member Add(Member memberData)
        {
            var group = context.Groups.Find(memberData.GroupId);
            if (group == null) {
                return null;
            }
            var members = context.Members.Where(x => x.GroupId == memberData.GroupId);
            if (group != null) {
                if (group.Type == 0) {
                    if (members.Count() >= 2)
                    {
                        return null;
                    }
                }
            }
            var memberList = members.ToArray();
            foreach (var member in memberList) {
                if (member.UserId == memberData.UserId) {
                    if (member.Status == (int)AppStatus.ACTIVE)
                    {
                        return null;
                    }
                    else {
                        member.Status = (int)AppStatus.ACTIVE;
                        member.JoinedOn = DateTime.Now;
                        context.Members.Attach(member);
                        context.Entry(member).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                        group.UpdatedOn = DateTime.Now;
                        context.Groups.Attach(group);
                        context.Entry(group).Property(x => x.UpdatedOn).IsModified = true;
                        context.SaveChanges();
                        return member;
                    }
                }
            }
            if (string.IsNullOrEmpty(memberData.Name)) {
                memberData.Name = "";
            }
            if (string.IsNullOrEmpty(memberData.ImagePath))
            {
                memberData.ImagePath = "";
            }
            if (string.IsNullOrEmpty(memberData.UniqueId))
            {
                memberData.UniqueId = "";
            }
            memberData.Status = (int)AppStatus.ACTIVE;
            context.Members.Add(memberData);
            group.UpdatedOn = DateTime.Now;
            context.Groups.Attach(group);
            context.Entry(group).Property(x => x.UpdatedOn).IsModified = true;
            context.SaveChanges();
            return memberData;
        }

        /// <summary>
        /// Update method is used to set a member record
        /// </summary>
        /// <param name="memberChanges"></param>
        /// <returns></returns>
        public Member Update(Member memberChanges)
        {
            if (!MemberExists(memberChanges.Id)) {
                return null;
            }
            if (string.IsNullOrEmpty(memberChanges.Name))
            {
                memberChanges.Name = "";
            }
            if (string.IsNullOrEmpty(memberChanges.ImagePath))
            {
                memberChanges.ImagePath = "";
            }
            if (string.IsNullOrEmpty(memberChanges.UniqueId))
            {
                memberChanges.UniqueId = "";
            }
            context.Members.Attach(memberChanges);
            context.Entry(memberChanges).Property(x => x.Status).IsModified = true;
            context.SaveChanges();
            return memberChanges;
        }

        /// <summary>
        /// DeleteByGroup method is used to remove all members of a group by status
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<Member> DeleteByGroup(int groupId)
        {
            IEnumerable<Member> members = GetByGroup(groupId);
            if (members.Count() > 0)
            {
                foreach (var member in members) {
                    if(member.Status == (int) AppStatus.HIDDEN){
                        continue;
                    }
                    member.Status = (int)AppStatus.DELETED;
                    context.Members.Attach(member);
                    context.Entry(member).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }
                context.SaveChanges();
                return members;
            }
            else {
                return null;
            }
        }

        /// <summary>
        /// Delete method is used to set the status as delete for a member
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        public Member Delete(int memberId)
        {
            Member member = context.Members.Find(memberId);
            if (member == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(member.UniqueId))
            {
                member.Status = (int)AppStatus.DELETED;
                context.Members.Attach(member);
                context.Entry(member).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
                return member;
            }
            else
            {
                return null;
            }
            
        }

        /// <summary>
        /// Hide method is used to clear conversatins for a user
        /// </summary>
        /// <param name="hideGroup"></param>
        /// <returns></returns>
        public IEnumerable<Member> Hide(HideGroup hideGroup)
        {
            var groupIds = JsonConvert.DeserializeObject<List<int>>(hideGroup.GroupIds);
            if (groupIds == null) {
                return null;
            }

            if (groupIds.Count() <= 0) {
                return null;
            }

            List<Member> memberShips = new List<Member>();
            foreach (var groupId in groupIds)
            {
                var tempMembers = context.Members.Where(x => x.UserId == hideGroup.UserId && x.GroupId == groupId);
                Member member = null;
                if (tempMembers == null)
                {
                    return null;
                }
                if (tempMembers.Count() > 0)
                {
                    member = tempMembers.First();
                    if (!string.IsNullOrEmpty(member.UniqueId))
                    {
                        continue;
                    }
                    member.Status = (int)AppStatus.HIDDEN;
                    context.Members.Attach(member);
                    context.Entry(member).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    memberShips.Add(member);
                }
            }
            
            context.SaveChanges();
            return memberShips;
        }


        /// <summary>
        /// GetByUser method is used to get all conversations by a user id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IEnumerable<Member> GetByUser(int id)
        {
            var members = context.Members.Where(member => member.UserId == id);
            return members;
        }


        /// <summary>
        /// GetByGroup returns all members of a conversation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IEnumerable<Member> GetByGroup(int id)
        {
            var members = context.Members.Where(member => member.GroupId == id);
            return members;
        }


        /// <summary>
        /// MemberExists method checks if a member with a given id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool MemberExists(int id)
        {
            Member member = context.Members.Find(id);
            if (member == null)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// GroupIdByUniqueChatId method is used to get one-to-one conversations based on unique id
        /// </summary>
        /// <param name="uniqueChatId"></param>
        /// <returns></returns>
        public int GroupIdByUniqueChatId(string uniqueChatId)
        {
            var member = context.Members.Where(x => x.UniqueId == uniqueChatId);
            if (member.Count() > 0)
            {
                return member.First().GroupId;
            }
            return -1;
        }


        /// <summary>
        /// isGroupMember method is used to check if a user is a member of conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool isGroupMember(int groupId, int userId)
        {
            return context.Members.Any(x => x.GroupId == groupId && x.UserId == userId);
        }

        /// <summary>
        /// GetByUserInGroup method returns the member record of a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public Member GetByUserInGroup(int userId, int groupId)
        {
            var members = context.Members.Where(x => x.GroupId == groupId && x.UserId == userId);
            if (members == null) {
                return null;
            }
            if (members.Count() <= 0) {
                return null;
            }
            return members.First();
        }

        public IEnumerable<Member> PermanentDelete(int id)
        {
            var member = context.Members.Where(x => x.GroupId == id);
            if (member == null)
            {
                return null;
            }
            context.Members.RemoveRange(member);
            context.SaveChanges();
            return member;
        }
    }
}
