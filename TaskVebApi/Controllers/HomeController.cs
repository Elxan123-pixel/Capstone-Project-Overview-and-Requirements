using System.Text.RegularExpressions;

public static class InputSanitizer
{
    // Removes dangerous characters and script tags
    public static string Sanitize(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remove script tags
        string sanitized = Regex.Replace(input, "<script.*?>.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Remove angle brackets and other potentially dangerous characters
        sanitized = Regex.Replace(sanitized, @"[<>""'%;)(&+]", "");

        return sanitized.Trim();
    }
}

public class InputValidator
{
    public static (bool IsValid, string ErrorMessage) ValidateUsername(string username)
    {
        username = InputSanitizer.Sanitize(username);

        // Username: 3-20 chars, letters, numbers, underscores only
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.");

        if (username.Length < 3 || username.Length > 20)
            return (false, "Username must be between 3 and 20 characters.");

        if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            return (false, "Username can only contain letters, numbers, and underscores.");

        return (true, string.Empty);
    }

    public static (bool IsValid, string ErrorMessage) ValidateEmail(string email)
    {
        email = InputSanitizer.Sanitize(email);

        // Basic email format check
        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email is required.");

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return (false, "Email format is invalid.");

        return (true, string.Empty);

    }

}
