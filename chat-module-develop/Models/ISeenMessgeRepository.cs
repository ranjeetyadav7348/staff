using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public interface ISeenMessgeRepository
    {
        /// <summary>
        /// List method returns all seen message markers for all conversations
        /// </summary>
        /// <returns></returns>
        IEnumerable<SeenMessage> List();

        /// <summary>
        /// ListByGroup method is used to get seen message marker for a conversation for all users
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IEnumerable<SeenMessage> ListByGroup(int groupId);

        /// <summary>
        /// Add method is used to set the seen message marker
        /// </summary>
        /// <param name="seenMessage"></param>
        /// <returns></returns>
        SeenMessage Add(SeenMessage seenMessage);

        /// <summary>
        /// ListByGroup method is used to get seen message marker for a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        int ReadMessage(int groupId);
    }
}
