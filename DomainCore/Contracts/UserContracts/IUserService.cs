using DomainCore.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.UserContracts
{
    public interface IUserService
    {
        Task<decimal> GetUserWalletBalance(int userId, CancellationToken cancellationToken);
        Task<UserLoginDto> Login(string username, string password, CancellationToken cancellationToken);
    }
}
