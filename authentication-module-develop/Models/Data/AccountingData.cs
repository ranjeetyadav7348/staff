using System;
namespace AuthenticationModule.Models.Data
{
    public class AccountingData
    {
        public int TotalUsers { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalContacts { get; set; }
        public int TotalAccountUpdateRequests { get; set; }
        public int TotalPermissions { get; set; }
        public int TotalRoles { get; set; }
        public AccountingData()
        {
        }
    }
}
