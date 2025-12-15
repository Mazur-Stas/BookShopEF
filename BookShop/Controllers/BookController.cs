using Microsoft.AspNetCore.Mvc;
using Storage.Interfaces;
using Storage.Models;

namespace BookShop.Controllers;


[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAll());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _service.GetById(id);
        return book == null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Book book)
    {
        try
        {
            var created = await _service.Add(book);
            return Created("/books", created);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Book book)
    {
        book.Id = id;

        try
        {
            var updated = await _service.Update(book);
            return updated == null ? NotFound() : Ok(updated);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool removed = await _service.Delete(id);
        return removed ? NoContent() : NotFound();
    }
}