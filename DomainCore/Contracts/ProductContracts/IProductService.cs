using DomainCore.Dtos.ProductDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.ProductContracts
{
    public interface IProductService
    {
        Task<GetProductDto?> Get(int Id, CancellationToken cancellationToken);
        Task<List<GetProductDto>> GetAll(CancellationToken cancellationToken);
        Task<List<GetProductDto>> GetCategoryProducts(int categoryId, CancellationToken cancellationToken);
        Task<int> GetProductCount(int productId, CancellationToken cancellationToken);
        Task<bool> UpdateCount(int productId, int count, CancellationToken cancellationToken);
    }
}
