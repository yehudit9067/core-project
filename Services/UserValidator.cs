using TravelApi.Models;

namespace TravelApi.Services;

public static class UserValidator
{
    /// <summary>
    /// מחזיר הודעת שגיאה אם הבקשה אינה תקינה, או null אם היא תקינה.
    /// </summary>
    public static string? Validate(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return "יש להזין שם למשתמש.";
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return "יש להזין כתובת אימייל.";
        }

        if (!request.Email.Contains('@')
            || request.Email.StartsWith('@')
            || request.Email.EndsWith('@'))
        {
            return "כתובת האימייל אינה תקינה.";
        }

        if (!Enum.IsDefined(request.Role))
        {
            return "תפקיד המשתמש אינו תקין.";
        }

        return null;
    }
}
