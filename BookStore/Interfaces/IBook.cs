using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Interfaces
{
    public interface IBook
    {
        Task<IEnumerable<Book>> GetAllBooksWithAuthorsAsync();

        Task<Book> GetBookAsync(int id);
        Task<IEnumerable<Book>> GetBooksByNameAsync(string name);
        Task AddBookAsync(Book book);
        Task DeleteBookAsync(Book book);
        Task EditBookAsync(Book book);
    }
}
