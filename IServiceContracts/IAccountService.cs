using UserService.DTO;
using UserService.DTOs;

namespace UserService.IServiceContracts
{
    public interface IAccountService
    {
        Task<AuthenticationResponse> Login(LoginDTO loginDto);
    }
}
