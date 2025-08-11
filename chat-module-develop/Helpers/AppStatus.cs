using System;
namespace ChatModule.Helpers
{
    public enum AppStatus
    {
        PENDING = 1,
        REJECTED = 2,
        ACTIVE = 3,
        BANNED = 4,
        DELETED = 5,
        HIDDEN = 6,
        VIEW_ONLY = 10
    }


    public enum MessageTypes {
        IMAGE = 1,
        VIDEO = 2,
        PDF = 3,
        AUDIO = 4,
        LOCATION = 5,
        TEXT = 6,
        SCREEN_SHOT = 7,
        CONTACT = 8,
        JOINED_GROUP = 9,
        LEFT_GROUP = 10,
        SHARED = 11,
        PERSONAL = 12,
        MISSED_VIDEO_CALL = 14,
        MISSED_AUDIO_CALL = 15,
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

    public enum CallType
    {
        AUDIO = 1,
        VIDEO = 2
    }

    public enum CallProgress
    {
        MISSED = 1,
        RECEIVED = 2,
        CANCELLED = 3,
        DECLINED = 4,
        BUSY = 5,
        ENDED = 6
    }

    public enum Conversation {
        ONE_TO_ONE = 0,
        ONE_TO_MANY = 1
    }
}
