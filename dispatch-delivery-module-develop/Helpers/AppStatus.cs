using System;
namespace DispatchDeliveryModule.Helpers
{
    public enum AppStatus
    {
        PENDING = 1,
        REJECTED = 2,
        ACTIVE = 3,
        BANNED = 4,
        DELETED = 5,
    }
    public enum TaskStatus
    {
        NEW = 1,
        IN_PROGRESS = 2,
        DELAYED = 3,
        CANCELLED = 4,
        COMPLETED = 5,
    }

    public enum UserRoles
    {
        USER_IS_ADMIN = 0,
        USER_IS_MODERATOR = 1,
        USER_IS_LEVEL_ONE_AGENT = 2,
        USER_IS_LEVEL_TWO_AGENT = 3,
        USER_IS_LEVEL_THREE_AGENT = 4,
        USER_IS_CUSTOM = 5
    }

    public enum TaskPriority
    {
        NORMAL = 1,
        MEDIUM = 2,
        HIGH = 3
    }
}