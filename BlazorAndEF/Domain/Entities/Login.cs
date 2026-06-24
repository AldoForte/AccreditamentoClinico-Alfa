namespace BlazorAndEF.Domain.Entities;

public class Login : AuditableEntity
{
    public int LoginId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SystemRoleId { get; set; }
    public SystemRole SystemRole { get; set; } = null!;
    public int HumanResourceId { get; set; }
    public HumanResource HumanResource { get; set; } = null!;
}