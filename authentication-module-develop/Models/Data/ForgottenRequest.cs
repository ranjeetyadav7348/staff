using System;
namespace AuthenticationModule.Models.Data
{
    public class ForgottenRequest : ForgottenPasswordRequest
    {
        public User User { get; set; }
        public ForgottenRequest()
        {
        }
    }
}
