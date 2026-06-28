using AutoMapper;
using E_CommerceProject.Application.Common;
using E_CommerceProject.Application.Contracts;
using E_CommerceProject.Application.Dtos.Produts;
using E_CommerceProject.Application.Specifications;
using E_CommerceProject.Domain.Contracts;
using E_CommerceProject.Domain.Entites.Products;

namespace E_CommerceProject.Application.Services
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.OK(data);

        }

        public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(int? BrandId, int? TypeId, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(BrandId,TypeId);
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec,ct);
            return Result<IReadOnlyList<ProductDto>>.OK(_mapper.Map<IReadOnlyList<ProductDto>>(products));
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            return Result<IReadOnlyList<TypeDto>>.OK(_mapper.Map<IReadOnlyList<TypeDto>>(types));
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int Id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(Id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec,ct);
            if (product is null)
                return Error.NotFound($"Product of Id=>{Id} is not found .");
            return _mapper.Map<ProductDto>(product);
        }
    }
}
