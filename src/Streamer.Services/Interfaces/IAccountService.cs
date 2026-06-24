using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface IAccountService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
