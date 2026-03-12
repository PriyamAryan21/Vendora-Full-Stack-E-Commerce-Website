using server.Entities;

namespace server.Interface.Repository
{
    public interface IWishListRepository:IGenericRepository<WishList>
    {
        Task<WishList?> GetWishListByUserIdIncludeProductAsync(int userId);
        Task<WishList?> GetWishListByUserIdAsync(int userId);
    }
}
