namespace Bigbot.Infrastructure.CustomModal.Models;

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public UserDto User { get; set; } = new();
}

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool AutoBiddingEnabled { get; set; }
    public bool UseAiGeneratedBids { get; set; }
    public bool UseSealedBids { get; set; }
    public int MaxBidsPerDay { get; set; }
    public int MaxBidsPerHour { get; set; }
    public int MinTimeBetweenBids { get; set; }
    public int AiCreditsRemaining { get; set; }
}
