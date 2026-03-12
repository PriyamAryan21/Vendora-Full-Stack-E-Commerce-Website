namespace server.Entities
{
    public class Product : AutitBaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal NewPrice 
        { 
            get 
            {
                if (DiscountAmount.HasValue && DiscountAmount>0)
                {
                    return OriginalPrice - DiscountAmount.Value;
                }
                if (DiscountPercentage.HasValue && DiscountPercentage >0)
                {
                    return OriginalPrice - (OriginalPrice * (DiscountPercentage.Value / 100));
                }
                
                return OriginalPrice;
                
            }
        }
        public bool IsOnDiscount 
        { 
            get 
            {
                return (DiscountAmount.HasValue && DiscountAmount > 0) || (DiscountPercentage.HasValue && DiscountPercentage > 0);
            }
        }
        public int StockQuantity { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public bool InStock 
        { 
            get { return StockQuantity > 0 ? true : false; } 
        }
        public bool IsFeatured { get; set; } = false;

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }
        public ICollection<ProductReview> ProductReviews { get; set; }
        public int? ThumbnailId { get; set; }
        public Image? Thumbnail { get; set; }

    }
}
