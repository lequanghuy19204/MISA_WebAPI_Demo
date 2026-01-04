using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MISA.Core.DTOs;
using MISA.Core.Entities;
using MISA.Core.Exceptions;
using MISA.Core.Interfaces.Repository;
using MISA.Core.Interfaces.Service;

namespace MISA.Core.Services;

public class UserService(
    IUserRepository userRepository,
    string jwtSecret,
    string jwtIssuer,
    string jwtAudience,
    int jwtExpirationMinutes = 60) : IUserService
{
    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        var user = await userRepository.GetByUserNameAsync(loginDto.UserName);
        
        if (user == null)
        {
            throw new NotFoundException("Tài khoản không tồn tại");
        }

        if (!user.IsActive)
        {
            throw new ConflictException("Tài khoản đã bị vô hiệu hóa");
        }

        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            throw new ConflictException("Mật khẩu không chính xác");
        }

        var token = GenerateJwtToken(user);
        var expiresAt = DateTime.UtcNow.AddMinutes(jwtExpirationMinutes);

        return new LoginResponseDto
        {
            Token = token,
            UserName = user.UserName,
            Email = user.Email,
            ExpiresAt = expiresAt
        };
    }

    public async Task<UserResponseDto> RegisterAsync(UserCreateDto createDto)
    {
        if (await userRepository.ExistsByUserNameAsync(createDto.UserName))
        {
            throw new ConflictException("Tên đăng nhập đã tồn tại");
        }

        if (await userRepository.ExistsByEmailAsync(createDto.Email))
        {
            throw new ConflictException("Email đã được sử dụng");
        }

        var user = new User
        {
            UserName = createDto.UserName,
            Email = createDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var id = await userRepository.CreateAsync(user);
        user.Id = id;

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto?> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id);
        return user != null ? MapToResponseDto(user) : null;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();
        return users.Select(MapToResponseDto);
    }

    public async Task<UserResponseDto> UpdateAsync(Guid id, UserUpdateDto updateDto)
    {
        var user = await userRepository.GetByIdAsync(id);
        
        if (user == null)
        {
            throw new NotFoundException("Tài khoản không tồn tại");
        }

        if (user.UserName != updateDto.UserName && 
            await userRepository.ExistsByUserNameAsync(updateDto.UserName))
        {
            throw new ConflictException("Tên đăng nhập đã tồn tại");
        }

        if (user.Email != updateDto.Email && 
            await userRepository.ExistsByEmailAsync(updateDto.Email))
        {
            throw new ConflictException("Email đã được sử dụng");
        }

        user.UserName = updateDto.UserName;
        user.Email = updateDto.Email;
        user.IsActive = updateDto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await userRepository.UpdateAsync(user);

        return MapToResponseDto(user);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id);
        
        if (user == null)
        {
            throw new NotFoundException("Tài khoản không tồn tại");
        }

        return await userRepository.DeleteAsync(id);
    }

    private string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserResponseDto MapToResponseDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
