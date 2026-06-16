using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BookBase.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet($"{nameof(GetCategoriesByBookId)}/{{bookId:int}}")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategoriesByBookId(int bookId)
        {
            var categories = await _categoryService.GetCategoriesByBookId(bookId);
            return Ok(categories);
        }
    }
}
