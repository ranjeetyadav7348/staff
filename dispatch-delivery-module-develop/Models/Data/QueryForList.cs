using System;
using System.ComponentModel.DataAnnotations;

namespace DispatchDeliveryModule.Models.Data
{
    public class QueryForList
    {
        [Range(0, 100000, ErrorMessage = "{0} must be between {1} and {2}")]
        public int Page { get; set; }
        [Range(0, 100000, ErrorMessage = "{0} must be between {1} and {2}")]
        public int PageSize { get; set; }
        [RegularExpression("[a-zA-Z0-9 ]*", ErrorMessage = "Alphanumeric values only")]
        public string SearchString { get; set; }
        [RegularExpression("[a-zA-Z ]*", ErrorMessage = "String value only and must be a valid key of attachment object")]
        public string SearchBy { get; set; }
        [RegularExpression("[a-zA-Z ]*", ErrorMessage = "String value only and must be a valid key of attachment object")]
        public string OrderBy { get; set; }
        [RegularExpression("(ASC)|(DESC)", ErrorMessage = "Value can either be DESC or ASC")]
        public string SortOrder { get; set; }
        public int Status { get; set; }
    }
}
