using BookBase.Repository.Interface;
using BookBase.Repository.Models.Dto;
using BookBase.Services.Abstractions;

namespace BookBase.Services
{
    public class QAPairService : IQAPairService
    {
        private readonly IQAPairRepository _qaPairRepository;

        public QAPairService(IQAPairRepository qaPairRepository)
        {
            _qaPairRepository = qaPairRepository;
        }

        public Task<List<QAPairDto>> GetAllQAPairByBookId(int bookId)
        {
            return _qaPairRepository.GetAllQAPairByBookId(bookId);
        }
    }
}
