using BookBase.Repository.Models.Dto;

namespace BookBase.Services.Abstractions
{
    public interface IQuoteService
    {
        Task<List<QuoteDto>> GetAllQuoteByBookId(int bookId);
    }
}
