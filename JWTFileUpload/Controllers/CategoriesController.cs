using JWTFileUpload.DTOs;
using JWTFileUpload.Models;
using JWTFileUpload.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTFileUpload.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly InMemoryDataStore _db;

        public CategoriesController(InMemoryDataStore db)
        {
            _db = db;
        }

        [HttpGet]
        public ActionResult<ApiResponse<IEnumerable<Category>>> Get()
            => Ok(ApiResponse<IEnumerable<Category>>.Ok(_db.GetCategories()));

        [HttpGet("{id:int}")]
        public ActionResult<ApiResponse<Category?>> Get(int id)
        {
            var c = _db.GetCategory(id);
            if (c == null) return NotFound(ApiResponse<Category?>.Fail("Not found"));
            return Ok(ApiResponse<Category?>.Ok(c));
        }

        [Authorize]
        [HttpPost]
        public ActionResult<ApiResponse<Category>> Create([FromBody] Category c)
        {
            var created = _db.AddCategory(c);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, ApiResponse<Category>.Ok(created, "Created"));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public ActionResult<ApiResponse<string>> Update(int id, [FromBody] Category c)
        {
            c.Id = id;
            if (_db.UpdateCategory(c)) return Ok(ApiResponse<string>.Ok("OK", "Updated"));
            return NotFound(ApiResponse<string>.Fail("Not found"));
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public ActionResult<ApiResponse<string>> Delete(int id)
        {
            if (_db.DeleteCategory(id)) return Ok(ApiResponse<string>.Ok("OK", "Deleted"));
            return BadRequest(ApiResponse<string>.Fail("Delete failed. Is it used by a book?"));
        }
    }
}
