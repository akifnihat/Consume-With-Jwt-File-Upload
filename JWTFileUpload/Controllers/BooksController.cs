using JWTFileUpload.DTOs;
using JWTFileUpload.Helpers;
using JWTFileUpload.Models;
using JWTFileUpload.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTFileUpload.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly InMemoryDataStore _db;
        private readonly FileHelper _files;

        public BooksController(InMemoryDataStore db, FileHelper files)
        {
            _db = db;
            _files = files;
        }

        [HttpGet]
        public ActionResult<ApiResponse<IEnumerable<Book>>> Get()
            => Ok(ApiResponse<IEnumerable<Book>>.Ok(_db.GetBooks()));

        [HttpGet("{id:int}")]
        public ActionResult<ApiResponse<Book?>> Get(int id)
        {
            var b = _db.GetBook(id);
            if (b == null) return NotFound(ApiResponse<Book?>.Fail("Not found"));
            return Ok(ApiResponse<Book?>.Ok(b));
        }

        [Authorize]
        [HttpPost]
        [RequestSizeLimit(20_000_000)]
        public async Task<ActionResult<ApiResponse<Book>>> Create([FromForm] BookCreateDto dto)
        {
            if (_db.GetCategory(dto.CategoryId) == null)
                return BadRequest(ApiResponse<Book>.Fail("Invalid category"));

            string? fileName = null;
            if (dto.Image != null)
            {
                fileName = await _files.SaveAsync(dto.Image);
            }

            var created = _db.AddBook(new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                CategoryId = dto.CategoryId,
                ImageFileName = fileName
            });

            return CreatedAtAction(nameof(Get), new { id = created.Id }, ApiResponse<Book>.Ok(created, "Created"));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [RequestSizeLimit(20_000_000)]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromForm] BookUpdateDto dto)
        {
            var existing = _db.GetBook(id);
            if (existing == null) return NotFound(ApiResponse<string>.Fail("Not found"));

            string? fileName = existing.ImageFileName;
            if (dto.RemoveImage)
            {
                _files.Delete(existing.ImageFileName);
                fileName = null;
            }
            if (dto.Image != null)
            {
                _files.Delete(existing.ImageFileName);
                fileName = await _files.SaveAsync(dto.Image);
            }

            var ok = _db.UpdateBook(new Book
            {
                Id = id,
                Title = dto.Title,
                Author = dto.Author,
                CategoryId = dto.CategoryId,
                ImageFileName = fileName
            });
            if (!ok) return BadRequest(ApiResponse<string>.Fail("Update failed"));
            return Ok(ApiResponse<string>.Ok("OK", "Updated"));
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public ActionResult<ApiResponse<string>> Delete(int id)
        {
            var existing = _db.GetBook(id);
            if (existing == null) return NotFound(ApiResponse<string>.Fail("Not found"));
            _files.Delete(existing.ImageFileName);
            if (_db.DeleteBook(id)) return Ok(ApiResponse<string>.Ok("OK", "Deleted"));
            return BadRequest(ApiResponse<string>.Fail("Delete failed"));
        }
    }
}
