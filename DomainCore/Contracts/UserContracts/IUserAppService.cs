using DomainCore.Dtos.UserDtos;
using DomainCore.Dtos.Z.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.UserContracts
{
    public interface IUserAppService
    {
        Task<ResultDto<UserLoginDto>> Login(string username, string password, CancellationToken cancellationToken);
        Task<decimal> GetUserWalletBalance(int userId, CancellationToken cancellationToken);
    }
}
