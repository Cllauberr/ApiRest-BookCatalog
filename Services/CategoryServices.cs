using System;
using api_rest.Communication;
using System.Threading.Tasks;
using api_rest.Domain.Models;
using api_rest.Domain.Services;
using System.Collections.Generic;
using api_rest.Domain.Repositories;
using System.Threading;

namespace api_rest.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Category>> ListAsync(CancellationToken cancellationToken)
        {
            return await _categoryRepository.ListAsync(cancellationToken);
        }

        public async Task<Category?> FindByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _categoryRepository.FindByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Category>> FindByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _categoryRepository.FindByNameAsync(name, cancellationToken);
        }

        public async Task<CategoryResponse> SaveAsync(Category category, CancellationToken cancellationToken)
        {
            await _categoryRepository.AddAsync(category, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return new CategoryResponse(category);
        }

        public async Task<CategoryResponse> UpdateAsync(int id, Category category, CancellationToken cancellationToken)
        {
            var existingCategory = await _categoryRepository.FindByIdAsync(id, cancellationToken);

            if (existingCategory == null)
                return new CategoryResponse("Category not found.");

            existingCategory.Name = category.Name;
            _categoryRepository.Update(existingCategory);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return new CategoryResponse(existingCategory);
        }

        public async Task<CategoryResponse> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var existingCategory = await _categoryRepository.FindByIdAsync(id, cancellationToken);

            if (existingCategory == null)
                return new CategoryResponse("Category not found.");

            _categoryRepository.Remove(existingCategory);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return new CategoryResponse(existingCategory);
        }

    }
}
