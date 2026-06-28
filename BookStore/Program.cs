
using BookStore.Data;
using BookStore.Helper;
using BookStore.Interfaces;
using BookStore.Repositories;

namespace BookStore
{
    public class Program
    {
        private static IBook _books;

        public static ApplicationContext DbContext() => new ApplicationContextFactory().CreateDbContext();
        static void Initialize()
        {
            new DbInit().Init(DbContext());
            _books = new BookRepository();
        }

        static async Task Main()
        {
            Initialize();
            MenuHelper menu = new MenuHelper();
            await menu.StartAsync();

        }
    }
}
