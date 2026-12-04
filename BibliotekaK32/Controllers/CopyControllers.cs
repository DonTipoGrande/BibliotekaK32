using Microsoft.AspNetCore.Mvc;
using BibliotekaK32.Models;
using BibliotekaK32.DTOs;
using BibliotekaK32.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaK32.Controllers
{
    [Route("copies")]
    [ApiController]
    public class CopyControllers : ControllerBase
    {

        private readonly LibraryContext _context;
        public CopyControllers(LibraryContext context) 
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CopyOutputDTO>>> GetCopy(int? bookId)
        {

            var query = _context.Copies.AsNoTracking();

            if (bookId.HasValue)
            {
                query = query.Where(c=>c.BookId == bookId);
            }

            var copy = await query
                .Select(c => new CopyOutputDTO
                {
                    Id = c.Id,
                    Book = new BookOutputDTO
                    {
                        Id = c.Book.Id,
                        Title = c.Book.Title,
                        Year = c.Book.Year,
                        Author = new AuthorOutputDTO
                        {
                            Id = c.Book.Author.Id,
                            FirstName = c.Book.Author.FirstName,
                            LastName = c.Book.Author.LastName
                        }
                    }
                }).ToListAsync();

            return Ok(copy);//200
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CopyOutputDTO>> GetCopyViaId(long id)
        {
            if (id < int.MinValue || id > int.MaxValue) return NotFound();//404

           var copy = await _context.Copies
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CopyOutputDTO{ 
                    Id = c.Id,
                    Book = new BookOutputDTO
                    {
                        Id = c.Book.Id,
                        Title= c.Book.Title,
                        Year = c.Book.Year,
                        Author = new AuthorOutputDTO
                        {
                            Id = c.Book.Author.Id,
                            FirstName = c.Book.Author.FirstName,
                            LastName= c.Book.Author.LastName
                        }
                    }
                }).FirstOrDefaultAsync();

                if (copy == null) return NotFound();//404
                return Ok(copy);
        }

        [HttpPost]
        public async Task<ActionResult<CopyOutputDTO>> NewCopy (CopyInputDTO dto)
        { 

            var book = await _context.Books.FindAsync(dto.BookId!.Value);
            if (book == null) return BadRequest("Book not found");//400

            var author = await _context.Authors.FindAsync(book.AuthorId);
            if (author == null) return BadRequest("Author not found");//400

            var copy = new Copy
            {
                BookId = book.Id,
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            var output = new CopyOutputDTO
            {
                Id = copy.Id,
                Book = new BookOutputDTO
                {
                    Id = book.Id,
                    Title = book.Title,
                    Year = book.Year,
                    Author = new AuthorOutputDTO
                    {
                        Id = author.Id,
                        FirstName= author.FirstName,
                        LastName = author.LastName
                    }
                }
            };
            return CreatedAtAction(nameof(GetCopyViaId), new {id = copy.Id} ,output);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCopy(CopyInputDTO dto, long id)
        {

            if (id < int.MinValue || id > int.MaxValue) return NotFound();

            var copy =await _context.Copies.FindAsync((int)id);
            if (copy == null) return NotFound();//404

            var book = await _context.Books.FindAsync(dto.BookId!.Value);
            if (book == null) return BadRequest();//400

            copy.BookId = dto.BookId!.Value;
            
            await _context.SaveChangesAsync();

            return NoContent();//204

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(long id)
        {
            if (id <int.MinValue || id > int.MaxValue) return NotFound();//404

            var copy = await _context.Copies.FindAsync((int)id);
            if (copy == null) return NotFound();///404

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent(); //204
        }

    }
}
