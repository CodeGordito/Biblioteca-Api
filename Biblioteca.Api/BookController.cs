using Biblioteca.Application.Contract;
using Biblioteca.Application.Dtos.Book;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService bookService;

        public BookController(IBookService bookService)
        {
            this.bookService = bookService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var result = bookService.GetAll();

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var result = bookService.GetById(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost("Save")]
        public IActionResult Save([FromBody] SaveBookDto dto)
        {
            var result = bookService.Save(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("Update")]
        public IActionResult Update([FromBody] UpdateBookDto dto)
        {
            var result = bookService.Update(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("Remove/{id}")]
        public IActionResult Remove(int id)
        {
            var result = bookService.Remove(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}