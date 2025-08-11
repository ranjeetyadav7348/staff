using System;
namespace ChatModule.Models.Data
{
    public class MemberData : Member
    {
        public static int STATUS_ACTIVE = 1;
        public static int STATUS_ONHOLD = 2;
        public static int STATUS_BANNED = 3;
        public static int STATUS_DELETED = 4;
        public MemberData()
        {
        }
    }
}
