using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server.Dto;
using server.Interface.Services;

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishListController : ControllerBase
    {
        private readonly IWishListService wishListService;
        private readonly IMapper mapper;
        public WishListController(IWishListService wishListService, IMapper mapper)
        {
            this.wishListService = wishListService;
            this.mapper = mapper;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<WishListItemDto>>> GetWishList(int userId)
        {
            var wishList = await wishListService.GetWithListIncludeProductAsync(userId);
            if (wishList == null)
            {
                return NotFound();
            }
            var wishListRes = mapper.Map<IEnumerable<WishListItemDto>>(wishList.WishListItems);
            return Ok(wishListRes);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ResponseDto>> AddToWishList([FromBody] AddWishlistItemDto wishlistItemDto)
        {
            ResponseDto res = new ResponseDto();
            await wishListService.AddToWishlistAsync(wishlistItemDto);
            res.Message = "Product added to wishlist successfully.";
            return Ok(res);
        }

        [HttpDelete("Remove/{userId}/{productId}")]
        public async Task<ActionResult<ResponseDto>> RemoveFromWishList(int userId, int productId)
        {
            ResponseDto res = new ResponseDto();
            await wishListService.RemoveFromWishListAsync(userId, productId);
            res.Message = "Product removed from wishlist successfully.";
            res.isSuccessed = true;
            return Ok(res);
        }
    }
}
