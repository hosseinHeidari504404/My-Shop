using DomainCore.Dtos.CategoryDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainCore.Contracts.CategoryContracts
{
    public interface ICategoryRepository
    {
        Task<List<GetCategoryDto>> GetAll(CancellationToken cancellationToken);
        Task<GetCategoryDto?> GetById(int id, CancellationToken cancellationToken);
    }
}
