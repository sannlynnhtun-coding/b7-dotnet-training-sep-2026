using Book.DataAccess.AppDbContextModels;
using BookNLayer.Domain.Features.BookFeature;
using Microsoft.AspNetCore.Mvc;

namespace BookNLayer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }




        // private readonly BookService _bookService = new BookService();

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var lst = await _bookService.GetBooks();
            return Ok(lst);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var item = await _bookService.GetBook(id);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(TblBook book)
        {
            var result = await _bookService.CreateBook(book);

            return WriteResponse(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, TblBook book)
        {
            var result = await _bookService.UpdateBook(id, book);

            return WriteResponse(result);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchBook(int id, PatchBookRequest book)
        {
            var result = await _bookService.PatchBook(id, book);

            return WriteResponse(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var item = await _bookService.DeleteBook(id);
            if (item is null)
            {
                return NotFound();
            }

            return Ok();
        }

        private IActionResult WriteResponse(BookWriteResult result)
        {
            if (result.Book is { } book)
            {
                return Ok(book);
            }

            return result.Error == BookWriteError.AuthorNotFound
                ? BadRequest("Author not found.")
                : NotFound();
        }
    }
}
