using DomainCore.Dtos.ProductDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.ProductContracts
{
    public interface IProductRepository
    {
        Task<List<GetProductDto>> GetAll(CancellationToken cancellationToken);
        Task<GetProductDto?> GetDetails(int id, CancellationToken cancellationToken);
        Task<List<GetProductDto>> GetCategoryProducts(int categoryId, CancellationToken cancellationToken);
        Task<int> GetProductCount(int productId, CancellationToken cancellationToken);
        Task<bool> UpdateCount(int productId, int count, CancellationToken cancellationToken);
    }
}
