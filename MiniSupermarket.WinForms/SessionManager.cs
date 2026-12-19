namespace MiniSupermarket.WinForms;

internal static class SessionManager
{
    public static string? JwtToken { get; private set; }
    public static string? CurrentRole { get; private set; }

    public static void StartSession(string jwtToken, string currentRole)
    {
        JwtToken = jwtToken;
        CurrentRole = currentRole;
    }

    public static void Clear()
    {
        JwtToken = null;
        CurrentRole = null;
    }
}
