using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.WalletContracts
{
    public interface IWalletService
    {
        Task<bool> Update(int userId, decimal newAmount, CancellationToken cancellationToken);
    }
}
