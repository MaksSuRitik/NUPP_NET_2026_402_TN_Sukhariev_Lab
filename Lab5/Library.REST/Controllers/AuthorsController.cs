using Library.Common;
using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly ICrudServiceAsync<AuthorModel> _service;

        public AuthorsController(ICrudServiceAsync<AuthorModel> service)
        {
            _service = service;
        }

        // Перегляд списку авторів доступний усім без авторизації
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuthorRestModel>>> GetAll(int? page, int? amount)
        {
            var items = (page.HasValue && amount.HasValue)
                ? await _service.ReadAllAsync(page.Value, amount.Value)
                : await _service.ReadAllAsync();

            var result = items.Select(a => new AuthorRestModel
            {
                Id = a.Id,
                ExternalId = a.ExternalId,
                FullName = a.FullName,
                Country = a.Country,
                BirthYear = a.BirthYear
            });

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthorRestModel>> GetById(Guid id)
        {
            var author = await _service.ReadAsync(id);
            if (author == null)
                return NotFound();

            return Ok(new AuthorRestModel
            {
                Id = author.Id,
                ExternalId = author.ExternalId,
                FullName = author.FullName,
                Country = author.Country,
                BirthYear = author.BirthYear
            });
        }

        // Додавати авторів можуть лише бібліотекар або адмін
        [HttpPost]
        [Authorize(Roles = "Librarian,Admin")]
        public async Task<ActionResult<AuthorRestModel>> Create(CreateAuthorModel model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName))
                return BadRequest("Потрібно вказати ім'я автора.");

            var author = new AuthorModel
            {
                ExternalId = Guid.NewGuid(),
                FullName = model.FullName,
                Country = model.Country,
                BirthYear = model.BirthYear
            };

            await _service.CreateAsync(author);
            await _service.SaveAsync();

            var created = new AuthorRestModel
            {
                Id = author.Id,
                ExternalId = author.ExternalId,
                FullName = author.FullName,
                Country = author.Country,
                BirthYear = author.BirthYear
            };

            return CreatedAtAction(nameof(GetById), new { id = created.ExternalId }, created);
        }

        // Редагувати авторів можуть лише бібліотекар або адмін
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Librarian,Admin")]
        public async Task<ActionResult<AuthorRestModel>> Update(Guid id, CreateAuthorModel model)
        {
            var author = await _service.ReadAsync(id);
            if (author == null)
                return NotFound();

            author.FullName = model.FullName;
            author.Country = model.Country;
            author.BirthYear = model.BirthYear;

            await _service.UpdateAsync(author);
            await _service.SaveAsync();

            return Ok(new AuthorRestModel
            {
                Id = author.Id,
                ExternalId = author.ExternalId,
                FullName = author.FullName,
                Country = author.Country,
                BirthYear = author.BirthYear
            });
        }

        // Видаляти авторів може тільки адміністратор
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var author = await _service.ReadAsync(id);
            if (author == null)
                return NotFound();

            await _service.RemoveAsync(author);
            await _service.SaveAsync();

            return NoContent();
        }
    }
}
