namespace MISA.Core.DTOs;

public class LoginResponseDto
{
    public required string Token { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public DateTime ExpiresAt { get; set; }
}
