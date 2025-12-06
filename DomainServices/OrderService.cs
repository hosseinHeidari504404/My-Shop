using DomainCore.Contracts.OrderContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainServices
{
    public class OrderService(IOrderRepository _repo) : IOrderService
    {
        public async Task<int> Create(int userId, decimal totalPrice, CancellationToken cancellationToken)
        {
            return await _repo.Create(userId, totalPrice, cancellationToken);
        }
    }
}
