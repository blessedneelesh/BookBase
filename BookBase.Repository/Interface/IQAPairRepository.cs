using BookBase.Repository.Models.Dto;

namespace BookBase.Repository.Interface
{
    public interface IQAPairRepository
    {
        Task<List<QAPairDto>> GetAllQAPairByBookId(int bookId);
    }
}
