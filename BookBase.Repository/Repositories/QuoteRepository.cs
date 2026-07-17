using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using Dapper;
using System.Data;

namespace BookBase.Repository.Repositories
{
    public class QuoteRepository : IQuoteRepository
    {
        private readonly IRepositoryContext _repositoryContext;

        public QuoteRepository(IRepositoryContext repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<List<QuoteDto>> GetAllQuoteByBookId(int bookId)
        {
            using IDbConnection connection = _repositoryContext.GetDatabaseConnection();

            const string sql = @"
                SELECT q.id AS Id,
                       book_id AS BookId,
                       chapter_id AS ChapterId,
                       category_id AS CategoryId,
                       c.name AS CategoryName,
                       content,
                       page_number AS PageNumber,
                       stars,
                       array_to_string(tags, ',') AS Tags,
                       insight,
                       deep_explanation AS DeepExplanation
                FROM quote q
                INNER JOIN category c ON q.category_id = c.id
                WHERE q.book_id = @BookId";

            var quotes = await connection.QueryAsync<QuoteDto>(sql, new { BookId = bookId });

            return quotes.ToList();
        }
    }
}
