namespace BlazorAndEF.Domain.Entities;

public class Login: AuditableEntity
{
    public int LoginId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RuoloSistemaId { get; set; } 
    public RuoloSistema RuoloSistema { get; set; } = null!;
    public int RisorsaUmanaId { get; set; }
    public RisorsaUmana RisorsaUmana { get; set; } = null!;
}