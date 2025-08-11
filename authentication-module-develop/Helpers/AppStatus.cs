using System;
namespace AuthenticationModule.Helpers
{
    public enum AppStatus
    {
        PENDING = 1,
        REJECTED = 2,
        ACTIVE = 3,
        BANNED = 4,
        DELETED = 5,
        DEACTIVATING = 6,
        DEACTIVATED = 7,
        FORGOTTEN = 8,
        REACTIVATING = 9,
        VIEW_ONLY = 10
    }

    public enum UserRoles {
        USER_IS_ADMIN = 0,
        USER_IS_MODERATOR = 1,
        USER_IS_LEVEL_ONE_AGENT = 2,
        USER_IS_LEVEL_TWO_AGENT = 3,
        USER_IS_LEVEL_THREE_AGENT = 4,
        USER_IS_CUSTOM = 5
    }

}
