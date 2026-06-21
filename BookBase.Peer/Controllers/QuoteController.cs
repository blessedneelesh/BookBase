using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookBase.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class QuoteController : ControllerBase
    {
        private readonly IQuoteService _quoteService;

        public QuoteController(IQuoteService quoteService)
        {
            _quoteService = quoteService;
        }

        [HttpGet($"{nameof(GetAllQuoteByBookId)}/{{bookId:int}}")]
        public async Task<ActionResult<IEnumerable<QuoteDto>>> GetAllQuoteByBookId(int bookId)
        {
            var quotes = await _quoteService.GetAllQuoteByBookId(bookId);
            return Ok(quotes);
        }
    }
}
