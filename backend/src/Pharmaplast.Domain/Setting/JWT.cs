namespace Pharmaplast.Domain.Setting
{
    /// <summary>Bound from the "JWT" section. Key must come from user-secrets / env var, never committed.</summary>
    public class JWT
    {
        public string Key { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public double DurationInMinutes { get; set; } = 1440;
    }
}
