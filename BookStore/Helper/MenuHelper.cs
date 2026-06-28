using BookStore.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Helper
{
    public class MenuHelper
    {
        private readonly BookRepository _bookRepository = new BookRepository();
        private readonly AuthorRepository _authorRepository = new AuthorRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();
        private readonly OrderRepository _orderRepository = new OrderRepository();
        private readonly PromotionRepository _promotionRepository = new PromotionRepository();
        private readonly ReviewRepository _reviewRepository = new ReviewRepository();

        public async Task StartAsync()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("====== МАГАЗИН КНИГ ======");
                Console.WriteLine("1. Показати всі книги");
                Console.WriteLine("2. Знайти книгу за назвою");
                Console.WriteLine("3. Додати книгу");
                Console.WriteLine("4. Редагувати книгу");
                Console.WriteLine("5. Видалити книгу");
                Console.WriteLine();
                Console.WriteLine("6. Показати всіх авторів");
                Console.WriteLine("7. Додати автора");
                Console.WriteLine("8. Знайти автора за ім'ям");
                Console.WriteLine();
                Console.WriteLine("9. Показати всі категорії");
                Console.WriteLine("10. Додати категорію");
                Console.WriteLine("11. Редагувати категорію");
                Console.WriteLine();
                Console.WriteLine("12. Показати всі замовлення");
                Console.WriteLine("13. Додати замовлення");
                Console.WriteLine("14. Редагувати замовлення");
                Console.WriteLine("15. Видалити замовлення");
                Console.WriteLine();
                Console.WriteLine("16. Показати всі акції");
                Console.WriteLine("17. Показати відгуки книги");
                Console.WriteLine();
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");


                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await ShowAllBooksAsync();
                        break;

                    case "2":
                        await SearchBookByNameAsync();
                        break;

                    case "3":
                        await AddBookAsync();
                        break;

                    case "4":
                        await UpdateBookAsync();
                        break;

                    case "5":
                        await DeleteBookAsync();
                        break;

                    case "6":
                        await ShowAllAuthorsAsync();
                        break;

                    case "7":
                        await AddAuthorAsync();
                        break;

                    case "8":
                        await SearchAuthorByNameAsync();
                        break;

                    case "9":
                        await ShowAllCategoriesAsync();
                        break;

                    case "10":
                        await AddCategoryAsync();
                        break;

                    case "11":
                        await UpdateCategoryAsync();
                        break;

                    case "12":
                        await ShowAllOrdersAsync();
                        break;

                    case "13":
                        await AddOrderAsync();
                        break;

                    case "14":
                        await UpdateOrderAsync();
                        break;

                    case "15":
                        await DeleteOrderAsync();
                        break;

                    case "16":
                        await ShowAllPromotionsAsync();
                        break;

                    case "17":
                        await ShowBookReviewsAsync();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }


        private async Task ShowAllBooksAsync()
        {
            Console.Clear();
            Console.WriteLine("====== СПИСОК КНИГ ======\n");

            try
            {
                var books = await _bookRepository.GetAllBooksWithAuthorsAsync();

                if (!books.Any())
                {
                    Console.WriteLine("Книг не знайдено.");
                    Pause();
                    return;
                }

                foreach (var book in books)
                {
                    Console.WriteLine($"Id: {book.Id}");
                    Console.WriteLine($"Назва: {book.Title}");
                    Console.WriteLine($"Ціна: {book.Price}");

                    if (book.Authors.Any())
                    {
                        Console.WriteLine("Автори:");

                        foreach (var author in book.Authors)
                        {
                            Console.WriteLine($"- {author.Name}");
                        }
                    }

                    Console.WriteLine("------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task SearchBookByNameAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ПОШУК КНИГИ ======\n");

            Console.Write("Введіть назву книги: ");
            string name = Console.ReadLine();

            try
            {
                var books = await _bookRepository.GetBooksByNameAsync(name);

                if (!books.Any())
                {
                    Console.WriteLine("Книги не знайдено.");
                    Pause();
                    return;
                }

                foreach (var book in books)
                {
                    Console.WriteLine($"Id: {book.Id}");
                    Console.WriteLine($"Назва: {book.Title}");
                    Console.WriteLine($"Ціна: {book.Price}");
                    Console.WriteLine("--------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task AddBookAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ДОДАВАННЯ КНИГИ ======\n");

            try
            {
                Console.Write("Введіть назву книги: ");
                string title = Console.ReadLine();

                Console.Write("Введіть опис книги: ");
                string description = Console.ReadLine();

                Console.Write("Введіть дату публікації (дд.мм.рррр): ");
                DateTime publishedOn = DateTime.Parse(Console.ReadLine());

                Console.Write("Введіть видавця: ");
                string publisher = Console.ReadLine();

                Console.Write("Введіть ціну: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Введіть Id категорії: ");
                int categoryId = int.Parse(Console.ReadLine());

                // Показываем всех авторов
                var authors = await _authorRepository.GetAllAuthorsAsync();

                Console.WriteLine("\nСписок авторів:");

                foreach (var author in authors)
                {
                    Console.WriteLine($"{author.Id}. {author.Name}");
                }

                Console.Write("\nВведіть Id авторів через кому: ");

                string input = Console.ReadLine();

                List<int> authorIds = input
                    .Split(',')
                    .Select(x => int.Parse(x.Trim()))
                    .ToList();

                List<Author> selectedAuthors = new();

                foreach (int id in authorIds)
                {
                    Author author = await _authorRepository.GetAuthorAsync(id);

                    if (author != null)
                    {
                        selectedAuthors.Add(author);
                    }
                }

                Book book = new Book()
                {
                    Title = title,
                    Description = description,
                    PublishedOn = publishedOn,
                    Publisher = publisher,
                    Price = price,
                    CategoryId = categoryId,
                    Authors = selectedAuthors
                };

                await _bookRepository.AddBookAsync(book);

                Console.WriteLine("\nКнигу успішно додано.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильний формат введення.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task UpdateBookAsync()
        {
            Console.Clear();
            Console.WriteLine("====== РЕДАГУВАННЯ КНИГИ ======\n");

            try
            {
                Console.Write("Введіть Id книги: ");
                int id = int.Parse(Console.ReadLine());

                Book book = await _bookRepository.GetBookAsync(id);

                if (book == null)
                {
                    Console.WriteLine("Книгу не знайдено.");
                    Pause();
                    return;
                }

                Console.WriteLine($"Поточна назва: {book.Title}");
                Console.Write("Нова назва: ");
                book.Title = Console.ReadLine();

                Console.WriteLine($"Поточний опис: {book.Description}");
                Console.Write("Новий опис: ");
                book.Description = Console.ReadLine();

                Console.WriteLine($"Поточна ціна: {book.Price}");
                Console.Write("Нова ціна: ");
                book.Price = decimal.Parse(Console.ReadLine());

                Console.WriteLine($"Поточний видавець: {book.Publisher}");
                Console.Write("Новий видавець: ");
                book.Publisher = Console.ReadLine();

                await _bookRepository.EditBookAsync(book);

                Console.WriteLine("\nКнигу успішно оновлено.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильний формат введення.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();

        }
        private async Task DeleteBookAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ВИДАЛЕННЯ КНИГИ ======\n");

            try
            {
                Console.Write("Введіть Id книги: ");
                int id = int.Parse(Console.ReadLine());

                Book book = await _bookRepository.GetBookAsync(id);

                if (book == null)
                {
                    Console.WriteLine("Книгу не знайдено.");
                    Pause();
                    return;
                }

                await _bookRepository.DeleteBookAsync(book);

                Console.WriteLine("Книгу успішно видалено.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильний формат Id.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        private async Task ShowAllAuthorsAsync()
        {
            Console.Clear();
            Console.WriteLine("====== СПИСОК АВТОРІВ ======\n");

            try
            {
                var authors = await _authorRepository.GetAllAuthorsAsync();

                if (!authors.Any())
                {
                    Console.WriteLine("Авторів не знайдено.");
                    Pause();
                    return;
                }

                foreach (var author in authors)
                {
                    Console.WriteLine($"{author.Id}. {author.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task AddAuthorAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ДОДАВАННЯ АВТОРА ======\n");

            try
            {
                Console.Write("Введіть ім'я автора: ");
                string name = Console.ReadLine();

                Author author = new Author()
                {
                    Name = name
                };

                await _authorRepository.AddAuthorAsync(author);

                Console.WriteLine("Автора успішно додано.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task SearchAuthorByNameAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ПОШУК АВТОРА ======\n");

            try
            {
                Console.Write("Введіть ім'я автора: ");
                string name = Console.ReadLine();

                var authors = await _authorRepository.GetAuthorsByNameAsync(name);

                if (!authors.Any())
                {
                    Console.WriteLine("Авторів не знайдено.");
                    Pause();
                    return;
                }

                foreach (var author in authors)
                {
                    Console.WriteLine($"{author.Id}. {author.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        private async Task ShowAllCategoriesAsync()
        {
            Console.Clear();
            Console.WriteLine("====== СПИСОК КАТЕГОРІЙ ======\n");

            try
            {
                var categories = await _categoryRepository.GetAllCategoriesAsync();

                if (!categories.Any())
                {
                    Console.WriteLine("Категорій не знайдено.");
                    Pause();
                    return;
                }

                foreach (var category in categories)
                {
                    Console.WriteLine($"Id: {category.Id}");
                    Console.WriteLine($"Назва: {category.Name}");
                    Console.WriteLine($"Опис: {category.Description}");
                    Console.WriteLine(new string('-', 30));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();

        }
        private async Task AddCategoryAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ДОДАВАННЯ КАТЕГОРІЇ ======\n");

            try
            {
                Console.Write("Введіть назву категорії: ");
                string name = Console.ReadLine();

                Console.Write("Введіть опис категорії: ");
                string description = Console.ReadLine();

                Category category = new Category()
                {
                    Name = name,
                    Description = description
                };

                await _categoryRepository.AddCategoryAsync(category);

                Console.WriteLine("Категорію успішно додано.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task UpdateCategoryAsync()
        {
            Console.Clear();
            Console.WriteLine("====== РЕДАГУВАННЯ КАТЕГОРІЇ ======\n");

            try
            {
                Console.Write("Введіть Id категорії: ");
                int id = int.Parse(Console.ReadLine());

                Category category = await _categoryRepository.GetCategoryAsync(id);

                if (category == null)
                {
                    Console.WriteLine("Категорію не знайдено.");
                    Pause();
                    return;
                }

                Console.WriteLine($"Поточна назва: {category.Name}");
                Console.Write("Нова назва: ");
                category.Name = Console.ReadLine();

                Console.WriteLine($"Поточний опис: {category.Description}");
                Console.Write("Новий опис: ");
                category.Description = Console.ReadLine();

                await _categoryRepository.UpdateCategoryAsync(category);

                Console.WriteLine("Категорію успішно оновлено.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат Id.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        private async Task ShowAllOrdersAsync()
        {
            Console.Clear();
            Console.WriteLine("====== СПИСОК ЗАМОВЛЕНЬ ======\n");

            try
            {
                var orders = await _orderRepository.GetAllOrdersAsync();

                if (!orders.Any())
                {
                    Console.WriteLine("Замовлень не знайдено.");
                    Pause();
                    return;
                }

                foreach (var order in orders)
                {
                    Console.WriteLine($"Id: {order.Id}");
                    Console.WriteLine($"Покупець: {order.CustomerName}");
                    Console.WriteLine($"Місто: {order.City}");
                    Console.WriteLine($"Адреса: {order.Address}");
                    Console.WriteLine($"Відправлено: {order.Shipped}");
                    Console.WriteLine(new string('-', 30));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task AddOrderAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ДОДАВАННЯ ЗАМОВЛЕННЯ ======\n");

            try
            {
                Console.Write("Введіть ім'я покупця: ");
                string customerName = Console.ReadLine();

                Console.Write("Введіть місто: ");
                string city = Console.ReadLine();

                Console.Write("Введіть адресу: ");
                string address = Console.ReadLine();

                Console.Write("Замовлення відправлено? true/false: ");
                bool shipped = bool.Parse(Console.ReadLine());

                Order order = new Order()
                {
                    CustomerName = customerName,
                    City = city,
                    Address = address,
                    Shipped = shipped,
                    Lines = new List<OrderLine>()
                };

                await _orderRepository.AddOrderAsync(order);

                Console.WriteLine("Замовлення успішно додано.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат введення.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task UpdateOrderAsync()
        {
            Console.Clear();
            Console.WriteLine("====== РЕДАГУВАННЯ ЗАМОВЛЕННЯ ======\n");

            try
            {
                Console.Write("Введіть Id замовлення: ");
                int id = int.Parse(Console.ReadLine());

                Order order = await _orderRepository.GetOrderAsync(id);

                if (order == null)
                {
                    Console.WriteLine("Замовлення не знайдено.");
                    Pause();
                    return;
                }

                Console.Write("Нове ім'я покупця: ");
                order.CustomerName = Console.ReadLine();

                Console.Write("Нове місто: ");
                order.City = Console.ReadLine();

                Console.Write("Нова адреса: ");
                order.Address = Console.ReadLine();

                Console.Write("Замовлення відправлено? (так/ні): ");
                string answer = Console.ReadLine().Trim().ToLower();

                if (answer == "так")
                    order.Shipped = true;
                else if (answer == "ні")
                    order.Shipped = false;
                else
                {
                    Console.WriteLine("Введіть тільки 'так' або 'ні'.");
                    Pause();
                    return;
                }

                await _orderRepository.UpdateOrderAsync(order);

                Console.WriteLine("Замовлення успішно оновлено.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат введення.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task DeleteOrderAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ВИДАЛЕННЯ ЗАМОВЛЕННЯ ======\n");

            try
            {
                Console.Write("Введіть Id замовлення: ");
                int id = int.Parse(Console.ReadLine());

                Order order = await _orderRepository.GetOrderAsync(id);

                if (order == null)
                {
                    Console.WriteLine("Замовлення не знайдено.");
                    Pause();
                    return;
                }

                await _orderRepository.DeleteOrderAsync(order);

                Console.WriteLine("Замовлення успішно видалено.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат Id.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }

        private async Task ShowAllPromotionsAsync()
        {
            Console.Clear();
            Console.WriteLine("====== СПИСОК АКЦІЙ ======\n");

            try
            {
                var promotions = await _promotionRepository.GetAllPromotionsAsync();

                if (!promotions.Any())
                {
                    Console.WriteLine("Акцій не знайдено.");
                    Pause();
                    return;
                }

                foreach (var promotion in promotions)
                {
                    Console.WriteLine($"Id: {promotion.Id}");
                    Console.WriteLine($"Назва: {promotion.Name}");
                    Console.WriteLine($"Знижка у відсотках: {promotion.Percent}");
                    Console.WriteLine($"Знижка сумою: {promotion.Amount}");
                    Console.WriteLine($"Id книги: {promotion.BookId}");
                    Console.WriteLine(new string('-', 30));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }
        private async Task ShowBookReviewsAsync()
        {
            Console.Clear();
            Console.WriteLine("====== ВІДГУКИ КНИГИ ======\n");

            try
            {
                Console.Write("Введіть Id книги: ");
                int bookId = int.Parse(Console.ReadLine());

                var reviews = await _reviewRepository.GetAllReviewsAsync(bookId);

                if (!reviews.Any())
                {
                    Console.WriteLine("Відгуків для цієї книги не знайдено.");
                    Pause();
                    return;
                }

                foreach (var review in reviews)
                {
                    Console.WriteLine($"Id: {review.Id}");
                    Console.WriteLine($"Користувач: {review.UserName}");
                    Console.WriteLine($"Email: {review.UserEmail}");
                    Console.WriteLine($"Коментар: {review.Comment}");
                    Console.WriteLine($"Оцінка: {review.Stars}");
                    Console.WriteLine(new string('-', 30));
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат Id.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Pause();
        }


        private void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
