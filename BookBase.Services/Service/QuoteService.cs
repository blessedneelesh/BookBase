using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;

namespace BookBase.Services
{
    public class QuoteService : IQuoteService
    {
        private readonly IQuoteRepository _quoteRepository;

        public QuoteService(IQuoteRepository quoteRepository)
        {
            _quoteRepository = quoteRepository;
        }

        public Task<List<QuoteDto>> GetAllQuoteByBookId(int bookId)
        {
            return _quoteRepository.GetAllQuoteByBookId(bookId);
        }
    }
}
