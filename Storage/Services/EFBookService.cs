using Storage.Interfaces;
using Storage.Models;

namespace Storage.Services;


public class EFBookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly IDescriptionValidatorService _validator;

    public EFBookService(
        IBookRepository repository,
        IDescriptionValidatorService validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public Task<Book[]> GetAll() =>  _repository.GetAll();

    public Task<Book?> GetById(int id) => _repository.GetById(id);

    public async Task<Book> Add(Book book)
    {
        Validate(book);

        if (_validator.ContainsBannedWords(book.Description))
            throw new Exception("Description contains forbidden words");

        return await _repository.Add(book);
    }

    public async Task<Book?> Update(Book book)
    {
        Validate(book);

        if (_validator.ContainsBannedWords(book.Description))
            throw new Exception("Description contains forbidden words");

        return await _repository.Update(book);
    }

    public Task<bool> Delete(int id) => _repository.Delete(id);

    private void Validate(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new Exception("Title is required");

        if (string.IsNullOrWhiteSpace(book.Author))
            throw new Exception("Author is required");

        if (book.Year < 1500 || book.Year > DateTime.Now.Year)
            throw new Exception("Invalid year");
    }
}