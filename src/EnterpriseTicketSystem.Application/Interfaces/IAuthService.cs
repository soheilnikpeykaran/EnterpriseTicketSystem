using EnterpriseTicketSystem.Application.DTOs.Auth;
using EnterpriseTicketSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnterpriseTicketSystem.Application.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(RegisterUserDto dto);
        Task<string> LoginAsync(LoginDto dto);
    }
}
