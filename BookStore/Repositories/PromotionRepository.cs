using BookStore.Data;
using BookStore.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories
{
    public class PromotionRepository : IPromotion
    {

        public async Task<IEnumerable<Promotion>> GetAllPromotionsAsync()
        {
            using (ApplicationContext context = Program.DbContext())
            {
                return await context.Promotions.ToListAsync();
            }
        }
    }
}
