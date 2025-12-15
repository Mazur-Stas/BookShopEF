using Storage.Interfaces;
using Storage.Models;

namespace BookShop.Repositories;

public class BookRepository : IBookRepository
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public Task<Book[]> GetAll()
    {
        return Task.FromResult(_books.ToArray());
    }

    public Task<Book?> GetById(int id)
    {
        return Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
    }

    public Task<Book> Add(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
        return Task.FromResult(book);
    }

    public Task<Book?> Update(Book book)
    {
        var existing = _books.FirstOrDefault(b => b.Id == book.Id);
        if (existing == null)
            return Task.FromResult<Book?>(null);

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Year = book.Year;
        existing.Description = book.Description;

        return Task.FromResult(existing);
    }

    public Task<bool> Delete(int id)
    {
        var existing = _books.FirstOrDefault(b => b.Id == id);
        if (existing == null)
            return Task.FromResult(false);

        _books.Remove(existing);
        return Task.FromResult(true);
    }
}