using Storage.Models;

namespace Storage.Interfaces;

public interface IBookService
{
    Task<Book[]> GetAll();
    Task<Book?> GetById(int id);
    Task<Book> Add(Book book);
    Task<Book?> Update(Book book);
    Task<bool> Delete(int id);
}
