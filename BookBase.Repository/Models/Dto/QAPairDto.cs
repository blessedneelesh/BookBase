namespace BookBase.Repository.Models.Dto
{
    public class QAPairDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public int ChapterId { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;

        public int Stars { get; set; }
    }
}
