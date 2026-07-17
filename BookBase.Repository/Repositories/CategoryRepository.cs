using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using Dapper;
using System.Data;

namespace BookBase.Repository.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IRepositoryContext _repositoryContext;

        public CategoryRepository(IRepositoryContext repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<List<CategoryDto>> GetCategoriesByBookId(int bookId)
        {
            using IDbConnection connection = _repositoryContext.GetDatabaseConnection();

            const string sql = @"
            SELECT DISTINCT
                c.id,
                c.name,
                c.description
            FROM category c
            INNER JOIN quote q
                ON q.category_id = c.id
            WHERE q.book_id = @BookId";

            var categories = await connection.QueryAsync<CategoryDto>(sql, new { BookId = bookId });

            return categories.ToList();
        }
    }
}
