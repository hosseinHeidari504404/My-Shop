using DomainCore.Dtos.OrderItemDtos;
using DomainCore.Dtos.Z.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.OrderItemContracts
{
    public interface IOrderItemAppService
    {
        Task<ResultDto<bool>> Add(List<CreateOrderItemDto> orderItems, CancellationToken cancellationToken);
    }
}
