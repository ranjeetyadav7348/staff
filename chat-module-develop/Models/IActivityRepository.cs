using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public interface IActivityRepository
    {
        Activity AddUpdate(int userId);
        Activity Disconnect(int userId);
        Activity View(int userId);
        IEnumerable<Activity> List(int page=1, int pageSize=100);
        int UsersWithStatus(int status);
    }
}
