using System;
using Book_LibraryManagment.Context;
using Book_LibraryManagment.DTOs;
using Book_LibraryManagment.Extensions;
using Book_LibraryManagment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Book_LibraryManagment.DTOs.ProductDtos;

namespace Book_LibraryManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly MyContext _db;

    public BooksController(MyContext db)
    {
        _db = db;
    }

    // GET: api/books?page=1&pageSize=10&search=novel&sort=title_desc
    [HttpGet]
    public async Task<ActionResult<PagedResultBook<ProductReadDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sort = null)
    {
        if (page <= 0) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 10;

        IQueryable<BookModel> q = _db.Books.AsNoTracking();

        // Search by title, author, or genre
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(b =>
                b.Title.ToLower().Contains(s) ||
                b.Author.ToLower().Contains(s) ||
                (b.Genre != null && b.Genre.ToLower().Contains(s)));
        }

        // Sorting
        q = sort?.ToLower() switch
        {
            "title_asc" => q.OrderBy(b => b.Title),
            "title_desc" => q.OrderByDescending(b => b.Title),
            "date_asc" => q.OrderBy(b => b.PublishedDate),
            "date_desc" => q.OrderByDescending(b => b.PublishedDate),
            _ => q.OrderBy(b => b.Title)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
                           .Select(b => b.ToReadDto())
                           .ToListAsync();

        return Ok(new PagedResultBook<ProductReadDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = total,
            Items = items
        });
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductReadDto>> GetById(int id)
    {
        var book = await _db.Books.FindAsync(id);
        return book is null ? NotFound() : Ok(book.ToReadDto());
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Create(ProductCreateDto dto)
    {
        var book = new BookModel
        {
            Title = dto.Title,
            Author = dto.Author,
            ISBN = dto.ISBN,
            PublishedDate = dto.PublishedDate,
            PageCount = dto.PageCount,
            Genre = dto.Genre,
            CreatedAt = DateTime.UtcNow
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book.ToReadDto());
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound();

        book.ProductUpdateDto(dto);
        book.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
