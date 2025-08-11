using System;
using System.Collections.Generic;
using AuthenticationModule.Helpers;

namespace NotificationsModule.Models
{
    public interface INotificationRepository
    {
        Notification Add(Notification notification);
        Notification View(int notificationId);
        IEnumerable<Notification> ViewByUser(int userId);
        IEnumerable<Notification> List(int page = 1, int pageSize = 20, string searchString = "", string searchBy = "", string orderBy = "Id", string sortOrder = "DESC", int status = (int)AppStatus.ACTIVE);
        Notification Delete(int notificationId);
        Notification SetStatus(int status);
    }
}
