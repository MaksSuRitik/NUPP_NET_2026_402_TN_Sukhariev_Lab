using Library.Common;
using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly ICrudServiceAsync<PrintedBookModel> _bookService;
        private readonly ICrudServiceAsync<AuthorModel> _authorService;

        public BooksController(
            ICrudServiceAsync<PrintedBookModel> bookService,
            ICrudServiceAsync<AuthorModel> authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        // Перегляд каталогу книг відкритий для всіх
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BookRestModel>>> GetAll(int? page, int? amount)
        {
            var books = (page.HasValue && amount.HasValue)
                ? await _bookService.ReadAllAsync(page.Value, amount.Value)
                : await _bookService.ReadAllAsync();

            var result = books.Select(b => new BookRestModel
            {
                Id = b.Id,
                ExternalId = b.ExternalId,
                Title = b.Title,
                Year = b.Year,
                PageCount = b.PageCount,
                CoverType = b.CoverType,
                ShelfNumber = b.ShelfNumber,
                AuthorId = b.AuthorId
            });

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookRestModel>> GetById(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
                return NotFound();

            return Ok(new BookRestModel
            {
                Id = book.Id,
                ExternalId = book.ExternalId,
                Title = book.Title,
                Year = book.Year,
                PageCount = book.PageCount,
                CoverType = book.CoverType,
                ShelfNumber = book.ShelfNumber,
                AuthorId = book.AuthorId
            });
        }

        // Забронювати книгу може будь-який авторизований користувач (Reader, Librarian або Admin)
        [HttpPost("{id:guid}/borrow")]
        [Authorize(Roles = "Reader,Librarian,Admin")]
        public async Task<IActionResult> Borrow(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
                return NotFound();

            book.IsAvailable = false;
            await _bookService.UpdateAsync(book);
            await _bookService.SaveAsync();

            return Ok(new { message = $"Книгу «{book.Title}» заброньовано користувачем {User.Identity?.Name}." });
        }

        // Додавати книги може лише бібліотекар або адмін
        [HttpPost]
        [Authorize(Roles = "Librarian,Admin")]
        public async Task<ActionResult<BookRestModel>> Create(CreateBookModel model)
        {
            var authors = await _authorService.ReadAllAsync();
            if (!authors.Any(a => a.Id == model.AuthorId))
                return BadRequest("Такого автора немає в базі.");

            var book = new PrintedBookModel
            {
                ExternalId = Guid.NewGuid(),
                Title = model.Title,
                Year = model.Year,
                PageCount = model.PageCount,
                CoverType = model.CoverType,
                ShelfNumber = model.ShelfNumber,
                AuthorId = model.AuthorId
            };

            await _bookService.CreateAsync(book);
            await _bookService.SaveAsync();

            var created = new BookRestModel
            {
                Id = book.Id,
                ExternalId = book.ExternalId,
                Title = book.Title,
                Year = book.Year,
                PageCount = book.PageCount,
                CoverType = book.CoverType,
                ShelfNumber = book.ShelfNumber,
                AuthorId = book.AuthorId
            };

            return CreatedAtAction(nameof(GetById), new { id = created.ExternalId }, created);
        }

        // Змінювати інформацію про книгу може лише бібліотекар або адмін
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Librarian,Admin")]
        public async Task<ActionResult<BookRestModel>> Update(Guid id, CreateBookModel model)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
                return NotFound();

            book.Title = model.Title;
            book.Year = model.Year;
            book.PageCount = model.PageCount;
            book.CoverType = model.CoverType;
            book.ShelfNumber = model.ShelfNumber;
            book.AuthorId = model.AuthorId;

            await _bookService.UpdateAsync(book);
            await _bookService.SaveAsync();

            return Ok(new BookRestModel
            {
                Id = book.Id,
                ExternalId = book.ExternalId,
                Title = book.Title,
                Year = book.Year,
                PageCount = book.PageCount,
                CoverType = book.CoverType,
                ShelfNumber = book.ShelfNumber,
                AuthorId = book.AuthorId
            });
        }

        // Видаляти книги може тільки адміністратор
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
                return NotFound();

            await _bookService.RemoveAsync(book);
            await _bookService.SaveAsync();

            return NoContent();
        }
    }
}
