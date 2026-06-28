using E_CommerceProject.Domain.Common;

namespace E_CommerceProject.Domain.Entites.Products
{
    public class ProductType: BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
