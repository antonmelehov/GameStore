namespace Gamestore.Domain.Entities;

public static class NotificationMethodTypeExtensions
{
    public static string ToApiValue(this NotificationMethodType method)
    {
        return method switch
        {
            NotificationMethodType.Sms => "sms",
            NotificationMethodType.Push => "push",
            NotificationMethodType.Email => "email",
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported notification method."),
        };
    }

    public static bool TryParseApiValue(string value, out NotificationMethodType method)
    {
        switch ((value ?? string.Empty).Trim().ToLowerInvariant())
        {
            case "sms":
                method = NotificationMethodType.Sms;
                return true;

            case "push":
                method = NotificationMethodType.Push;
                return true;

            case "email":
                method = NotificationMethodType.Email;
                return true;

            default:
                method = default;
                return false;
        }
    }

    public static NotificationMethodType ParseApiValue(string value)
    {
        if (TryParseApiValue(value, out var method))
        {
            return method;
        }

        throw new ArgumentException($"Unsupported notification method '{value}'.", nameof(value));
    }
}