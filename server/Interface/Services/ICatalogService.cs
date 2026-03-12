using server.Dto;
using server.Entities;

namespace server.Interface.Services
{
    public interface ICatalogService
    {
        //Product
        Task<ProductPagination> GetAllProducts(CatalogSpec req);
        Task<Product> CreateProduct(CreateProductReq inData);
        Task DeleteProduct(int productId);

        //Brand
        Task<IEnumerable<Brand>> GetAllBrands();
        Task<Brand> CreateBrand(CreateBrandReq inData);
        Task DeleteBrand(int brandId);

        //Category
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category> CreateCategory(CreateCategoryReq inData);
        Task DeleteCategory(int categoryId);
    }
}
