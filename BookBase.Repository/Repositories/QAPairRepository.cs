using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using Dapper;
using System.Data;

namespace BookBase.Repository.Repositories
{
    public class QAPairRepository : IQAPairRepository
    {
        private readonly IRepositoryContext _repositoryContext;

        public QAPairRepository(IRepositoryContext repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<List<QAPairDto>> GetAllQAPairByBookId(int bookId)
        {
            using IDbConnection connection = _repositoryContext.GetDatabaseConnection();

            const string sql = @"
                SELECT id,
                       book_id AS BookId,
                       chapter_id AS ChapterId,
                       question,
                       answer,
                       stars
                FROM qa_pair
                WHERE book_id = @BookId";

            var qaPairs = await connection.QueryAsync<QAPairDto>(sql, new { BookId = bookId });

            return qaPairs.ToList();
        }
    }
}
