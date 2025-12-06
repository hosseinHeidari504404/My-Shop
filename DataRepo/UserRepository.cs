using Db_Infra.DbHandeller;
using DomainCore.Contracts.UserContracts;
using DomainCore.Dtos.UserDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataRepo
{
    public class UserRepository(AppDbContext _context) : IUserRepository
    {
        public async Task<UserLoginDto?> Login(string username, string password, CancellationToken cancellationToken)
        {
            return _context.Users
                .AsNoTracking()
                .Where(u => u.Username == username && u.PasswordHash == password)
                .Select(u => new UserLoginDto
                {
                    UserId = u.Id,
                    UserName = u.Username,
                })
                .FirstOrDefault();
        }
        public async Task<decimal> GetUserWalletBalance(int userId, CancellationToken cancellationToken)
        {
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Wallet.Amount)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
