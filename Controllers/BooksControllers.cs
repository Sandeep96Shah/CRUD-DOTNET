using Microsoft.AspNetCore.Mvc;
using BookApi.Models;
using BookApi.Repositories;

namespace BookApi.Controllers{
    
    [ApiController]
    [Route("api/[controller]")]

    public class BooksController : ControllerBase{
        private readonly BookRepository _repository = new BookRepository();

        // GET - api/books
        [HttpGet]
        public IActionResult GetAll(){
            var books =  _repository.GetAll();
            return Ok(books);
        }

        // GET = api/books/id
        [HttpGet("{id}")]
        public IActionResult GetById(int id){
            var book = _repository.GetById(id);

            if(book == null) return NotFound();

            return Ok(book);
        }

        // POST = api/books
        [HttpPost]
        public IActionResult Create(Book book){
            _repository.Add(book);
            return CreatedAtAction(nameof(GetById), new {id = book.Id}, book);
        }

        // PUT - api/books/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, Book book){
            if(id != book.Id) return BadRequest();
            var existing = _repository.GetById(id);
            if(existing == null) return NotFound();
            _repository.Update(book);
            return NoContent();
        }

        // DELETE - api/books/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id){
            var book = _repository.GetById(id);
            if(book == null) return NotFound();
            _repository.Delete(id);
            return NoContent();
        }
    }
}