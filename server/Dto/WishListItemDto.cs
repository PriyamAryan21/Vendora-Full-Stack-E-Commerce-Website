namespace server.Dto
{
    public class AddWishlistItemDto
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
    }

    public class WishListItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public ProductResDto Product { get; set; }
    }
}
