using DomainCore.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.UserContracts
{
    public interface IUserRepository
    {
        Task<UserLoginDto> Login(string username, string password, CancellationToken cancellationToken);
        Task<decimal> GetUserWalletBalance(int userId, CancellationToken cancellationToken);
    }
}
