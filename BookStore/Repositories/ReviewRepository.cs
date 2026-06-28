using BookStore.Data;
using BookStore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories
{
    public class ReviewRepository : IReview
    {

        public async Task<IEnumerable<Review>> GetAllReviewsAsync(int bookId)
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Reviews.Where(e => e.BookId == bookId).ToListAsync();
            }
        }
    }
}
