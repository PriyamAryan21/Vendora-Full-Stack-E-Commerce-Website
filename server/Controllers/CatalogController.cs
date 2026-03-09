using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server.Dto;
using server.Entities;
using server.Interface.Repository;
using server.Interface.Services;
using server.Repository;

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class CatalogController : ControllerBase
    {
        private readonly ICatalogService catalogService;
        public CatalogController(ICatalogService catalogService)
        {
            this.catalogService = catalogService;
        }

        #region product api
        [HttpPost]
        [Route("product/getall")]
        //[Authorize(Roles ="ADMIN,USER")]
        public async Task<ActionResult<ResponseDto>> GetAllProduct(CatalogSpec req)
        {
            ResponseDto response = new ResponseDto();
            Pagination<Product> products = await catalogService.GetAllProducts(req);
            response.Data = products;
            return Ok(response);
        }

        //[HttpGet]
        //[Route("getproduct/{productId}")]
        //[Authorize(Roles = "ADMIN,USER")]
        //public async Task<ActionResult<ResponseDto>> GetProduct(int productId)
        //{
        //    ResponseDto response = new ResponseDto();
        //    Product product = await productRepository.GetByIdAsync(productId);
        //    response.Data = product;

        //    return Ok(response);
        //}

        [HttpPost]
        [Route("product/create")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult> CreateProduct(CreateProductReq newProduct)
        {
            ResponseDto response = new ResponseDto();
            Product product = await catalogService.CreateProduct(newProduct);
            response.Data = product;
            return Ok(response);
        }

        [HttpDelete]
        [Route("product/delete/{productId}")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> DeleteProduct(int productId)
        {
            ResponseDto response = new ResponseDto();
            await catalogService.DeleteProduct(productId);
            response.Message = "Product deleted successfully";
            return Ok(response);
        }
        #endregion 


        #region category api
        [HttpGet]
        [Route("category/getall")]
        //[Authorize(Roles = "ADMIN,USER")]
        public async Task<ActionResult<ResponseDto>> GetAllCategories()
        {
            ResponseDto response = new ResponseDto();
            IEnumerable<Category> categories = await catalogService.GetAllCategories();
            response.Data = categories;
            return Ok(response);
        }

        //[HttpGet]
        //[Route("getproduct/{productId}")]
        //[Authorize(Roles = "ADMIN,USER")]
        //public async Task<ActionResult<ResponseDto>> GetProduct(int productId)
        //{
        //    ResponseDto response = new ResponseDto();
        //    Product product = await productRepository.GetByIdAsync(productId);
        //    response.Data = product;

        //    return Ok(response);
        //}

        [HttpPost]
        [Route("category/create")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult> CreateCategory(CreateCategoryReq newCategory)
        {
            ResponseDto response = new ResponseDto();
            Category category = await catalogService.CreateCategory(newCategory);
            response.Data = category;
            return Ok(response);
        }

        [HttpDelete]
        [Route("category/delete/{categoryId}")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> DeleteCategory(int categoryId)
        {
            ResponseDto response = new ResponseDto();
            await catalogService.DeleteCategory(categoryId);
            response.Message = "Category deleted successfully";
            return Ok(response);
        }
        #endregion


        #region brand api
        [HttpGet]
        [Route("brand/getall")]
        //[Authorize(Roles = "ADMIN,USER")]
        public async Task<ActionResult<ResponseDto>> GetAllBrand()
        {
            ResponseDto response = new ResponseDto();
            IEnumerable<Brand> brands = await catalogService.GetAllBrands();
            response.Data = brands;
            return Ok(response);
        }

        //[HttpGet]
        //[Route("getproduct/{productId}")]
        //[Authorize(Roles = "ADMIN,USER")]
        //public async Task<ActionResult<ResponseDto>> GetProduct(int productId)
        //{
        //    ResponseDto response = new ResponseDto();
        //    Product product = await productRepository.GetByIdAsync(productId);
        //    response.Data = product;

        //    return Ok(response);
        //}

        [HttpPost]
        [Route("brand/create")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult> CreateBrand(CreateBrandReq newBrand)
        {
            ResponseDto response = new ResponseDto();
            Brand brand = await catalogService.CreateBrand(newBrand);
            response.Data = brand;
            return Ok(response);
        }

        [HttpDelete]
        [Route("brand/delete/{brandId}")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> DeleteBrand(int brandId)
        {
            ResponseDto response = new ResponseDto();
            await catalogService.DeleteBrand(brandId);
            response.Message = "Brand deleted successfully";
            return Ok(response);
        }
        #endregion
    }
}
