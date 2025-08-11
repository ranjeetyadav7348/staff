using System;
using System.Collections.Generic;

namespace NotificationsModule.Models
{
    public class SQLNotificationRepository : INotificationRepository
    {
        public SQLNotificationRepository()
        {
        }

        public Notification Add(Notification notification)
        {
            throw new NotImplementedException();
        }

        public Notification Delete(int notificationId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Notification> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = 3)
        {
            throw new NotImplementedException();
        }

        public Notification SetStatus(int status)
        {
            throw new NotImplementedException();
        }

        public Notification View(int notificationId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Notification> ViewByUser(int userId)
        {
            throw new NotImplementedException();
        }
    }
}
