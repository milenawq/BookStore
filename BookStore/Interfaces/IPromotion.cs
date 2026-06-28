using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Interfaces
{
    public interface IPromotion
    {
        Task<IEnumerable<Promotion>> GetAllPromotionsAsync();
    }
}
