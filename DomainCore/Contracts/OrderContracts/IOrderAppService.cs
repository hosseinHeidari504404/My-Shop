using DomainCore.Dtos.OrderDtos;
using DomainCore.Dtos.Z.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.OrderContracts
{
    public interface IOrderAppService
    {
        Task<ResultDto<bool>> MakeOrder(CreateOrderDto orderDto, CancellationToken cancellationToken);
    }
}
