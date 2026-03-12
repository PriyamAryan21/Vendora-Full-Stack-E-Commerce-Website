using server.Dto;
using server.Entities;
using server.Interface.Repository;
using server.Interface.Services;
using server.Repository;

namespace server.Services
{
    public class WishListService : IWishListService
    {
        private readonly IWishListRepository repo;
        private readonly IWishListItemRepository wishListItemRepo;
        private readonly IProductRepository productRepository;

        public WishListService(IWishListRepository repo, IWishListItemRepository wishListItemRepo, IProductRepository productRepository)
        {
            this.repo = repo;
            this.wishListItemRepo = wishListItemRepo;
            this.productRepository = productRepository;
        }
        public async Task AddToWishlistAsync(AddWishlistItemDto item)
        {
            var WishList = await repo.GetWishListByUserIdAsync(item.UserId);
            if (WishList == null)
            {
                WishList = new WishList()
                {
                    UserId = item.UserId,
                    WishListItems = new List<WishListItem>()
                };
                await repo.AddAsync(WishList);
            }

            var productExists = await productRepository.GetByIdAsync(item.ProductId);
            if(productExists == null)
            {
                throw new Exception("Product not found");
            }

            var itemExists = WishList.WishListItems.Any(w => w.ProductId == item.ProductId);
            if (!itemExists)
            {
                await wishListItemRepo.AddAsync(new WishListItem
                {
                    ProductId = item.ProductId,
                    WishListId = WishList.Id
                });
            }
        }

        public async Task<WishList?> GetWithListIncludeProductAsync(int userId)
        {
            return await repo.GetWishListByUserIdIncludeProductAsync(userId);
        }

        public async Task RemoveFromWishListAsync(int userId, int productId)
        {
            var wishList = await repo.GetWishListByUserIdAsync(userId);
            if (wishList == null)
            {
                throw new Exception("WishList not found");
            }
            var wishListItem = wishList.WishListItems.FirstOrDefault(w=> w.ProductId == productId);
            if(wishListItem == null)
            {
                throw new Exception("Product not found in wishlist");
            }
            await wishListItemRepo.DeleteAsync(wishListItem);
        }
    }
}
