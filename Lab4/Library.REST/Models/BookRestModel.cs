namespace Library.REST.Models
{
    public class BookRestModel
    {
        public int Id { get; set; }
        public Guid ExternalId { get; set; }
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public int PageCount { get; set; }
        public string CoverType { get; set; } = "";
        public string ShelfNumber { get; set; } = "";
        public int AuthorId { get; set; }
    }

    // Модель для створення і зміни книги без зайвих полів Id та ExternalId
    public class CreateBookModel
    {
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public int PageCount { get; set; }
        public string CoverType { get; set; } = "";
        public string ShelfNumber { get; set; } = "";
        public int AuthorId { get; set; }
    }
}
