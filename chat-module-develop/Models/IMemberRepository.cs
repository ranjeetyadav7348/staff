using System;
using System.Collections.Generic;
using ChatModule.Helpers;
using ChatModule.Models.Data;

namespace ChatModule.Models
{
    public interface IMemberRepository
    {
        /// <summary>
        /// View method is used to get a member record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Member View(int id);

        /// <summary>
        /// List method is used to filter members based on given parameters
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="searchBy"></param>
        /// <param name="orderBy"></param>
        /// <param name="sortOrder"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        IEnumerable<Member> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);

        /// <summary>
        /// Add method is used to add a member to a conversation
        /// </summary>
        /// <param name="memberData"></param>
        /// <returns></returns>
        Member Add(Member memberData);

        /// <summary>
        /// Update method is used to edit the member record
        /// </summary>
        /// <param name="memberChanges"></param>
        /// <returns></returns>
        Member Update(Member memberChanges);

        /// <summary>
        /// Delete method is used to delete a member record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Member Delete(int id);

        /// <summary>
        /// Delete method is used to delete a member record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Member> PermanentDelete(int id);

        /// <summary>
        /// Hide method is used to hide a conversation for a user
        /// </summary>
        /// <param name="hideGroup"></param>
        /// <returns></returns>
        IEnumerable<Member> Hide(HideGroup hideGroup);

        /// <summary>
        /// DeleteByGroup method is used remove members of a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<Member> DeleteByGroup(int groupId);

        /// <summary>
        /// GetByUser method is used to get all conversations of a user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Member> GetByUser(int id);

        /// <summary>
        /// GetByGroup method is used to get all members of a conversation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IEnumerable<Member> GetByGroup(int id);

        /// <summary>
        /// GetByUserInGroup method is used to lookup member records by userid in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Member GetByUserInGroup(int userId, int groupId);

        /// <summary>
        /// isGroupMember method is used to check if user is a member of a converstion
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        bool isGroupMember(int groupId, int userId);

        /// <summary>
        /// GroupIdByUniqyeChatId method is used to get one-to-one conversation based on its unique id
        /// </summary>
        /// <param name="uniqueChatId"></param>
        /// <returns></returns>
        int GroupIdByUniqueChatId(string uniqueChatId);

        /// <summary>
        /// MemberExists method is used to check if a member eixsts at all
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool MemberExists(int id);
    }
}
