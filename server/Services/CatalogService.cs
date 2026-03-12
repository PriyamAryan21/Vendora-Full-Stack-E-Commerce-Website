using AutoMapper;
using server.Dto;
using server.Entities;
using server.Interface.Repository;
using server.Interface.Services;

namespace server.Services
{
    public class CatalogService:ICatalogService
    {
        private readonly IProductRepository productRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly IBrandRepository brandRepository;
        private readonly IImageService imageService;
        private readonly IMapper mapper;
        public CatalogService(IProductRepository productRepository, ICategoryRepository categoryRepository, IBrandRepository brandRepository, IImageService imageService, IMapper mapper)
        {
            this.productRepository = productRepository;
            this.categoryRepository = categoryRepository;
            this.brandRepository = brandRepository;
            this.imageService = imageService;
            this.mapper = mapper;
        }

        public async Task<Brand> CreateBrand(CreateBrandReq inData)
        {
            Image image = await this.imageService.SaveImageAsync(inData.Image);
            Brand brand = mapper.Map<Brand>(inData);
            brand.Image = image;
            return await this.brandRepository.AddAsync(brand);
        }

        public async Task<Category> CreateCategory(CreateCategoryReq inData)
        {
            Image image = await this.imageService.SaveImageAsync(inData.Image);
            Category category = mapper.Map<Category>(inData);
            category.Image = image;
            return await this.categoryRepository.AddAsync(category);
        }

        public async Task<Product> CreateProduct(CreateProductReq inData)
        {
            Category? category = await this.categoryRepository.GetByIdAsync(inData.CategoryId);
            Brand? brand = await this.brandRepository.GetByIdAsync(inData.BrandId);

            if (category == null) 
            {
                throw new Exception($"Category with id {inData.CategoryId} not found");
            }
            if(brand == null)
            {
                throw new Exception($"Brand with id {inData.BrandId} not found");
            }

            Image image = await this.imageService.SaveImageAsync(inData.Thumbnail);

            Product newProduct = mapper.Map<Product>(inData);
            newProduct.Brand = brand;
            newProduct.Category = category;
            newProduct.Thumbnail = image;
            newProduct.OriginalPrice = inData.Price;
            newProduct.Description = inData.Description;
            newProduct.StockQuantity = inData.StockQuantity;
            newProduct.IsFeatured = inData.IsFeatured;


            return await this.productRepository.AddAsync(newProduct);
        }

        public async Task DeleteBrand(int brandId)
        {
            Brand? brand = await this.brandRepository.GetByIdAsync(brandId);
            if(brand == null)
            {
                throw new Exception($"Brand with id {brandId} not found");
            }
            if (brand.ImageId.HasValue)
            { 
                await imageService.DeleteImageAsync(brand.ImageId.Value);
            }

            await brandRepository.DeleteAsync(brand);
        }

        public async Task DeleteCategory(int categoryId)
        {
            Category? category = await this.categoryRepository.GetByIdAsync(categoryId);
            if(category == null) 
            {
                throw new Exception($"Category with id {categoryId} not found");
            }
            if (category.ImageId.HasValue) { 
                await imageService.DeleteImageAsync(category.ImageId.Value);
            }
            await categoryRepository.DeleteAsync(category);
        }

        public async Task<IEnumerable<Brand>> GetAllBrands()
        {
            return await brandRepository.GetAllIncludingImage();
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await categoryRepository.GetAllIncludingImage();
        }

        public async Task<ProductPagination> GetAllProducts(CatalogSpec inData)
        {
            return await productRepository.GetAllIncludingChildEntities(inData);
        }

        public async Task DeleteProduct(int productId)
        {
            Product product = await productRepository.GetByIdAsync(productId);
            if(product == null)
            {
                throw new Exception($"Product with id {productId} not found");
            }
            if (product.ThumbnailId.HasValue)
            { 
                await imageService.DeleteImageAsync(product.ThumbnailId.Value);
            }
            await productRepository.DeleteAsync(product);
        }

     
    }

}
