using BookStore.Data;
using BookStore.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Repositories
{
    public class BookRepository : IBook
    {
        public async Task AddBookAsync(Book book)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                context.Authors.AttachRange(book.Authors);
                await context.Books.AddAsync(book);
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteBookAsync(Book book)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                context.Remove(book);
                await context.SaveChangesAsync();
            }
        }

        public async Task EditBookAsync(Book book)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                var currentBook = context.Books
                    .Include(b => b.Authors)
                    .FirstOrDefault(b => b.Id == book.Id);

                if (currentBook is null) return;

                // Копируем простые свойства книги
                context.Entry(currentBook).CurrentValues.SetValues(book);

                // Получаем список ID авторов из book
                var incomingAuthorIds = book.Authors.Select(a => a.Id).ToList();

                // Загружаем авторов из базы по этим ID, чтобы избежать конфликта трекинга
                var updatedAuthors = context.Authors
                    .Where(a => incomingAuthorIds.Contains(a.Id))
                    .ToList();

                // Удаляем старых авторов, которых больше нет в обновлённом списке
                currentBook.Authors = currentBook.Authors.Where(a => !incomingAuthorIds.Contains(a.Id)).ToList();

                // Добавляем новых авторов, которых ещё нет в currentBook.Authors
                foreach (var author in updatedAuthors)
                {
                    if (!currentBook.Authors.Any(a => a.Id == author.Id))
                    {
                        currentBook.Authors.Add(author);
                    }
                }

                context.SaveChanges();
            }
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.ToListAsync();
            }
        }

        public async Task<IEnumerable<Book>> GetAllBooksWithAuthorsAsync()
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Authors).ToListAsync();
            }
        }

        public async Task<Book> GetBookAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.FirstOrDefaultAsync(e => e.Id == id);
            }
        }

        public async Task<IEnumerable<Book>> GetBooksByNameAsync(string name)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Where(e => e.Title.Contains(name)).ToListAsync();
            }
        }

        public async Task<Book> GetBookWithAuthorsAndReviewAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Authors).Include(e => e.Reviews).FirstOrDefaultAsync(e => e.Id == id);
            }
        }

        public async Task<Book> GetBookWithAuthorsAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Authors).FirstOrDefaultAsync(e => e.Id == id);
            }
        }

        public async Task<Book> GetBookWithCategoryAndAuthorsAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Category).Include(e => e.Authors).FirstOrDefaultAsync(e => e.Id == id);
            }
        }

        public async Task<Book> GetBookWithPromotionAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Promotion).FirstOrDefaultAsync(e => e.Id == id);
            }
        }

        public async Task<Book> GetBooksWithAuthorsAndReviewAndCategoryAsync(int id)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Books.Include(e => e.Category).Include(e => e.Authors).Include(e => e.Reviews).FirstOrDefaultAsync(e => e.Id == id);
            }
        }
    }
}
