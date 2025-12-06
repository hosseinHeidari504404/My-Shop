using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.OrderContracts
{
    public interface IOrderRepository
    {
        Task<int> Create(int userId, decimal totalPrice, CancellationToken cancellationToken);
    }
}
