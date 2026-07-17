using BookBase.Repository.Models.Dto;

namespace BookBase.Services.Abstractions
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetCategoriesByBookId(int bookId);
    }
}
