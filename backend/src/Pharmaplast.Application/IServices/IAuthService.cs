using Pharmaplast.Application.DTOs.Auth;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    public interface IAuthService
    {
        Task<ServiceResult<LoginResponse>> LoginAsync(LoginRequest request);
    }
}
