using E_CommerceProject.Domain.Common;

namespace E_CommerceProject.Domain.Entites.Products
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
