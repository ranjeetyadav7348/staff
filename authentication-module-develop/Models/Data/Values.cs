using System;
namespace AuthenticationModule.Models.Data
{
    public class Values
    {
        public static string USERNAME_TAKEN = "Username is already taken";
        public static string CONTACT_TAKEN = "Contact is already in use";
        public static string EMAIL_TAKEN = "Email already exists";
        public static string ACCOUNT_NOT_FOUND = "Account does not exist";
        public static string INCORRECT_PASSWORD = "Password is incorrect";
        public static string INCORRECT_ANSWER = "Security answer is incorrect";
        public static string INCORRECT_OLD_PASSWORD = "Old password is incorrect";
        public static string EXPIRED_PASSWORD = "Time limit to change password expired.";
        public static double TimeLimit = 2.0;
        public static string REQUEST_NOT_PROCESSED = "Request is not processed. Try again.";
        public static string RECORD_NOT_FOUND = "Record not found";
        public static string ACTION_ALREADY_TAKEN = "Action on this request has already been taken and hence cannot be processed further.";

        public static string ADMIN_ACCEPTS_PASSWORD = "Admin has accepted your forgotten password request.";
        public static string ADMIN_REJECTS_PASSWORD = "Admin has rejected your forgotten password request.";
        public static string ADMIN_DELETES_PASSWORD = "Admin has deleted your forgotten password request.";

        public static string ACCOUNT_ACTIVATED_TITLE = "Account Approved";
        public static string ACCOUNT_ACTIVATED_MESSAGE = "Admin has approved your account";
        public static string ACCOUNT_REJECTED_TITLE = "Account Rejected";
        public static string ACCOUNT_REJECTED_MESSAGE = "Admin has rejected your account";
        public static string ACCOUNT_PENDING_TITLE = "Account Pending";
        public static string ACCOUNT_PENDING_MESSAGE = "Admin has change your account back to pending";
        public static string ACCOUNT_BANNED_TITLE = "Account Banned";
        public static string ACCOUNT_BANNED_MESSAGE = "Admin has banned your account";
        public static string ACCOUNT_DELETED_TITLE = "Account Deleted";
        public static string ACCOUNT_DELETED_MESSAGE = "Admin has deleted your account";
        public static string ACCOUNT_DEACTIVATED_TITLE = "Account Deactivated";
        public static string ACCOUNT_DEACTIVATED_MESSAGE = "Admin has deactivated your account";

        //Signup Data Model 
        public static string REQUIRED_NAME = "The name is required";
        public static string REQUIRED_EMAIL = "The email address is required"; 
        public static string REQUIRED_USERNAME = "The username is required";
        public static string REQUIRED_CONTACT = "The contact is required";
        public static string REQUIRED_GENDER = "The gender is required";
        public static string REQUIRED_TERMS = "Terms and conditions must be accepted to use this application";
        public static string REQUIRED_PASSWORD = "The password is required";
        public static string REQUIRED_QUESTION = "The security question is required";
        public static string REQUIRED_ANSWER = "The answer to the selected security question is required";

        public static string ERROR_LENGTH = "{0} length must be between {2} and {1}.";
        public static string ERROR_NAME = "Name must contain alphabets and spaces only";
        public static string ERROR_EMAIL = "Please enter valid email";
        public static string ERROR_USERNAME = "Username must only contain [.-_] or alphanumeric characters e.g. john.doe or john";
        public static string ERROR_CONTACT = "Please provide a valid contact number e.g. +<CountryCode><CarrierCode/AreaCode><7 Digits>";
        public static string ERROR_GENDER = "Please enter valid value. e.g Male or Female";
        public static string ERROR_TERMS = "The value should be 'accepted'";
        public static string ERROR_QUESTION = "Question must be a gramatically and syntatically accurate statement";
        public static string ERROR_ANSWER = "The answer to the selected security question is required";

        //Contact
        public static string OWNER_NOT_FOUND = "User does not exist";
        public static string CONTACT_NOT_FOUND = "Contact does not exist";


        public static string VALID_IDENTIFIER_REQUIRED = "At least one identifier is required. (IMEI, IMSI, UDID, SIM)";

        public Values()
        {
        }
    }
}
