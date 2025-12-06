using Db_Infra.DbHandeller;
using DomainCore.Contracts.OrderContracts;
using DomainCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataRepo
{
    public class OrderRepository(AppDbContext _context) : IOrderRepository
    {
        public async Task<int> Create(int userId, decimal totalPrice, CancellationToken cancellationToken)
        {
            var entity = new Order
            {
                UserId = userId,
                TotalPrice = totalPrice,
            };
            await _context.Orders.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}
