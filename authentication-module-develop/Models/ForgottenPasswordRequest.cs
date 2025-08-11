using System;
namespace AuthenticationModule.Models
{
    /// <summary>
    ///  ForgottenPasswordRequest model defines the database table that records
    ///  forgotten passwrod recovery requests
    /// </summary>
    public class ForgottenPasswordRequest
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Token { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
        public ForgottenPasswordRequest()
        {
        }
    }
}
