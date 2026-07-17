using BookBase.Repository.Models.Dto;

namespace BookBase.Services.Abstractions
{
    public interface IQAPairService
    {
        Task<List<QAPairDto>> GetAllQAPairByBookId(int bookId);
    }
}
