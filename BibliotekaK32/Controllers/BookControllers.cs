using Microsoft.AspNetCore.Mvc;
using BibliotekaK32.Models;
using BibliotekaK32.DTOs;
using Microsoft.AspNetCore.Authorization;
using BibliotekaK32.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ExceptionServices;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace BibliotekaK32.Controllers
{
    [Route("books")]
    [ApiController]
    public class BookControllers : ControllerBase
    {



        private readonly LibraryContext _context;

        public BookControllers(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookOutputDTO>>> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books.AsNoTracking();

            if (authorId.HasValue)
            {
                query = query.Where(x => x.AuthorId == authorId.Value);
            }

            var books = await query
                .Select(x => new BookOutputDTO
                {
                    Id = x.Id,
                    Title = x.Title,
                    Year = x.Year,
                    Author = new AuthorOutputDTO
                    {
                        Id = x.Author.Id,
                        FirstName = x.Author.FirstName,
                        LastName = x.Author.LastName
                    }
                })
                .ToListAsync();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookOutputDTO>> GetBookViaId(long id)
        {
            if (id < int.MinValue || id > int.MaxValue) return NotFound();

            var book = await _context.Books
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new BookOutputDTO
                {
                    Id = x.Id,
                    Title = x.Title,
                    Year = x.Year,
                    Author = new AuthorOutputDTO
                    {
                        Id = x.Author.Id,
                        FirstName = x.Author.FirstName,
                        LastName = x.Author.LastName
                    }
                })
                .FirstOrDefaultAsync();

            if (book == null) return NotFound();//404

            return Ok(book);//200
        }



        [HttpPost]
        public async Task<ActionResult<BookOutputDTO>> CreateBook(BookInputDTO dto)
        {
            var author = await _context.Authors.FindAsync(dto.AuthorId!.Value);
            if (author == null) return BadRequest("Author not found");

            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year!.Value,
                AuthorId = dto.AuthorId!.Value
            };
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var output = new BookOutputDTO
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = new AuthorOutputDTO
                {
                    Id = author.Id,
                    FirstName = author.FirstName,
                    LastName = author.LastName
                }

            };
            return CreatedAtAction(nameof(GetBookViaId), new { id = book.Id }, output);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(BookInputDTO dto, long id)
        {
            if (id < int.MinValue || id > int.MaxValue) return NotFound();//404

            var book = await _context.Books.FindAsync((int)id);
            if (book == null) return NotFound();//czm tu nie bad request

            var author = await _context.Authors.FindAsync(dto.AuthorId!.Value);
            if (author == null) return BadRequest();


            book.Title = dto.Title;
            book.Year = dto.Year!.Value;
            book.AuthorId = dto.AuthorId!.Value;

            await _context.SaveChangesAsync();

            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(long id)
        {
            if(id < int.MinValue|| id > int.MaxValue ) return NotFound();
            
            var book = await _context.Books.FindAsync((int)id);
            if(book == null) return NotFound();//404

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();//204
        }

    } 
}
