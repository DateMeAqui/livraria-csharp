using BookstoreManager.Communication.Requests;
using BookstoreManager.Communication.Responses;
using BookstoreManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreManager.Controllers
{
    public class BookController : BaseController
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseBookRegistered), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
        public IActionResult CreateBook([FromBody] RequestBookJson request)
        {
            // Validação de duplicidade - verifica se já existe um livro com o mesmo título
            var existingBook = books.Find(b => 
                b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase));
            
            if (existingBook != null)
            {
                return Conflict(new ResponseErrorJson("Já existe um livro cadastrado com este título"));
            }

            var newBook = new Book
            {
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Genre = request.Genre.Trim(),
                Price = request.Price,
                Stock = request.Stock,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            books.Add(newBook);

            var responseNewBook = new ResponseBookRegistered
            {
                Id = newBook.Id,
                Title = newBook.Title
            };
            return Created("", responseNewBook);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult GetBook()
        {
            
            return Ok(books); 
        }

        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult GetBookById(Guid id)
        {
            Book? book = books.Find(bookResponse => bookResponse.Id == id);
            if (book == null)
            {
                return NotFound(new ResponseErrorJson("Livro não encontrado"));
            }
            return Ok(book);
        }

        [HttpPatch]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseBookRegistered), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
        public IActionResult UpdateBookById(Guid id, [FromBody] RequestBookJson request)
        {
            Book? book = books.Find(bookResponse => bookResponse.Id == id);
            if (book == null)
            {
                return NotFound(new ResponseErrorJson("Livro não encontrado"));
            }

            // Validação de duplicidade - verifica se outro livro já tem este título
            var duplicateBook = books.Find(b => 
                b.Id != id && b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase));
            
            if (duplicateBook != null)
            {
                return Conflict(new ResponseErrorJson("Já existe outro livro cadastrado com este título"));
            }

            book.Title = request.Title.Trim();
            book.UpdatedAt = DateTime.UtcNow;

            return NoContent();
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseBookRegistered), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
        public IActionResult UpdateTotalBookById(Guid id, [FromBody] RequestBookJson request)
        {
            Book? book = books.Find(bookResponse => bookResponse.Id == id);
            if (book == null)
            {
                return NotFound(new ResponseErrorJson("Livro não encontrado"));
            }

            // Validação de duplicidade - verifica se outro livro já tem este título
            var duplicateBook = books.Find(b => 
                b.Id != id && b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase));
            
            if (duplicateBook != null)
            {
                return Conflict(new ResponseErrorJson("Já existe outro livro cadastrado com este título"));
            }

            book.Title = request.Title.Trim();
            book.Author = request.Author.Trim();
            book.Genre = request.Genre.Trim();
            book.Price = request.Price;
            book.Stock = request.Stock;
            book.UpdatedAt = DateTime.UtcNow;

            var responseUpdatedBook = new ResponseBookRegistered
            {
                Id = book.Id,
                Title = book.Title
            };
            return Ok(responseUpdatedBook); 
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult DeleteBookById(Guid id)
        {
            Book? book = books.Find(bookResponse => bookResponse.Id == id);
            if (book == null)
            {
                return NotFound(new ResponseErrorJson("Livro não encontrado"));
            }
            books.Remove(book);
            return NoContent();
        }
    }
}
