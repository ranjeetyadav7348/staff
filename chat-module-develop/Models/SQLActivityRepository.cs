using System;
using System.Collections.Generic;
using System.Linq;

namespace ChatModule.Models
{
    public class SQLActivityRepository : IActivityRepository
    {
        public AppDbContext context { get; }

        public SQLActivityRepository(AppDbContext context)
        {
            this.context = context;
        }

        public Activity AddUpdate(int userId)
        {
            var tempActivity = context.Activities.Where(x => x.UserId == userId);
            if(tempActivity != null)
            {
                if (tempActivity.Count() > 0)
                {
                    var activity = tempActivity.First();
                    activity.Status = 1;
                    activity.LastSeen = DateTime.Now;
                    context.Activities.Attach(activity);
                    context.Entry(activity).Property(x => x.Status).IsModified = true;
                    context.Entry(activity).Property(x => x.LastSeen).IsModified = true;
                    context.SaveChanges();
                    return activity;
                }
                else {
                    var activity = new Activity()
                    {
                        UserId = userId,
                        LastSeen = DateTime.Now,
                        Status = 1
                    };
                    context.Activities.Add(activity);
                    context.SaveChanges();
                    return activity;
                }
            }
            return null;
        }

        public IEnumerable<Activity> List(int page = 1, int pageSize = 100)
        {
            var activities = context.Activities.Where(x => x.Id > 0);
            activities = activities.Skip((page - 1) * pageSize).Take(pageSize);
            return activities;
        }

        public Activity View(int userId)
        {
            var tempActivity = context.Activities.Where(x => x.UserId == userId);
            if (tempActivity == null) {
                return null;
            }
            if (tempActivity.Count() <= 0) {
                return null;
            }
            return tempActivity.First();
        }

        public Activity Disconnect(int userId)
        {
            var tempActivity = context.Activities.Where(x => x.UserId == userId);
            if (tempActivity != null)
            {
                if (tempActivity.Count() > 0)
                {
                    var activity = tempActivity.First();
                    activity.Status = 0;
                    activity.LastSeen = DateTime.Now;
                    context.Activities.Attach(activity);
                    context.Entry(activity).Property(x => x.Status).IsModified = true;
                    context.Entry(activity).Property(x => x.LastSeen).IsModified = true;
                    context.SaveChanges();
                    return activity;
                }
                else
                {
                    var activity = new Activity()
                    {
                        UserId = userId,
                        LastSeen = DateTime.Now,
                        Status = 0
                    };
                    context.Activities.Add(activity);
                    context.SaveChanges();
                    return activity;
                }
            }
            return null;
        }

        public int UsersWithStatus(int status)
        {
            var tempActivity = context.Activities.Where(x => x.Status == status);
            return tempActivity.Count();
        }
    }
}
