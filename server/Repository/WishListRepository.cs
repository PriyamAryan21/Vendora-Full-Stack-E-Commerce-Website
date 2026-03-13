using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Entities;
using server.Interface.Repository;

namespace server.Repository
{
    public class WishListRepository : GenericRepository<WishList>, IWishListRepository
    {
        private readonly DataContex contex;
        public WishListRepository(DataContex contex) : base(contex)
        {
            this.contex = contex;
        }

        public async Task<WishList?> GetWishListByUserIdAsync(int userId)
        {
            return await contex.WishLists
                .Include(w => w.WishListItems)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public async Task<WishList?> GetWishListByUserIdIncludeProductAsync(int userId)
        {
            return await contex.WishLists
                .Include(w => w.WishListItems)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p=> p.Thumbnail)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
    }
}
