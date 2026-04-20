namespace FlowBoard.Auth.Config
{
    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public int ExpiryHours { get; set; } = 24;
    }
}