using BookBase.Repository.Models.Dto;

namespace BookBase.Repository.Interface
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetCategoriesByBookId(int bookId);
    }
}
