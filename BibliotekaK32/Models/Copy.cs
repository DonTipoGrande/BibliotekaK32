namespace BibliotekaK32.Models
{
    public class Copy
    {

        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!; // Właściwość nawigacyjna do książki


    }
}
