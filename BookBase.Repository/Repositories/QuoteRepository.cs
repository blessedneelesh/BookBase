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
                SELECT id,
                       book_id AS BookId,
                       chapter_id AS ChapterId,
                       category_id AS CategoryId,
                       content,
                       page_number AS PageNumber,
                       stars,
                       array_to_string(tags, ',') AS Tags,
                       insight,
                       deep_explanation AS DeepExplanation
                FROM quote
                WHERE book_id = @BookId";

            var quotes = await connection.QueryAsync<QuoteDto>(sql, new { BookId = bookId });

            return quotes.ToList();
        }
    }
}
