using DomainCore.Contracts.CategoryContracts;
using DomainCore.Dtos.CategoryDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainAppServices
{
    public class CategoryAppService(ICategoryService categoryService) : ICategoryAppService
    {
        public Task<List<GetCategoryDto>> GetAll(CancellationToken cancellationToken)
        {
            return categoryService.GetAll(cancellationToken);
        }

        public Task<GetCategoryDto?> GetById(int id, CancellationToken cancellationToken)
        {
            return categoryService.GetById(id, cancellationToken);
        }
    }
}
