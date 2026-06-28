using E_CommerceProject.Application.Contracts;
using E_CommerceProject.Application.Dtos.Produts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceProject.API.Controllers
{
   
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }

        #region GetAllProduct
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(int? BrandId,int? TypeId,CancellationToken ct)
        {
            var result = await productService.GetAllProductsAsync(BrandId,TypeId,ct);
            return ToActionResult(result);

        }
        #endregion

        #region Get Product by Id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken ct)
        {
            var product = await productService.GetProductByIdAsync(id, ct);
            return ToActionResult(product);
        }
        #endregion
        #region Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var brands = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }
        #endregion
        #region Get All Types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productService.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
        #endregion


    }
}
