using System.Text.Json.Serialization;

namespace server.Entities
{
    public class WishListItem
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int WishListId { get; set; }
        [JsonIgnore]
        public WishList WishList { get; set; }
    }
}
