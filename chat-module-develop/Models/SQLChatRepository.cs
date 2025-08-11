using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using ChatModule.Helpers;

namespace ChatModule.Models
{
    public class SQLChatRepository : IChatRepository
    {
        public AppDbContext context { get; }

        public SQLChatRepository(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// View method is used to get a message by its ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Chat View(int id)
        {
            return context.Chats.Find(id);
        }

        /// <summary>
        /// List method is used to get all messages
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Chat> List()
        {
            return context.Chats;
        }

        /// <summary>
        /// Add method is used to create a new message
        /// </summary>
        /// <param name="chatData"></param>
        /// <returns></returns>
        public Chat Add(Chat chatData)
        {
            chatData.CreatedAt = DateTime.Now;
            context.Chats.Add(chatData);
            context.SaveChanges();
            return chatData;
        }

        /// <summary>
        /// Update method is used to edit a message
        /// </summary>
        /// <param name="chatChanges"></param>
        /// <returns></returns>
        public Chat Update(Chat chatChanges)
        {
            Chat chat = context.Chats.Find(chatChanges.Id);
            if (chat == null) {
                return null;
            }
            chat.Text = chatChanges.Text;
            chat.IsEdited = true;
            context.Chats.Attach(chat);
            context.Entry(chat).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return chat;
        }

        /// <summary>
        /// SoftDelete method is used to set the status of message as deleted
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Chat SoftDelete(int id, int userId)
        {
            if (!ChatExists(id))
            {
                return null;
            }
            var chat = context.Chats.Find(id);
            if (chat.SenderId != userId)
            {
                return null;
            }
            chat.Status = (int) Helpers.AppStatus.DELETED;
            context.Chats.Attach(chat);
            context.Entry(chat).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
            return chat;
        }

        /// <summary>
        /// Delete method is used to remove a message
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Chat Delete(int id, int userId)
        {
            if (!ChatExists(id))
            {
                return null;
            }
            var chat = context.Chats.Find(id);
            if (chat.SenderId != userId) {
                return null;
            }
            context.Chats.Remove(chat);
            return chat;
        }

        /// <summary>
        /// GetByUser method is used to get all message sent by a user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IEnumerable<Chat> GetByUser(int id)
        {
            var chats = context.Chats.Where(chat => chat.SenderId == id);
            return chats;
        }

        /// <summary>
        /// GetByGroup method is ised to get messages of a conversation later than a given message id
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="lastMessageId"></param>
        /// <returns></returns>
        public IEnumerable<Chat> GetByGroup(int groupId, int lastMessageId = 0)
        {
            var chats = context.Chats.Where(chat => chat.GroupId == groupId && chat.Id > lastMessageId);
            return chats;
        }

        /// <summary>
        /// Search method is used to search messages with a substrin in a conversation
        /// </summary>
        /// <param name="searchQuery"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IEnumerable<Chat> Search(string searchQuery, int groupId)
        {
            var chats = context.Chats.Where(chat => chat.Text.Contains(searchQuery) && chat.GroupId == groupId);
            return chats;
        }

        /// <summary>
        /// ChatExists method is used to check if a message with a givne id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool ChatExists(int id)
        {
            Chat chat = context.Chats.Find(id);
            if (chat == null)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// LatestByGroup method is used to get latest message sent in a conversation
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public Chat LatestByGroup(int groupId)
        {
            var chats = context.Chats.Where(x => x.GroupId == groupId);
            if (chats.Count() > 0) {
                var chat = chats.Last();
                chat.LocalId = chat.Id*123;
                return chat;
            }
            return null;
        }

        /// <summary>
        /// LatestByUserInGroup method is used to get latest message assigned to a user in a conversation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public Chat LatestByUserInGroup(int userId, int groupId)
        {
            var chats = context.Chats.Join(
                context.MyMessages.Where(x => x.UserId == userId && x.GroupId == groupId && x.Status != (int)AppStatus.HIDDEN && x.Status !=(int)AppStatus.DELETED),
                c => c.Id,
                m => m.MessageId,
                (c, m) => new Chat()
                {
                    Id = c.Id,
                    GroupId = c.GroupId,
                    SenderId = c.SenderId,
                    Text = c.Text,
                    IsReply = c.IsReply,
                    IsEdited = c.IsEdited,
                    IsForwarded = c.IsForwarded,
                    HasAttachment = c.HasAttachment,
                    Attachments = c.Attachments,
                    FileName = c.FileName,
                    Duration = c.Duration,
                    HasLocation = c.HasLocation,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    CreatedAt = c.CreatedAt,
                    SentAt = c.SentAt,
                    DeliveryStatus = c.DeliveryStatus,
                    Status = m.Status,
                    Type = c.Type,
                    LocalId = c.LocalId
                }
            );

            if (chats == null) {
                return null;
            }

            if (chats.Count() <= 0) {
                return null;
            }

            return chats.Last();
        }

        /// <summary>
        /// GetByUserInGroup method is used to get assigned messages of a user in conversation starting from a given message
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="startFromId"></param>
        /// <returns></returns>
        public IEnumerable<Chat> GetByUserInGroup(int userId, int groupId, int startFromId = 0)
        {
            var chats = context.Chats.Join(
                context.MyMessages.Where(x => x.UserId == userId && x.GroupId == groupId && x.Status != (int)AppStatus.HIDDEN && x.MessageId > startFromId),
                c => c.Id,
                m => m.MessageId,
                (c, m) => new Chat()
                {
                    Id = c.Id,
                    GroupId = c.GroupId,
                    SenderId = c.SenderId,
                    Text = c.Text,
                    IsReply = c.IsReply,
                    IsEdited = c.IsEdited,
                    IsForwarded = c.IsForwarded,
                    HasAttachment = c.HasAttachment,
                    Attachments = c.Attachments,
                    FileName = c.FileName,
                    Duration = c.Duration,
                    HasLocation = c.HasLocation,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    CreatedAt = c.CreatedAt,
                    SentAt = c.SentAt,
                    DeliveryStatus = c.DeliveryStatus,
                    Status = m.Status,
                    Type = c.Type,
                    LocalId = c.LocalId
                }
            );
            return chats;
        }

        /// <summary>
        /// GetMessage method is used to filter messages for a user in a given conversation with pagination
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public Object GetMessages(int userId, int groupId, int page = 1, int pageSize = 40, string order = "DESC")
        {
            var activeMessages = context.Chats.Join(
                context.MyMessages.Where(x => x.UserId == userId && x.GroupId == groupId && x.Status != (int)AppStatus.HIDDEN),
                c => c.Id,
                m => m.MessageId,
                (c, m) => new Chat() {
                    Id= c.Id,
                    GroupId = c.GroupId,
                    SenderId = c.SenderId,
                    Text = c.Text,
                    IsReply = c.IsReply,
                    IsEdited = c.IsEdited,
                    IsForwarded = c.IsForwarded,
                    HasAttachment = c.HasAttachment,
                    Attachments = c.Attachments,
                    FileName = c.FileName,
                    Duration = c.Duration,
                    HasLocation = c.HasLocation,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    CreatedAt = c.CreatedAt,
                    SentAt = c.SentAt,
                    DeliveryStatus = c.DeliveryStatus,
                    Status = m.Status,
                    Type = c.Type,
                    LocalId = c.LocalId
                }
            );
            var total = activeMessages.Count();
            if (pageSize * (page-1) > total) {
                return null;
            }

            if (activeMessages.Count() > 0 && order == "DESC") {
                activeMessages.Reverse();
            }

            var seenMessageId = 0;
            var  seenMessage = context.SeenMessages.Where(x => x.GroupId == groupId && x.UserId == userId);

            if (seenMessage != null) {
                if (seenMessage.Count() > 0)
                {
                    seenMessageId = seenMessage.First().MessageId;
                }
            }

            var newMessagesCount = 0;
            var newMessages = activeMessages.Where(x => x.Id > seenMessageId);
            if (newMessages != null) {
                newMessagesCount = newMessages.Count();
            }

            var selectedMessages = activeMessages.Skip((page - 1) * pageSize).Take(pageSize);
            var obj = new { page = page, pageSize = pageSize, total = total, unread = newMessagesCount, messages = selectedMessages };
            return obj;
        }

        /// <summary>
        /// GetUserMedia method is used to get files shared by user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Object GetUserMedia(int userId, int groupId, int page = 1, int pageSize = 40)
        {
            var selectedMessages = context.Chats.Where(x => x.HasAttachment == true && x.Status == (int)AppStatus.ACTIVE);
            if (selectedMessages == null) {
                var res = new { page = page, pageSize = pageSize, total = 0, attachments = new List<string>().ToArray()};
                return res;
            }
            if (userId > 0)
            {
                selectedMessages = selectedMessages.Where(x => x.SenderId == userId);
            }
            var total = selectedMessages.Count();
            if (groupId > 0) {
                selectedMessages = selectedMessages.Where(x => x.GroupId == groupId);
            }

            selectedMessages = selectedMessages.Skip((page - 1) * pageSize).Take(pageSize);
            List<string> attachments = new List<string>();
            foreach(var msg in selectedMessages) {
                attachments.Add(msg.Attachments);
            }
            var obj = new { page = page, pageSize = pageSize, total = total,  attachments = attachments.ToArray()};
            return obj;
        }

        /// <summary>
        /// SearchMessages method is used to search based on given text
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchQuery"></param>
        /// <returns></returns>
        public object SearchMessages(int userId, int groupId, string searchQuery = "", int page = 1, int pageSize = 40)
        {
            var selectedMessages = context.Chats.Where(x => x.SenderId == userId && x.HasAttachment == true && x.Status == (int)AppStatus.ACTIVE);
            if (selectedMessages == null)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(searchQuery)) {
                selectedMessages = selectedMessages.Where(x => x.Text.Contains(searchQuery));
            }
            var total = selectedMessages.Count();
            if (groupId > 0)
            {
                selectedMessages = selectedMessages.Where(x => x.GroupId == groupId);
            }

            selectedMessages = selectedMessages.Skip((page - 1) * pageSize).Take(pageSize);
            List<string> attachments = new List<string>();
            foreach (var msg in selectedMessages)
            {
                attachments.Add(msg.Attachments);
            }
            var obj = new { page = page, pageSize = pageSize, total = total, attachments = attachments.ToArray() };
            return obj;
        }

        public int MessageCountWihtStatus(int status, int senderId, int type)
        {
            var selectedMessages = context.Chats.Where(x => x.Id > 0);
            if (type >= 0) {
                selectedMessages = selectedMessages.Where(x => x.Type == type);
            }
            if (status > 0) {
                selectedMessages = selectedMessages.Where(x => x.Status == status);
            }

            if (senderId > 0) {
                selectedMessages = selectedMessages.Where(x => x.SenderId == senderId);
            }
            return selectedMessages.Count();
        }
    }
}
