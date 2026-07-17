using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookBase.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class QAPairController : ControllerBase
    {
        private readonly IQAPairService _qaPairService;

        public QAPairController(IQAPairService qaPairService)
        {
            _qaPairService = qaPairService;
        }

        [HttpGet($"{nameof(GetAllQAPairByBookId)}/{{bookId:int}}")]
        public async Task<ActionResult<IEnumerable<QAPairDto>>> GetAllQAPairByBookId(int bookId)
        {
            var qaPairs = await _qaPairService.GetAllQAPairByBookId(bookId);
            return Ok(qaPairs);
        }
    }
}
