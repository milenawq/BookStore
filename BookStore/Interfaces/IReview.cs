using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Interfaces
{
    public interface IReview
    {
        Task<IEnumerable<Review>> GetAllReviewsAsync(int bookId);
    }
}
