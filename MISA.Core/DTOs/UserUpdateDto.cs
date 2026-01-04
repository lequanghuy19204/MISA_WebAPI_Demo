namespace MISA.Core.DTOs;

public class UserUpdateDto
{
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public bool IsActive { get; set; }
}