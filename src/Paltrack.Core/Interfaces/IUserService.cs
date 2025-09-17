using Paltrack.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paltrack.Core.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, string ipAddress, string userAgent);
    }

}
