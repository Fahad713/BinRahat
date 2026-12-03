namespace BinRahat.Web.Models.DTOs.Account;

/// <summary>The signed-in person's own details.</summary>
public class ProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>What the profile form can change (the email is the sign-in name and stays as it is).</summary>
public class UpdateProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ResetPasswordDto
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>
/// Result of "forgot password". The page always says the same thing (so nobody can test which emails have
/// accounts). While email is in test mode in Development, <see cref="DevelopmentLink"/> carries the link.
/// </summary>
public class PasswordResetRequestResultDto
{
    public string? DevelopmentLink { get; set; }
}
