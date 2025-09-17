namespace Paltrack.Core.Messages;

public class UserLoginMessage
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
}

