using MISA.Core.DTOs;

namespace MISA.Core.Interfaces.Service;

public interface IUserService
{
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserResponseDto> RegisterAsync(UserCreateDto createDto);
    Task<UserResponseDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto> UpdateAsync(Guid id, UserUpdateDto updateDto);
    Task<bool> DeleteAsync(Guid id);
}
