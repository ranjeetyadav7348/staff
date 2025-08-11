using System;
using System.Collections.Generic;
using System.Linq;

namespace ChatModule.Models
{
    public class SQLRequestLogRepository : IRequestLogRepository
    {
        AppDbContext context { get; set; }
        public SQLRequestLogRepository(AppDbContext context)
        {
            this.context = context;
        }

        public RequestLog Add(int userId, string route)
        {
            RequestLog requestLog = new RequestLog() {
                UserId = userId,
                Route = route,
                Time = DateTime.Now
            };
            context.RequestLogs.Add(requestLog);
            context.SaveChanges();
            return requestLog;
        }

        public IEnumerable<RequestLog> List(int userId, int page, int pageSize)
        {
            var requestLogs = context.RequestLogs.Where(x => x.Id > 0);
            if (page <= 0)
            {
                page = 1;
            }
            if (pageSize <= 0)
            {
                pageSize = 20;
            }
            if (userId > 0)
            {
                requestLogs = context.RequestLogs.Where(x => x.UserId == userId);
            }
            requestLogs = requestLogs.Skip((page - 1) * pageSize).Take(pageSize);
            return requestLogs;
        }

        public int Total(int userId, string route)
        {
            var requestLogs = context.RequestLogs.Where(x => x.Id > 0);
            if (userId > 0)
            {
                requestLogs = requestLogs.Where(x => x.UserId == userId);
            }
            if (!string.IsNullOrEmpty(route))
            {
                requestLogs = requestLogs.Where(x => x.Route == route);
            }
            return requestLogs.Count();
        }
    }
}
