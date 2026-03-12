using server.Dto;
using server.Entities;

namespace server.Interface.Services
{
    public interface IWishListService
    {
        Task<WishList?> GetWithListIncludeProductAsync(int userId);
        Task AddToWishlistAsync(AddWishlistItemDto item);
        Task RemoveFromWishListAsync(int userId, int productId);
    }
}
