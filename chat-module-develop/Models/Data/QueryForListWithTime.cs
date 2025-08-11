using System;
namespace ChatModule.Models.Data
{
    public class QueryForListWithTime
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public string SearchBy { get; set; }
        public string OrderBy { get; set; }
        public string SortOrder { get; set; }
        public int Status { get; set; }
        public DateTime startTime {get; set; }
        public DateTime endTime {get; set;}
    }
}
