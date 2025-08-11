using System;
namespace AuthenticationModule.Models.Data
{
    public class QueryForList
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public string SearchBy { get; set; }
        public string OrderBy { get; set; }
        public string SortOrder { get; set; }
        public int Status { get; set; }
    }
}
