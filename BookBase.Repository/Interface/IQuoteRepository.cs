using BookBase.Repository.Models.Dto;

namespace BookBase.Repository.Interface
{
    public interface IQuoteRepository
    {
        Task<List<QuoteDto>> GetAllQuoteByBookId(int bookId);
    }
}
