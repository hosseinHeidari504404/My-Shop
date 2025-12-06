using DomainCore.Dtos.OrderItemDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.OrderItemContracts
{
    public interface IOrderItemRepository
    {
        Task<bool> Add(List<CreateOrderItemDto> OrderItems, CancellationToken cancellationToken);
    }
}
