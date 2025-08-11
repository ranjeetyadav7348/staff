using System;
using System.Collections.Generic;

namespace ChatModule.Models
{
    public interface IRequestLogRepository
    {
        RequestLog Add(int userId, string route);
        IEnumerable<RequestLog> List(int userId, int page, int pageSize);
        int Total(int userId, string route);
    }
}
