using System.Text.RegularExpressions;

namespace WITS_TestApp.Common
{
    public static class UsernameValidator
    {
        private static readonly Regex UsernameRegex =
            new("^[a-zA-Z0-9]{6,30}$", RegexOptions.Compiled);

        public static bool IsValid(string username)
        {
            return !string.IsNullOrWhiteSpace(username)
                   && UsernameRegex.IsMatch(username);
        }
    }

}
