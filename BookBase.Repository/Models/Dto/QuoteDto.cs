namespace BookBase.Repository.Models.Dto
{
    public class QuoteDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public int ChapterId { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        //public decimal PageNumber { get; set; }

        public int Stars { get; set; }

        public string Tags { get; set; } = string.Empty;

        public string Insight { get; set; } = string.Empty;

        public string DeepExplanation { get; set; } = string.Empty;
    }
}
