namespace PlayverseArena.Core.Utilities
{
    public class AppSettings
    {
        public ConnectionStrings ConnectionStrings { get; set; } = new();
        public JwtSettings Jwt { get; set; } = new();
    }

    public class ConnectionStrings
    {
        public string Dbcs { get; set; } = string.Empty;
    }

    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public double Expiration { get; set; }
    }
}
