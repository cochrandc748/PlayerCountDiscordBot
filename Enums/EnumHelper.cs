namespace DiscordPlayerCountBot.Enums;

public static class EnumHelper
{
    public static int GetActivityType(int value)
    {
        return Enum.IsDefined(typeof(ActivityType), value)
            ? value
            : (int)ActivityType.CustomStatus;
    }
}