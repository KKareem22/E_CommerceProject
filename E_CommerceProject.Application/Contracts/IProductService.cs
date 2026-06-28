using E_CommerceProject.Application.Dtos.Produts;

namespace E_CommerceProject.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(int? BrandId,int? TypeId,CancellationToken ct = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int Id, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
