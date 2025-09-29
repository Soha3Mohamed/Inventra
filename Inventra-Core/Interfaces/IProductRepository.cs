using Inventra_Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventra_Core.Interfaces
{
    public interface IProductRepository
    {
        Task<bool> ProductExistsAsync(int productId);
        Task<Product> GetProductAsync(int productId);

        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task AddProductAsync(Product product);
        Task DeleteProductAsync(int productId);
        Task UpdateProductAsync(Product product);
        Task SaveChangesAsync();
        
    }
}
