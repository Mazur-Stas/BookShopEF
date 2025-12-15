using Microsoft.EntityFrameworkCore;
using Storage.Interfaces;
using Storage.Models;

namespace Storage.Repository;


public class EFBookRepository : IBookRepository
{
    private readonly DataContext _context;

    public EFBookRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<Book[]> GetAll()
    {
        return await _context.Books.ToArrayAsync();
    }

    public async Task<Book?> GetById(int id)
    {
        return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> Add(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> Update(Book book)
    {
        var existing = await _context.Books.FirstOrDefaultAsync(b => b.Id == book.Id);
        if (existing == null)
            return null;

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Year = book.Year;
        existing.Description = book.Description;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null)
            return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}