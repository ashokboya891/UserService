using UserService.DTO;
using UserService.DTOs;

namespace UserService.IRepoContracts
{
    public interface IAccountRepository
    {
        Task<AuthenticationResponse> Login(LoginDTO loginDto);

    }
}
