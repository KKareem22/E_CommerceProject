using E_CommerceProject.Domain.Entites.Products;

namespace E_CommerceProject.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpec : BaseSpecifications<Product, int>
    {
        //Get All
        public ProductWithTypeAndBrandSpec(int? BrandId, int? TypeId) :
            base(p => (!BrandId.HasValue || p.BrandId == BrandId.Value) && (!TypeId.HasValue || p.TypeId == TypeId.Value))
        {
            AddInclude(x => x.Brand);
            AddInclude(x => x.Type);
        }

        //Get By Id
        public ProductWithTypeAndBrandSpec(int id) : base(x => x.Id == id)
        {
            AddInclude(x => x.Brand);
            AddInclude(x => x.Type);
        }
    }
}
