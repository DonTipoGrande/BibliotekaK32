using Microsoft.AspNetCore.Mvc;
using BibliotekaK32.Models;
using BibliotekaK32.DTOs;
using Microsoft.AspNetCore.Authorization;
using BibliotekaK32.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ExceptionServices;

namespace BibliotekaK32.Controllers
{
    [Route("authors")]
    [ApiController]//RESTAPI syignal -> auto validation of DTO's
    public class AuthorsControllers : ControllerBase
    {

        private readonly LibraryContext _context;

        public AuthorsControllers(LibraryContext context)
        {
            _context = context;
        }


        [HttpGet] //customer side
        public async Task<ActionResult<IEnumerable<AuthorOutputDTO>>> GetAuthors()//serwer side
        {
            var author = await _context.Authors
                .AsNoTracking()
                .Select(x => new AuthorOutputDTO 
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName
            }).ToListAsync();

            return Ok(author);

        }

        [HttpGet("{id}")] // wyszukanie po id
        public async Task<ActionResult<AuthorOutputDTO>> GetAuthor(long id)
        {

            if (id < int.MinValue || id > int.MaxValue) return NotFound();

            var author = await _context.Authors
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new AuthorOutputDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName
                }).FirstOrDefaultAsync();

            if (author == null) return NotFound(); 

                
            return Ok(author);
        }


        [HttpPost] // dodanie Autora przez POST
        public async Task<ActionResult<AuthorOutputDTO>> CreateAuthor(AuthorInputDTO dto)
        {
            var author = new Author//creating object
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            //adding to database and save
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            var output = new AuthorOutputDTO //packing output for customer
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName
            };

            return CreatedAtAction(nameof(GetAuthor), new {id= author.Id}, output);//201 created
           
        }

        [HttpPut("{id}")]//aktualizacja systemu przez PUT
        public async Task<IActionResult> CreateAuthorID(AuthorInputDTO input, long id)
        {
            if(id< int.MinValue || id > int.MaxValue) return NotFound();

            var author = await _context.Authors.FindAsync((int)id);
            if (author == null) return NotFound();

            author.FirstName = input.FirstName;
            author.LastName = input.LastName;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(long id)
        {

            if(id<int.MinValue || id > int.MaxValue) return NotFound();

            var author = await _context.Authors.FindAsync((int)id);
            if (author == null) return NotFound();

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();

        }
    }
}
