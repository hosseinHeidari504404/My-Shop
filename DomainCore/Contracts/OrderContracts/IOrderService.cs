using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.OrderContracts
{
    public interface IOrderService
    {
        Task<int> Create(int userId, decimal totalPrice, CancellationToken cancellationToken);
    }
}
