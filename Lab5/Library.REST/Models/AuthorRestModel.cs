namespace Library.REST.Models
{
    public class AuthorRestModel
    {
        public int Id { get; set; }
        public Guid ExternalId { get; set; }
        public string FullName { get; set; } = "";
        public string Country { get; set; } = "";
        public int BirthYear { get; set; }
    }

    // Окрема модель для додавання і оновлення без Id та ExternalId
    public class CreateAuthorModel
    {
        public string FullName { get; set; } = "";
        public string Country { get; set; } = "";
        public int BirthYear { get; set; }
    }
}
