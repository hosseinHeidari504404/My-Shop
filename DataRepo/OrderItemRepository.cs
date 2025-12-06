using Db_Infra.DbHandeller;
using DomainCore.Contracts.OrderItemContracts;
using DomainCore.Dtos.OrderItemDtos;
using DomainCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataRepo
{
    public class OrderItemRepository(AppDbContext context) : IOrderItemRepository
    {
        public async Task<bool> Add(List<CreateOrderItemDto> OrderItems, CancellationToken cancellationToken)
        {
            var entities = OrderItems.Select(o => new OrderItem
            {
                ProductId = o.ProductId,
                OrderId = o.OrderId.Value, 
                Count = o.Count,
                UnitPrice = o.UnitPrice

            }).ToList();

            await context.OrderItems.AddRangeAsync(entities, cancellationToken);
            return await context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
