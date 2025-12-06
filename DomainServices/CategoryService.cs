using DomainCore.Contracts.CategoryContracts;
using DomainCore.Dtos.CategoryDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainServices
{
    public class CategoryService(ICategoryRepository _repo) : ICategoryService
    {
        public Task<List<GetCategoryDto>> GetAll(CancellationToken cancellationToken)
        {
            return _repo.GetAll(cancellationToken);
        }

        public Task<GetCategoryDto?> GetById(int id, CancellationToken cancellationToken)
        {
            return _repo.GetById(id, cancellationToken);
        }
    }
}
