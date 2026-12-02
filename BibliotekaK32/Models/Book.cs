namespace BibliotekaK32.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!; // Właściwość nawigacyjna do autora książki
        public ICollection<Copy> Copies { get; set; } = new List<Copy>();


    }
}
