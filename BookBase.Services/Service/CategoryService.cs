using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;

namespace BookBase.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public Task<List<CategoryDto>> GetCategoriesByBookId(int bookId)
        {
            return _categoryRepository.GetCategoriesByBookId(bookId);
        }
    }
}
